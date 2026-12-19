using System;
using System.Diagnostics;
using System.Security.Principal;
using System.Windows.Forms;
using ForceDelete.Services;

namespace ForceDelete
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            UpdateService.EnsureTls12();

            string initialPath = (args != null && args.Length > 0) ? args[0] : "";

            if (!IsAdministrator())
            {
                try
                {
                    ProcessStartInfo psi = new ProcessStartInfo
                    {
                        FileName = Application.ExecutablePath,
                        Arguments = string.IsNullOrEmpty(initialPath) ? "" : "\"" + initialPath + "\"",
                        UseShellExecute = true,
                        Verb = "runas"
                    };
                    Process.Start(psi);
                    return;
                }
                catch
                {
                    MessageBox.Show(
                        "این نرم‌افزار برای گرفتن مالکیت و حذف پوشه‌های قفل‌شده نیاز به دسترسی Administrator دارد.\nAdministrator privileges are required.",
                        AppInfo.AppName,
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }

            Application.Run(new MainForm(initialPath));
        }

        private static bool IsAdministrator()
        {
            try
            {
                return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
            }
            catch
            {
                return false;
            }
        }
    }
}
