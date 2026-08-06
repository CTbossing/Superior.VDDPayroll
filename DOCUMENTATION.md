# Payroll System

> **Main Repository:** https://github.com/CTbossing/PayrollPH

A Philippine payroll management desktop application (**PayrollPH**) built with
.NET 10 Windows Forms and Entity Framework Core over Microsoft SQL Server. It
provides secure user authentication, employee record management, payroll
locking/unlocking controls, and a full audit trail of user actions.

---

## Table of Contents

1. [Overview](#overview)
2. [Technology Stack](#technology-stack)
3. [Solution Architecture](#solution-architecture)
4. [Project Structure](#project-structure)
5. [Data Model](#data-model)
6. [Core Services](#core-services)
7. [Security](#security)
8. [Application Flow](#application-flow)
9. [Configuration](#configuration)
10. [Getting Started](#getting-started)
11. [Roles & Access Control](#roles--access-control)
12. [Audit Logging](#audit-logging)

---

## Overview

The Payroll System is a layered Windows desktop application intended for HR /
payroll staff. Users log in with a username and password, and — depending on
their role — manage employee records and payroll runs. Every meaningful action
(login, logout, employee create/update/deactivate, payroll lock/unlock) is
recorded in an audit log.

Key capabilities:

- **Authentication** with securely hashed passwords (PBKDF2 / HMAC-SHA256).
- **Employee management** — create, update, and deactivate employee records.
- **Payroll lifecycle** — payroll results move through `Draft → Computed →
  Locked` status, with controlled lock/unlock operations.
- **Audit trail** — all key operations are persisted with the acting user,
  affected entity, and remarks.
- **Role-based UI** — administrative menus are shown only to `SuperAdmin`.

---

## Technology Stack

| Layer            | Technology                                          |
| ---------------- | --------------------------------------------------- |
| Runtime          | .NET 10 (`net10.0-windows`)                         |
| UI               | Windows Forms                                       |
| ORM              | Entity Framework Core 10.0.6                         |
| Database         | Microsoft SQL Server (SQL Server Express by default)|
| Password hashing | `Microsoft.AspNetCore.Cryptography.KeyDerivation`   |
| Configuration    | `Microsoft.Extensions.Configuration` (JSON)         |

---

## Solution Architecture

The solution (`PayrollPH.slnx`) is split into four projects following a clean,
layered design. Dependencies flow downward — the UI depends on Services,
Services depend on Data, and everything can reference Common.

```
┌───────────────────────────────────────────────┐
│              PayrollPH.Winforms                │  Presentation (UI)
│   FrmLogin, FrmMain, FrmEmployeeList,          │
│   UserSession, DbContextFactory, Program       │
└───────────────────────┬───────────────────────┘
                        │ depends on
┌───────────────────────▼───────────────────────┐
│              PayrollPH.Services                 │  Business logic
│   AuthService, EmployeeService,                 │
│   PayrollService, AuditService, PasswordHasher  │
└───────────────────────┬───────────────────────┘
                        │ depends on
┌───────────────────────▼───────────────────────┐
│               PayrollPH.Data                    │  Data access
│   PayrollDbContext, Entities (EF Core)          │
└───────────────────────┬───────────────────────┘
                        │ depends on
┌───────────────────────▼───────────────────────┐
│               PayrollPH.Common                  │  Shared types
│   Enums (EmployeeType)                          │
└─────────────────────────────────────────────────┘
```

---

## Project Structure

```
PayrollPH/
├── PayrollPH.slnx                      # Solution file
├── README.md
│
├── PayrollPH.Common/                   # Shared enums / common types
│   └── Enums/
│       └── EmployeeType.cs             # Regular = 1, Contractual = 2
│
├── PayrollPH.Data/                     # EF Core data layer
│   ├── PayrollDbContext.cs             # DbContext + table mappings
│   └── Entities/
│       ├── Employee.cs
│       ├── User.cs
│       ├── Role.cs
│       ├── PayrollResult.cs
│       └── AuditLog.cs
│
├── PayrollPH.Services/                 # Business logic layer
│   ├── Auth/
│   │   ├── AuthService.cs              # Login + audit
│   │   └── AuthResult.cs               # Success/Fail result object
│   ├── Employees/
│   │   └── EmployeeService.cs          # CRUD + deactivate
│   ├── Payroll/
│   │   ├── PayrollService.cs           # Lock / unlock / guards
│   │   └── PayrollStatus.cs            # Draft / Computed / Locked
│   ├── Audit/
│   │   └── AuditService.cs             # Writes AuditLog rows
│   └── Security/
│       └── PasswordHasher.cs           # PBKDF2 hashing/verification
│
└── PayrollPH.Winforms/                 # Presentation layer (entry point)
    ├── Program.cs                      # App bootstrap + config
    ├── DbContextFactory.cs             # Creates DbContext instances
    ├── UserSession.cs                  # Static per-session user state
    ├── FrmLogin.cs                     # Login screen
    ├── FrmMain.cs                      # Main menu / shell
    ├── FrmEmployeeList.cs              # Employee grid
    └── appsettings.json                # Connection string
```

---

## Data Model

All entities are mapped to `tbl_`-prefixed tables via `PayrollDbContext`.

### Employee — `tbl_Employees`

| Field                | Type            | Notes                                  |
| -------------------- | --------------- | -------------------------------------- |
| `EmployeeId`         | int (PK)        |                                        |
| `EmployeeNumber`     | string          | Business identifier                    |
| `FirstName` / `MiddleName` / `Surname` | string | Name parts                    |
| `FullName`           | string          |                                        |
| `BirthDate`          | DateTime?       |                                        |
| `Department` / `Position` | string     |                                        |
| `EmployeeType`       | enum            | `Regular` / `Contractual`              |
| `EmploymentStatus`   | bool            |                                        |
| `IsActive`           | bool            | Soft-delete flag                       |
| `MonthlyBasicSalary` | decimal         |                                        |
| `RatePerDay`         | decimal         |                                        |
| `TaxStatus`          | string          |                                        |
| `VLCredit` / `SLCredit` | decimal      | Vacation / sick leave credits          |
| `CreatedAt` / `UpdatedAt` | DateTime   |                                        |
| `User`               | navigation      | One-to-one with `User`                 |

### User — `tbl_Users`

| Field          | Type       | Notes                                   |
| -------------- | ---------- | --------------------------------------- |
| `UserId`       | int (PK)   |                                         |
| `UserName`     | string     |                                         |
| `PasswordHash` | string     | `iterations.salt.key` format            |
| `IsActive`     | bool       |                                         |
| `EmployeeId`   | int?       | FK → Employee (one-to-one, cascade)     |
| `RoleId`       | int        | FK → Role                               |
| `CreatedAt`    | DateTime   |                                         |

### Role — `tbl_Roles`

| Field       | Type     | Notes                    |
| ----------- | -------- | ------------------------ |
| `RoleId`    | int (PK) |                          |
| `RoleName`  | string   | e.g. `SuperAdmin`        |
| `CreatedAt` | DateTime |                          |

### PayrollResult — `tbl_PayrollResults`

| Field             | Type     | Notes                                 |
| ----------------- | -------- | ------------------------------------- |
| `PayrollResultID` | int (PK) |                                       |
| `Year` / `Month`  | int      | Payroll period                        |
| `EmplyoeeID`      | int      | Employee reference                    |
| `GrossPay`        | decimal  |                                       |
| `NetPay`          | decimal  |                                       |
| `Status`          | string   | `Draft` / `Computed` / `Locked`       |
| `CreatedAt`       | DateTime | Defaults to `SYSDATETIME()`           |

### AuditLog — `tbl_AuditLogs`

| Field         | Type     | Notes                                   |
| ------------- | -------- | --------------------------------------- |
| `AuditLogId`  | int (PK) |                                         |
| `UserId`      | int      | Who performed the action                |
| `EmployeeId`  | int?     | Related employee, if any                |
| `Action`      | string   | e.g. `LOGIN_SUCCESS`, `EMPLOYEE_CREATED`|
| `EntityName`  | string   | Affected entity type                    |
| `EntityId`    | int?     | Affected entity id                      |
| `Remarks`     | string   | Free-text description                   |
| `CreatedAt`   | DateTime | Defaults to `SYSDATETIME()`             |

**Relationships**

- `User` ↔ `Employee`: one-to-one, FK on `User.EmployeeId`, cascade delete.
- `User` → `Role`: many-to-one via `RoleId`.

---

## Core Services

### AuthService (`Auth/AuthService.cs`)

- `Login(userName, password)` — validates the user is active, verifies the
  password via `PasswordHasher.Verify`, resolves the role name, writes a
  `LOGIN_SUCCESS` audit entry, and returns an `AuthResult`.
- Returns a generic *"Invalid username or password."* message on any failure
  (user not found, inactive, or wrong password) to avoid leaking which check
  failed.

### EmployeeService (`Employees/EmployeeService.cs`)

- `CreateEmployee(...)` — adds a new active employee and audits
  `EMPLOYEE_CREATED`.
- `UpdateEmployee(...)` — updates an existing **active** employee's fields and
  audits `EMPLOYEE_UPDATE`. Rejects updates to inactive employees.
- `DeactiveteEmployee(...)` — soft-deletes (sets `IsActive = false`) and audits
  `EMPLOYEE_DEACTIVATED`.

### PayrollService (`Payroll/PayrollService.cs`)

Guards and lifecycle transitions for payroll results:

- `EnsurePayrollExists(id)` — throws if the record is missing.
- `EnsurePayrollIsEditable(id)` — throws if the payroll is `Locked`.
- `LockPayroll(...)` — sets status to `Locked`, audits `PAYROLL_LOCKED`.
- `UnlockPayroll(..., remark, ...)` — requires a remark, returns status to
  `Computed`, audits `PAYROLL_UNLOCKED`.

### AuditService (`Audit/AuditService.cs`)

- `Log(userId, employeeId, action, entityName, entityId, remarks)` — inserts an
  `AuditLog` row. Used by every other service.

---

## Security

Passwords are never stored in plaintext. `PasswordHasher` uses **PBKDF2** with:

- **Algorithm:** HMAC-SHA256
- **Salt:** 128-bit, randomly generated per password
- **Key length:** 256-bit
- **Iterations:** 100,000

Stored format: `{iterations}.{base64(salt)}.{base64(key)}`

Verification re-derives the key using the stored salt/iterations and compares
using `CryptographicOperations.FixedTimeEquals` to defend against timing
attacks.

---

## Application Flow

1. **`Program.cs`** initializes Windows Forms, loads `appsettings.json`, builds
   the `PayrollDbContext` options (SQL Server), and initializes
   `DbContextFactory`. It then launches **`FrmLogin`**.
2. **`FrmLogin`** collects credentials and calls `AuthService.Login`. On
   success it starts a `UserSession` and opens **`FrmMain`**.
3. **`FrmMain`** shows the shell. It hides the Admin menu for non-`SuperAdmin`
   users and displays the logged-in user/role in the title bar. Logout writes a
   `LOGOUT` audit entry and clears the session.
4. **`FrmEmployeeList`** binds a projected list of employees (with a computed
   full name and last-updated date) into a data grid.

`UserSession` is a static holder for the current `UserId`, `UserName`,
`RoleName`, and `EmployeeId`. `DbContextFactory` produces short-lived
`PayrollDbContext` instances from shared options.

---

## Configuration

Connection settings live in `PayrollPH.Winforms/appsettings.json` (copied to the
output directory on build):

```json
{
  "ConnectionStrings": {
    "PayrollDb": "Server=.\\SQLEXPRESS;Database=PayrollPH;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Update the `PayrollDb` connection string to point at your SQL Server instance.

---

## Getting Started

### Prerequisites

- Windows OS (the app targets `net10.0-windows` / Windows Forms)
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Microsoft SQL Server (SQL Server Express is the default target)

### Setup

```bash
# 1. Clone the repository
git clone https://github.com/CTbossing/PayrollPH.git
cd PayrollPH

# 2. Restore dependencies
dotnet restore

# 3. Configure the database connection
#    Edit PayrollPH.Winforms/appsettings.json

# 4. Build the solution
dotnet build PayrollPH.slnx

# 5. Run the WinForms application
dotnet run --project PayrollPH.Winforms
```

> **Database:** EF Core maps entities to `tbl_`-prefixed tables. Ensure the
> `PayrollPH` database exists and is reachable via the configured connection
> string. Seed at least one active `Role` and `User` (with a
> `PasswordHasher`-generated hash) to be able to log in.

---

## Roles & Access Control

- Roles are stored in `tbl_Roles` and referenced by each `User`.
- The UI currently distinguishes the **`SuperAdmin`** role — only `SuperAdmin`
  users see the Admin menu in `FrmMain`.
- All other role behavior is driven by the role name resolved at login and
  carried in `UserSession`.

---

## Audit Logging

Every significant action produces an `AuditLog` row via `AuditService`. Actions
currently recorded include:

| Action                | Raised by            |
| --------------------- | -------------------- |
| `LOGIN_SUCCESS`       | AuthService          |
| `LOGOUT`              | FrmMain              |
| `EMPLOYEE_CREATED`    | EmployeeService      |
| `EMPLOYEE_UPDATE`     | EmployeeService      |
| `EMPLOYEE_DEACTIVATED`| EmployeeService      |
| `PAYROLL_LOCKED`      | PayrollService       |
| `PAYROLL_UNLOCKED`    | PayrollService       |

Each entry captures who acted, the affected entity, and a human-readable remark,
giving a complete, timestamped history of changes.

---

_Repository: https://github.com/CTbossing/PayrollPH_
