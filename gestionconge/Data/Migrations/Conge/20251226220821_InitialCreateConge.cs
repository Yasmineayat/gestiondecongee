using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace gestionconge.Data.Migrations.Conge
{
    /// <inheritdoc />
    public partial class InitialCreateConge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TypeCongee",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JoursMax = table.Column<int>(type: "int", nullable: false),
                    RequiertApprobiton = table.Column<bool>(type: "bit", nullable: true),
                    EstActif = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeCongee", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UtilisateurEmployes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UtilisateurEmployes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Utilisateurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroEmploye = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MotDePasseHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    DateEmbauche = table.Column<DateOnly>(type: "date", nullable: false),
                    EstActif = table.Column<bool>(type: "bit", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Utilisateurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Utilisateur_Manager",
                        column: x => x.ManagerId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "DemandeConges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilisateurId = table.Column<int>(type: "int", nullable: false),
                    TypeCongeId = table.Column<int>(type: "int", nullable: false),
                    DateDebut = table.Column<DateOnly>(type: "date", nullable: false),
                    DateFin = table.Column<DateOnly>(type: "date", nullable: false),
                    NombreJours = table.Column<int>(type: "int", nullable: false),
                    Motif = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Statut = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ManagerId = table.Column<int>(type: "int", nullable: true),
                    CommentaireManager = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DemandeConges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DemandeConges_Manager",
                        column: x => x.ManagerId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_DemandeConges_TypeConge",
                        column: x => x.TypeCongeId,
                        principalTable: "TypeCongee",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DemandeConges_Utilisateur",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "SoldeConges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UtilisateurId = table.Column<int>(type: "int", nullable: false),
                    TypeCongeId = table.Column<int>(type: "int", nullable: false),
                    Annee = table.Column<int>(type: "int", nullable: false),
                    JoursTotaux = table.Column<int>(type: "int", nullable: false),
                    JoursUtilises = table.Column<int>(type: "int", nullable: false),
                    JoursRestants = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SoldeConges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SoldeConges_TypeConge",
                        column: x => x.TypeCongeId,
                        principalTable: "TypeCongee",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SoldeConges_Utilisateur",
                        column: x => x.UtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistoriqueConges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DemandeCongeId = table.Column<int>(type: "int", nullable: false),
                    AncienStatut = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NouveauStatut = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ModifieParUtilisateurId = table.Column<int>(type: "int", nullable: false),
                    Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateModification = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoriqueConges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoriqueConges_DemandeConge",
                        column: x => x.DemandeCongeId,
                        principalTable: "DemandeConges",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HistoriqueConges_Utilisateur",
                        column: x => x.ModifieParUtilisateurId,
                        principalTable: "Utilisateurs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DemandeConges_ManagerId",
                table: "DemandeConges",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_DemandeConges_TypeCongeId",
                table: "DemandeConges",
                column: "TypeCongeId");

            migrationBuilder.CreateIndex(
                name: "IX_DemandeConges_UtilisateurId",
                table: "DemandeConges",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoriqueConges_DemandeCongeId",
                table: "HistoriqueConges",
                column: "DemandeCongeId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoriqueConges_ModifieParUtilisateurId",
                table: "HistoriqueConges",
                column: "ModifieParUtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_SoldeConges_TypeCongeId",
                table: "SoldeConges",
                column: "TypeCongeId");

            migrationBuilder.CreateIndex(
                name: "IX_SoldeConges_UtilisateurId",
                table: "SoldeConges",
                column: "UtilisateurId");

            migrationBuilder.CreateIndex(
                name: "IX_Utilisateurs_ManagerId",
                table: "Utilisateurs",
                column: "ManagerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistoriqueConges");

            migrationBuilder.DropTable(
                name: "SoldeConges");

            migrationBuilder.DropTable(
                name: "UtilisateurEmployes");

            migrationBuilder.DropTable(
                name: "DemandeConges");

            migrationBuilder.DropTable(
                name: "Utilisateurs");

            migrationBuilder.DropTable(
                name: "TypeCongee");
        }
    }
}
