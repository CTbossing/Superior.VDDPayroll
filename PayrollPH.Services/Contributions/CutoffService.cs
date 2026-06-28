using System;
using System.Linq;
using PayrollPH.Data;
using PayrollPH.Data.Entities;

namespace PayrollPH.Services.Contributions
{
    public class CutoffService
    {
        private readonly PayrollDbContext _db;
        public CutoffService(PayrollDbContext db) => _db = db;

        /// <summary>Returns the single cutoff config row, creating a default if none exists.</summary>
        public CutoffSetting Get()
        {
            var setting = _db.CutoffSettings.OrderBy(s => s.CutoffSettingId).FirstOrDefault();
            if (setting == null)
            {
                setting = new CutoffSetting
                {
                    Period1StartDay = 1,
                    Period1EndDay = 15,
                    Period2StartDay = 16,
                    Period2EndDay = 31,
                    UpdatedAt = DateTime.Now
                };
                _db.CutoffSettings.Add(setting);
                _db.SaveChanges();
            }
            return setting;
        }

        public void Save(CutoffSetting input, int userId)
        {
            var setting = _db.CutoffSettings.OrderBy(s => s.CutoffSettingId).FirstOrDefault();
            if (setting == null)
            {
                setting = new CutoffSetting();
                _db.CutoffSettings.Add(setting);
            }
            setting.Period1StartDay = input.Period1StartDay;
            setting.Period1EndDay = input.Period1EndDay;
            setting.Period2StartDay = input.Period2StartDay;
            setting.Period2EndDay = input.Period2EndDay;
            setting.UpdatedAt = DateTime.Now;
            setting.UpdatedByUserId = userId;
            _db.SaveChanges();
        }

        /// <summary>
        /// Resolves the actual start/end dates for a given year, month and period (1 or 2),
        /// handling periods that wrap into the previous/next month.
        /// </summary>
        public (DateTime start, DateTime end) ResolvePeriod(int year, int month, int period)
        {
            var s = Get();
            int startDay = period == 1 ? s.Period1StartDay : s.Period2StartDay;
            int endDay = period == 1 ? s.Period1EndDay : s.Period2EndDay;

            // Start date: if the start day is greater than the end day, the period
            // begins in the PREVIOUS month (e.g. P1 = 28 -> 12).
            DateTime start, end;

            if (startDay > endDay)
            {
                // Wrapping period: start is in the previous month
                var prev = new DateTime(year, month, 1).AddMonths(-1);
                start = new DateTime(prev.Year, prev.Month, ClampDay(prev.Year, prev.Month, startDay));
                end = new DateTime(year, month, ClampDay(year, month, endDay));
            }
            else
            {
                start = new DateTime(year, month, ClampDay(year, month, startDay));
                end = new DateTime(year, month, ClampDay(year, month, endDay));
            }
            return (start, end);
        }

        /// <summary>Clamp a day number to the last valid day of the month (handles 31 -> 28/30).</summary>
        private static int ClampDay(int year, int month, int day)
        {
            int max = DateTime.DaysInMonth(year, month);
            return Math.Min(Math.Max(day, 1), max);
        }
    }
}