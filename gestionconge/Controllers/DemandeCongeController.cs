
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestionconge.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace gestionconge.Controllers
{
    [Authorize]
    public class DemandeCongeController : Controller
    {
        private readonly congeContext _context;

        public DemandeCongeController(congeContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            IQueryable<DemandeConge> query = _context.DemandeConges
                .Include(d => d.Manager)
                .Include(d => d.TypeConge)
                .Include(d => d.Utilisateur);

            if (role == "Employe" || role == "Employé")
                query = query.Where(d => d.UtilisateurId == userId);
            else if (role == "Manager")
                query = query.Where(d => d.UtilisateurId == userId || d.ManagerId == userId);

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var demande = await _context.DemandeConges
                .Include(d => d.Manager)
                .Include(d => d.TypeConge)
                .Include(d => d.Utilisateur)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (demande == null) return NotFound();

            return View(demande);
        }

        public IActionResult Create()
        {
            ViewData["TypeCongeId"] = new SelectList(_context.TypeCongees, "Id", "Nom");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TypeCongeId,DateDebut,DateFin,Motif")] DemandeConge demande)
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            var user = await _context.Utilisateurs.FindAsync(userId);

            if (user == null) return Unauthorized();

            demande.UtilisateurId = userId;
            demande.ManagerId = user.ManagerId;
            demande.Statut = "EnAttente";
            demande.DateCreation = DateTime.Now;

            // Supprimer les erreurs de validation pour les champs gérés automatiquement
            ModelState.Remove("UtilisateurId");
            ModelState.Remove("ManagerId");
            ModelState.Remove("Utilisateur");
            ModelState.Remove("TypeConge");

            if (demande.DateFin < demande.DateDebut)
                ModelState.AddModelError("DateFin", "Date fin invalide");

            demande.NombreJours =
                (demande.DateFin.DayNumber - demande.DateDebut.DayNumber) + 1;

            if (demande.NombreJours <= 0)
                ModelState.AddModelError("", "Nombre de jours invalide");

            var solde = await _context.SoldeConges
                .FirstOrDefaultAsync(s => s.UtilisateurId == userId &&
                                          s.TypeCongeId == demande.TypeCongeId &&
                                          s.Annee == demande.DateDebut.Year);

            if (solde == null || (solde.JoursTotaux - solde.JoursUtilises) < demande.NombreJours)
            {
                ModelState.AddModelError("", "Solde insuffisant pour ce type de congé en " + demande.DateDebut.Year);
            }

            if (!ModelState.IsValid)
            {
                ViewData["TypeCongeId"] = new SelectList(_context.TypeCongees, "Id", "Nom");
                return View(demande);
            }

            _context.DemandeConges.Add(demande);
            await _context.SaveChangesAsync();

            _context.HistoriqueConges.Add(new HistoriqueConge
            {
                DemandeCongeId = demande.Id,
                AncienStatut = "N/A",
                NouveauStatut = "EnAttente",
                ModifieParUtilisateurId = userId,
                DateModification = DateTime.Now,
                Commentaire = "Création de la demande"
            });

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Valider(int id, string returnUrl = null)
        {
            var demande = await _context.DemandeConges.FindAsync(id);
            if (demande == null) return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            // Fallback to Referer if returnUrl is missing
            if (string.IsNullOrEmpty(returnUrl))
            {
                returnUrl = Request.Headers["Referer"].ToString();
            }

            if (demande.Statut != "EnAttente")
            {
                TempData["ErrorMessage"] = "Demande déjà traitée.";
                if (!string.IsNullOrEmpty(returnUrl)) return LocalRedirect(returnUrl);
                return RedirectToAction(nameof(Index));
            }

            if (!User.IsInRole("Administrateur") && !User.IsInRole("Admin") && (demande.ManagerId == null || demande.ManagerId != userId))
                return Forbid();

            var solde = await _context.SoldeConges
                .FirstOrDefaultAsync(s => s.UtilisateurId == demande.UtilisateurId &&
                                          s.TypeCongeId == demande.TypeCongeId &&
                                          s.Annee == demande.DateDebut.Year);

            if (solde == null || solde.JoursRestants < demande.NombreJours)
            {
                TempData["ErrorMessage"] = "Solde insuffisant pour valider cette demande.";
                if (!string.IsNullOrEmpty(returnUrl)) return LocalRedirect(returnUrl);
                return RedirectToAction(nameof(Index));
            }

            solde.JoursUtilises += demande.NombreJours;
            solde.JoursUtilises += demande.NombreJours;
            // solde.JoursRestants -= demande.NombreJours; // Colonne calculée

            demande.Statut = "Approuvee";
            demande.DateModification = DateTime.Now;

            // _context.Update(solde); // Change tracking handles this automatically
            // _context.Update(demande);

            _context.HistoriqueConges.Add(new HistoriqueConge
            {
                DemandeCongeId = demande.Id,
                AncienStatut = "EnAttente",
                NouveauStatut = "Approuvee",
                ModifieParUtilisateurId = userId,
                DateModification = DateTime.Now,
                Commentaire = "Validation"
            });

            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Demande validée avec succès.";
            if (!string.IsNullOrEmpty(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Refuser(int id, string commentaire, string returnUrl = null)
        {
            var demande = await _context.DemandeConges.FindAsync(id);
            if (demande == null) return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            // Fallback to Referer if returnUrl is missing
            if (string.IsNullOrEmpty(returnUrl))
            {
                returnUrl = Request.Headers["Referer"].ToString();
            }

            if (demande.Statut != "EnAttente")
            {
                TempData["ErrorMessage"] = "Demande déjà traitée.";
                if (!string.IsNullOrEmpty(returnUrl)) return LocalRedirect(returnUrl);
                return RedirectToAction(nameof(Index));
            }

            if (demande.ManagerId != userId && !User.IsInRole("Administrateur") && !User.IsInRole("Admin"))
                return Forbid();

            demande.Statut = "Rejetee";
            demande.DateModification = DateTime.Now;
            demande.CommentaireManager = commentaire;

            _context.Update(demande);

            _context.HistoriqueConges.Add(new HistoriqueConge
            {
                DemandeCongeId = demande.Id,
                AncienStatut = "EnAttente",
                NouveauStatut = "Rejetee",
                ModifieParUtilisateurId = userId,
                DateModification = DateTime.Now,
                Commentaire = commentaire
            });

            await _context.SaveChangesAsync();
            
            TempData["SuccessMessage"] = "Demande refusée.";
            if (!string.IsNullOrEmpty(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var demande = await _context.DemandeConges.FindAsync(id);
            if (demande == null) return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (demande.UtilisateurId != userId && !User.IsInRole("Administrateur") && !User.IsInRole("Admin"))
                return Forbid();

            ViewData["TypeCongeId"] = new SelectList(_context.TypeCongees, "Id", "Nom", demande.TypeCongeId);
            return View(demande);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DemandeConge demande)
        {
            if (id != demande.Id) return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (demande.UtilisateurId != userId && !User.IsInRole("Administrateur") && !User.IsInRole("Admin"))
                return Forbid();

            if (!ModelState.IsValid)
            {
                ViewData["TypeCongeId"] = new SelectList(_context.TypeCongees, "Id", "Nom", demande.TypeCongeId);
                return View(demande);
            }

            _context.Update(demande);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var demande = await _context.DemandeConges
                .Include(d => d.TypeConge)
                .Include(d => d.Utilisateur)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (demande == null) return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (demande.UtilisateurId != userId && !User.IsInRole("Administrateur") && !User.IsInRole("Admin"))
                return Forbid();

            return View(demande);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var demande = await _context.DemandeConges.FindAsync(id);
            if (demande == null) return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (demande.UtilisateurId != userId && !User.IsInRole("Administrateur") && !User.IsInRole("Admin"))
                return Forbid();

            _context.DemandeConges.Remove(demande);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var demande = await _context.DemandeConges.FindAsync(id);
            if (demande == null) return NotFound();

            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
            if (demande.UtilisateurId != userId) return Forbid();

            if (demande.Statut != "EnAttente")
            {
                TempData["ErrorMessage"] = "Seules les demandes en attente peuvent être annulées.";
                return RedirectToAction(nameof(Index));
            }

            demande.Statut = "Annulee";
            demande.DateModification = DateTime.Now;

            _context.HistoriqueConges.Add(new HistoriqueConge
            {
                DemandeCongeId = demande.Id,
                AncienStatut = "EnAttente",
                NouveauStatut = "Annulee",
                ModifieParUtilisateurId = userId,
                DateModification = DateTime.Now,
                Commentaire = "Annulation par l'utilisateur"
            });

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Demande annulée avec succès.";
            return RedirectToAction(nameof(Index));
        }
    }
}
