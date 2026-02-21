using System;
using System.Collections.Generic;

namespace gestionconge.ViewModels
{
    public class DashboardViewModel
    {
        // Ajoutez ? pour toutes les propriétés de référence
        public string? NomUtilisateur { get; set; }
        public string? RoleUtilisateur { get; set; }
        public bool EstManager { get; set; }

        // Statistiques principales
        public int DemandesEnAttente { get; set; }
        public int DemandesApprouvees { get; set; }
        public int DemandesRefusees { get; set; }
        public int ProchainsConges { get; set; }
        public int TotalDemandes { get; set; }
        public int DemandesEnCours { get; set; }
        public int DemandesAValider { get; set; }

        // Graphiques
        public Dictionary<string, int>? DemandesParStatut { get; set; }
        public Dictionary<string, int>? DemandesParMois { get; set; }

        // Soldes
        public List<SoldeViewModel>? Soldes { get; set; }

        // Demandes récentes
        public List<DemandeViewModel>? DemandesRecentes { get; set; }

        // Pour les managers
        public List<DemandeValidationViewModel>? DemandesAVerifier { get; set; }

        // Congés en cours dans l'équipe
        public List<CongeEnCoursViewModel>? CongesEnCoursEquipe { get; set; }
    }

    public class SoldeViewModel
    {
        public string? TypeConge { get; set; }
        public int JoursTotaux { get; set; }
        public int JoursUtilises { get; set; }
        public int JoursRestants { get; set; }
        public decimal PourcentageUtilise { get; set; }
    }

    public class DemandeViewModel
    {
        public int Id { get; set; }
        public string? TypeConge { get; set; }
        public string? Motif { get; set; }
        public DateOnly DateDebut { get; set; }
        public DateOnly DateFin { get; set; }
        public int NombreJours { get; set; }
        public string? Statut { get; set; }
        public string? StatutTexte { get; set; }
        public string? NomValidateur { get; set; }
        public DateTime? DateCreation { get; set; }
        public string? CommentaireManager { get; set; }
    }

    public class DemandeValidationViewModel
    {
        public int Id { get; set; }
        public string? NomEmploye { get; set; }
        public string? EmailEmploye { get; set; }
        public string? TypeConge { get; set; }
        public DateOnly DateDebut { get; set; }
        public DateOnly DateFin { get; set; }
        public int NombreJours { get; set; }
        public string? Motif { get; set; }
        public DateTime DateDemande { get; set; }
        public string? NumeroEmploye { get; set; }
    }

    public class CongeEnCoursViewModel
    {
        public string? NomEmploye { get; set; }
        public string? TypeConge { get; set; }
        public DateOnly DateDebut { get; set; }
        public DateOnly DateFin { get; set; }
        public int JoursRestants { get; set; }
        public string? Motif { get; set; }
    }
}