using System;
using PayrollPH.Common.Enums;

namespace PayrollPH.Data.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }

        // ✅ Computed — not stored in DB, always stays in sync with name parts
        public string FullName =>
            string.IsNullOrWhiteSpace(MiddleName)
                ? $"{FirstName} {Surname}"
                : $"{FirstName} {MiddleName} {Surname}";

        public string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public string Surname { get; set; }
        public DateTime? BirthDate { get; set; }

        public string Department { get; set; }
        public string Position { get; set; }

        public EmployeeType EmployeeType { get; set; }
        public bool EmploymentStatus { get; set; }
        public bool IsActive { get; set; }

        public decimal MonthlyBasicSalary { get; set; }
        public decimal RatePerDay { get; set; }

        public string TaxStatus { get; set; }

        // ── Government IDs ────────────────────────────────────────────────
        public string SSSNumber { get; set; }
        public string PhilHealthNumber { get; set; }
        public string PagIBIGNumber { get; set; }
        public string TIN { get; set; }

        public decimal VLCredit { get; set; }
        public decimal SLCredit { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public User User { get; set; }
    }
}