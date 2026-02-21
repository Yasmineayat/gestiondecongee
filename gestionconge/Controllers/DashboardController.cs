using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using gestionconge.Models;
using gestionconge.ViewModels;
using System.Linq;
using System.Collections.Generic;
using System;

namespace gestionconge.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly congeContext _context;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(congeContext context, ILogger<DashboardController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Récupérer l'utilisateur connecté
                // Récupérer l'utilisateur connecté
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdStr))
                    return RedirectToAction("Login", "Account");

                // Restriction : l'Admin n'a pas accès au Dashboard utilisateur
                // Mais l'employé spécifique doit passer même s'il a des reliquats de claims
                var userEmail = User.FindFirstValue(ClaimTypes.Email);
                if ((User.IsInRole("Administrateur") || User.HasClaim("IsAdmin", "true")) && userEmail != "employe@entreprise.com")
                {
                    return RedirectToAction("Index", "Admin");
                }

                var userId = int.Parse(userIdStr);
                var user = await _context.Utilisateurs
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                    return RedirectToAction("Login", "Account");

                // Construire le ViewModel
                var model = new DashboardViewModel
                {
                    NomUtilisateur = $"{user.Prenom} {user.Nom}",
                    RoleUtilisateur = user.Role,
                    EstManager = user.Role == "Manager" || user.Role == "Administrateur" || User.IsInRole("Administrateur") || User.HasClaim("IsAdmin", "true"),
                    DemandesEnAttente = await GetDemandesEnAttente(user.Id),
                    DemandesApprouvees = await GetDemandesApprouvees(user.Id),
                    DemandesRefusees = await GetDemandesRefusees(user.Id),
                    ProchainsConges = await GetProchainsConges(user.Id),
                    TotalDemandes = await GetTotalDemandes(user.Id),
                    DemandesEnCours = await GetDemandesEnCours(user.Id),
                    DemandesAValider = await GetDemandesAValider(user.Id),
                    DemandesParStatut = await GetDemandesParStatut(user.Id),
                    DemandesParMois = await GetDemandesParMois(user.Id),
                    Soldes = await GetSoldes(user.Id),
                    DemandesRecentes = await GetDemandesRecentes(user.Id),
                    DemandesAVerifier = (user.Role == "Manager" || user.Role == "Administrateur" || User.IsInRole("Administrateur") || User.HasClaim("IsAdmin", "true"))
                        ? await GetDemandesAVerifier(user.Id)
                        : new List<DemandeValidationViewModel>(),
                    CongesEnCoursEquipe = (user.Role == "Manager" || user.Role == "Administrateur" || User.IsInRole("Administrateur") || User.HasClaim("IsAdmin", "true"))
                        ? await GetCongesEnCoursEquipe(user.Id)
                        : new List<CongeEnCoursViewModel>()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du chargement du tableau de bord");

                // Retourner une vue avec un modèle vide plutôt qu'une vue par défaut
                return View(new DashboardViewModel
                {
                    NomUtilisateur = "Utilisateur",
                    RoleUtilisateur = "Employé",
                    EstManager = false,
                    Soldes = new List<SoldeViewModel>(),
                    DemandesRecentes = new List<DemandeViewModel>(),
                    DemandesAVerifier = new List<DemandeValidationViewModel>(),
                    CongesEnCoursEquipe = new List<CongeEnCoursViewModel>(),
                    DemandesParStatut = new Dictionary<string, int>
                    {
                        { "EnAttente", 0 },
                        { "Approuvee", 0 },
                        { "Rejetee", 0 },
                        { "Annulee", 0 }
                    },
                    DemandesParMois = new Dictionary<string, int>()
                });
            }
        }

        // Méthodes privées pour récupérer les données
        private async Task<int> GetDemandesEnAttente(int userId)
        {
            return await _context.DemandeConges
                .Where(d => d.UtilisateurId == userId && d.Statut == "EnAttente")
                .CountAsync();
        }

        private async Task<int> GetDemandesApprouvees(int userId)
        {
            var currentYear = DateTime.Now.Year;
            return await _context.DemandeConges
                .Where(d => d.UtilisateurId == userId &&
                           d.Statut == "Approuvee" &&
                           d.DateDebut.Year == currentYear)
                .CountAsync();
        }

        private async Task<int> GetDemandesRefusees(int userId)
        {
            return await _context.DemandeConges
                .Where(d => d.UtilisateurId == userId && d.Statut == "Rejetee")
                .CountAsync();
        }

        private async Task<int> GetProchainsConges(int userId)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);
            var next30Days = today.AddDays(30);

            return await _context.DemandeConges
                .Where(d => d.UtilisateurId == userId &&
                           d.Statut == "Approuvee" &&
                           d.DateDebut >= today &&
                           d.DateDebut <= next30Days)
                .CountAsync();
        }

        private async Task<int> GetTotalDemandes(int userId)
        {
            return await _context.DemandeConges
                .Where(d => d.UtilisateurId == userId)
                .CountAsync();
        }

        private async Task<int> GetDemandesEnCours(int userId)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return await _context.DemandeConges
                .Where(d => d.UtilisateurId == userId &&
                           d.Statut == "Approuvee" &&
                           d.DateDebut <= today &&
                           d.DateFin >= today)
                .CountAsync();
        }

        private async Task<int> GetDemandesAValider(int userId)
        {
            // Pour les managers, compter les demandes de leur équipe
            var user = await _context.Utilisateurs.FindAsync(userId);
            if (user?.Role != "Manager" && user?.Role != "Administrateur")
                return 0;

            return await _context.DemandeConges
                .Where(d => d.Statut == "EnAttente" &&
                           d.Utilisateur.ManagerId == userId)
                .CountAsync();
        }

        private async Task<Dictionary<string, int>> GetDemandesParStatut(int userId)
        {
            var currentYear = DateTime.Now.Year;

            var demandes = await _context.DemandeConges
                .Where(d => d.UtilisateurId == userId && d.DateDebut.Year == currentYear)
                .GroupBy(d => d.Statut)
                .Select(g => new { Statut = g.Key, Count = g.Count() })
                .ToListAsync();

            var result = new Dictionary<string, int>
            {
                { "EnAttente", 0 },
                { "Approuvee", 0 },
                { "Rejetee", 0 },
                { "Annulee", 0 }
            };

            foreach (var item in demandes)
            {
                result[item.Statut] = item.Count;
            }

            return result;
        }

        private async Task<Dictionary<string, int>> GetDemandesParMois(int userId)
        {
            var currentYear = DateTime.Now.Year;

            var demandes = await _context.DemandeConges
                .Where(d => d.UtilisateurId == userId && d.DateDebut.Year == currentYear)
                .GroupBy(d => d.DateDebut.Month)
                .Select(g => new { Mois = g.Key, Count = g.Count() })
                .ToListAsync();

            var result = new Dictionary<string, int>();
            var nomsMois = new[] { "Jan", "Fév", "Mar", "Avr", "Mai", "Juin", "Juil", "Août", "Sep", "Oct", "Nov", "Déc" };

            for (int i = 1; i <= 12; i++)
            {
                var demandeMois = demandes.FirstOrDefault(d => d.Mois == i);
                result[nomsMois[i - 1]] = demandeMois?.Count ?? 0;
            }

            return result;
        }

        private async Task<List<SoldeViewModel>> GetSoldes(int userId)
        {
            var currentYear = DateTime.Now.Year;

            var soldes = await _context.SoldeConges
                .Include(s => s.TypeConge)
                .Where(s => s.UtilisateurId == userId && s.Annee == currentYear)
                .Select(s => new SoldeViewModel
                {
                    TypeConge = s.TypeConge != null ? s.TypeConge.Nom : "Inconnu",
                    JoursTotaux = s.JoursTotaux,
                    JoursUtilises = s.JoursUtilises,
                    JoursRestants = s.JoursRestants ?? (s.JoursTotaux - s.JoursUtilises),
                    PourcentageUtilise = s.JoursTotaux > 0 ?
                        (decimal)s.JoursUtilises / s.JoursTotaux * 100 : 0
                })
                .ToListAsync();

            return soldes;
        }

        private async Task<List<DemandeViewModel>> GetDemandesRecentes(int userId)
        {
            return await _context.DemandeConges
                .Include(d => d.TypeConge)
                .Include(d => d.Manager)
                .Where(d => d.UtilisateurId == userId)
                .OrderByDescending(d => d.DateCreation)
                .Take(10)
                .Select(d => new DemandeViewModel
                {
                    Id = d.Id,
                    TypeConge = d.TypeConge != null ? d.TypeConge.Nom : "Inconnu",
                    Motif = d.Motif,
                    DateDebut = d.DateDebut,
                    DateFin = d.DateFin,
                    NombreJours = d.NombreJours,
                    Statut = d.Statut,
                    StatutTexte = d.Statut == "EnAttente" ? "En attente" :
                                 d.Statut == "Approuvee" ? "Approuvé" :
                                 d.Statut == "Rejetee" ? "Refusé" :
                                 d.Statut == "Annulee" ? "Annulé" : d.Statut,
                    NomValidateur = d.Manager != null ? $"{d.Manager.Prenom} {d.Manager.Nom}" : "Non assigné",
                    DateCreation = d.DateCreation,
                    CommentaireManager = d.CommentaireManager
                })
                .ToListAsync();
        }

        private async Task<List<DemandeValidationViewModel>> GetDemandesAVerifier(int managerId)
        {
            return await _context.DemandeConges
                .Include(d => d.Utilisateur)
                .Include(d => d.TypeConge)
                .Where(d => d.Statut == "EnAttente" && d.Utilisateur.ManagerId == managerId)
                .OrderBy(d => d.DateCreation)
                .Select(d => new DemandeValidationViewModel
                {
                    Id = d.Id,
                    NomEmploye = d.Utilisateur != null ? $"{d.Utilisateur.Prenom} {d.Utilisateur.Nom}" : "Inconnu",
                    EmailEmploye = d.Utilisateur != null ? d.Utilisateur.Email : "",
                    NumeroEmploye = d.Utilisateur != null ? d.Utilisateur.NumeroEmploye : "",
                    TypeConge = d.TypeConge != null ? d.TypeConge.Nom : "Inconnu",
                    DateDebut = d.DateDebut,
                    DateFin = d.DateFin,
                    NombreJours = d.NombreJours,
                    Motif = d.Motif,
                    DateDemande = d.DateCreation ?? DateTime.MinValue
                })
                .ToListAsync();
        }

        private async Task<List<CongeEnCoursViewModel>> GetCongesEnCoursEquipe(int managerId)
        {
            var today = DateOnly.FromDateTime(DateTime.Now);

            return await _context.DemandeConges
                .Include(d => d.Utilisateur)
                .Include(d => d.TypeConge)
                .Where(d => d.Statut == "Approuvee" &&
                           d.Utilisateur.ManagerId == managerId &&
                           d.DateDebut <= today &&
                           d.DateFin >= today)
                .Select(d => new CongeEnCoursViewModel
                {
                    NomEmploye = $"{d.Utilisateur.Prenom} {d.Utilisateur.Nom}",
                    TypeConge = d.TypeConge.Nom,
                    DateDebut = d.DateDebut,
                    DateFin = d.DateFin,
                    JoursRestants = (d.DateFin.ToDateTime(TimeOnly.MinValue) - DateTime.Now).Days,
                    Motif = d.Motif
                })
                .ToListAsync();
        }

        private string GetStatutTexte(string statut)
        {
            return statut switch
            {
                "EnAttente" => "En attente",
                "Approuvee" => "Approuvé",
                "Rejetee" => "Refusé",
                "Annulee" => "Annulé",
                _ => statut
            };
        }

        // Actions API pour les validations
        [HttpPost]
        public async Task<IActionResult> ApprouverDemande(int id)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var demande = await _context.DemandeConges
                    .Include(d => d.Utilisateur)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (demande == null || demande.Utilisateur.ManagerId != userId)
                    return Json(new { success = false, message = "Demande non trouvée ou non autorisée" });

                demande.Statut = "Approuvee";
                demande.DateModification = DateTime.Now;

                // Créer un historique
                var historique = new HistoriqueConge
                {
                    DemandeCongeId = id,
                    AncienStatut = "EnAttente",
                    NouveauStatut = "Approuvee",
                    ModifieParUtilisateurId = userId,
                    Commentaire = "Demande approuvée",
                    DateModification = DateTime.Now
                };

                _context.HistoriqueConges.Add(historique);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de l'approbation");
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> RefuserDemande(int id, string commentaire)
        {
            try
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var demande = await _context.DemandeConges
                    .Include(d => d.Utilisateur)
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (demande == null || demande.Utilisateur.ManagerId != userId)
                    return Json(new { success = false, message = "Demande non trouvée ou non autorisée" });

                demande.Statut = "Rejetee";
                demande.CommentaireManager = commentaire;
                demande.DateModification = DateTime.Now;

                // Créer un historique
                var historique = new HistoriqueConge
                {
                    DemandeCongeId = id,
                    AncienStatut = "EnAttente",
                    NouveauStatut = "Rejetee",
                    ModifieParUtilisateurId = userId,
                    Commentaire = commentaire,
                    DateModification = DateTime.Now
                };

                _context.HistoriqueConges.Add(historique);
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors du refus");
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Ajoutez ces méthodes pour le layout
        [HttpGet]
        public async Task<JsonResult> GetPendingCount()
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdStr)) return Json(0);
                var userId = int.Parse(userIdStr);

                var user = await _context.Utilisateurs.FindAsync(userId);

                if (user?.Role != "Manager" && user?.Role != "Administrateur")
                    return Json(0);

                var count = await _context.DemandeConges
                    .Where(d => d.Statut == "EnAttente" && d.Utilisateur.ManagerId == userId)
                    .CountAsync();

                return Json(count);
            }
            catch
            {
                return Json(0);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetStatsWidget()
        {
            try
            {
                var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (string.IsNullOrEmpty(userIdStr)) return Json(new { error = "Non connecté" });
                var userId = int.Parse(userIdStr);

                var stats = new
                {
                    EnAttente = await GetDemandesEnAttente(userId),
                    Approuvees = await GetDemandesApprouvees(userId),
                    Prochains = await GetProchainsConges(userId),
                    Total = await GetTotalDemandes(userId)
                };

                return Json(stats);
            }
            catch
            {
                return Json(new { error = "Impossible de charger les statistiques" });
            }
        }
    }
}