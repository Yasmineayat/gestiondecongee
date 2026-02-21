using System;
using System.Collections.Generic;

namespace gestionconge.Models.Auth;

public partial class Compte
{
    public int Id { get; set; }

    public int UtilisateurId { get; set; }

    public string NomUtilisateur { get; set; } = null!;

    public string MotDePasseHash { get; set; } = null!;

    public string Salt { get; set; } = null!;

    public DateOnly? DateExpirationMdp { get; set; }

    public DateTime? DerniereConnexion { get; set; }

    public int? TentativesEchecs { get; set; }

    public bool? CompteBloque { get; set; }

    public DateTime? DateDeblocage { get; set; }

    public bool? EstActif { get; set; }

    public DateTime? DateCreation { get; set; }

    public virtual Utilisateur Utilisateur { get; set; } = null!;
}
