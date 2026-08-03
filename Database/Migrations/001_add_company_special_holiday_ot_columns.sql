-- ============================================================
-- Migration 001 — Add CompanyName, Special Holiday, and new OT columns
-- Run once on an existing PayrollPH database.
-- Safe to re-run: each ALTER is guarded by a column existence check.
-- ============================================================

USE PayrollPH;
GO

-- ────────────────────────────────────────────────────────────
-- tbl_Employees: CompanyName
-- ────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('tbl_Employees') AND name = 'CompanyName'
)
BEGIN
    ALTER TABLE tbl_Employees
        ADD CompanyName NVARCHAR(150) NULL;
    PRINT 'Added tbl_Employees.CompanyName';
END
ELSE
    PRINT 'SKIP tbl_Employees.CompanyName (already exists)';
GO

-- ────────────────────────────────────────────────────────────
-- tbl_PayrollResults: Special Holiday premium
-- ────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('tbl_PayrollResults') AND name = 'SpecialHolidayHours'
)
BEGIN
    ALTER TABLE tbl_PayrollResults
        ADD SpecialHolidayHours DECIMAL(18,2) NOT NULL DEFAULT 0,
            SpecialHolidayPay   DECIMAL(18,2) NOT NULL DEFAULT 0;
    PRINT 'Added tbl_PayrollResults.SpecialHolidayHours / SpecialHolidayPay';
END
ELSE
    PRINT 'SKIP tbl_PayrollResults.SpecialHolidayHours (already exists)';
GO

-- ────────────────────────────────────────────────────────────
-- tbl_PayrollResults: Regular Holiday on Rest Day OT
-- ────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('tbl_PayrollResults') AND name = 'HolidayRestdayOTHours'
)
BEGIN
    ALTER TABLE tbl_PayrollResults
        ADD HolidayRestdayOTHours DECIMAL(18,2) NOT NULL DEFAULT 0,
            HolidayRestdayOTPay   DECIMAL(18,2) NOT NULL DEFAULT 0;
    PRINT 'Added tbl_PayrollResults.HolidayRestdayOTHours / HolidayRestdayOTPay';
END
ELSE
    PRINT 'SKIP tbl_PayrollResults.HolidayRestdayOTHours (already exists)';
GO

-- ────────────────────────────────────────────────────────────
-- tbl_PayrollResults: Special Holiday OT
-- ────────────────────────────────────────────────────────────
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('tbl_PayrollResults') AND name = 'SpecialHolidayOTHours'
)
BEGIN
    ALTER TABLE tbl_PayrollResults
        ADD SpecialHolidayOTHours DECIMAL(18,2) NOT NULL DEFAULT 0,
            SpecialHolidayOTPay   DECIMAL(18,2) NOT NULL DEFAULT 0;
    PRINT 'Added tbl_PayrollResults.SpecialHolidayOTHours / SpecialHolidayOTPay';
END
ELSE
    PRINT 'SKIP tbl_PayrollResults.SpecialHolidayOTHours (already exists)';
GO

PRINT 'Migration 001 complete.';
GO
