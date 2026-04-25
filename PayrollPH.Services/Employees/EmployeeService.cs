using Microsoft.VisualBasic.ApplicationServices;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Audit;
using System;
using System.Collections.Generic;
using System.Text;

namespace PayrollPH.Services.Employees
{
    public class EmployeeService
    {
        private readonly PayrollDbContext _db;
        private readonly AuditService _audit;
        public EmployeeService(PayrollDbContext db)
        {
            _db = db;
            _audit = new AuditService(db);
        }

        public int CreateEmployee(Employee employee, int performedByUserId, int?performedByEmplyeeID)
        {
            if ( employee == null ) 
                throw new ArgumentNullException(nameof(employee));

            employee.CreatedAt = DateTime.Now;
            employee.IsActive = true;

            _db.Employees.Add( employee );
            _db.SaveChanges();

            _audit.Log(
                "EMPLOYEE_CREATED",
                "Employee",
                performedByEmplyeeID,
                performedByUserId,
                "Employee record created"
            );
            return employee.EmployeeId;
        }

        public void UpdateEmployee(Employee employee, int performedByUserId, int? performedbyEmployeeId, string remarks)
        {
            var existing = _db.Employees.Find(employee.EmployeeId);
            if (existing == null)
                throw new InvalidOperationException("Employee not found.");

            if (!existing.IsActive)
                throw new InvalidOperationException("Inactive employee cannot be updated");

            var oldValues = existing.ToString();
            existing.FirstName = employee.FirstName;
            existing.MiddleName = employee.MiddleName;
            existing.Surname = employee.Surname;
            existing.EmployeeNumber = employee.EmployeeNumber;
            existing.EmployeeType = employee.EmployeeType;
            existing.EmploymentStatus = employee.EmploymentStatus;
            existing.Department = employee.Department;
            existing.Position = employee.Position;
            existing.MonthlyBasicSalary = employee.MonthlyBasicSalary;
            existing.RatePerDay = employee.RatePerDay;
            existing.TaxStatus = employee.TaxStatus;
            existing.VLCredit = employee.VLCredit;
            existing.SLCredit = employee.SLCredit;
            existing.BirthDate = employee.BirthDate;
            existing.UpdatedAt = DateTime.Now;

            _db.SaveChanges();

            _audit.LogCRUD(
                "EMPLOYEE_UPDATE",
                "Employee",
                performedbyEmployeeId,
                performedByUserId,
                $"Employee {existing.EmployeeNumber} update Remarks: {remarks} ",
                oldValues,
                existing.ToString()
            );
        }

        public void DeactivateEmployee(Employee employee, int performedByUserId, int? performedbyEmployeeId, string remarks)
        {
            var existing = _db.Employees.Find(employee.EmployeeId);
            if (existing == null)
                throw new InvalidOperationException("Employee not found.");

            if (!existing.IsActive)
                throw new InvalidOperationException("Employee already inactive");
            var oldValues = existing.ToString();

            existing.IsActive = false;
            existing.UpdatedAt = DateTime.Now;

            _db.SaveChanges();

            _audit.LogCRUD(
                "EMPLOYEE_DEACTIVATED",
                "Employee",
                performedbyEmployeeId,
                performedByUserId,
                $"Employee {existing.EmployeeNumber} deactivated Remarks: {remarks} ",
                oldValues,
                existing.ToString()
            );
        }

    }
}
