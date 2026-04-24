using Microsoft.EntityFrameworkCore;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Audit;
using System;
using System.Linq;

namespace PayrollPH.Services.Payroll
{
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

        /// <summary>
        /// Computes payroll values from inputs. Does NOT save to DB.
        /// Returns a populated PayrollResult ready for review or saving.
        /// </summary>
        public PayrollResult Compute(
            Employee employee,
            int year, int month,
            decimal daysPresent,
            decimal otHours,
            decimal vlUsed, decimal slUsed, decimal elUsed,
            decimal otherDeductions,
            string remarks)
        {
            decimal ratePerDay = employee.RatePerDay;
            decimal ratePerHour = ratePerDay / 8m;

            // Earnings
            decimal basicPay = ratePerDay * daysPresent;
            decimal otPay = ratePerHour * 1.25m * otHours;         // regular day OT = 125%
            decimal leavePay = ratePerDay * (vlUsed + slUsed + elUsed);
            decimal grossPay = basicPay + otPay + leavePay;

            // Mandatory contributions (PH 2024 rates)
            decimal sss = ComputeSSS(employee.MonthlyBasicSalary);
            decimal philHealth = ComputePhilHealth(employee.MonthlyBasicSalary);
            decimal pagIBIG = ComputePagIBIG(employee.MonthlyBasicSalary);

            // Taxable income = Gross Pay - non-taxable contributions
            decimal taxableIncome = grossPay - sss - philHealth - pagIBIG;
            decimal withholdingTax = ComputeWithholdingTax(taxableIncome);

            decimal totalDeductions = sss + philHealth + pagIBIG + withholdingTax + otherDeductions;
            decimal netPay = grossPay - totalDeductions;

            return new PayrollResult
            {
                EmployeeId = employee.EmployeeId,
                Year = year,
                Month = month,
                DaysPresent = daysPresent,
                OTHours = otHours,
                VLUsed = vlUsed,
                SLUsed = slUsed,
                ELUsed = elUsed,
                BasicPay = basicPay,
                OTPay = otPay,
                LeavePay = leavePay,
                GrossPay = grossPay,
                SSS = sss,
                PhilHealth = philHealth,
                PagIBIG = pagIBIG,
                WithholdingTax = withholdingTax,
                OtherDeductions = otherDeductions,
                TotalDeductions = totalDeductions,
                NetPay = netPay,
                Status = PayrollStatus.Computed,
                Remarks = remarks,
            };
        }

        /// <summary>Saves a computed PayrollResult. Overwrites existing record for same employee/year/month.</summary>
        public PayrollResult Save(PayrollResult result, int userId, int? employeeId)
        {
            // Check for existing record
            var existing = _db.PayrollResults
                .FirstOrDefault(p =>
                    p.EmployeeId == result.EmployeeId &&
                    p.Year == result.Year &&
                    p.Month == result.Month);

            if (existing != null)
            {
                if (existing.Status == PayrollStatus.Locked)
                    throw new InvalidOperationException("Payroll is locked and cannot be modified.");

                // Update existing
                existing.DaysPresent = result.DaysPresent;
                existing.OTHours = result.OTHours;
                existing.VLUsed = result.VLUsed;
                existing.SLUsed = result.SLUsed;
                existing.ELUsed = result.ELUsed;
                existing.BasicPay = result.BasicPay;
                existing.OTPay = result.OTPay;
                existing.LeavePay = result.LeavePay;
                existing.GrossPay = result.GrossPay;
                existing.SSS = result.SSS;
                existing.PhilHealth = result.PhilHealth;
                existing.PagIBIG = result.PagIBIG;
                existing.WithholdingTax = result.WithholdingTax;
                existing.OtherDeductions = result.OtherDeductions;
                existing.TotalDeductions = result.TotalDeductions;
                existing.NetPay = result.NetPay;
                existing.Status = result.Status;
                existing.Remarks = result.Remarks;
                existing.UpdatedAt = DateTime.Now;
                _db.SaveChanges();

                _audit.LogPayroll("PAYROLL_UPDATED", "Payroll", employeeId, userId,
                    existing.PayrollResultId, $"Payroll updated for {result.Year}-{result.Month:D2}");

                return existing;
            }
            else
            {
                result.CreatedAt = DateTime.Now;
                _db.PayrollResults.Add(result);
                _db.SaveChanges();

                _audit.LogPayroll("PAYROLL_SAVED", "Payroll", employeeId, userId,
                    result.PayrollResultId, $"Payroll saved for {result.Year}-{result.Month:D2}");

                return result;
            }
        }

        public PayrollResult GetExisting(int employeeId, int year, int month)
            => _db.PayrollResults
                .AsNoTracking()
                .FirstOrDefault(p =>
                    p.EmployeeId == employeeId &&
                    p.Year == year &&
                    p.Month == month);

        // ── Lock / Unlock ──────────────────────────────────────────────────

        public void LockPayroll(int payrollResultId, int userId, int? employeeId)
        {
            var payroll = _db.PayrollResults.Find(payrollResultId);
            if (payroll == null)
                throw new InvalidOperationException("Payroll record not found.");
            if (payroll.Status == PayrollStatus.Locked)
                throw new InvalidOperationException("Payroll is already locked.");

            payroll.Status = PayrollStatus.Locked;
            payroll.UpdatedAt = DateTime.Now;
            _db.SaveChanges();

            _audit.LogPayroll("PAYROLL_LOCKED", "Payroll", employeeId, userId,
                payrollResultId, "Payroll locked");
        }

        public void UnlockPayroll(int payrollResultId, string remark, int userId, int? employeeId)
        {
            if (string.IsNullOrWhiteSpace(remark))
                throw new InvalidOperationException("Remark is required to unlock payroll.");

            var payroll = _db.PayrollResults.Find(payrollResultId);
            if (payroll == null)
                throw new InvalidOperationException("Payroll record not found.");
            if (payroll.Status != PayrollStatus.Locked)
                throw new InvalidOperationException("Only locked payroll can be unlocked.");

            payroll.Status = PayrollStatus.Computed;
            payroll.Remarks = remark;
            payroll.UpdatedAt = DateTime.Now;
            _db.SaveChanges();

            _audit.LogPayroll("PAYROLL_UNLOCKED", "Payroll", employeeId, userId,
                payrollResultId, "Payroll unlocked");
        }

        // ── PH Contribution Calculators ────────────────────────────────────

        /// <summary>SSS Employee Share — 2024 rates (4.5% of MSC, min ₱180, max ₱900)</summary>
        public static decimal ComputeSSS(decimal monthlySalary)
        {
            // SSS Monthly Salary Credit (MSC) brackets — simplified 2024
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

            return Math.Round(msc * 0.045m, 2); // 4.5% employee share
        }

        /// <summary>PhilHealth Employee Share — 2024: 2.5% of basic, min ₱250, max ₱2,500</summary>
        public static decimal ComputePhilHealth(decimal monthlySalary)
        {
            decimal contribution = monthlySalary * 0.025m;
            if (contribution < 250m) contribution = 250m;
            if (contribution > 2500m) contribution = 2500m;
            return Math.Round(contribution, 2);
        }

        /// <summary>Pag-IBIG Employee Share — 2%  of salary, max ₱200</summary>
        public static decimal ComputePagIBIG(decimal monthlySalary)
        {
            decimal contribution = monthlySalary * 0.02m;
            return Math.Round(Math.Min(contribution, 200m), 2);
        }

        /// <summary>BIR Withholding Tax — TRAIN Law 2023 monthly table</summary>
        public static decimal ComputeWithholdingTax(decimal monthlyTaxableIncome)
        {
            if (monthlyTaxableIncome <= 0) return 0;
            if (monthlyTaxableIncome <= 20_833) return 0;
            if (monthlyTaxableIncome <= 33_332) return Math.Round((monthlyTaxableIncome - 20_833) * 0.20m, 2);
            if (monthlyTaxableIncome <= 66_666) return Math.Round(2_500 + (monthlyTaxableIncome - 33_333) * 0.25m, 2);
            if (monthlyTaxableIncome <= 166_666) return Math.Round(10_833.33m + (monthlyTaxableIncome - 66_667) * 0.30m, 2);
            if (monthlyTaxableIncome <= 666_666) return Math.Round(40_833.33m + (monthlyTaxableIncome - 166_667) * 0.32m, 2);
            return Math.Round(200_833.33m + (monthlyTaxableIncome - 666_667) * 0.35m, 2);
        }
    }
}