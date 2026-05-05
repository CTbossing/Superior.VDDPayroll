using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PayrollPH.Data;
using PayrollPH.Winforms;
using PayrollPH.WinForms;
using System;
using System.Windows.Forms;

namespace PayrollPH.Winforms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var options = new DbContextOptionsBuilder<PayrollDbContext>()
                .UseSqlServer(config.GetConnectionString("PayrollDb"))
                .Options;

            DbContextFactory.Initialize(options);

            Application.Run(new FrmLogin());
        }
    }
}