using PayrollPH.Data.Entities;

namespace PayrollPH.WinForms
{
    public static class UserSession
    {
        public static int UserId { get; private set; }
        public static string UserName { get; private set; }
        public static string RoleName { get; private set; }
        public static int? EmployeeId { get; private set; }
        public static int? RoleId { get; private set; }

        public static void Start(int userId, string userName, string roleName, int? employeeId,int roleID)
        {
            UserId = userId;
            EmployeeId = employeeId;
            UserName = userName;
            RoleName = roleName;
            RoleId = roleID;
        }

        public static void Clear()
        {
            UserId = 0;
            EmployeeId = null;
            UserName = null;
            RoleName = null;
            RoleId = 0;
        }
    }
}
