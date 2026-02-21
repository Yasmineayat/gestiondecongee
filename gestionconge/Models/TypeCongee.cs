using System;
using System.Collections.Generic;

namespace gestionconge.Models;

public partial class TypeCongee
{
    public int Id { get; set; }

    public string Nom { get; set; } = null!;

    public string? Description { get; set; }

    public int JoursMax { get; set; }

    public bool? RequiertApprobiton { get; set; }

    public bool? EstActif { get; set; }

    public virtual ICollection<DemandeConge> DemandeConges { get; set; } = new List<DemandeConge>();

    public virtual ICollection<SoldeConge> SoldeConges { get; set; } = new List<SoldeConge>();
}
