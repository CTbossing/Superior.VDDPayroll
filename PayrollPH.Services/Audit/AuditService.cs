using PayrollPH.Data;
using PayrollPH.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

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
            string actionType,
            string action,
            int? EntityID,
            int UserId,
            string Remarks
            )
        {
            var log = new AuditLog
            {
                ActionType = actionType,
                Action = action,
                EntityID = EntityID,
                UserId = UserId,
                Remarks = Remarks,
                CreatedAt = DateTime.Now,

            };
            _db.AuditLogs.Add(log);
            _db.SaveChanges();
        }
        public void LogCRUD(
            string actionType,
            string action,
            int? entityID,
            int userId,
            string remarks,
            string oldValues,
            string newValues
            )
        {
            var log = new AuditLog
            {
                ActionType = actionType,
                Action = action,
                EntityID = entityID,
                UserId = userId,
                Remarks = remarks,
                OldValues = oldValues,
                NewValues = newValues,
                CreatedAt = DateTime.Now,

            };
            _db.AuditLogs.Add(log);
            _db.SaveChanges();
        }
        public void LogPayroll(
            string actionType,
            string action,
            int? entityID,
            int userId,
            int recordId,
            string remarks
            )
        {
            var log = new AuditLog
            {
                ActionType = actionType,
                Action = action,
                EntityID = entityID,
                UserId = userId,
                Remarks = remarks,
                RecordId = recordId.ToString(),
                CreatedAt = DateTime.Now,

            };
            _db.AuditLogs.Add(log);
            _db.SaveChanges();
        }
    }
}
