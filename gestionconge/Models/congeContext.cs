using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace gestionconge.Models;

public partial class congeContext : DbContext
{
    public congeContext()
    {
    }

    public congeContext(DbContextOptions<congeContext> options)
        : base(options)
    {
    }

    public virtual DbSet<DemandeConge> DemandeConges { get; set; }

    public virtual DbSet<HistoriqueConge> HistoriqueConges { get; set; }

    public virtual DbSet<SoldeConge> SoldeConges { get; set; }

    public virtual DbSet<TypeCongee> TypeCongees { get; set; }

    public virtual DbSet<Utilisateur> Utilisateurs { get; set; }

    public virtual DbSet<UtilisateurEmploye> UtilisateurEmployes { get; set; }

    // SUPPRIMEZ TOUTE CETTE PARTIE :
    // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    // #warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
    //     => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=GestionConges;Integrated Security=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DemandeConge>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.Utilisateur)
                .WithMany(p => p.DemandeCongeUtilisateurs)
                .HasForeignKey(d => d.UtilisateurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DemandeConges_Utilisateur");

            entity.HasOne(d => d.Manager)
                .WithMany(p => p.DemandeCongeManagers)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK_DemandeConges_Manager");

            entity.HasOne(d => d.TypeConge)
                .WithMany(p => p.DemandeConges)
                .HasForeignKey(d => d.TypeCongeId)
                .HasConstraintName("FK_DemandeConges_TypeConge");
        });

        modelBuilder.Entity<HistoriqueConge>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.DemandeConge)
                .WithMany(p => p.HistoriqueConges)
                .HasForeignKey(d => d.DemandeCongeId)
                .HasConstraintName("FK_HistoriqueConges_DemandeConge");

            entity.HasOne(d => d.ModifieParUtilisateur)
                .WithMany(p => p.HistoriqueConges)
                .HasForeignKey(d => d.ModifieParUtilisateurId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_HistoriqueConges_Utilisateur");
        });

        modelBuilder.Entity<SoldeConge>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.Utilisateur)
                .WithMany(p => p.SoldeConges)
                .HasForeignKey(d => d.UtilisateurId)
                .HasConstraintName("FK_SoldeConges_Utilisateur");

            entity.HasOne(d => d.TypeConge)
                .WithMany(p => p.SoldeConges)
                .HasForeignKey(d => d.TypeCongeId)
                .HasConstraintName("FK_SoldeConges_TypeConge");

            entity.Property(e => e.JoursRestants)
                .HasComputedColumnSql("[JoursTotaux] - [JoursUtilises]");
        });

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(d => d.Manager)
                .WithMany(p => p.InverseManager)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK_Utilisateur_Manager");
        });

        modelBuilder.Entity<TypeCongee>(entity =>
        {
            entity.ToTable("TypeCongee");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}