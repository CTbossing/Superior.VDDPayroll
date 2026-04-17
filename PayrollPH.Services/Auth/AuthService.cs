using Microsoft.EntityFrameworkCore;
using PayrollPH.Data;
using PayrollPH.Services.Security;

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

            var roleName = _db.Roles
                .AsNoTracking()
                .Where(r => r.RoleId == user.RoleId)
                .Select(r => r.RoleName)
                .First();
            
            return AuthResult.Success(user.UserId, user.UserName, roleName);
        }
    }
}
