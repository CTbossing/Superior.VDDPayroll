namespace PayrollPH.Data.Entities
{
    /// <summary>BIR TRAIN Law annual income tax bracket. Stored in DB so rates can be updated.</summary>
    public class WithholdingTaxBracket
    {
        public int Id { get; set; }
        public int EffectiveYear { get; set; }
        public int OrderIndex { get; set; }   // display/sort order
        public decimal MinIncome { get; set; }   // annual floor (exclusive)
        public decimal MaxIncome { get; set; }   // annual ceiling (0 = no limit)
        public decimal BaseTax { get; set; }   // fixed tax on base amount
        public decimal Rate { get; set; }   // rate on excess (0.15 = 15%)
    }
}