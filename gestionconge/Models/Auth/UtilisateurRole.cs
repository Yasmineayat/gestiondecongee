using System;
using System.Collections.Generic;

namespace gestionconge.Models.Auth;

public partial class UtilisateurRole
{
    public int Id { get; set; }

    public int UtilisateurId { get; set; }

    public int RoleId { get; set; }

    public DateTime? DateAffectation { get; set; }

    public bool? EstActif { get; set; }

    public virtual Role Role { get; set; } = null!;

    public virtual Utilisateur Utilisateur { get; set; } = null!;
}
