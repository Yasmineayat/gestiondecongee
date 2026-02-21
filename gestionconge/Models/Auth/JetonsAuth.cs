using System;
using System.Collections.Generic;

namespace gestionconge.Models.Auth;

public partial class JetonsAuth
{
    public int Id { get; set; }

    public int UtilisateurId { get; set; }

    public string Jeton { get; set; } = null!;

    public string? JetonRafraichissement { get; set; }

    public DateTime DateExpiration { get; set; }

    public DateTime? DateCreation { get; set; }

    public bool? EstValide { get; set; }

    public virtual Utilisateur Utilisateur { get; set; } = null!;
}
