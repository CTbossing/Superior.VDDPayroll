using PayrollPH.Data;
using PayrollPH.Services.Audit;
using System;
using System.Collections.Generic;
using System.Text;

namespace PayrollPH.Services.Payroll
{
    public class PayrollService
    {
        private readonly PayrollDbContext _db;
        private readonly AuditService _audit;
        public PayrollService(PayrollDbContext db)
        {
            _db = db;
            _audit = new AuditService(db);
        }
        public void EnsurePayrollExists(int payrollResultId)
        {
            if (_db.PayrollResults.Find(payrollResultId) == null)
                throw new InvalidOperationException("Payroll record not found.");
        }

        public void EnsurePayrollIsEditable(int payrollResultId)
        {
            var payroll = _db.PayrollResults.Find(payrollResultId);
            if (payroll == null)
                throw new InvalidOperationException("Payroll record not found");
            if (payroll.Status == PayrollStatus.Locked)
                throw new InvalidOperationException("Payroll is locked and cannot be modified");
        }
        public void LockPayroll(int payrollResultId, int userId, int? employeeId)
        {
            var payroll = _db.PayrollResults.Find(payrollResultId);
            if(payroll == null)
                throw new InvalidOperationException("Payroll record not found");
            if (payroll.Status == PayrollStatus.Locked)
                throw new InvalidOperationException("Payroll is already locked");

            payroll.Status= PayrollStatus.Locked;
            _db.SaveChanges();

            _audit.LogPayroll(
                "PAYROLL_LOCKED",
                "Payroll",
                employeeId,
                userId,
                payrollResultId,
                "Payroll locked"
            );
        }

        public void UnlockPayroll( int payrollResultId, string remark, int userId, int? employeeId)
        {
            if (string.IsNullOrWhiteSpace(remark))
                throw new InvalidOperationException("Remark is required to unlock payroll");

            var payroll = _db.PayrollResults.Find(payrollResultId);
            if (payroll == null)
                throw new InvalidOperationException("Payroll record not found");
            if (payroll.Status != PayrollStatus.Locked)
                throw new InvalidOperationException("Only locked payroll can be unlocked");

            payroll.Status = PayrollStatus.Computed;
            _db.SaveChanges();

            _audit.LogPayroll(
                "PAYROLL_UNLOCKED",
                "Payroll",
                employeeId,
                userId,
                payrollResultId,
                "Payroll unlocked"
                );
        }

        public void UpdatePayrollPlaceholder(int payrollResultId)
        {
            EnsurePayrollIsEditable(payrollResultId);
        }
    }
}
