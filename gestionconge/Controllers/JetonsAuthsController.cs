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
    public class JetonsAuthsController : Controller
    {
        private readonly AuthenContext _context;

        public JetonsAuthsController(AuthenContext context)
        {
            _context = context;
        }

        // GET: JetonsAuths
        public async Task<IActionResult> Index()
        {
            var authenContext = _context.JetonsAuths.Include(j => j.Utilisateur);
            return View(await authenContext.ToListAsync());
        }

        // GET: JetonsAuths/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jetonsAuth = await _context.JetonsAuths
                .Include(j => j.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jetonsAuth == null)
            {
                return NotFound();
            }

            return View(jetonsAuth);
        }

        // GET: JetonsAuths/Create
        public IActionResult Create()
        {
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id");
            return View();
        }

        // POST: JetonsAuths/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UtilisateurId,Jeton,JetonRafraichissement,DateExpiration,DateCreation,EstValide")] JetonsAuth jetonsAuth)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jetonsAuth);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", jetonsAuth.UtilisateurId);
            return View(jetonsAuth);
        }

        // GET: JetonsAuths/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jetonsAuth = await _context.JetonsAuths.FindAsync(id);
            if (jetonsAuth == null)
            {
                return NotFound();
            }
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", jetonsAuth.UtilisateurId);
            return View(jetonsAuth);
        }

        // POST: JetonsAuths/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UtilisateurId,Jeton,JetonRafraichissement,DateExpiration,DateCreation,EstValide")] JetonsAuth jetonsAuth)
        {
            if (id != jetonsAuth.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jetonsAuth);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JetonsAuthExists(jetonsAuth.Id))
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
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", jetonsAuth.UtilisateurId);
            return View(jetonsAuth);
        }

        // GET: JetonsAuths/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jetonsAuth = await _context.JetonsAuths
                .Include(j => j.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (jetonsAuth == null)
            {
                return NotFound();
            }

            return View(jetonsAuth);
        }

        // POST: JetonsAuths/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jetonsAuth = await _context.JetonsAuths.FindAsync(id);
            if (jetonsAuth != null)
            {
                _context.JetonsAuths.Remove(jetonsAuth);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool JetonsAuthExists(int id)
        {
            return _context.JetonsAuths.Any(e => e.Id == id);
        }
    }
}
