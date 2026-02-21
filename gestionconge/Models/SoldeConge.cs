using System;
using System.Collections.Generic;

namespace gestionconge.Models;

public partial class SoldeConge
{
    public int Id { get; set; }

    public int UtilisateurId { get; set; }

    public int TypeCongeId { get; set; }

    public int Annee { get; set; }

    public int JoursTotaux { get; set; }

    public int JoursUtilises { get; set; }

    public int? JoursRestants { get; set; }

    public virtual TypeCongee TypeConge { get; set; } = null!;

    public virtual Utilisateur Utilisateur { get; set; } = null!;
}
