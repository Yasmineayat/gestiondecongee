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
    public class UtilisateurRolesController : Controller
    {
        private readonly AuthenContext _context;

        public UtilisateurRolesController(AuthenContext context)
        {
            _context = context;
        }

        // GET: UtilisateurRoles
        public async Task<IActionResult> Index()
        {
            var authenContext = _context.UtilisateurRoles.Include(u => u.Role).Include(u => u.Utilisateur);
            return View(await authenContext.ToListAsync());
        }

        // GET: UtilisateurRoles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilisateurRole = await _context.UtilisateurRoles
                .Include(u => u.Role)
                .Include(u => u.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (utilisateurRole == null)
            {
                return NotFound();
            }

            return View(utilisateurRole);
        }

        // GET: UtilisateurRoles/Create
        public IActionResult Create()
        {
            ViewData["RoleId"] = new SelectList(_context.Roles, "Id", "Id");
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id");
            return View();
        }

        // POST: UtilisateurRoles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,UtilisateurId,RoleId,DateAffectation,EstActif")] UtilisateurRole utilisateurRole)
        {
            if (ModelState.IsValid)
            {
                _context.Add(utilisateurRole);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RoleId"] = new SelectList(_context.Roles, "Id", "Id", utilisateurRole.RoleId);
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", utilisateurRole.UtilisateurId);
            return View(utilisateurRole);
        }

        // GET: UtilisateurRoles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilisateurRole = await _context.UtilisateurRoles.FindAsync(id);
            if (utilisateurRole == null)
            {
                return NotFound();
            }
            ViewData["RoleId"] = new SelectList(_context.Roles, "Id", "Id", utilisateurRole.RoleId);
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", utilisateurRole.UtilisateurId);
            return View(utilisateurRole);
        }

        // POST: UtilisateurRoles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,UtilisateurId,RoleId,DateAffectation,EstActif")] UtilisateurRole utilisateurRole)
        {
            if (id != utilisateurRole.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(utilisateurRole);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UtilisateurRoleExists(utilisateurRole.Id))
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
            ViewData["RoleId"] = new SelectList(_context.Roles, "Id", "Id", utilisateurRole.RoleId);
            ViewData["UtilisateurId"] = new SelectList(_context.Utilisateurs, "Id", "Id", utilisateurRole.UtilisateurId);
            return View(utilisateurRole);
        }

        // GET: UtilisateurRoles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var utilisateurRole = await _context.UtilisateurRoles
                .Include(u => u.Role)
                .Include(u => u.Utilisateur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (utilisateurRole == null)
            {
                return NotFound();
            }

            return View(utilisateurRole);
        }

        // POST: UtilisateurRoles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var utilisateurRole = await _context.UtilisateurRoles.FindAsync(id);
            if (utilisateurRole != null)
            {
                _context.UtilisateurRoles.Remove(utilisateurRole);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UtilisateurRoleExists(int id)
        {
            return _context.UtilisateurRoles.Any(e => e.Id == id);
        }
    }
}
