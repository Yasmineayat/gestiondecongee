-- Script SQL pour vérifier quels utilisateurs de congeContext existent dans Identity
-- Note: Ce script est informatif. Pour créer les utilisateurs dans Identity, utilisez l'interface d'administration
-- ou créez-les manuellement via l'application web

-- Vérifier les utilisateurs dans congeContext
SELECT 
    Id,
    Email,
    Nom,
    Prenom,
    NumeroEmploye,
    Role
FROM GestionConges.dbo.Utilisateurs
WHERE EstActif = 1;

-- Vérifier les utilisateurs dans Identity (authen)
SELECT 
    Id,
    Email,
    UserName,
    EmailConfirmed
FROM authen.dbo.Users;

-- Pour créer un utilisateur dans Identity via SQL, vous devez générer un PasswordHash
-- Il est RECOMMANDÉ d'utiliser l'interface web ou le code C# pour créer les utilisateurs
-- car le hachage des mots de passe nécessite des algorithmes spécifiques d'ASP.NET Identity

-- Exemple de création manuelle (DÉCONSEILLÉ - utilisez plutôt l'interface web):
/*
INSERT INTO authen.dbo.Users (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, AccessFailedCount, LockoutEnabled, PhoneNumberConfirmed, TwoFactorEnabled)
VALUES 
    (NEWID(), 'admin@entreprise.com', 'ADMIN@ENTREPRISE.COM', 'admin@entreprise.com', 'ADMIN@ENTREPRISE.COM', 1, 
     -- PasswordHash pour 'Admin123!' - DOIT être généré par ASP.NET Identity PasswordHasher
     'AQAAAAIAAYagAAAAE...', -- Ce hash est un exemple, vous devez utiliser PasswordHasher pour générer le vrai hash
     NEWID().ToString(), NEWID().ToString(), 0, 1, 0, 0);
*/

PRINT 'Utilisez l''interface web pour créer les utilisateurs dans Identity avec leurs mots de passe.';

