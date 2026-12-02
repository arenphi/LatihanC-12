using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemAkademikMini.Forms
{
    public class FormSplash : Form
    {
        private ProgressBar progressBar;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblStatus;
        private System.Windows.Forms.Timer timer;

        public FormSplash()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Memuat Aplikasi";
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(480, 260);
            this.BackColor = Color.FromArgb(24, 42, 68);

            lblTitle = new Label
            {
                Text = "SISTEM AKADEMIK MINI",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 45, 440, 40)
            };

            lblSubtitle = new Label
            {
                Text = "Aplikasi Desktop Terpadu (.NET 8 WinForms & MySQL XAMPP)",
                ForeColor = Color.FromArgb(180, 205, 235),
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(20, 90, 440, 28)
            };

            lblStatus = new Label
            {
                Text = "Menyiapkan modul aplikasi...",
                ForeColor = Color.WhiteSmoke,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft,
                Bounds = new Rectangle(40, 165, 400, 22)
            };

            progressBar = new ProgressBar
            {
                Bounds = new Rectangle(40, 192, 400, 22),
                Minimum = 0,
                Maximum = 100,
                Value = 0
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(lblStatus);
            this.Controls.Add(progressBar);

            timer = new System.Windows.Forms.Timer { Interval = 30 };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (progressBar.Value < 100)
            {
                progressBar.Value += 4;
                if (progressBar.Value == 32) lblStatus.Text = "Memuat konfigurasi koneksi MySQL...";
                else if (progressBar.Value == 68) lblStatus.Text = "Menginisialisasi arsitektur Model-Repository...";
                else if (progressBar.Value == 92) lblStatus.Text = "Membuka halaman login...";
            }
            else
            {
                timer.Stop();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
