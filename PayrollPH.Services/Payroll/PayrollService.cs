using Microsoft.EntityFrameworkCore;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Audit;
using System;
using System.Linq;

namespace PayrollPH.Services.Payroll
{
    /// <summary>All inputs for a single payroll computation.</summary>
    public class PayrollInputs
    {
        // Period
        public int Period { get; set; } = 1;
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }

        // Basic Pay
        public decimal DaysPresent { get; set; }
        public decimal Allowance { get; set; }

        // Premium Pay
        public decimal HolidayHours { get; set; }
        public decimal NightDifferentialHours { get; set; }

        // Overtime
        public decimal RegularOTHours { get; set; }
        public decimal RestdayOTHours { get; set; }
        public decimal HolidayOTHours { get; set; }

        // Gov Deductions (overrideable — auto-filled from salary)
        public decimal SSS { get; set; }
        public decimal PhilHealth { get; set; }
        public decimal PagIBIG { get; set; }
        public decimal SSSRefund { get; set; }

        // Loans & Other
        public decimal SSSLoan { get; set; }
        public decimal CashAdvance { get; set; }
        public decimal SSSAdjustment { get; set; }
        public decimal MealLodging { get; set; }

        // Adjustments
        public decimal EarnAdjustment { get; set; }
        public decimal DeductionAdjustment { get; set; }

        public string Remarks { get; set; }
    }

    public class PayrollService
    {
        private readonly PayrollDbContext _db;
        private readonly AuditService _audit;

        public PayrollService(PayrollDbContext db)
        {
            _db = db;
            _audit = new AuditService(db);
        }

        // ── Computation ────────────────────────────────────────────────────

        /// <summary>Computes payroll from inputs. Does NOT save to DB.</summary>
        public PayrollResult Compute(Employee employee, int year, int month, PayrollInputs inp)
        {
            decimal ratePerDay = employee.RatePerDay;
            decimal ratePerHour = ratePerDay / 8m;

            // ── Basic Pay ──────────────────────────────────────────────────
            decimal basicPay = Math.Round(ratePerDay * inp.DaysPresent, 2);

            // ── Premium Pay ────────────────────────────────────────────────
            // ── Longevity Pay — auto-calculated
            // Paid on last period of month: Period 2 (Semi-Monthly) or Period 1 (Monthly)
            // Must be Active. Scale: ₱150 at 2yrs, +₱50 every additional 2 years.
            // Formula: ₱100 + (floor(years / 2) × ₱50)
            decimal longevityPay = 0m;
            bool isLastPeriod = employee.PayrollType == PayrollPH.Common.Enums.PayrollType.Monthly
                             || (employee.PayrollType == PayrollPH.Common.Enums.PayrollType.SemiMonthly
                                 && inp.Period == 2);
            if (isLastPeriod
                && employee.Status == PayrollPH.Common.Enums.EmployeeStatus.Active
                && employee.HireDate != default)
            {
                double yearsEmployed = (inp.PeriodEnd - employee.HireDate).TotalDays / 365.25;
                int tiers = (int)(yearsEmployed / 2);
                if (tiers >= 1)
                    longevityPay = 100m + tiers * 50m;
            }

            decimal holidayPay = Math.Round(inp.HolidayHours * ratePerHour, 2);
            decimal nightDifferentialPay = Math.Round(inp.NightDifferentialHours * ratePerHour * 0.10m, 2);

            // ── Overtime Pay ───────────────────────────────────────────────
            decimal regularOTPay = Math.Round(inp.RegularOTHours * ratePerHour * 1.25m, 2);
            decimal restdayOTPay = Math.Round(inp.RestdayOTHours * ratePerHour * 1.30m, 2);
            decimal holidayOTPay = Math.Round(inp.HolidayOTHours * ratePerHour * 2.60m, 2);

            // ── Gross Pay ──────────────────────────────────────────────────
            decimal grossPay = basicPay + inp.Allowance + longevityPay
                             + holidayPay + nightDifferentialPay
                             + regularOTPay + restdayOTPay + holidayOTPay
                             + inp.EarnAdjustment;

            // ── Total Deductions ───────────────────────────────────────────
            decimal totalDeductions =
                inp.SSS + inp.PhilHealth + inp.PagIBIG
                - inp.SSSRefund
                + inp.SSSLoan + inp.CashAdvance + inp.SSSAdjustment + inp.MealLodging
                + inp.DeductionAdjustment;

            decimal netPay = grossPay - totalDeductions;

            return new PayrollResult
            {
                EmployeeId = employee.EmployeeId,
                Year = year,
                Month = month,
                Period = inp.Period,
                PeriodStart = inp.PeriodStart,
                PeriodEnd = inp.PeriodEnd,

                DaysPresent = inp.DaysPresent,
                RatePerDay = ratePerDay,
                BasicPay = basicPay,
                Allowance = inp.Allowance,

                LongevityPay = longevityPay,
                HolidayHours = inp.HolidayHours,
                HolidayPay = holidayPay,
                NightDifferentialHours = inp.NightDifferentialHours,
                NightDifferentialPay = nightDifferentialPay,

                RegularOTHours = inp.RegularOTHours,
                RegularOTPay = regularOTPay,
                RestdayOTHours = inp.RestdayOTHours,
                RestdayOTPay = restdayOTPay,
                HolidayOTHours = inp.HolidayOTHours,
                HolidayOTPay = holidayOTPay,

                SSS = inp.SSS,
                PhilHealth = inp.PhilHealth,
                PagIBIG = inp.PagIBIG,
                SSSRefund = inp.SSSRefund,

                SSSLoan = inp.SSSLoan,
                CashAdvance = inp.CashAdvance,
                SSSAdjustment = inp.SSSAdjustment,
                MealLodging = inp.MealLodging,

                EarnAdjustment = inp.EarnAdjustment,
                DeductionAdjustment = inp.DeductionAdjustment,

                GrossPay = grossPay,
                TotalDeductions = totalDeductions,
                NetPay = netPay,

                Status = PayrollStatus.Computed,
                Remarks = inp.Remarks,
            };
        }

        /// <summary>Saves a computed PayrollResult. Overwrites existing for same employee/year/month/period.</summary>
        public PayrollResult Save(PayrollResult result, int userId, int? employeeId)
        {
            var existing = _db.PayrollResults.FirstOrDefault(p =>
                p.EmployeeId == result.EmployeeId &&
                p.Year == result.Year &&
                p.Month == result.Month &&
                p.Period == result.Period);

            if (existing != null)
            {
                if (existing.Status == PayrollStatus.Locked)
                    throw new InvalidOperationException("Payroll is locked and cannot be modified.");

                existing.PeriodStart = result.PeriodStart;
                existing.PeriodEnd = result.PeriodEnd;
                existing.DaysPresent = result.DaysPresent;
                existing.RatePerDay = result.RatePerDay;
                existing.BasicPay = result.BasicPay;
                existing.Allowance = result.Allowance;

                existing.LongevityPay = result.LongevityPay;
                existing.HolidayHours = result.HolidayHours;
                existing.HolidayPay = result.HolidayPay;
                existing.NightDifferentialHours = result.NightDifferentialHours;
                existing.NightDifferentialPay = result.NightDifferentialPay;

                existing.RegularOTHours = result.RegularOTHours;
                existing.RegularOTPay = result.RegularOTPay;
                existing.RestdayOTHours = result.RestdayOTHours;
                existing.RestdayOTPay = result.RestdayOTPay;
                existing.HolidayOTHours = result.HolidayOTHours;
                existing.HolidayOTPay = result.HolidayOTPay;

                existing.SSS = result.SSS;
                existing.PhilHealth = result.PhilHealth;
                existing.PagIBIG = result.PagIBIG;
                existing.SSSRefund = result.SSSRefund;

                existing.SSSLoan = result.SSSLoan;
                existing.CashAdvance = result.CashAdvance;
                existing.SSSAdjustment = result.SSSAdjustment;
                existing.MealLodging = result.MealLodging;

                existing.EarnAdjustment = result.EarnAdjustment;
                existing.DeductionAdjustment = result.DeductionAdjustment;

                existing.GrossPay = result.GrossPay;
                existing.TotalDeductions = result.TotalDeductions;
                existing.NetPay = result.NetPay;
                existing.Status = result.Status;
                existing.Remarks = result.Remarks;
                existing.UpdatedAt = DateTime.Now;

                _db.SaveChanges();
                _audit.LogPayroll("PAYROLL_UPDATED", "Payroll", employeeId, userId,
                    existing.PayrollResultId,
                    $"Payroll updated for {result.Year}-{result.Month:D2} Period {result.Period}");

                return existing;
            }
            else
            {
                result.CreatedAt = DateTime.Now;
                _db.PayrollResults.Add(result);
                _db.SaveChanges();
                _audit.LogPayroll("PAYROLL_SAVED", "Payroll", employeeId, userId,
                    result.PayrollResultId,
                    $"Payroll saved for {result.Year}-{result.Month:D2} Period {result.Period}");

                return result;
            }
        }

        public PayrollResult GetExisting(int employeeId, int year, int month, int period)
            => _db.PayrollResults.AsNoTracking()
                .FirstOrDefault(p =>
                    p.EmployeeId == employeeId &&
                    p.Year == year &&
                    p.Month == month &&
                    p.Period == period);

        // ── Lock / Unlock ──────────────────────────────────────────────────

        public void LockPayroll(int payrollResultId, int userId, int? employeeId)
        {
            var payroll = _db.PayrollResults.Find(payrollResultId);
            if (payroll == null) throw new InvalidOperationException("Payroll record not found.");
            if (payroll.Status == PayrollStatus.Locked) throw new InvalidOperationException("Already locked.");

            payroll.Status = PayrollStatus.Locked;
            payroll.UpdatedAt = DateTime.Now;
            _db.SaveChanges();
            _audit.LogPayroll("PAYROLL_LOCKED", "Payroll", employeeId, userId, payrollResultId, "Payroll locked");
        }

        public void UnlockPayroll(int payrollResultId, string remark, int userId, int? employeeId)
        {
            if (string.IsNullOrWhiteSpace(remark))
                throw new InvalidOperationException("Remark is required to unlock payroll.");

            var payroll = _db.PayrollResults.Find(payrollResultId);
            if (payroll == null) throw new InvalidOperationException("Payroll record not found.");
            if (payroll.Status != PayrollStatus.Locked) throw new InvalidOperationException("Only locked payroll can be unlocked.");

            payroll.Status = PayrollStatus.Computed;
            payroll.Remarks = remark;
            payroll.UpdatedAt = DateTime.Now;
            _db.SaveChanges();
            _audit.LogPayroll("PAYROLL_UNLOCKED", "Payroll", employeeId, userId, payrollResultId, "Payroll unlocked");
        }

        // ── PH Contribution Calculators ────────────────────────────────────

        /// <summary>SSS Employee Share — 4.5% of MSC (2024)</summary>
        public static decimal ComputeSSS(decimal monthlySalary)
        {
            decimal msc;
            if (monthlySalary < 4_250) msc = 4_000;
            else if (monthlySalary < 4_750) msc = 4_500;
            else if (monthlySalary < 5_250) msc = 5_000;
            else if (monthlySalary < 5_750) msc = 5_500;
            else if (monthlySalary < 6_250) msc = 6_000;
            else if (monthlySalary < 6_750) msc = 6_500;
            else if (monthlySalary < 7_250) msc = 7_000;
            else if (monthlySalary < 7_750) msc = 7_500;
            else if (monthlySalary < 8_250) msc = 8_000;
            else if (monthlySalary < 8_750) msc = 8_500;
            else if (monthlySalary < 9_250) msc = 9_000;
            else if (monthlySalary < 9_750) msc = 9_500;
            else if (monthlySalary < 10_250) msc = 10_000;
            else if (monthlySalary < 10_750) msc = 10_500;
            else if (monthlySalary < 11_250) msc = 11_000;
            else if (monthlySalary < 11_750) msc = 11_500;
            else if (monthlySalary < 12_250) msc = 12_000;
            else if (monthlySalary < 12_750) msc = 12_500;
            else if (monthlySalary < 13_250) msc = 13_000;
            else if (monthlySalary < 13_750) msc = 13_500;
            else if (monthlySalary < 14_250) msc = 14_000;
            else if (monthlySalary < 14_750) msc = 14_500;
            else if (monthlySalary < 15_250) msc = 15_000;
            else if (monthlySalary < 15_750) msc = 15_500;
            else if (monthlySalary < 16_250) msc = 16_000;
            else if (monthlySalary < 16_750) msc = 16_500;
            else if (monthlySalary < 17_250) msc = 17_000;
            else if (monthlySalary < 17_750) msc = 17_500;
            else if (monthlySalary < 18_250) msc = 18_000;
            else if (monthlySalary < 18_750) msc = 18_500;
            else if (monthlySalary < 19_250) msc = 19_000;
            else if (monthlySalary < 19_750) msc = 19_500;
            else msc = 20_000;

            return Math.Round(msc * 0.045m, 2);
        }

        /// <summary>PhilHealth Employee Share — 2.5% of basic, min ₱250, max ₱2,500 (2024)</summary>
        public static decimal ComputePhilHealth(decimal monthlySalary)
        {
            decimal contribution = monthlySalary * 0.025m;
            if (contribution < 250m) contribution = 250m;
            if (contribution > 2500m) contribution = 2500m;
            return Math.Round(contribution, 2);
        }

        /// <summary>Pag-IBIG Employee Share — 2% of salary, max ₱200</summary>
        public static decimal ComputePagIBIG(decimal monthlySalary)
            => Math.Round(Math.Min(monthlySalary * 0.02m, 200m), 2);
    }
}