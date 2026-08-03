using System;

namespace PayrollPH.Data.Entities
{
    public class PayrollResult
    {
        public int PayrollResultId { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }

        // ── Period ────────────────────────────────────────────────────────
        public int Year { get; set; }
        public int Month { get; set; }
        public int Period { get; set; }  // 1 = 1st half, 2 = 2nd half
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        // ── Basic Pay ─────────────────────────────────────────────────────
        public decimal DaysPresent { get; set; }
        public decimal RatePerDay { get; set; }
        public decimal BasicPay { get; set; }   // RatePerDay * DaysPresent
        public decimal AllowanceDays { get; set; }
        public decimal Allowance { get; set; }
        public decimal OtherEarning { get; set; }
        public bool OtherEarningTaxable { get; set; }

        // ── Premium Pay ───────────────────────────────────────────────────
        public decimal LongevityPay { get; set; }
        public decimal HolidayHours { get; set; }
        public decimal HolidayPay { get; set; }
        public decimal SpecialHolidayHours { get; set; }
        public decimal SpecialHolidayPay   { get; set; }
        public decimal NightDifferentialHours { get; set; }
        public decimal NightDifferentialPay { get; set; }

        // ── Overtime Pay ──────────────────────────────────────────────────
        public decimal RegularOTHours { get; set; }
        public decimal RegularOTPay { get; set; }
        public decimal RestdayOTHours { get; set; }
        public decimal RestdayOTPay { get; set; }
        public decimal HolidayOTHours { get; set; }
        public decimal HolidayOTPay { get; set; }
        public decimal HolidayRestdayOTHours { get; set; }
        public decimal HolidayRestdayOTPay { get; set; }
        public decimal SpecialHolidayOTHours { get; set; }
        public decimal SpecialHolidayOTPay { get; set; }

        // ── Government Deductions ─────────────────────────────────────────
        public decimal SSS { get; set; }
        public decimal PhilHealth { get; set; }
        public decimal PagIBIG { get; set; }
        public decimal SSSRefund { get; set; }  // reduces deductions
        public decimal WithholdingTax { get; set; }  // auto-computed BIR TRAIN Law

        // ── Loans & Other Deductions ──────────────────────────────────────
        public decimal SSSLoan { get; set; }
        public decimal CashAdvance { get; set; }
        public decimal SSSAdjustment { get; set; }
        public decimal MealLodging { get; set; }

        // ── Adjustments ───────────────────────────────────────────────────
        public decimal EarnAdjustment { get; set; }
        public decimal DeductionAdjustment { get; set; }

        // ── Summary ───────────────────────────────────────────────────────
        public decimal GrossPay { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetPay { get; set; }

        public string Status { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}