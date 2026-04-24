using System;

namespace PayrollPH.Data.Entities
{
    public class PayrollResult
    {
        public int PayrollResultId { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }

        // ── Attendance Inputs ──────────────────────────────────────────────
        public decimal DaysPresent { get; set; }
        public decimal OTHours { get; set; }
        public decimal VLUsed { get; set; }
        public decimal SLUsed { get; set; }
        public decimal ELUsed { get; set; }

        // ── Earnings ───────────────────────────────────────────────────────
        public decimal BasicPay { get; set; }
        public decimal OTPay { get; set; }
        public decimal LeavePay { get; set; }
        public decimal GrossPay { get; set; }

        // ── Mandatory Deductions ───────────────────────────────────────────
        public decimal SSS { get; set; }
        public decimal PhilHealth { get; set; }
        public decimal PagIBIG { get; set; }
        public decimal WithholdingTax { get; set; }
        public decimal OtherDeductions { get; set; }
        public decimal TotalDeductions { get; set; }

        // ── Summary ────────────────────────────────────────────────────────
        public decimal NetPay { get; set; }
        public string Status { get; set; }
        public string? Remarks { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}