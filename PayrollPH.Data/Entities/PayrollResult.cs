using System;

namespace PayrollPH.Data.Entities
{
    public class PayrollResult
    {
        public int PayrollResultId { get; set; }

        public int Year { get; set; }
        public int Month { get; set; }

        public int EmployeeId { get; set; }       // ✅ fixed typo: was EmplyoeeId
        public Employee Employee { get; set; }    // ✅ added navigation property

        public decimal GrossPay { get; set; }
        public decimal NetPay { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}