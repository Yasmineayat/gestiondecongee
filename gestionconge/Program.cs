using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using gestionconge.Models;
using gestionconge.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Linq;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// =============================================
// CONFIGURATION DES DEUX BASES DE DONNÉES
// =============================================

// 1. Base de données métier (GestionConges)
builder.Services.AddDbContext<congeContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("congeDb")));

// 2. Base de données d'authentification (authen)
builder.Services.AddDbContext<AuthenContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("authDb"),
        b => b.MigrationsAssembly("gestionconge")
    ));

// =============================================
// CONFIGURATION IDENTITY (utilise AuthenContext)
// =============================================

builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true; 
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
})
.AddRoles<IdentityRole>() // Active les rôles
.AddEntityFrameworkStores<AuthenContext>() // Utilise la base 'authen'
.AddDefaultTokenProviders();

// Configuration des cookies
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(2);
    options.SlidingExpiration = true;
});

// Autres services
builder.Services.AddHttpContextAccessor();
builder.Services.AddSession();
builder.Services.AddRazorPages();

// Configuration Anti-forgery pour AJAX
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "X-CSRF-TOKEN";
});

var app = builder.Build();

// =============================================
// CONFIGURATION DU PIPELINE
// =============================================

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

// =============================================
// CONFIGURATION DE L'AUTHENTIFICATION ET AUTORISATION
// =============================================
app.UseAuthentication(); // IMPORTANT: Doit être avant UseAuthorization
app.UseAuthorization();

// =============================================
// APPLIQUER LES MIGRATIONS ET CRÉER LES RÔLES
// =============================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    
    try
    {
        // Créer les tables Identity si elles n'existent pas
        var authContext = services.GetRequiredService<AuthenContext>();
        
        try
        {
            // Vérifier si la base de données peut se connecter
            if (!authContext.Database.CanConnect())
            {
                authContext.Database.EnsureCreated();
            }
            else
            {
                // Vérifier si toutes les tables Identity existent en essayant une requête sur Users
                try
                {
                    var _ = authContext.Set<Microsoft.AspNetCore.Identity.IdentityUser>().Count();
                    // Si ça fonctionne, vérifier aussi UserClaims qui est souvent manquant
                    try
                    {
                        var __ = authContext.Database.ExecuteSqlRaw("SELECT COUNT(*) FROM UserClaims");
                    }
                    catch
                    {
                        // UserClaims n'existe pas, créer toutes les tables
                        authContext.Database.EnsureCreated();
                    }
                }
                catch
                {
                    // Users n'existe pas, créer toutes les tables
                    authContext.Database.EnsureCreated();
                }
            }
        }
        catch (Exception ex)
        {
            var logger = services.GetRequiredService<ILogger<Program>>();
            logger.LogWarning(ex, "Impossible de créer automatiquement les tables Identity. Veuillez exécuter le script SQL create_all_identity_tables.sql manuellement.");
        }
        
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
        // Liste des rôles à créer
        var roles = new[] { "Administrateur", "Manager", "Employé" };
        
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
                Console.WriteLine($"Rôle {roleName} créé avec succès");
            }
        }
        
        // --- CRÉATION AUTOMATIQUE DE L'ADMINISTRATEUR ---
        var adminEmail = "admin@entreprise.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new IdentityUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(adminUser, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Administrateur");
                Console.WriteLine("Utilisateur Admin créé avec succès");
            }
        }

        // --- CRÉATION AUTOMATIQUE DE L'EMPLOYÉ ---
        var employeEmail = "employe@entreprise.com";
        var employeUser = await userManager.FindByEmailAsync(employeEmail);
        if (employeUser == null)
        {
            employeUser = new IdentityUser { UserName = employeEmail, Email = employeEmail, EmailConfirmed = true };
            var result = await userManager.CreateAsync(employeUser, "Employe123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(employeUser, "Employé");
                Console.WriteLine("Utilisateur Employé créé avec succès");
            }
        }
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Erreur lors de la création des rôles/utilisateurs.");
    }
}

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Dashboard}/{action=Index}/{id?}");

app.Run();