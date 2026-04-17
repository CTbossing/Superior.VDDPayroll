namespace PayrollPH.Services.Auth
{
    public class AuthResult
    {
        public bool IsSuccess { get; private set; }
        public string Message { get; private set; }

        public int UserId { get; private set; }
        public string Username { get; private set; }
        public string RoleName { get; private set; }

        private AuthResult() { }

        public static AuthResult Success(int userId, string userName, string roleName)
            => new AuthResult
            {
                IsSuccess = true,
                UserId = userId,
                Username = userName,
                RoleName = roleName
            };

        public static AuthResult Fail(string message)
            => new AuthResult
            {
                IsSuccess = false,
                Message = message
            };
    }
}
