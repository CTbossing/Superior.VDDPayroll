namespace PayrollPH.Common
{
    /// <summary>
    /// Central role name constants — use these everywhere instead of magic strings.
    /// </summary>
    public static class Roles
    {
        public const string SuperAdmin = "SuperAdmin";
        public const string Admin = "Admin";
        public const string HR = "HR";
        public const string Payroll = "Payroll";

        // ── Permission helpers ─────────────────────────────────────────

        /// <summary>Can view employee details (View button)</summary>
        public static bool CanViewEmployee(string role) =>
            role == SuperAdmin || role == Admin || role == HR || role == Payroll;

        /// <summary>Can create, edit, soft-delete employees and manage user accounts</summary>
        public static bool CanManageEmployees(string role) =>
            role == SuperAdmin || role == HR;

        /// <summary>Can open Payroll Computation, edit VL/SL/EL, export payroll slip</summary>
        public static bool CanProcessPayroll(string role) =>
            role == SuperAdmin || role == Payroll;

        /// <summary>Has access to the Admin menu (user account management)</summary>
        public static bool CanAccessAdminMenu(string role) =>
            role == SuperAdmin;
    }
}