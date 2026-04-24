using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Configuration;
using PayrollPH.Data;
using PayrollPH.Data.Entities;
using PayrollPH.Services.Security;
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

DbContextFactory.Initialize(options);
//var temp = PasswordHasher.Hash("Montech22");
//MessageBox.Show(PasswordHasher.Hash("Montech22"));


// Continue to main form
Application.Run(new FrmLogin());
