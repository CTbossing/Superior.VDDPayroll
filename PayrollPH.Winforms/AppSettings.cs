using Microsoft.Extensions.Configuration;
using System;

namespace PayrollPH.WinForms
{
    public static class AppSettings
    {
        private static readonly IConfiguration _config;

        static AppSettings()
        {
            _config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .Build();
        }

        public static string DefaultPassword
            => _config["AppSettings:DefaultPassword"] ?? "Welcome@123";

        public static bool EnableExportLogging
            => bool.TryParse(_config["AppSettings:EnableExportLogging"], out bool val) && val;
    }
}