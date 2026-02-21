using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestionconge.Models.Auth;
using gestionconge.Data;  // Ajoutez cette ligne
// etc.
namespace gestionconge.Controllers
{
    public class ComptesController : Controller
    {
        private readonly AuthenContext _context;

        public ComptesController(AuthenContext context)
        {
            _context = context;
        }

        // GET: Comptes
        public async Task<IActionResult> Index()
        {
            var authenContext = _context.Set<Compte>().Include(c => c.Utilisateur);
            return View(await authenContext.ToListAsync());
        }

        // GET: Comptes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var compte = await _context.Set<Compte>()
                .Include(c => c.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (compte == null)
            {
                return NotFound();
            }

            return View(compte);
        }

        // GET: Comptes/Create
        public IActionResult Create()
        {
            ViewData["UtilisateurId"] = new SelectList(_context.Set<Compte>(), "Id", "Id");
            return View();
        }

        // POST: Comptes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UtilisateurId,NomUtilisateur,MotDePasseHash,Salt,DateExpirationMdp,DerniereConnexion,TentativesEchecs,CompteBloque,DateDeblocage,EstActif,DateCreation")] Compte compte)
        {
            if (ModelState.IsValid)
            {
                _context.Add(compte);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UtilisateurId"] = new SelectList(_context.Set<Compte>(), "Id", "Id", compte.UtilisateurId);
            return View(compte);
        }

        // GET: Comptes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var compte = await _context.Set<Compte>().FindAsync(id);
            if (compte == null)
            {
                return NotFound();
            }
            ViewData["UtilisateurId"] = new SelectList(_context.Set<Compte>(), "Id", "Id", compte.UtilisateurId);
            return View(compte);
        }

        // POST: Comptes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UtilisateurId,NomUtilisateur,MotDePasseHash,Salt,DateExpirationMdp,DerniereConnexion,TentativesEchecs,CompteBloque,DateDeblocage,EstActif,DateCreation")] Compte compte)
        {
            if (id != compte.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(compte);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CompteExists(compte.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UtilisateurId"] = new SelectList(_context.Set<Compte>(), "Id", "Id", compte.UtilisateurId);
            return View(compte);
        }

        // GET: Comptes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var compte = await _context.Set<Compte>()
                .Include(c => c.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (compte == null)
            {
                return NotFound();
            }

            return View(compte);
        }

        // POST: Comptes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var compte = await _context.Set<Compte>().FindAsync(id);
            if (compte != null)
            {
                _context.Set<Compte>().Remove(compte);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CompteExists(int id)
        {
            return _context.Set<Compte>().Any(e => e.Id == id);
        }
    }
}
