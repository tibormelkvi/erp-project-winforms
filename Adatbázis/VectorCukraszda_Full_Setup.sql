-- ==========================================================
-- ERP PROJECT - ADATBÁZIS TELEPÍTŐ SCRIPT (MS SQL Server)
-- A script automatikusan létrehozza az ERPProjectDb adatbázist,
-- majd abban hozza létre a szükséges táblákat, adatokat és jogosultságokat.
-- ==========================================================

USE [master];
GO

IF DB_ID(N'ERPProjectDb') IS NULL
BEGIN
    CREATE DATABASE [ERPProjectDb];
END;
GO

IF DB_ID(N'ERPProjectDb') IS NULL
BEGIN
    RAISERROR(N'Az ERPProjectDb adatbázis nem jött létre. Ellenőrizd, hogy van-e jogosultságod CREATE DATABASE műveletre.', 16, 1);
    RETURN;
END;
GO

USE [ERPProjectDb];
GO

SET NOCOUNT ON;

-- 1) PARTNEREK TÁBLA
IF OBJECT_ID(N'dbo.Partnerek', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Partnerek
    (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Nev NVARCHAR(100) NOT NULL,
        Iranyitoszam NVARCHAR(10) NOT NULL,
        Telepules NVARCHAR(100) NOT NULL,
        Utca NVARCHAR(150) NOT NULL,
        Hazszam NVARCHAR(20) NOT NULL,
        Engedmeny DECIMAL(5,2) NOT NULL CONSTRAINT DF_Partnerek_Engedmeny DEFAULT (0),
        CONSTRAINT CK_Partnerek_Engedmeny CHECK (Engedmeny >= 0 AND Engedmeny <= 100)
    );
END;

-- 2) TERMÉKEK TÁBLA
IF OBJECT_ID(N'dbo.Termekek', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Termekek
    (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Cikkszam NVARCHAR(50) NOT NULL,
        Megnevezes NVARCHAR(255) NOT NULL,
        AfaKulcs DECIMAL(5,2) NOT NULL,
        EladasiEgysegarNetto DECIMAL(18,2) NOT NULL,
        CONSTRAINT UQ_Termekek_Cikkszam UNIQUE (Cikkszam),
        CONSTRAINT CK_Termekek_AfaKulcs CHECK (AfaKulcs >= 0 AND AfaKulcs <= 100),
        CONSTRAINT CK_Termekek_EladasiEgysegarNetto CHECK (EladasiEgysegarNetto > 0)
    );
END;

-- 3) TÉTELEK TÁBLA
IF OBJECT_ID(N'dbo.Tetelek', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Tetelek
    (
        ID INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        PartnerID INT NOT NULL,
        TermekID INT NOT NULL,
        Mennyiseg DECIMAL(18,2) NOT NULL,
        Egysegar DECIMAL(18,2) NOT NULL,
        Engedmeny DECIMAL(5,2) NOT NULL,
        Megjegyzes NVARCHAR(1000) NULL,
        LetrehozasDatuma DATETIME2(0) NOT NULL CONSTRAINT DF_Tetelek_LetrehozasDatuma DEFAULT (SYSDATETIME()),
        CONSTRAINT FK_Tetelek_Partnerek FOREIGN KEY (PartnerID) REFERENCES dbo.Partnerek(ID),
        CONSTRAINT FK_Tetelek_Termekek FOREIGN KEY (TermekID) REFERENCES dbo.Termekek(ID),
        CONSTRAINT CK_Tetelek_Mennyiseg CHECK (Mennyiseg > 0),
        CONSTRAINT CK_Tetelek_Egysegar CHECK (Egysegar > 0),
        CONSTRAINT CK_Tetelek_Engedmeny CHECK (Engedmeny >= 0 AND Engedmeny <= 100)
    );
END;

-- Visszafelé kompatibilitás: ha a régi alkalmazás Tetel táblát keresne
IF OBJECT_ID(N'dbo.Tetel', N'U') IS NULL AND OBJECT_ID(N'dbo.Tetelek', N'U') IS NOT NULL
BEGIN
    EXEC(N'CREATE VIEW dbo.Tetel AS SELECT ID, PartnerID, TermekID, Mennyiseg, Egysegar, Engedmeny, Megjegyzes FROM dbo.Tetelek;');
END;

-- 4) KEZDŐ ADATOK
IF NOT EXISTS (SELECT 1 FROM dbo.Partnerek)
BEGIN
    INSERT INTO dbo.Partnerek (Nev, Iranyitoszam, Telepules, Utca, Hazszam, Engedmeny)
    VALUES
        (N'Arany Kft.', N'1051', N'Budapest', N'Petőfi Sándor utca', N'34.', 10.00),
        (N'Szervánszky Testvérek Kft.', N'6230', N'Soltvadkert', N'Kossuth Lajos utca', N'5.', 5.00),
        (N'Édes Élet Cukrászda', N'6720', N'Szeged', N'Kárász utca', N'12.', 0.00),
        (N'Habcsók Bt.', N'4024', N'Debrecen', N'Piac utca', N'8.', 7.50),
        (N'Marcipán Manufaktúra', N'1014', N'Budapest', N'Bécsi kapu tér', N'2.', 12.00);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Termekek)
BEGIN
    INSERT INTO dbo.Termekek (Cikkszam, Megnevezes, AfaKulcs, EladasiEgysegarNetto)
    VALUES
        (N'LISZT-01', N'Búzafinomliszt (BL-55) 1kg', 27.00, 280.00),
        (N'CUK-05', N'Kristálycukor 5kg', 27.00, 1850.00),
        (N'VAJ-82', N'Teavaj (82% zsírtartalom) 250g', 27.00, 1150.00),
        (N'CSOKI-BEL', N'Belga étcsokoládé pasztilla 1kg', 27.00, 4200.00),
        (N'DIO-PUC', N'Dióbél (pucolt, válogatott) 1kg', 27.00, 3800.00);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Tetelek)
BEGIN
    INSERT INTO dbo.Tetelek (PartnerID, TermekID, Mennyiseg, Egysegar, Engedmeny, Megjegyzes)
    SELECT p.ID, t.ID, v.Mennyiseg, t.EladasiEgysegarNetto, v.Engedmeny, v.Megjegyzes
    FROM
    (
        VALUES
            (N'Arany Kft.', N'LISZT-01', CAST(12.00 AS DECIMAL(18,2)), CAST(10.00 AS DECIMAL(5,2)), N'Kezdő tétel'),
            (N'Szervánszky Testvérek Kft.', N'CUK-05', CAST(5.00 AS DECIMAL(18,2)), CAST(5.00 AS DECIMAL(5,2)), N'Kezdő tétel'),
            (N'Édes Élet Cukrászda', N'VAJ-82', CAST(8.00 AS DECIMAL(18,2)), CAST(0.00 AS DECIMAL(5,2)), N'Kezdő tétel'),
            (N'Habcsók Bt.', N'CSOKI-BEL', CAST(3.00 AS DECIMAL(18,2)), CAST(7.50 AS DECIMAL(5,2)), N'Kezdő tétel'),
            (N'Marcipán Manufaktúra', N'DIO-PUC', CAST(4.00 AS DECIMAL(18,2)), CAST(12.00 AS DECIMAL(5,2)), N'Kezdő tétel')
    ) v(PartnerNev, Cikkszam, Mennyiseg, Engedmeny, Megjegyzes)
    INNER JOIN dbo.Partnerek p ON p.Nev = v.PartnerNev
    INNER JOIN dbo.Termekek t ON t.Cikkszam = v.Cikkszam;
END;

-- 5) FELHASZNÁLÓK ÉS JOGOSULTSÁGOK
DECLARE @targetDb SYSNAME = N'ERPProjectDb';

-- Admin (írás/olvasás + struktúra kezelés)
USE [master];
IF SUSER_ID(N'CukraszdaAdmin') IS NULL
BEGIN
    CREATE LOGIN [CukraszdaAdmin]
    WITH PASSWORD = 'AdminPassword123',
         CHECK_POLICY = OFF,
         CHECK_EXPIRATION = OFF;
END;

DECLARE @sql NVARCHAR(MAX);

IF DB_ID(@targetDb) IS NULL
BEGIN
    RAISERROR(N'A cél adatbázis (%s) nem létezik, ezért a login jogosultságok kiosztása leállt.', 16, 1, @targetDb);
    RETURN;
END;

SET @sql = N'ALTER LOGIN [CukraszdaAdmin] WITH DEFAULT_DATABASE = [' + @targetDb + N'];';
EXEC(@sql);

SET @sql = N'USE [' + @targetDb + N'];
IF USER_ID(N''CukraszdaAdmin'') IS NULL
    CREATE USER [CukraszdaAdmin] FOR LOGIN [CukraszdaAdmin];
IF NOT EXISTS (
    SELECT 1
    FROM sys.database_role_members drm
    JOIN sys.database_principals r ON drm.role_principal_id = r.principal_id
    JOIN sys.database_principals u ON drm.member_principal_id = u.principal_id
    WHERE r.name = N''db_owner'' AND u.name = N''CukraszdaAdmin'')
BEGIN
    ALTER ROLE [db_owner] ADD MEMBER [CukraszdaAdmin];
END;';
EXEC(@sql);

-- Vendég / néző felhasználó (csak olvasás)
USE [master];
IF SUSER_ID(N'CukraszdaGuest') IS NULL
BEGIN
    CREATE LOGIN [CukraszdaGuest]
    WITH PASSWORD = 'GuestPassword123',
         CHECK_POLICY = OFF,
         CHECK_EXPIRATION = OFF;
END;

SET @sql = N'ALTER LOGIN [CukraszdaGuest] WITH DEFAULT_DATABASE = [' + @targetDb + N'];';
EXEC(@sql);

SET @sql = N'USE [' + @targetDb + N'];
IF USER_ID(N''CukraszdaGuest'') IS NULL
    CREATE USER [CukraszdaGuest] FOR LOGIN [CukraszdaGuest];
IF NOT EXISTS (
    SELECT 1
    FROM sys.database_role_members drm
    JOIN sys.database_principals r ON drm.role_principal_id = r.principal_id
    JOIN sys.database_principals u ON drm.member_principal_id = u.principal_id
    WHERE r.name = N''db_datareader'' AND u.name = N''CukraszdaGuest'')
BEGIN
    ALTER ROLE [db_datareader] ADD MEMBER [CukraszdaGuest];
END;';
EXEC(@sql);

PRINT N'Sikeres telepítés: táblák, kezdeti adatok, admin és vendég (csak olvasó) felhasználó létrehozva.';