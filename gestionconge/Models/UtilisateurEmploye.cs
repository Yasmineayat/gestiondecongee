using System;

namespace gestionconge.Models
{
    public class UtilisateurEmploye
    {
        public int Id { get; set; }
        public string UserId { get; set; } // ID de l'utilisateur Identity (GUID)
        public string Email { get; set; }
        public string Role { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;
    }
}
