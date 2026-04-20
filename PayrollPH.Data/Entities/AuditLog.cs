using System;
using System.Collections.Generic;
using System.Text;

namespace PayrollPH.Data.Entities
{
    public class AuditLog
    {
        public int AuditLogId { get; set; }
        public int UserId { get; set; }
        public int? EmployeeId { get; set; }
        public string Action {  get; set; }
        public string EntityName { get; set; }
        public int? EntityId { get; set; }
        public string Remarks { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
