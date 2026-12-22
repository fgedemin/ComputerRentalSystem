using CRS.Core;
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

        using var context = new ComputerRentalSystemEntities();

        Application.Run(new Forms.MainForm(context));
    }
}