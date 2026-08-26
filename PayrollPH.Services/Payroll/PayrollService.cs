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
        public decimal AllowanceDays { get; set; }
        public decimal Allowance { get; set; }
        // Default true preserves the historical behavior (allowance taxed)
        public bool AllowanceTaxable { get; set; } = true;
        public decimal OtherEarning { get; set; }
        public bool OtherEarningTaxable { get; set; }

        // Premium Pay
        public decimal HolidayHours { get; set; }
        public decimal SpecialHolidayHours { get; set; }
        public decimal NightDifferentialHours { get; set; }

        // Overtime
        public decimal RegularOTHours { get; set; }
        public decimal RestdayOTHours { get; set; }
        public decimal HolidayOTHours { get; set; }
        public decimal HolidayRestdayOTHours { get; set; }
        public decimal SpecialHolidayOTHours { get; set; }

        // Gov Deductions (overrideable — auto-filled from salary)
        public decimal SSS { get; set; }
        public decimal PhilHealth { get; set; }
        public decimal PagIBIG { get; set; }
        public decimal SSSRefund { get; set; }
        public decimal WithholdingTax { get; set; }
        public bool ApplyWithholdingTax { get; set; } = true; // false = skip withholding tax entirely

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
        public PayrollResult Compute(Employee employee, int year, int month, PayrollInputs inp,
            System.Collections.Generic.IReadOnlyList<PayrollPH.Data.Entities.WithholdingTaxBracket> taxBrackets = null)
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
            if (employee.LongevityPay > 0)
            {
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
            }

            decimal holidayPay = Math.Round(inp.HolidayHours * ratePerHour, 2);
            decimal specialHolidayPay = Math.Round(inp.SpecialHolidayHours * ratePerHour * 0.30m, 2);
            decimal nightDifferentialPay = Math.Round(inp.NightDifferentialHours * ratePerHour * 0.10m, 2);

            // ── Overtime Pay ───────────────────────────────────────────────
            // Regular workday OT: +25% premium (Art. 87)
            decimal regularOTPay = Math.Round(inp.RegularOTHours * ratePerHour * 1.25m, 2);
            // Rest day OT: 130% × 1.30 = 169% total (Art. 93)
            decimal restdayOTPay = Math.Round(inp.RestdayOTHours * ratePerHour * 1.69m, 2);
            // Regular holiday OT: 200% × 1.30 = 260% (Art. 94)
            decimal holidayOTPay = Math.Round(inp.HolidayOTHours * ratePerHour * 2.60m, 2);
            // Regular holiday on rest day OT: 260% × 1.30 = 338%
            decimal holidayRestdayOTPay = Math.Round(inp.HolidayRestdayOTHours * ratePerHour * 3.38m, 2);
            // Special holiday OT: 130% × 1.30 = 169% (RA 9492)
            decimal specialHolidayOTPay = Math.Round(inp.SpecialHolidayOTHours * ratePerHour * 1.69m, 2);

            // ── Gross Pay ──────────────────────────────────────────────────
            decimal allowanceTotal = Math.Round(employee.Allowance * inp.AllowanceDays, 2);
            decimal grossPay = basicPay + allowanceTotal + inp.OtherEarning + longevityPay
                             + holidayPay + specialHolidayPay + nightDifferentialPay
                             + regularOTPay + restdayOTPay + holidayOTPay
                             + holidayRestdayOTPay + specialHolidayOTPay
                             + inp.EarnAdjustment;

            // ── Total Deductions ───────────────────────────────────────────
            // Withholding Tax — TRAIN Law 2023
            // Taxable = gross earnings minus mandatory contributions (non-taxable)
            // Allowance and OtherEarning are taxed only if their checkbox is ticked
            decimal taxableIncome = Math.Max(0m,
                basicPay + longevityPay
                + holidayPay + specialHolidayPay + nightDifferentialPay
                + regularOTPay + restdayOTPay + holidayOTPay
                + holidayRestdayOTPay + specialHolidayOTPay
                + inp.EarnAdjustment
                + (inp.AllowanceTaxable ? allowanceTotal : 0m)
                + (inp.OtherEarningTaxable ? inp.OtherEarning : 0m)
                - inp.SSS - inp.PhilHealth - inp.PagIBIG);
            decimal withholdingTax = inp.ApplyWithholdingTax
                ? ComputeWithholdingTax(taxableIncome, employee.PayrollType, taxBrackets)
                : 0m;

            decimal totalDeductions =
                inp.SSS + inp.PhilHealth + inp.PagIBIG
                + withholdingTax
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
                AllowanceDays = inp.AllowanceDays,
                Allowance = allowanceTotal,
                OtherEarning = inp.OtherEarning,
                OtherEarningTaxable = inp.OtherEarningTaxable,

                LongevityPay = longevityPay,
                HolidayHours = inp.HolidayHours,
                HolidayPay = holidayPay,
                SpecialHolidayHours = inp.SpecialHolidayHours,
                SpecialHolidayPay = specialHolidayPay,
                NightDifferentialHours = inp.NightDifferentialHours,
                NightDifferentialPay = nightDifferentialPay,

                RegularOTHours = inp.RegularOTHours,
                RegularOTPay = regularOTPay,
                RestdayOTHours = inp.RestdayOTHours,
                RestdayOTPay = restdayOTPay,
                HolidayOTHours = inp.HolidayOTHours,
                HolidayOTPay = holidayOTPay,
                HolidayRestdayOTHours = inp.HolidayRestdayOTHours,
                HolidayRestdayOTPay = holidayRestdayOTPay,
                SpecialHolidayOTHours = inp.SpecialHolidayOTHours,
                SpecialHolidayOTPay = specialHolidayOTPay,

                SSS = inp.SSS,
                PhilHealth = inp.PhilHealth,
                PagIBIG = inp.PagIBIG,
                SSSRefund = inp.SSSRefund,
                WithholdingTax = withholdingTax,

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
                existing.AllowanceDays = result.AllowanceDays;
                existing.Allowance = result.Allowance;
                existing.OtherEarning = result.OtherEarning;
                existing.OtherEarningTaxable = result.OtherEarningTaxable;

                existing.LongevityPay = result.LongevityPay;
                existing.HolidayHours = result.HolidayHours;
                existing.HolidayPay = result.HolidayPay;
                existing.SpecialHolidayHours = result.SpecialHolidayHours;
                existing.SpecialHolidayPay = result.SpecialHolidayPay;
                existing.NightDifferentialHours = result.NightDifferentialHours;
                existing.NightDifferentialPay = result.NightDifferentialPay;

                existing.RegularOTHours = result.RegularOTHours;
                existing.RegularOTPay = result.RegularOTPay;
                existing.RestdayOTHours = result.RestdayOTHours;
                existing.RestdayOTPay = result.RestdayOTPay;
                existing.HolidayOTHours = result.HolidayOTHours;
                existing.HolidayOTPay = result.HolidayOTPay;
                existing.HolidayRestdayOTHours = result.HolidayRestdayOTHours;
                existing.HolidayRestdayOTPay = result.HolidayRestdayOTPay;
                existing.SpecialHolidayOTHours = result.SpecialHolidayOTHours;
                existing.SpecialHolidayOTPay = result.SpecialHolidayOTPay;

                existing.SSS = result.SSS;
                existing.PhilHealth = result.PhilHealth;
                existing.PagIBIG = result.PagIBIG;
                existing.SSSRefund = result.SSSRefund;
                existing.WithholdingTax = result.WithholdingTax;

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

        /// <summary>SSS Employee Share — flat rate: salary × employeeRate (default 5%).</summary>
        public static decimal ComputeSSS(decimal monthlySalary, decimal employeeRate = 0.05m)
        {
            // Flat rate: SSS = Monthly Salary × Employee Rate (%)
            if (monthlySalary <= 0m) return 0m;
            return Math.Round(monthlySalary * employeeRate, 2);
        }


        /// <summary>PhilHealth Employee Share — 2.5% (half of 5% total, 2025)
        /// Floor: ₱10,000 salary → min ₱500 | Ceiling: ₱100,000 salary → max ₱5,000</summary>
        public static decimal ComputePhilHealth(decimal monthlySalary, decimal employeeRate = 0.025m)
        {
            decimal clamped = Math.Max(10_000m, Math.Min(100_000m, monthlySalary));
            return Math.Round(clamped * employeeRate, 2);
        }

        /// <summary>Pag-IBIG Employee Share — 2% of salary, max ₱100
        /// (employee share only: ₱5,000 max fund salary × 2%).</summary>
        public static decimal ComputePagIBIG(decimal monthlySalary, decimal employeeRate = 0.02m, decimal maxAmount = 100m)
            => Math.Round(Math.Min(monthlySalary * employeeRate, maxAmount), 2);

        /// <summary>BIR Withholding Tax — uses DB brackets (TRAIN Law).
        /// Pass brackets from ContributionService; falls back to hardcoded if null/empty.
        /// Taxable income must already have mandatory contributions deducted.</summary>
        public static decimal ComputeWithholdingTax(
            decimal periodTaxableIncome,
            PayrollPH.Common.Enums.PayrollType payrollType,
            System.Collections.Generic.IReadOnlyList<PayrollPH.Data.Entities.WithholdingTaxBracket> brackets = null)
        {
            if (periodTaxableIncome <= 0m) return 0m;

            int periods = payrollType == PayrollPH.Common.Enums.PayrollType.SemiMonthly ? 24 : 12;
            decimal annual = periodTaxableIncome * periods;
            decimal annualTax = 0m;

            if (brackets != null && brackets.Count > 0)
            {
                // Use DB brackets — find the highest bracket whose MinIncome < annual
                PayrollPH.Data.Entities.WithholdingTaxBracket match = null;
                foreach (var b in brackets)
                    if (annual > b.MinIncome) match = b;
                if (match != null)
                    annualTax = match.BaseTax + (annual - match.MinIncome) * match.Rate;
            }
            else
            {
                // Fallback — hardcoded TRAIN Law 2023 brackets
                if (annual <= 250_000m) annualTax = 0m;
                else if (annual <= 400_000m) annualTax = (annual - 250_000m) * 0.15m;
                else if (annual <= 800_000m) annualTax = 22_500m + (annual - 400_000m) * 0.20m;
                else if (annual <= 2_000_000m) annualTax = 102_500m + (annual - 800_000m) * 0.25m;
                else if (annual <= 8_000_000m) annualTax = 402_500m + (annual - 2_000_000m) * 0.30m;
                else annualTax = 2_202_500m + (annual - 8_000_000m) * 0.35m;
            }

            return Math.Round(annualTax / periods, 2);
        }
    }
}