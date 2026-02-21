using System;
using System.Collections.Generic;

namespace gestionconge.Models.Auth;

public partial class Role
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string? Description { get; set; }

    public bool? EstActif { get; set; }

    public DateTime? DateCreation { get; set; }

    public virtual ICollection<UtilisateurRole> UtilisateurRoles { get; set; } = new List<UtilisateurRole>();
}
