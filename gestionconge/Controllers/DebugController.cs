using Microsoft.AspNetCore.Mvc;
using gestionconge.Models;
using Microsoft.EntityFrameworkCore;

namespace gestionconge.Controllers
{
    public class DebugController : Controller
    {
        private readonly congeContext _context;

        public DebugController(congeContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Users()
        {
             var users = await _context.Utilisateurs
                .Select(u => new { 
                    u.Id, 
                    u.Nom, 
                    u.Prenom, 
                    u.Email, 
                    u.Role, 
                    u.EstActif,
                    PasswordHash = u.MotDePasseHash 
                })
                .ToListAsync();
             return Json(users); 
        }
    }
}
