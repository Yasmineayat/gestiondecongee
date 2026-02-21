using System;
using System.Collections.Generic;

namespace gestionconge.Models;

public partial class HistoriqueConge
{
    public int Id { get; set; }

    public int DemandeCongeId { get; set; }

    public string? AncienStatut { get; set; }

    public string NouveauStatut { get; set; } = null!;

    public int ModifieParUtilisateurId { get; set; }

    public string? Commentaire { get; set; }

    public DateTime? DateModification { get; set; }

    public virtual DemandeConge DemandeConge { get; set; } = null!;

    public virtual Utilisateur ModifieParUtilisateur { get; set; } = null!;
}
