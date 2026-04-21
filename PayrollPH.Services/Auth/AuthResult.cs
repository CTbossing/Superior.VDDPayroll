namespace PayrollPH.Services.Auth
{
    public class AuthResult
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; }

        public int UserId { get; private set; }
        public string Username { get; private set; }
        public string RoleName { get; private set; }
        public int RoleId { get; private set; }
        public int? EmployeeID { get; private set; }

        private AuthResult() { }

        public static AuthResult Success(int userId, string userName, string roleName, int roleId, int? employeeId)
        {
            return new AuthResult
            {
                IsSuccess = true,
                UserId = userId,
                Username = userName,
                RoleName = roleName,
                RoleId = roleId,
                EmployeeID = employeeId
            };
        }

        public static AuthResult Fail(string message)
        {
            return new AuthResult
            {
                IsSuccess = false,
                Message = message
            };
        }
    }
}