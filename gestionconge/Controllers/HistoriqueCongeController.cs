using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestionconge.Models;

namespace gestionconge.Controllers
{
    public class HistoriqueCongeController : Controller
    {
        private readonly congeContext _context;

        public HistoriqueCongeController(congeContext context)
        {
            _context = context;
        }

        // GET: HistoriqueConges
        public async Task<IActionResult> Index()
        {
            var congeContext = _context.HistoriqueConges.Include(h => h.DemandeConge).Include(h => h.ModifieParUtilisateur);
            return View(await congeContext.ToListAsync());
        }

        // GET: HistoriqueConges/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historiqueConge = await _context.HistoriqueConges
                .Include(h => h.DemandeConge)
                .Include(h => h.ModifieParUtilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (historiqueConge == null)
            {
                return NotFound();
            }

            return View(historiqueConge);
        }

        // GET: HistoriqueConges/Create
        public IActionResult Create()
        {
            ViewData["DemandeCongeId"] = new SelectList(_context.DemandeConges, "Id", "Id");
            ViewData["ModifieParUtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id");
            return View();
        }

        // POST: HistoriqueConges/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DemandeCongeId,AncienStatut,NouveauStatut,ModifieParUtilisateurId,Commentaire,DateModification")] HistoriqueConge historiqueConge)
        {
            if (ModelState.IsValid)
            {
                _context.Add(historiqueConge);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DemandeCongeId"] = new SelectList(_context.DemandeConges, "Id", "Id", historiqueConge.DemandeCongeId);
            ViewData["ModifieParUtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", historiqueConge.ModifieParUtilisateurId);
            return View(historiqueConge);
        }

        // GET: HistoriqueConges/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historiqueConge = await _context.HistoriqueConges.FindAsync(id);
            if (historiqueConge == null)
            {
                return NotFound();
            }
            ViewData["DemandeCongeId"] = new SelectList(_context.DemandeConges, "Id", "Id", historiqueConge.DemandeCongeId);
            ViewData["ModifieParUtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", historiqueConge.ModifieParUtilisateurId);
            return View(historiqueConge);
        }

        // POST: HistoriqueConges/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DemandeCongeId,AncienStatut,NouveauStatut,ModifieParUtilisateurId,Commentaire,DateModification")] HistoriqueConge historiqueConge)
        {
            if (id != historiqueConge.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(historiqueConge);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HistoriqueCongeExists(historiqueConge.Id))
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
            ViewData["DemandeCongeId"] = new SelectList(_context.DemandeConges, "Id", "Id", historiqueConge.DemandeCongeId);
            ViewData["ModifieParUtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", historiqueConge.ModifieParUtilisateurId);
            return View(historiqueConge);
        }

        // GET: HistoriqueConges/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historiqueConge = await _context.HistoriqueConges
                .Include(h => h.DemandeConge)
                .Include(h => h.ModifieParUtilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (historiqueConge == null)
            {
                return NotFound();
            }

            return View(historiqueConge);
        }

        // POST: HistoriqueConges/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var historiqueConge = await _context.HistoriqueConges.FindAsync(id);
            if (historiqueConge != null)
            {
                _context.HistoriqueConges.Remove(historiqueConge);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HistoriqueCongeExists(int id)
        {
            return _context.HistoriqueConges.Any(e => e.Id == id);
        }
    }
}
