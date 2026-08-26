using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Audit;
using PayrollPH.Services.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PayrollPH.Services.Contributions
{
    public class ContributionService
    {
        private readonly PayrollDbContext _db;
        private readonly AuditService _audit;

        public ContributionService(PayrollDbContext db)
        {
            _db = db;
            _audit = new AuditService(db);
        }

        // ── SSS ────────────────────────────────────────────────────────────

        public decimal ComputeSSS(decimal monthlySalary)
        {
            var brackets = _db.SSSBrackets
                .Where(b => b.EffectiveYear == DateTime.Now.Year)
                .OrderBy(b => b.MinSalary)
                .ToList();

            // Fall back to hardcoded if no DB records
            if (!brackets.Any())
                return PayrollService.ComputeSSS(monthlySalary);

            var bracket = brackets.LastOrDefault(b => monthlySalary >= b.MinSalary)
                       ?? brackets.First();

            return Math.Round(bracket.MSC * bracket.EmployeeRate, 2);
        }

        public List<SSSBracket> GetSSSBrackets(int year)
            => _db.SSSBrackets
                .Where(b => b.EffectiveYear == year)
                .OrderBy(b => b.MinSalary)
                .ToList();

        public void SaveSSSBrackets(List<SSSBracket> brackets, int year, int userId)
        {
            var existing = _db.SSSBrackets
                .Where(b => b.EffectiveYear == year)
                .ToList();
            _db.SSSBrackets.RemoveRange(existing);

            foreach (var b in brackets)
            {
                b.EffectiveYear = year;
                b.UpdatedAt = DateTime.Now;
            }

            _db.SSSBrackets.AddRange(brackets);
            _db.SaveChanges();

            _audit.Log("SSS_BRACKETS_UPDATED", "ContributionSettings", null, userId,
                $"SSS brackets updated for year {year}");
        }

        // ── PhilHealth ─────────────────────────────────────────────────────

        public decimal ComputePhilHealth(decimal monthlySalary)
        {
            var setting = GetSetting("PhilHealth");
            if (setting == null)
                return PayrollService.ComputePhilHealth(monthlySalary);

            decimal contribution = monthlySalary * setting.Rate;
            if (contribution < setting.MinAmount) contribution = setting.MinAmount;
            if (contribution > setting.MaxAmount) contribution = setting.MaxAmount;
            return Math.Round(contribution, 2);
        }

        // ── Pag-IBIG ───────────────────────────────────────────────────────

        public decimal ComputePagIBIG(decimal monthlySalary)
        {
            var setting = GetSetting("PagIBIG");
            if (setting == null)
                return PayrollService.ComputePagIBIG(monthlySalary);

            decimal contribution = monthlySalary * setting.Rate;
            return Math.Round(Math.Min(contribution, setting.MaxAmount), 2);
        }

        // ── Settings helpers ───────────────────────────────────────────────

        public ContributionSetting GetSetting(string type)
            => _db.ContributionSettings
                .Where(s => s.ContributionType == type)
                .OrderByDescending(s => s.EffectiveYear)
                .FirstOrDefault();

        public void SaveSetting(ContributionSetting setting, int userId)
        {
            var existing = _db.ContributionSettings
                .FirstOrDefault(s =>
                    s.ContributionType == setting.ContributionType &&
                    s.EffectiveYear == setting.EffectiveYear);

            if (existing != null)
            {
                existing.Rate = setting.Rate;
                existing.MinAmount = setting.MinAmount;
                existing.MaxAmount = setting.MaxAmount;
                existing.UpdatedAt = DateTime.Now;
                existing.UpdatedByUserId = userId;
            }
            else
            {
                setting.UpdatedAt = DateTime.Now;
                setting.UpdatedByUserId = userId;
                _db.ContributionSettings.Add(setting);
            }

            _db.SaveChanges();

            _audit.Log(
                $"{setting.ContributionType.ToUpper()}_RATE_UPDATED",
                "ContributionSettings",
                null, userId,
                $"{setting.ContributionType} rate updated: {setting.Rate:P2}, " +
                $"Min: {setting.MinAmount:N2}, Max: {setting.MaxAmount:N2}"
            );
        }
    }
}