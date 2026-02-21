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
    public class TypeCongeeController : Controller
    {
        private readonly congeContext _context;

        public TypeCongeeController(congeContext context)
        {
            _context = context;
        }

        // GET: TypeCongees
        public async Task<IActionResult> Index()
        {
            return View(await _context.TypeCongees.ToListAsync());
        }

        // GET: TypeCongees/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var typeCongee = await _context.TypeCongees
                .FirstOrDefaultAsync(m => m.Id == id);
            if (typeCongee == null)
            {
                return NotFound();
            }

            return View(typeCongee);
        }

        // GET: TypeCongees/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TypeCongees/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nom,Description,JoursMax,RequiertApprobiton,EstActif")] TypeCongee typeCongee)
        {
            if (ModelState.IsValid)
            {
                _context.Add(typeCongee);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(typeCongee);
        }

        // GET: TypeCongees/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var typeCongee = await _context.TypeCongees.FindAsync(id);
            if (typeCongee == null)
            {
                return NotFound();
            }
            return View(typeCongee);
        }

        // POST: TypeCongees/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Description,JoursMax,RequiertApprobiton,EstActif")] TypeCongee typeCongee)
        {
            if (id != typeCongee.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(typeCongee);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TypeCongeeExists(typeCongee.Id))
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
            return View(typeCongee);
        }

        // GET: TypeCongees/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var typeCongee = await _context.TypeCongees
                .FirstOrDefaultAsync(m => m.Id == id);
            if (typeCongee == null)
            {
                return NotFound();
            }

            return View(typeCongee);
        }

        // POST: TypeCongees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var typeCongee = await _context.TypeCongees.FindAsync(id);
            if (typeCongee != null)
            {
                _context.TypeCongees.Remove(typeCongee);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TypeCongeeExists(int id)
        {
            return _context.TypeCongees.Any(e => e.Id == id);
        }
    }
}
