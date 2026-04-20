using PayrollPH.Data;
using PayrollPH.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PayrollPH.Services.Audit
{
    public class AuditService
    {
        private readonly PayrollDbContext _db;

        public AuditService(PayrollDbContext db)
        {
            _db = db;
        }
        public void Log(
            int userId,
            int? employeeId,
            string action,
            string entityName,
            int? entityId = null,
            string remarks = null
            )
        {
            var log = new AuditLog
            {
                UserId = userId,
                EmployeeId = employeeId,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Remarks = remarks
            };
            _db.AuditLogs.Add( log );
            _db.SaveChanges();
        }
    }
}
