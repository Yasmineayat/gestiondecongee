using System;
using System.Collections.Generic;

namespace gestionconge.Models.Auth;

public partial class HistoriqueConnexion
{
    public int Id { get; set; }

    public int UtilisateurId { get; set; }

    public DateTime? DateConnexion { get; set; }

    public string? AdresseIp { get; set; }

    public string? UserAgent { get; set; }

    public bool? Reussie { get; set; }

    public string? RaisonEchec { get; set; }

    public virtual Utilisateur Utilisateur { get; set; } = null!;
}
