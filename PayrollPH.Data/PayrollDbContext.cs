using Microsoft.EntityFrameworkCore;
using PayrollPH.Data.Entities;

namespace PayrollPH.Data
{
    public class PayrollDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<PayrollResult> PayrollResults { get; set; }

        public PayrollDbContext(DbContextOptions<PayrollDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //table mapping
            modelBuilder.Entity<User>().ToTable("tbl_Users");
            modelBuilder.Entity<Employee>().ToTable("tbl_Employees");
            modelBuilder.Entity<Role>().ToTable("tbl_Roles");
            modelBuilder.Entity<AuditLog>().ToTable("tbl_AuditLogs");

            modelBuilder.Entity<User>()
                .HasOne(u => u.Employee)
                .WithOne(e => e.User)
                .HasForeignKey<User>(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AuditLog>()
                .Property(a => a.CreatedAt)
                .HasDefaultValueSql("SYSDATETIME()");

            modelBuilder.Entity<PayrollResult>()
                .ToTable("tbl_PayrollResults");

            modelBuilder.Entity<PayrollResult>()
                .Property(a => a.CreatedAt)
                .HasDefaultValueSql("SYSDATETIME()");

            base.OnModelCreating(modelBuilder);
        }
    }
}