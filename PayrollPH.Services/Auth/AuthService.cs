using Microsoft.EntityFrameworkCore;
using PayrollPH.Data;
using PayrollPH.Services.Security;
using PayrollPH.Services.Audit;

namespace PayrollPH.Services.Auth
{
    public class AuthService
    {
        private readonly PayrollDbContext _db;

        public AuthService(PayrollDbContext db)
        {
            _db = db;
        }

        public AuthResult Login(string userName, string password)
        {
            var user = _db.Users
                .AsNoTracking()
                .FirstOrDefault(u =>
                    u.UserName == userName &&
                    u.IsActive);

            if (user == null)
                return AuthResult.Fail("Invalid username or password.");

            if (!PasswordHasher.Verify(password, user.PasswordHash))
                return AuthResult.Fail("Invalid username or password.");

            string roleName = _db.Roles
                .AsNoTracking()
                .Where(r => r.RoleId == user.RoleId)
                .Select(r => r.RoleName)
                .First();
            var auditService = new AuditService(_db);
            auditService.Log(
                user.UserId,
                user.EmployeeId,
                "LOGIN_SUCCESS",
                "User",
                user.UserId,
                "User Logged in successfully"
                );
            
            return AuthResult.Success(user.UserId, user.UserName, roleName, user.EmployeeId);
        }
    }
}
