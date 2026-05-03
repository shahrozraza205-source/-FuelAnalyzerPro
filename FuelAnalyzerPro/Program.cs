using System;
using System.Windows.Forms;
using FuelAnalyzer.DL;
using FuelAnalyzer.UI;

namespace FuelAnalyzer
{
    // ============================================================
    //   Program.cs  —  Entry Point
    //   FuelAnalyzer Pro
    // ============================================================
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Check DB connection before starting
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show(
                    "❌ Cannot connect to MySQL database!\n\n" +
                    "Please ensure:\n" +
                    "1. MySQL / XAMPP is running\n" +
                    "2. FuelAnalyzerDB exists (run FuelAnalyzer_DB.sql)\n" +
                    "3. Connection string is correct in DatabaseHelper.cs",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
