using Microsoft.EntityFrameworkCore;
using PayrollPH.Data;

namespace PayrollPH.WinForms
{
    public static class DbContextFactory
    {
        private static DbContextOptions<PayrollDbContext> _options;

        public static void Initialize(DbContextOptions<PayrollDbContext> options)
        {
            _options = options;
        }

        public static PayrollDbContext Create()
        {
            return new PayrollDbContext(_options);
        }
    }
}
