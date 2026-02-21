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
    public class SoldeCongeController : Controller
    {
        private readonly congeContext _context;

        public SoldeCongeController(congeContext context)
        {
            _context = context;
        }

        // GET: SoldeConges
        public async Task<IActionResult> Index()
        {
            var userIdStr = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            
            IQueryable<SoldeConge> query = _context.SoldeConges
                .Include(s => s.TypeConge)
                .Include(s => s.Utilisateur);

            // Si c'est un employé, il ne voit que ses propres soldes
            if (role == "Employe" || role == "Employé")
            {
                if (int.TryParse(userIdStr, out int userId))
                {
                    query = query.Where(s => s.UtilisateurId == userId);
                }
            }
            // Les admins et managers voient tout (ou on pourrait restreindre les managers à leur équipe)

            return View(await query.ToListAsync());
        }

        // GET: SoldeConges/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var soldeConge = await _context.SoldeConges
                .Include(s => s.TypeConge)
                .Include(s => s.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (soldeConge == null)
            {
                return NotFound();
            }

            return View(soldeConge);
        }

        // GET: SoldeConges/Create
        public IActionResult Create()
        {
            ViewData["TypeCongeId"] = new SelectList(_context.TypeCongees, "Id", "Id");
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id");
            return View();
        }

        // POST: SoldeConges/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UtilisateurId,TypeCongeId,Annee,JoursTotaux,JoursUtilises,JoursRestants")] SoldeConge soldeConge)
        {
            if (ModelState.IsValid)
            {
                _context.Add(soldeConge);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TypeCongeId"] = new SelectList(_context.TypeCongees, "Id", "Id", soldeConge.TypeCongeId);
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", soldeConge.UtilisateurId);
            return View(soldeConge);
        }

        // GET: SoldeConges/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var soldeConge = await _context.SoldeConges.FindAsync(id);
            if (soldeConge == null)
            {
                return NotFound();
            }
            ViewData["TypeCongeId"] = new SelectList(_context.TypeCongees, "Id", "Id", soldeConge.TypeCongeId);
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", soldeConge.UtilisateurId);
            return View(soldeConge);
        }

        // POST: SoldeConges/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UtilisateurId,TypeCongeId,Annee,JoursTotaux,JoursUtilises,JoursRestants")] SoldeConge soldeConge)
        {
            if (id != soldeConge.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(soldeConge);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SoldeCongeExists(soldeConge.Id))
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
            ViewData["TypeCongeId"] = new SelectList(_context.TypeCongees, "Id", "Id", soldeConge.TypeCongeId);
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", soldeConge.UtilisateurId);
            return View(soldeConge);
        }

        // GET: SoldeConges/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var soldeConge = await _context.SoldeConges
                .Include(s => s.TypeConge)
                .Include(s => s.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (soldeConge == null)
            {
                return NotFound();
            }

            return View(soldeConge);
        }

        // POST: SoldeConges/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var soldeConge = await _context.SoldeConges.FindAsync(id);
            if (soldeConge != null)
            {
                _context.SoldeConges.Remove(soldeConge);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SoldeCongeExists(int id)
        {
            return _context.SoldeConges.Any(e => e.Id == id);
        }
    }
}
