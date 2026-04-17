namespace PayrollPH.WinForms
{
    public static class UserSession
    {
        public static int UserId { get; private set; }
        public static string UserName { get; private set; }
        public static string RoleName { get; private set; }

        public static void Start(int userId, string userName, string roleName)
        {
            UserId = userId;
            UserName = userName;
            RoleName = roleName;
        }

        public static void Clear()
        {
            UserId = 0;
            UserName = null;
            RoleName = null;
        }
    }
}
