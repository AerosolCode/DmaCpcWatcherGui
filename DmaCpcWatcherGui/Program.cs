using System;

using System.Windows.Forms;
namespace DmaCpcWatcherGui
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "DmaCpcWatcherGui could not start.\r\n\r\n" + ex.Message,
                    "DmaCpcWatcherGui startup error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
