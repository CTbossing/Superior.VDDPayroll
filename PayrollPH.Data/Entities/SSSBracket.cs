using System;

namespace PayrollPH.Data.Entities
{
    public class SSSBracket
    {
        public int SSSBracketId { get; set; }
        public decimal MinSalary { get; set; }
        public decimal MaxSalary { get; set; }  // 0 = no upper limit (last bracket)
        public decimal MSC { get; set; }  // Monthly Salary Credit
        public decimal EmployeeRate { get; set; }  // e.g. 0.045 = 4.5%
        public int EffectiveYear { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}