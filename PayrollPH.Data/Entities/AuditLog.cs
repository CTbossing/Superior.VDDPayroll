using System;
using System.Collections.Generic;
using System.Text;

namespace PayrollPH.Data.Entities
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }
        public string ActionType { get; set; }
        public string Action { get; set; }
        public int? EntityID { get; set; }
        public string RecordId { get; set; }
        public string OldValues { get; set; }
        public string NewValues { get; set; }
        public string UserName { get; set; }
        public string UserRole { get; set; }
        public int UserId { get; set; }
        public string Remarks { get; set; }
        public string PayrollPeriod { get; set; }
        public string ExportFormat { get; set; }
        public int IsPostComputationChange { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
