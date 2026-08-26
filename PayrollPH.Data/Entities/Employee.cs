using System;
using PayrollPH.Common.Enums;

namespace PayrollPH.Data.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }

        public string FullName =>
            string.IsNullOrWhiteSpace(MiddleName)
                ? $"{FirstName} {Surname}"
                : $"{FirstName} {MiddleName} {Surname}";

        // "Surname, FirstName MiddleName" — used in payroll exports / reports
        public string FullNameLastFirst =>
            string.IsNullOrWhiteSpace(MiddleName)
                ? $"{Surname}, {FirstName}"
                : $"{Surname}, {FirstName} {MiddleName}";

        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string Surname { get; set; }
        public DateTime? BirthDate { get; set; }
        public DateTime HireDate { get; set; }

        public string? CompanyName { get; set; }
        public string Department { get; set; }
        public string Position { get; set; }

        public EmployeeType EmployeeType { get; set; }
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
        public PayrollType PayrollType { get; set; } = PayrollType.SemiMonthly;

        // Computed — not mapped to DB
        public bool IsActive => Status == EmployeeStatus.Active;

        public decimal MonthlyBasicSalary { get; set; }
        public decimal RatePerDay { get; set; }
        public decimal Allowance { get; set; }
        public decimal LongevityPay { get; set; }

        public string TaxStatus { get; set; }
        public string? Branch { get; set; }
        public bool HasSSS { get; set; } = true;
        public bool HasPhilHealth { get; set; } = true;
        public bool HasPagIBIG { get; set; } = true;
        // Per-employee fixed contribution override. If > 0 (and benefit enabled),
        // this fixed value is used instead of computing rate × salary.
        public decimal PhilHealthDefault { get; set; } = 0m;
        public decimal PagIBIGDefault { get; set; } = 0m;

        public string? SSSNumber { get; set; }
        public string? PhilHealthNumber { get; set; }
        public string? PagIBIGNumber { get; set; }
        public string? BankAccount { get; set; }
        public string? TIN { get; set; }

        public decimal VLCredit { get; set; }
        public decimal SLCredit { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public User User { get; set; }
    }
}