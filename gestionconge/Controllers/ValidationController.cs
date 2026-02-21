using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using gestionconge.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace gestionconge.Controllers
{
    [Authorize(Roles = "Manager,Administrateur")]
    public class ValidationController : Controller
    {
        private readonly congeContext _context;

        public ValidationController(congeContext context)
        {
            _context = context;
        }

        // GET: Validation
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

            var demandes = await _context.DemandeConges
                .Include(d => d.Utilisateur)
                .Include(d => d.TypeConge)
                .Where(d => d.ManagerId == userId && d.Statut == "EnAttente")
                .OrderByDescending(d => d.DateCreation)
                .ToListAsync();

            return View(demandes);
        }
    }
}
