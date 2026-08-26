namespace PayrollPH.Data.Entities
{
    /// <summary>
    /// Global pay-period cutoff configuration (single row, Id = 1).
    /// Days are day-of-month numbers. Periods may wrap across months:
    /// e.g. Period 1 = day 28 (prev month) to day 12; Period 2 = day 13 to day 27.
    /// </summary>
    public class CutoffSetting
    {
        public int CutoffSettingId { get; set; }

        public int Period1StartDay { get; set; } = 1;
        public int Period1EndDay { get; set; } = 15;
        public int Period2StartDay { get; set; } = 16;
        public int Period2EndDay { get; set; } = 31; // 31 = treat as end-of-month

        public System.DateTime UpdatedAt { get; set; }
        public int UpdatedByUserId { get; set; }
    }
}