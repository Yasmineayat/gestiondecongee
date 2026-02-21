using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using gestionconge.Models;
using Microsoft.AspNetCore.Identity;
using System.Linq;

namespace gestionconge.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly congeContext _context;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            congeContext context,
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager,
            ILogger<AdminController> logger)
        {
            _context = context;
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }

        // Vérifier si l'utilisateur est admin
        private async Task<bool> IsAdminAsync()
        {
            // Vérifier d'abord le claim spécial pour la connexion forcée
            if (User.HasClaim("IsAdmin", "true")) return true;

            var identityUser = await _userManager.GetUserAsync(User);
            if (identityUser == null) return User.IsInRole("Administrateur");

            var roles = await _userManager.GetRolesAsync(identityUser);
            return roles.Contains("Administrateur");
        }

        // GET: Admin
        public async Task<IActionResult> Index()
        {
            if (!await IsAdminAsync())
            {
                return RedirectToAction("Index", "Dashboard");
            }

            try
            {
                // Récupérer toutes les demandes en attente avec les informations des utilisateurs
                var demandesEnAttente = await _context.DemandeConges
                    .Include(d => d.Utilisateur)
                    .Include(d => d.TypeConge)
                    .Where(d => d.Statut == "EnAttente")
                    .OrderBy(d => d.DateCreation)
                    .Select(d => new
                    {
                        d.Id,
                        NomEmploye = $"{d.Utilisateur.Prenom} {d.Utilisateur.Nom}",
                        d.Utilisateur.Email,
                        d.Utilisateur.NumeroEmploye,
                        TypeConge = d.TypeConge.Nom,
                        d.DateDebut,
                        d.DateFin,
                        d.NombreJours,
                        d.Motif,
                        d.DateCreation
                    })
                    .ToListAsync();

                // Récupérer aussi les demandes récentes (tous statuts) pour historique
                var toutesDemandes = await _context.DemandeConges
                    .Include(d => d.Utilisateur)
                    .Include(d => d.TypeConge)
                    .OrderByDescending(d => d.DateCreation)
                    .Take(50)
                    .Select(d => new
                    {
                        d.Id,
                        NomEmploye = $"{d.Utilisateur.Prenom} {d.Utilisateur.Nom}",
                        d.Utilisateur.Email,
                        d.Utilisateur.NumeroEmploye,
                        TypeConge = d.TypeConge.Nom,
                        d.DateDebut,
                        d.DateFin,
                        d.NombreJours,
                        d.Motif,
                        d.Statut,
                        d.DateCreation,
                        d.DateModification,
                        d.CommentaireManager
                    })
                    .ToListAsync();

                ViewBag.DemandesEnAttente = demandesEnAttente;
                ViewBag.ToutesDemandes = toutesDemandes;
                ViewBag.NombreEnAttente = demandesEnAttente.Count;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du chargement de la page admin");
                ViewBag.Error = "Une erreur s'est produite lors du chargement des demandes.";
                return View();
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accepter([FromForm] int id, [FromForm] string? commentaire = null)
        {
            if (!await IsAdminAsync()) return Json(new { success = false, message = "Non autorisé" });

            try
            {
                var demande = await _context.DemandeConges
                    .Include(d => d.Utilisateur)
                    .Include(d => d.TypeConge)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (demande == null) return Json(new { success = false, message = "Demande non trouvée" });
                if (demande.Statut != "EnAttente") return Json(new { success = false, message = "Cette demande a déjà été traitée" });

                // Résolution robuste de l'ID du modérateur
                int modifieParId = 0;
                var currentUserIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(currentUserIdStr) && int.TryParse(currentUserIdStr, out int parsedId))
                {
                    // Vérifier si cet ID existe vraiment dans la table Utilisateurs
                    if (await _context.Utilisateurs.AnyAsync(u => u.Id == parsedId))
                    {
                        modifieParId = parsedId;
                    }
                }
                
                if (modifieParId == 0)
                {
                    var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("AdminEmail");
                    if (!string.IsNullOrEmpty(userEmail))
                    {
                        var busUser = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == userEmail);
                        if (busUser != null) modifieParId = busUser.Id;
                    }
                }
                
                // Fallbacks si toujours 0
                if (modifieParId == 0)
                {
                    // Essayer l'ID manager de la demande
                    if (demande.ManagerId.HasValue && await _context.Utilisateurs.AnyAsync(u => u.Id == demande.ManagerId.Value))
                    {
                        modifieParId = demande.ManagerId.Value;
                    } 
                    // Essayer de trouver n'importe quel admin
                    else 
                    {
                        var adminUser = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Role == "Administrateur" || u.Role == "Admin");
                        if (adminUser != null) modifieParId = adminUser.Id;
                        // ULITME FALLBACK: Utilisateur de la demande lui-même (mieux que de crasher)
                        else modifieParId = demande.UtilisateurId; 
                    }
                }

                // 1. Mettre à jour la demande
                demande.Statut = "Approuvee";
                demande.DateModification = DateTime.Now;
                if (!string.IsNullOrEmpty(commentaire)) demande.CommentaireManager = commentaire;

                // 2. Mettre à jour le solde (filtré par année)
                int anneeDemande = demande.DateDebut.Year;
                var solde = await _context.SoldeConges
                    .FirstOrDefaultAsync(s => s.UtilisateurId == demande.UtilisateurId && 
                                             s.TypeCongeId == demande.TypeCongeId && 
                                             s.Annee == anneeDemande);
                
                if (solde != null)
                {
                    solde.JoursUtilises += demande.NombreJours;
                    // JoursRestants est calculé par la DB automatiquement
                }

                // 3. Créer l'historique
                var history = new HistoriqueConge
                {
                    DemandeCongeId = id,
                    AncienStatut = "EnAttente",
                    NouveauStatut = "Approuvee",
                    ModifieParUtilisateurId = modifieParId,
                    Commentaire = commentaire ?? "Demande approuvée par l'administrateur",
                    DateModification = DateTime.Now
                };
                _context.HistoriqueConges.Add(history);

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Demande approuvée avec succès.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                string fullErrorMessage = ex.Message;
                var currentEx = ex.InnerException;
                while (currentEx != null) { fullErrorMessage += " --> " + currentEx.Message; currentEx = currentEx.InnerException; }
                
                _logger.LogError(ex, "Erreur approbation {DemandeId}: {FullMessage}", id, fullErrorMessage);
                TempData["ErrorMessage"] = "Erreur lors de l'approbation : " + fullErrorMessage;
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Rejeter([FromForm] int id, [FromForm] string? commentaire = null)
        {
            if (!await IsAdminAsync()) return Json(new { success = false, message = "Non autorisé" });

            try
            {
                var demande = await _context.DemandeConges.Include(d => d.Utilisateur).FirstOrDefaultAsync(d => d.Id == id);
                if (demande == null) return Json(new { success = false, message = "Demande non trouvée" });
                if (demande.Statut != "EnAttente") return Json(new { success = false, message = "Cette demande a déjà été traitée" });
                if (string.IsNullOrEmpty(commentaire)) return Json(new { success = false, message = "Un commentaire est requis pour le rejet" });

                // Résolution robuste de l'ID du modérateur
                int modifieParId = 0;
                var currentUserIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(currentUserIdStr) && int.TryParse(currentUserIdStr, out int parsedId))
                {
                    if (await _context.Utilisateurs.AnyAsync(u => u.Id == parsedId))
                    {
                        modifieParId = parsedId;
                    }
                }
                
                if (modifieParId == 0)
                {
                    var userEmail = User.FindFirstValue(ClaimTypes.Email) ?? User.FindFirstValue("AdminEmail");
                    if (!string.IsNullOrEmpty(userEmail))
                    {
                        var busUser = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Email == userEmail);
                        if (busUser != null) modifieParId = busUser.Id;
                    }
                }
                
                // Fallbacks
                if (modifieParId == 0)
                {
                   if (demande.ManagerId.HasValue && await _context.Utilisateurs.AnyAsync(u => u.Id == demande.ManagerId.Value))
                   {
                       modifieParId = demande.ManagerId.Value;
                   }
                   else
                   {
                        var adminUser = await _context.Utilisateurs.FirstOrDefaultAsync(u => u.Role == "Administrateur" || u.Role == "Admin");
                        if (adminUser != null) modifieParId = adminUser.Id;
                        else modifieParId = demande.UtilisateurId;
                   }
                }

                demande.Statut = "Rejetee";
                demande.CommentaireManager = commentaire;
                demande.DateModification = DateTime.Now;

                _context.HistoriqueConges.Add(new HistoriqueConge
                {
                    DemandeCongeId = id,
                    AncienStatut = "EnAttente",
                    NouveauStatut = "Rejetee",
                    ModifieParUtilisateurId = modifieParId,
                    Commentaire = commentaire,
                    DateModification = DateTime.Now
                });

                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Demande rejetée.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                string fullErrorMessage = ex.Message;
                var currentEx = ex.InnerException;
                while (currentEx != null) { fullErrorMessage += " --> " + currentEx.Message; currentEx = currentEx.InnerException; }
                
                _logger.LogError(ex, "Erreur rejet {DemandeId}: {FullMessage}", id, fullErrorMessage);
                TempData["ErrorMessage"] = "Erreur lors du rejet : " + fullErrorMessage;
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Admin/CreateUserAccount
        // Action pour créer un compte Identity pour un utilisateur existant dans congeContext
        [HttpGet]
        public async Task<IActionResult> CreateUserAccount(string email, string password)
        {
            if (!await IsAdminAsync())
            {
                return Json(new { success = false, message = "Non autorisé" });
            }

            try
            {
                // Vérifier si l'utilisateur existe dans Identity
                var existingUser = await _userManager.FindByEmailAsync(email);
                if (existingUser != null)
                {
                    return Json(new { success = false, message = "Un compte avec cet email existe déjà dans Identity" });
                }

                // Vérifier si l'utilisateur existe dans congeContext
                var employeUser = await _context.Utilisateurs
                    .FirstOrDefaultAsync(u => u.Email == email);

                if (employeUser == null)
                {
                    return Json(new { success = false, message = "Utilisateur non trouvé dans la base de données" });
                }

                // Créer l'utilisateur dans Identity
                var identityUser = new IdentityUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await _userManager.CreateAsync(identityUser, password);

                if (result.Succeeded)
                {
                    // Ajouter le rôle correspondant
                    var roleName = employeUser.Role ?? "Employé";
                    if (await _userManager.IsInRoleAsync(identityUser, roleName))
                    {
                        // Déjà dans le rôle
                    }
                    else
                    {
                        await _userManager.AddToRoleAsync(identityUser, roleName);
                    }

                    _logger.LogInformation("Compte Identity créé pour {Email}", email);
                    return Json(new { success = true, message = $"Compte créé avec succès pour {email}" });
                }
                else
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    return Json(new { success = false, message = $"Erreur lors de la création: {errors}" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création du compte Identity pour {Email}", email);
                return Json(new { success = false, message = "Une erreur s'est produite lors de la création du compte" });
            }
        }

        // GET: Admin/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (!await IsAdminAsync())
            {
                return RedirectToAction("Index", "Dashboard");
            }

            if (id == null)
            {
                return NotFound();
            }

            var demande = await _context.DemandeConges
                .Include(d => d.Utilisateur)
                .Include(d => d.TypeConge)
                .Include(d => d.HistoriqueConges)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (demande == null)
            {
                return NotFound();
            }

            return View(demande);
        }
    }
}
