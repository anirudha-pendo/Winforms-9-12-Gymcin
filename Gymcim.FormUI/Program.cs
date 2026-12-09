using Gymcim.FormUI.Views;
using Pendo.Desktop.WinForms;
using System;
using System.Windows.Forms;

namespace Gymcim.FormUI
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            PendoWinForms.Initialize("74cf95c8-a48d-47b9-a561-0da657213b5c", "https://data.pendo.io");
            Application.Run(new frmLogin());
        }
    }
}
