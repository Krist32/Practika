-- =====================================================
-- init.sql — БД ComputerClubDB (Компьютерный клуб)
-- =====================================================
IF DB_ID('ComputerClubDB') IS NOT NULL
BEGIN
    ALTER DATABASE ComputerClubDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ComputerClubDB;
END
GO

CREATE DATABASE ComputerClubDB;
GO

USE ComputerClubDB;
GO

-- 1. Роли
CREATE TABLE Roles (
    RoleId   INT PRIMARY KEY IDENTITY(1,1),
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

INSERT INTO Roles (RoleName) VALUES (N'Client'), (N'Manager');

-- 2. Пользователи
CREATE TABLE Users (
    UserId       INT PRIMARY KEY IDENTITY(1,1),
    Login        NVARCHAR(50) NOT NULL UNIQUE,
    Password     NVARCHAR(100) NOT NULL,
    FullName     NVARCHAR(150) NOT NULL,
    RoleId       INT NOT NULL,
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles(RoleId)
);

INSERT INTO Users (Login, Password, FullName, RoleId) VALUES
    (N'klementev', N'qwerty', N'Клементьев Кирилл', 1),
    (N'manager',   N'qwerty', N'Иван Менеджеров', 2);

-- 3. ПК
CREATE TABLE Pcs (
    PcId          INT PRIMARY KEY IDENTITY(1,1),
    PcName        NVARCHAR(50) NOT NULL UNIQUE,
    CpuBrand      NVARCHAR(10) NOT NULL CHECK (CpuBrand IN (N'Intel', N'AMD')),
    CpuModel      NVARCHAR(100) NOT NULL,
    Gpu           NVARCHAR(100) NOT NULL,
    RamGb         INT NOT NULL CHECK (RamGb > 0),
    PricePerHour  DECIMAL(10,2) NOT NULL CHECK (PricePerHour >= 0),
    IsBroken      BIT NOT NULL DEFAULT 0,
    Description   NVARCHAR(300) NULL
);

INSERT INTO Pcs (PcName, CpuBrand, CpuModel, Gpu, RamGb, PricePerHour, IsBroken, Description) VALUES
    (N'PC-01', N'Intel', N'Core i5-12400F', N'RTX 3060', 16, 150.00, 0, N'Стандартный зал'),
    (N'PC-02', N'Intel', N'Core i7-13700K', N'RTX 4070', 32, 250.00, 0, N'Стандартный зал'),
    (N'PC-03', N'AMD',   N'Ryzen 5 5600X',  N'RTX 3060 Ti', 16, 180.00, 0, N'Стандартный зал'),
    (N'PC-04', N'AMD',   N'Ryzen 7 7700X',  N'RX 7800 XT', 32, 260.00, 0, N'Стандартный зал'),
    (N'PC-05', N'Intel', N'Core i3-12100F', N'GTX 1650', 16, 100.00, 0, N'Бюджетный'),
    (N'PC-06', N'AMD',   N'Ryzen 5 3600',   N'GTX 1660 Super', 16, 120.00, 1, N'Сломан — не бронировать');

-- 4. Брони
CREATE TABLE Bookings (
    BookingId   INT PRIMARY KEY IDENTITY(1,1),
    UserId      INT NOT NULL,
    PcId        INT NOT NULL,
    StartTime   DATETIME2 NOT NULL,
    EndTime     DATETIME2 NOT NULL,
    TotalCost   DECIMAL(10,2) NOT NULL,
    CreatedAt   DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Bookings_Users FOREIGN KEY (UserId) REFERENCES Users(UserId),
    CONSTRAINT FK_Bookings_Pcs   FOREIGN KEY (PcId)   REFERENCES Pcs(PcId),
    CONSTRAINT CK_Bookings_Time  CHECK (EndTime > StartTime)
);
GO

CREATE TRIGGER TR_Bookings_Check
ON Bookings
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN Pcs p ON p.PcId = i.PcId
        WHERE p.IsBroken = 1
    )
    BEGIN
        THROW 50001, N'Нельзя забронировать сломанный ПК.', 1;
        ROLLBACK TRANSACTION;
        RETURN;
    END

    IF EXISTS (
        SELECT 1
        FROM inserted i
        JOIN Bookings b ON b.PcId = i.PcId AND b.BookingId <> i.BookingId
        WHERE i.StartTime < b.EndTime AND i.EndTime > b.StartTime
    )
    BEGIN
        THROW 50002, N'Пересечение по времени с существующей бронью для этого ПК.', 1;
        ROLLBACK TRANSACTION;
        RETURN;
    END
END
GO

CREATE VIEW vw_PcsWithStatus AS
SELECT
    p.PcId,
    p.PcName,
    p.CpuBrand,
    p.CpuModel,
    p.Gpu,
    p.RamGb,
    p.PricePerHour,
    p.IsBroken,
    CASE
        WHEN p.IsBroken = 1 THEN N'Сломан'
        WHEN EXISTS (
            SELECT 1 FROM Bookings b
            WHERE b.PcId = p.PcId
              AND b.EndTime > SYSDATETIME()
        ) THEN N'Забронирован'
        ELSE N'Доступен'
    END AS DisplayStatus
FROM Pcs p;
GO

INSERT INTO Bookings (UserId, PcId, StartTime, EndTime, TotalCost)
VALUES
    (1, 1, DATEADD(HOUR, 1, SYSDATETIME()), DATEADD(HOUR, 3, SYSDATETIME()), 300.00);
GO