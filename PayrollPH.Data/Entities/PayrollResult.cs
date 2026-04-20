using System;
using System.Collections.Generic;
using System.Text;

namespace PayrollPH.Data.Entities
{
    public class PayrollResult
    {
        public int PayrollResultID { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int EmplyoeeID { get; set; }
        public decimal GrossPay {  get; set; }
        public decimal NetPay { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
