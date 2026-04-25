using System;

namespace PayrollPH.Data.Entities
{
    /// <summary>Stores PhilHealth and Pag-IBIG configurable rates.</summary>
    public class ContributionSetting
    {
        public int ContributionSettingId { get; set; }
        public string ContributionType { get; set; }  // "PhilHealth" or "PagIBIG"
        public decimal Rate { get; set; }  // e.g. 0.025 = 2.5%
        public decimal MinAmount { get; set; }
        public decimal MaxAmount { get; set; }
        public int EffectiveYear { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int UpdatedByUserId { get; set; }
    }
}