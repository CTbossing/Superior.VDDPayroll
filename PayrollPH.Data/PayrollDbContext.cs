using Microsoft.EntityFrameworkCore;
using PayrollPH.Data.Entities;

namespace PayrollPH.Data
{
    public class PayrollDbContext : DbContext
    {
        public PayrollDbContext(DbContextOptions<PayrollDbContext> options)
            : base(options)
        {
        }

        // DbSets (Phase 1)
        public DbSet<Employee> Employees { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Explicit table mapping (no conventions)
            modelBuilder.Entity<Employee>()
                .ToTable("tbl_Employees");
            modelBuilder.Entity<User>()
                .ToTable("tbl_Users");
            modelBuilder.Entity<Role>()
                .ToTable("tbl_Roles");

            base.OnModelCreating(modelBuilder);
        }
    }
}