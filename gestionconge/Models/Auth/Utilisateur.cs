using System;
using System.Collections.Generic;

namespace gestionconge.Models.Auth;

public partial class Utilisateur
{
    public int Id { get; set; }

    public string? Matricule { get; set; }

    public string Nom { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Telephone { get; set; }

    public string? Departement { get; set; }

    public string? Poste { get; set; }

    public DateOnly? DateEmbauche { get; set; }

    public int? ManagerId { get; set; }

    public bool? EstActif { get; set; }

    public DateTime? DateCreation { get; set; }

    public DateTime? DateModification { get; set; }

    public virtual Compte? Compte { get; set; }

    public virtual ICollection<HistoriqueConnexion> HistoriqueConnexions { get; set; } = new List<HistoriqueConnexion>();

    public virtual ICollection<Utilisateur> InverseManager { get; set; } = new List<Utilisateur>();

    public virtual ICollection<JetonsAuth> JetonsAuths { get; set; } = new List<JetonsAuth>();

    public virtual Utilisateur? Manager { get; set; }

    public virtual ICollection<UtilisateurRole> UtilisateurRoles { get; set; } = new List<UtilisateurRole>();
}
