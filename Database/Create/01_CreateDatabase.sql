-- ============================================================
-- PayrollPH - Full Database Create Script
-- Run once on a fresh SQL Server instance (SQLEXPRESS).
-- Creates the database and all tables with seed data.
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'PayrollPH')
BEGIN
    CREATE DATABASE PayrollPH;
END
GO

USE PayrollPH;
GO

-- ────────────────────────────────────────────────────────────
-- tbl_Roles
-- ────────────────────────────────────────────────────────────
IF OBJECT_ID('tbl_Roles', 'U') IS NULL
CREATE TABLE tbl_Roles (
    RoleId    INT           IDENTITY(1,1) PRIMARY KEY,
    RoleName  NVARCHAR(50)  NOT NULL,
    CreatedAt DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);
GO

-- ────────────────────────────────────────────────────────────
-- tbl_Employees
-- ────────────────────────────────────────────────────────────
IF OBJECT_ID('tbl_Employees', 'U') IS NULL
CREATE TABLE tbl_Employees (
    EmployeeId           INT              IDENTITY(1,1) PRIMARY KEY,
    EmployeeNumber       NVARCHAR(20)     NOT NULL UNIQUE,
    FirstName            NVARCHAR(100)    NOT NULL,
    MiddleName           NVARCHAR(100)    NULL,
    Surname              NVARCHAR(100)    NOT NULL,
    BirthDate            DATE             NULL,
    HireDate             DATE             NOT NULL,
    CompanyName          NVARCHAR(150)    NULL,
    Department           NVARCHAR(100)    NOT NULL,
    Position             NVARCHAR(100)    NOT NULL,
    EmployeeType         INT              NOT NULL DEFAULT 0,   -- 0=Regular, 1=Contractual
    Status               INT              NOT NULL DEFAULT 0,   -- 0=Active, 1=Inactive, 2=Retired, 3=Deleted
    PayrollType          INT              NOT NULL DEFAULT 0,   -- 0=SemiMonthly, 1=Monthly
    MonthlyBasicSalary   DECIMAL(18,2)    NOT NULL DEFAULT 0,
    RatePerDay           DECIMAL(18,2)    NOT NULL DEFAULT 0,
    Allowance            DECIMAL(18,2)    NOT NULL DEFAULT 0,
    LongevityPay         DECIMAL(18,2)    NOT NULL DEFAULT 0,
    TaxStatus            NVARCHAR(10)     NULL,
    Branch               NVARCHAR(100)    NULL,
    HasSSS               BIT              NOT NULL DEFAULT 1,
    HasPhilHealth        BIT              NOT NULL DEFAULT 1,
    HasPagIBIG           BIT              NOT NULL DEFAULT 1,
    PhilHealthDefault    DECIMAL(18,2)    NOT NULL DEFAULT 0,
    PagIBIGDefault       DECIMAL(18,2)    NOT NULL DEFAULT 0,
    SSSNumber            NVARCHAR(20)     NULL,
    PhilHealthNumber     NVARCHAR(20)     NULL,
    PagIBIGNumber        NVARCHAR(20)     NULL,
    BankAccount          NVARCHAR(50)     NULL,
    TIN                  NVARCHAR(20)     NULL,
    VLCredit             DECIMAL(18,2)    NOT NULL DEFAULT 0,
    SLCredit             DECIMAL(18,2)    NOT NULL DEFAULT 0,
    CreatedAt            DATETIME2        NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt            DATETIME2        NULL
);
GO

-- ────────────────────────────────────────────────────────────
-- tbl_Users
-- ────────────────────────────────────────────────────────────
IF OBJECT_ID('tbl_Users', 'U') IS NULL
CREATE TABLE tbl_Users (
    UserId       INT           IDENTITY(1,1) PRIMARY KEY,
    UserName     NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    IsActive     BIT           NOT NULL DEFAULT 1,
    EmployeeId   INT           NULL REFERENCES tbl_Employees(EmployeeId) ON DELETE CASCADE,
    RoleId       INT           NOT NULL REFERENCES tbl_Roles(RoleId),
    CreatedAt    DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);
GO

-- ────────────────────────────────────────────────────────────
-- tbl_AuditLogs
-- ────────────────────────────────────────────────────────────
IF OBJECT_ID('tbl_AuditLogs', 'U') IS NULL
CREATE TABLE tbl_AuditLogs (
    AuditLogId              INT            IDENTITY(1,1) PRIMARY KEY,
    ActionType              NVARCHAR(50)   NULL,
    Action                  NVARCHAR(MAX)  NULL,
    EntityID                INT            NULL,
    RecordId                NVARCHAR(100)  NULL,
    OldValues               NVARCHAR(MAX)  NULL,
    NewValues               NVARCHAR(MAX)  NULL,
    UserName                NVARCHAR(100)  NULL,
    UserRole                NVARCHAR(50)   NULL,
    UserId                  INT            NOT NULL DEFAULT 0,
    Remarks                 NVARCHAR(MAX)  NULL,
    PayrollPeriod           NVARCHAR(50)   NULL,
    ExportFormat            NVARCHAR(50)   NULL,
    IsPostComputationChange INT            NOT NULL DEFAULT 0,
    CreatedAt               DATETIME2      NOT NULL DEFAULT SYSDATETIME()
);
GO

-- ────────────────────────────────────────────────────────────
-- tbl_PayrollResults
-- ────────────────────────────────────────────────────────────
IF OBJECT_ID('tbl_PayrollResults', 'U') IS NULL
CREATE TABLE tbl_PayrollResults (
    PayrollResultId      INT           IDENTITY(1,1) PRIMARY KEY,
    EmployeeId           INT           NOT NULL REFERENCES tbl_Employees(EmployeeId) ON DELETE RESTRICT,
    -- Period
    Year                 INT           NOT NULL,
    Month                INT           NOT NULL,
    Period               INT           NOT NULL,
    PeriodStart          DATE          NOT NULL,
    PeriodEnd            DATE          NOT NULL,
    -- Basic Pay
    DaysPresent          DECIMAL(18,2) NOT NULL DEFAULT 0,
    RatePerDay           DECIMAL(18,2) NOT NULL DEFAULT 0,
    BasicPay             DECIMAL(18,2) NOT NULL DEFAULT 0,
    AllowanceDays        DECIMAL(18,2) NOT NULL DEFAULT 0,
    Allowance            DECIMAL(18,2) NOT NULL DEFAULT 0,
    OtherEarning         DECIMAL(18,2) NOT NULL DEFAULT 0,
    OtherEarningTaxable  BIT           NOT NULL DEFAULT 0,
    -- Premium Pay
    LongevityPay                DECIMAL(18,2) NOT NULL DEFAULT 0,
    HolidayHours                DECIMAL(18,2) NOT NULL DEFAULT 0,
    HolidayPay                  DECIMAL(18,2) NOT NULL DEFAULT 0,
    SpecialHolidayHours         DECIMAL(18,2) NOT NULL DEFAULT 0,
    SpecialHolidayPay           DECIMAL(18,2) NOT NULL DEFAULT 0,
    NightDifferentialHours      DECIMAL(18,2) NOT NULL DEFAULT 0,
    NightDifferentialPay        DECIMAL(18,2) NOT NULL DEFAULT 0,
    -- Overtime Pay
    RegularOTHours              DECIMAL(18,2) NOT NULL DEFAULT 0,
    RegularOTPay                DECIMAL(18,2) NOT NULL DEFAULT 0,
    RestdayOTHours              DECIMAL(18,2) NOT NULL DEFAULT 0,
    RestdayOTPay                DECIMAL(18,2) NOT NULL DEFAULT 0,
    HolidayOTHours              DECIMAL(18,2) NOT NULL DEFAULT 0,
    HolidayOTPay                DECIMAL(18,2) NOT NULL DEFAULT 0,
    HolidayRestdayOTHours       DECIMAL(18,2) NOT NULL DEFAULT 0,
    HolidayRestdayOTPay         DECIMAL(18,2) NOT NULL DEFAULT 0,
    SpecialHolidayOTHours       DECIMAL(18,2) NOT NULL DEFAULT 0,
    SpecialHolidayOTPay         DECIMAL(18,2) NOT NULL DEFAULT 0,
    -- Government Deductions
    SSS                  DECIMAL(18,2) NOT NULL DEFAULT 0,
    PhilHealth           DECIMAL(18,2) NOT NULL DEFAULT 0,
    PagIBIG              DECIMAL(18,2) NOT NULL DEFAULT 0,
    SSSRefund            DECIMAL(18,2) NOT NULL DEFAULT 0,
    WithholdingTax       DECIMAL(18,2) NOT NULL DEFAULT 0,
    -- Loans & Other Deductions
    SSSLoan              DECIMAL(18,2) NOT NULL DEFAULT 0,
    CashAdvance          DECIMAL(18,2) NOT NULL DEFAULT 0,
    SSSAdjustment        DECIMAL(18,2) NOT NULL DEFAULT 0,
    MealLodging          DECIMAL(18,2) NOT NULL DEFAULT 0,
    -- Adjustments
    EarnAdjustment       DECIMAL(18,2) NOT NULL DEFAULT 0,
    DeductionAdjustment  DECIMAL(18,2) NOT NULL DEFAULT 0,
    -- Summary
    GrossPay             DECIMAL(18,2) NOT NULL DEFAULT 0,
    TotalDeductions      DECIMAL(18,2) NOT NULL DEFAULT 0,
    NetPay               DECIMAL(18,2) NOT NULL DEFAULT 0,
    Status               NVARCHAR(50)  NOT NULL DEFAULT 'Draft',
    Remarks              NVARCHAR(MAX) NULL,
    CreatedAt            DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    UpdatedAt            DATETIME2     NULL,
    -- Unique constraint: one payroll result per employee per period
    CONSTRAINT UQ_PayrollResult UNIQUE (EmployeeId, Year, Month, Period)
);
GO

-- ────────────────────────────────────────────────────────────
-- tbl_SSSBrackets
-- ────────────────────────────────────────────────────────────
IF OBJECT_ID('tbl_SSSBrackets', 'U') IS NULL
CREATE TABLE tbl_SSSBrackets (
    SSSBracketId   INT           IDENTITY(1,1) PRIMARY KEY,
    MinSalary      DECIMAL(18,2) NOT NULL,
    MaxSalary      DECIMAL(18,2) NOT NULL DEFAULT 0,  -- 0 = no upper limit
    MSC            DECIMAL(18,2) NOT NULL,
    EmployeeRate   DECIMAL(10,6) NOT NULL,
    EffectiveYear  INT           NOT NULL,
    UpdatedAt      DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);
GO

-- ────────────────────────────────────────────────────────────
-- tbl_ContributionSettings
-- ────────────────────────────────────────────────────────────
IF OBJECT_ID('tbl_ContributionSettings', 'U') IS NULL
CREATE TABLE tbl_ContributionSettings (
    ContributionSettingId INT           IDENTITY(1,1) PRIMARY KEY,
    ContributionType      NVARCHAR(20)  NOT NULL,  -- 'PhilHealth' or 'PagIBIG'
    Rate                  DECIMAL(10,6) NOT NULL,
    MinAmount             DECIMAL(18,2) NOT NULL DEFAULT 0,
    MaxAmount             DECIMAL(18,2) NOT NULL DEFAULT 0,
    EffectiveYear         INT           NOT NULL,
    UpdatedAt             DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    UpdatedByUserId       INT           NOT NULL DEFAULT 0
);
GO

-- ────────────────────────────────────────────────────────────
-- tbl_CutoffSettings
-- ────────────────────────────────────────────────────────────
IF OBJECT_ID('tbl_CutoffSettings', 'U') IS NULL
CREATE TABLE tbl_CutoffSettings (
    CutoffSettingId  INT       IDENTITY(1,1) PRIMARY KEY,
    Period1StartDay  INT       NOT NULL DEFAULT 1,
    Period1EndDay    INT       NOT NULL DEFAULT 15,
    Period2StartDay  INT       NOT NULL DEFAULT 16,
    Period2EndDay    INT       NOT NULL DEFAULT 31,
    UpdatedAt        DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    UpdatedByUserId  INT       NOT NULL DEFAULT 0
);
GO

-- ────────────────────────────────────────────────────────────
-- tbl_WithholdingTaxBrackets  (BIR TRAIN Law 2023)
-- ────────────────────────────────────────────────────────────
IF OBJECT_ID('tbl_WithholdingTaxBrackets', 'U') IS NULL
CREATE TABLE tbl_WithholdingTaxBrackets (
    Id            INT           IDENTITY(1,1) PRIMARY KEY,
    EffectiveYear INT           NOT NULL,
    OrderIndex    INT           NOT NULL,
    MinIncome     DECIMAL(18,2) NOT NULL,
    MaxIncome     DECIMAL(18,2) NOT NULL DEFAULT 0,  -- 0 = no upper limit
    BaseTax       DECIMAL(18,2) NOT NULL DEFAULT 0,
    Rate          DECIMAL(10,6) NOT NULL DEFAULT 0,
    CONSTRAINT UQ_TaxBracket UNIQUE (EffectiveYear, OrderIndex)
);
GO

-- ────────────────────────────────────────────────────────────
-- Seed: Roles
-- ────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM tbl_Roles)
BEGIN
    INSERT INTO tbl_Roles (RoleName) VALUES
        ('SuperAdmin'),
        ('HR'),
        ('Payroll'),
        ('Employee');
END
GO

-- ────────────────────────────────────────────────────────────
-- Seed: CutoffSettings (default: 1-15 / 16-31)
-- ────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM tbl_CutoffSettings)
BEGIN
    INSERT INTO tbl_CutoffSettings (Period1StartDay, Period1EndDay, Period2StartDay, Period2EndDay)
    VALUES (1, 15, 16, 31);
END
GO

-- ────────────────────────────────────────────────────────────
-- Seed: ContributionSettings (2024 rates)
-- ────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM tbl_ContributionSettings)
BEGIN
    INSERT INTO tbl_ContributionSettings (ContributionType, Rate, MinAmount, MaxAmount, EffectiveYear) VALUES
        ('PhilHealth', 0.025,  200.00, 3200.00, 2024),
        ('PagIBIG',    0.02,     0.00,  100.00, 2024);
END
GO

-- ────────────────────────────────────────────────────────────
-- Seed: WithholdingTaxBrackets (BIR TRAIN Law 2023+)
-- Annual income brackets; semi-monthly taxable income × 24
-- ────────────────────────────────────────────────────────────
IF NOT EXISTS (SELECT 1 FROM tbl_WithholdingTaxBrackets WHERE EffectiveYear = 2023)
BEGIN
    INSERT INTO tbl_WithholdingTaxBrackets (EffectiveYear, OrderIndex, MinIncome, MaxIncome, BaseTax, Rate) VALUES
        (2023, 1,        0,   250000, 0,        0.00),
        (2023, 2,   250000,   400000, 0,        0.15),
        (2023, 3,   400000,   800000, 22500,    0.20),
        (2023, 4,   800000,  2000000, 102500,   0.25),
        (2023, 5,  2000000,  8000000, 402500,   0.30),
        (2023, 6,  8000000,        0, 2202500,  0.35);
END
GO
