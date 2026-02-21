using gestionconge.Data;
using gestionconge.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;

namespace gestionconge
{
    public class ProgramMigrations
    {
        public static void Main(string[] args)
        {
            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            // Créez le contexte AuthenContext
            var optionsBuilder = new DbContextOptionsBuilder<AuthenContext>();
            optionsBuilder.UseSqlServer(config.GetConnectionString("authDb"));

            using (var context = new AuthenContext(optionsBuilder.Options))
            {
                try
                {
                    Console.WriteLine("Création de la base de données authen...");
                    context.Database.EnsureCreated();
                    Console.WriteLine("Base de données authen créée avec succès!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur: {ex.Message}");
                }
            }

            // Créez le contexte congeContext
            var optionsBuilder2 = new DbContextOptionsBuilder<congeContext>();
            optionsBuilder2.UseSqlServer(config.GetConnectionString("congeDb"));

            using (var context2 = new congeContext(optionsBuilder2.Options))
            {
                try
                {
                    Console.WriteLine("Création de la base de données GestionConges...");
                    context2.Database.EnsureCreated();
                    Console.WriteLine("Base de données GestionConges créée avec succès!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erreur: {ex.Message}");
                }
            }
        }
    }
}