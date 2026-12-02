using System;
using System.Windows.Forms;
using SistemAkademikMini.Forms;
using SistemAkademikMini.Utils;

namespace SistemAkademikMini
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Splash Screen
            using (var splash = new FormSplash())
            {
                splash.ShowDialog();
            }

            // 2. Siklus Login -> Form Utama (MDI) -> Ganti Pengguna / Auto-Logout / Keluar
            while (true)
            {
                using (var loginForm = new FormLogin())
                {
                    if (loginForm.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                using (var mainForm = new FormMain())
                {
                    Application.Run(mainForm);

                    if (mainForm.IsLogout)
                    {
                        SessionManager.Logout();
                        continue;
                    }
                }

                break;
            }
        }
    }
}
