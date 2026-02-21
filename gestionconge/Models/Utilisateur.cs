using System;
using System.Collections.Generic;

namespace gestionconge.Models;

public partial class Utilisateur
{
    public int Id { get; set; }

    public string NumeroEmploye { get; set; } = null!;

    public string Prenom { get; set; } = null!;

    public string Nom { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string MotDePasseHash { get; set; } = null!;

    public string Role { get; set; } = null!;

    public int? ManagerId { get; set; } 

    public DateOnly DateEmbauche { get; set; }

    public bool? EstActif { get; set; }

    public DateTime? DateCreation { get; set; }

    public virtual ICollection<DemandeConge> DemandeCongeManagers { get; set; } = new List<DemandeConge>();

    public virtual ICollection<DemandeConge> DemandeCongeUtilisateurs { get; set; } = new List<DemandeConge>();

    public virtual ICollection<HistoriqueConge> HistoriqueConges { get; set; } = new List<HistoriqueConge>();

    public virtual ICollection<Utilisateur> InverseManager { get; set; } = new List<Utilisateur>();

    public virtual Utilisateur? Manager { get; set; }

    public virtual ICollection<SoldeConge> SoldeConges { get; set; } = new List<SoldeConge>();


}
