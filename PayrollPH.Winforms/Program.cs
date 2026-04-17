using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Configuration;
using PayrollPH.Data;
using PayrollPH.Winforms;
using PayrollPH.WinForms;

ApplicationConfiguration.Initialize();

// Load configuration
var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

// Build DbContext options
var options = new DbContextOptionsBuilder<PayrollDbContext>()
    .UseSqlServer(config.GetConnectionString("PayrollDb"))
    .Options;

//// EF Core smoke test
//using (var db = new PayrollDbContext(options))
//{
//    var count = db.Employees.Count();
//    MessageBox.Show($"EF Core connected successfully.\nEmployees found: {count}",
//        "EF Smoke Test",
//        MessageBoxButtons.OK,
//        MessageBoxIcon.Information);
//}


DbContextFactory.Initialize(options);

// Continue to main form
Application.Run(new FrmLogin());
