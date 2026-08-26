using PayrollPH.Common.Enums;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Audit;
using System;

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

        public int CreateEmployee(Employee employee, int performedByUserId, int? performedByEmplyeeID)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            employee.CreatedAt = DateTime.Now;
            employee.Status = EmployeeStatus.Active;

            _db.Employees.Add(employee);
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

            var oldValues = existing.ToString();

            existing.FirstName = employee.FirstName;
            existing.MiddleName = employee.MiddleName;
            existing.Surname = employee.Surname;
            existing.EmployeeNumber = employee.EmployeeNumber;
            existing.EmployeeType = employee.EmployeeType;
            existing.Status = employee.Status;
            existing.CompanyName = employee.CompanyName;
            existing.Department = employee.Department;
            existing.Position = employee.Position;
            existing.MonthlyBasicSalary = employee.MonthlyBasicSalary;
            existing.RatePerDay = employee.RatePerDay;
            existing.TaxStatus = employee.TaxStatus;
            existing.VLCredit = employee.VLCredit;
            existing.SLCredit = employee.SLCredit;
            existing.BirthDate = employee.BirthDate;
            existing.HireDate = employee.HireDate;
            existing.PayrollType = employee.PayrollType;
            existing.Allowance = employee.Allowance;
            existing.LongevityPay = employee.LongevityPay;
            existing.Branch = employee.Branch;
            existing.BankAccount = employee.BankAccount;
            existing.HasSSS = employee.HasSSS;
            existing.HasPhilHealth = employee.HasPhilHealth;
            existing.HasPagIBIG = employee.HasPagIBIG;
            existing.PhilHealthDefault = employee.PhilHealthDefault;
            existing.PagIBIGDefault = employee.PagIBIGDefault;
            existing.SSSNumber = employee.SSSNumber;
            existing.PhilHealthNumber = employee.PhilHealthNumber;
            existing.PagIBIGNumber = employee.PagIBIGNumber;
            existing.UpdatedAt = DateTime.Now;

            _db.SaveChanges();

            _audit.LogCRUD(
                "EMPLOYEE_UPDATE",
                "Employee",
                performedbyEmployeeId,
                performedByUserId,
                $"Employee {existing.EmployeeNumber} updated. Remarks: {remarks}",
                oldValues,
                existing.ToString()
            );
        }
    }
}