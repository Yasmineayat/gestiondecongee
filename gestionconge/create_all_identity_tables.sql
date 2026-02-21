-- Script SQL complet pour créer TOUTES les tables Identity manquantes dans la base de données authen
-- Exécuter ce script dans SQL Server Management Studio

USE [authen]
GO

-- Table Users
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );
    
    CREATE INDEX [EmailIndex] ON [dbo].[Users]([NormalizedEmail]);
    CREATE UNIQUE INDEX [UserNameIndex] ON [dbo].[Users]([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
    
    PRINT 'Table Users créée avec succès';
END
ELSE
BEGIN
    PRINT 'La table Users existe déjà';
END
GO

-- Table Roles (si elle n'existe pas déjà)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Roles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Roles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
    
    CREATE UNIQUE INDEX [RoleNameIndex] ON [dbo].[Roles]([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
    
    PRINT 'Table Roles créée avec succès';
END
ELSE
BEGIN
    PRINT 'La table Roles existe déjà';
END
GO

-- Table UserRoles
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserRoles]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_UserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_UserRoles_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_UserRoles_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
    
    CREATE INDEX [IX_UserRoles_RoleId] ON [dbo].[UserRoles]([RoleId]);
    
    PRINT 'Table UserRoles créée avec succès';
END
ELSE
BEGIN
    PRINT 'La table UserRoles existe déjà';
END
GO

-- Table UserClaims
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserClaims]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserClaims] (
        [Id] int NOT NULL IDENTITY(1,1),
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_UserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UserClaims_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
    
    CREATE INDEX [IX_UserClaims_UserId] ON [dbo].[UserClaims]([UserId]);
    
    PRINT 'Table UserClaims créée avec succès';
END
ELSE
BEGIN
    PRINT 'La table UserClaims existe déjà';
END
GO

-- Table UserLogins
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserLogins]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_UserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_UserLogins_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
    
    CREATE INDEX [IX_UserLogins_UserId] ON [dbo].[UserLogins]([UserId]);
    
    PRINT 'Table UserLogins créée avec succès';
END
ELSE
BEGIN
    PRINT 'La table UserLogins existe déjà';
END
GO

-- Table RoleClaims
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[RoleClaims]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[RoleClaims] (
        [Id] int NOT NULL IDENTITY(1,1),
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_RoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RoleClaims_Roles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([Id]) ON DELETE CASCADE
    );
    
    CREATE INDEX [IX_RoleClaims_RoleId] ON [dbo].[RoleClaims]([RoleId]);
    
    PRINT 'Table RoleClaims créée avec succès';
END
ELSE
BEGIN
    PRINT 'La table RoleClaims existe déjà';
END
GO

-- Table UserTokens
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserTokens]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[UserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_UserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_UserTokens_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([Id]) ON DELETE CASCADE
    );
    
    PRINT 'Table UserTokens créée avec succès';
END
ELSE
BEGIN
    PRINT 'La table UserTokens existe déjà';
END
GO

-- Table __EFMigrationsHistory (pour suivre les migrations)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[__EFMigrationsHistory]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
    
    PRINT 'Table __EFMigrationsHistory créée avec succès';
END
ELSE
BEGIN
    PRINT 'La table __EFMigrationsHistory existe déjà';
END
GO

PRINT '';
PRINT '========================================';
PRINT 'Script terminé avec succès!';
PRINT 'Toutes les tables Identity nécessaires ont été créées ou existent déjà.';
PRINT '========================================';
GO

