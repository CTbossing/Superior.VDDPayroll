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
        public DbSet<WithholdingTaxBracket> WithholdingTaxBrackets { get; set; }
        public DbSet<PayrollResult> PayrollResults { get; set; }
        public DbSet<SSSBracket> SSSBrackets { get; set; }
        public DbSet<ContributionSetting> ContributionSettings { get; set; }
        public DbSet<CutoffSetting> CutoffSettings { get; set; }

        public PayrollDbContext(DbContextOptions<PayrollDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Table mapping
            modelBuilder.Entity<User>().ToTable("tbl_Users");
            modelBuilder.Entity<Employee>().ToTable("tbl_Employees");
            modelBuilder.Entity<Role>().ToTable("tbl_Roles");
            modelBuilder.Entity<AuditLog>().ToTable("tbl_AuditLogs");
            modelBuilder.Entity<PayrollResult>().ToTable("tbl_PayrollResults");
            modelBuilder.Entity<SSSBracket>().ToTable("tbl_SSSBrackets");
            modelBuilder.Entity<ContributionSetting>().ToTable("tbl_ContributionSettings");
            modelBuilder.Entity<CutoffSetting>().ToTable("tbl_CutoffSettings");
            modelBuilder.Entity<WithholdingTaxBracket>().ToTable("tbl_WithholdingTaxBrackets");

            // Computed properties — not mapped to DB columns
            modelBuilder.Entity<Employee>()
                .Ignore(e => e.FullName)
                .Ignore(e => e.FullNameLastFirst)
                .Ignore(e => e.IsActive);

            // PayrollResult — composite key is (EmployeeId, Year, Month, Period)
            modelBuilder.Entity<PayrollResult>()
                .HasIndex(p => new { p.EmployeeId, p.Year, p.Month, p.Period })
                .IsUnique();

            modelBuilder.Entity<WithholdingTaxBracket>()
                .HasIndex(b => new { b.EffectiveYear, b.OrderIndex })
                .IsUnique();

            // User → Employee (one-to-one)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Employee)
                .WithOne(e => e.User)
                .HasForeignKey<User>(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            // AuditLog default timestamp
            modelBuilder.Entity<AuditLog>()
                .Property(a => a.CreatedAt)
                .HasDefaultValueSql("SYSDATETIME()");

            // PayrollResult default timestamp
            modelBuilder.Entity<PayrollResult>()
                .Property(a => a.CreatedAt)
                .HasDefaultValueSql("SYSDATETIME()");

            // ✅ PayrollResult → Employee FK
            modelBuilder.Entity<PayrollResult>()
                .HasOne(p => p.Employee)
                .WithMany()
                .HasForeignKey(p => p.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Rate columns are DECIMAL(10,6). Without explicit precision EF Core defaults
            // to decimal(18,2) and silently rounds rates on save — e.g. 2.5% (0.025) → 0.03,
            // 4.5% (0.045) → 0.05. Match the actual column so fractional rates persist exactly.
            modelBuilder.Entity<ContributionSetting>()
                .Property(c => c.Rate).HasPrecision(10, 6);
            modelBuilder.Entity<SSSBracket>()
                .Property(s => s.EmployeeRate).HasPrecision(10, 6);
            modelBuilder.Entity<WithholdingTaxBracket>()
                .Property(b => b.Rate).HasPrecision(10, 6);

            base.OnModelCreating(modelBuilder);
        }
    }
}