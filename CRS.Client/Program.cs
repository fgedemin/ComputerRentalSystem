using CRS.Core;
using CRS.Core.Configuration;
using CRS.Core.Contexts;
using Microsoft.Extensions.Configuration;
using System;
using System.Windows.Forms;

namespace CRS.Client;

static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var cfg = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var dbo = cfg.GetSection(CrsDatabaseOptions.SectionName).Get<CrsDatabaseOptions>() ?? new CrsDatabaseOptions();
        
        var con = cfg.GetConnectionString(dbo.Provider.ToString()) ?? throw new InvalidOperationException($"Missing connection string for '{dbo.Provider}'.");

        using var ctx = CrsDbContextFactory.Create(dbo.Provider, con);

        if (dbo.AutoMigrate)
        {
            ctx.Database.Migrate();
        }

        CrsDbSeeder.Seed(ctx);

        Application.Run(new Forms.MainForm(ctx));
    }
}