using System;
using System.Collections.Generic;

namespace gestionconge.Models;

public partial class DemandeConge
{
    public int Id { get; set; }

    public int UtilisateurId { get; set; }

    public int TypeCongeId { get; set; }

    public DateOnly DateDebut { get; set; }

    public DateOnly DateFin { get; set; }

    public int NombreJours { get; set; }

    public string? Motif { get; set; }

    public string? Statut { get; set; }

    public int? ManagerId { get; set; }

    public string? CommentaireManager { get; set; }

    public DateTime? DateCreation { get; set; }

    public DateTime? DateModification { get; set; }

    public virtual ICollection<HistoriqueConge> HistoriqueConges { get; set; } = new List<HistoriqueConge>();

    public virtual Utilisateur? Manager { get; set; }

    public virtual TypeCongee TypeConge { get; set; } = null!;

    public virtual Utilisateur Utilisateur { get; set; } = null!;
}
