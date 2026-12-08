using System;
using System.Threading;
using System.Windows.Forms;

namespace EMR.StorageMigrator
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (s, e) =>
            {
                Logger.Error("Loi giao dien khong mong muon", e.Exception);
                MessageBox.Show(e.Exception.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                Logger.Error("Loi khong mong muon", e.ExceptionObject as Exception);
            };

            Application.Run(new MainForm());
        }
    }
}
