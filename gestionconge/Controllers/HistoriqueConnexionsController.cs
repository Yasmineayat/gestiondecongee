using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestionconge.Models.Auth;
using gestionconge.Data;

namespace gestionconge.Controllers
{
    public class HistoriqueConnexionsController : Controller
    {
        private readonly AuthenContext _context;

        public HistoriqueConnexionsController(AuthenContext context)
        {
            _context = context;
        }

        // GET: HistoriqueConnexions
        public async Task<IActionResult> Index()
        {
            var authenContext = _context.HistoriqueConnexions.Include(h => h.Utilisateur);
            return View(await authenContext.ToListAsync());
        }

        // GET: HistoriqueConnexions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historiqueConnexion = await _context.HistoriqueConnexions
                .Include(h => h.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (historiqueConnexion == null)
            {
                return NotFound();
            }

            return View(historiqueConnexion);
        }

        // GET: HistoriqueConnexions/Create
        public IActionResult Create()
        {
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id");
            return View();
        }

        // POST: HistoriqueConnexions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UtilisateurId,DateConnexion,AdresseIp,UserAgent,Reussie,RaisonEchec")] HistoriqueConnexion historiqueConnexion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(historiqueConnexion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", historiqueConnexion.UtilisateurId);
            return View(historiqueConnexion);
        }

        // GET: HistoriqueConnexions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historiqueConnexion = await _context.HistoriqueConnexions.FindAsync(id);
            if (historiqueConnexion == null)
            {
                return NotFound();
            }
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", historiqueConnexion.UtilisateurId);
            return View(historiqueConnexion);
        }

        // POST: HistoriqueConnexions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UtilisateurId,DateConnexion,AdresseIp,UserAgent,Reussie,RaisonEchec")] HistoriqueConnexion historiqueConnexion)
        {
            if (id != historiqueConnexion.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(historiqueConnexion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HistoriqueConnexionExists(historiqueConnexion.Id))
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
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", historiqueConnexion.UtilisateurId);
            return View(historiqueConnexion);
        }

        // GET: HistoriqueConnexions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var historiqueConnexion = await _context.HistoriqueConnexions
                .Include(h => h.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (historiqueConnexion == null)
            {
                return NotFound();
            }

            return View(historiqueConnexion);
        }

        // POST: HistoriqueConnexions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var historiqueConnexion = await _context.HistoriqueConnexions.FindAsync(id);
            if (historiqueConnexion != null)
            {
                _context.HistoriqueConnexions.Remove(historiqueConnexion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HistoriqueConnexionExists(int id)
        {
            return _context.HistoriqueConnexions.Any(e => e.Id == id);
        }
    }
}
