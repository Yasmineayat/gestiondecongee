using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using gestionconge.Models.Auth;

namespace gestionconge.Data
{
    public class AuthenContext : IdentityDbContext<IdentityUser>
    {
        public AuthenContext(DbContextOptions<AuthenContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Utilisateur> Utilisateurs { get; set; }
        public virtual DbSet<Compte> Comptes { get; set; }
        public virtual DbSet<JetonsAuth> JetonsAuths { get; set; }
        public new virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<UtilisateurRole> UtilisateurRoles { get; set; }
        public virtual DbSet<HistoriqueConnexion> HistoriqueConnexions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Personnalisations optionnelles des tables Identity
            builder.Entity<IdentityUser>().ToTable("Users");
            builder.Entity<IdentityRole>().ToTable("Roles");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");

            // Mapping des modèles personnalisés pour éviter les conflits
            builder.Entity<Utilisateur>().ToTable("CustomUsers");
            builder.Entity<Role>().ToTable("CustomRoles");
            builder.Entity<Compte>().ToTable("CustomComptes");
            builder.Entity<JetonsAuth>().ToTable("CustomJetons");
            builder.Entity<UtilisateurRole>().ToTable("CustomUserRoles");
            builder.Entity<HistoriqueConnexion>().ToTable("CustomHistoriqueConnexions");
        }
    }
}