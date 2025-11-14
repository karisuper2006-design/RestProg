SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = 'dbo')
BEGIN
    EXEC('CREATE SCHEMA dbo');
END
GO

IF OBJECT_ID('dbo.Clients', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Clients
    (
        Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Clients PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        Phone NVARCHAR(30) NULL,
        Notes NVARCHAR(500) NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Clients_IsActive DEFAULT (1),
        CreatedAt DATETIMEOFFSET(0) NOT NULL,
        UpdatedAt DATETIMEOFFSET(0) NULL
    );

    CREATE UNIQUE INDEX IX_Clients_Email ON dbo.Clients (Email);
    CREATE INDEX IX_Clients_Name ON dbo.Clients (Name);
END
GO

IF OBJECT_ID('dbo.Orders', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        Id UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Orders PRIMARY KEY,
        ClientId UNIQUEIDENTIFIER NOT NULL,
        Amount DECIMAL(18, 2) NOT NULL,
        Currency CHAR(3) NOT NULL,
        Status INT NOT NULL,
        Description NVARCHAR(500) NULL,
        CreatedAt DATETIMEOFFSET(0) NOT NULL,
        UpdatedAt DATETIMEOFFSET(0) NULL,
        CONSTRAINT FK_Orders_Clients FOREIGN KEY (ClientId) REFERENCES dbo.Clients(Id) ON DELETE CASCADE
    );

    CREATE INDEX IX_Orders_ClientId_CreatedAt ON dbo.Orders (ClientId, CreatedAt DESC);
    CREATE INDEX IX_Orders_Status ON dbo.Orders (Status);
END
GO

IF OBJECT_ID('dbo.vw_OrderTotals', 'V') IS NOT NULL
BEGIN
    DROP VIEW dbo.vw_OrderTotals;
END
GO

CREATE VIEW dbo.vw_OrderTotals
AS
SELECT
    o.ClientId,
    SUM(o.Amount) AS TotalAmount,
    COUNT_BIG(1) AS OrderCount,
    MIN(o.CreatedAt) AS FirstOrderDate,
    MAX(o.CreatedAt) AS LastOrderDate
FROM dbo.Orders o
GROUP BY o.ClientId;
GO
