using System;
using PayrollPH.Common.Enums;

namespace PayrollPH.Data.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeNumber { get; set; }
        public string FullName { get; set; }

        public string Department { get; set; }
        public string Position { get; set; }

        public EmployeeType EmployeeType { get; set; }
        public bool EmploymentStatus { get; set; }

        public decimal MonthlyBasicSalary { get; set; }
        public decimal RatePerDay { get; set; }

        public string TaxStatus { get; set; }

        public decimal VLCredit { get; set; }
        public decimal SLCredit { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
