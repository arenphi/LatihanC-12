using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemAkademikMini.Forms
{
    public class FormIdleWarning : Form
    {
        private int _secondsRemaining = 30;
        private Label lblCountdown;
        private Button btnTetapMasuk;
        private Button btnLogoutSekarang;
        private System.Windows.Forms.Timer countdownTimer;

        public FormIdleWarning()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Peringatan Sesi Tidak Aktif";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(420, 210);
            this.Font = new Font("Segoe UI", 9.5f);

            var lblInfo = new Label
            {
                Text = "Tidak terdeteksi aktivitas keyboard/mouse selama 5 menit.\nSesi Anda akan otomatis keluar dalam:",
                Bounds = new Rectangle(25, 20, 360, 45)
            };

            lblCountdown = new Label
            {
                Text = $"{_secondsRemaining} detik",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.Firebrick,
                TextAlign = ContentAlignment.MiddleCenter,
                Bounds = new Rectangle(25, 70, 360, 35)
            };

            btnTetapMasuk = new Button
            {
                Text = "Tetap Masuk",
                Bounds = new Rectangle(115, 120, 120, 34),
                BackColor = Color.FromArgb(24, 42, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTetapMasuk.Click += (s, e) =>
            {
                countdownTimer.Stop();
                this.DialogResult = DialogResult.Cancel; // Batal logout
                this.Close();
            };

            btnLogoutSekarang = new Button
            {
                Text = "Logout Sekarang",
                Bounds = new Rectangle(245, 120, 130, 34)
            };
            btnLogoutSekarang.Click += (s, e) =>
            {
                countdownTimer.Stop();
                this.DialogResult = DialogResult.OK; // Lanjut logout
                this.Close();
            };

            this.Controls.AddRange(new Control[] { lblInfo, lblCountdown, btnTetapMasuk, btnLogoutSekarang });

            countdownTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            countdownTimer.Tick += (s, e) =>
            {
                _secondsRemaining--;
                lblCountdown.Text = $"{_secondsRemaining} detik";
                if (_secondsRemaining <= 0)
                {
                    countdownTimer.Stop();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            };
            countdownTimer.Start();
        }
    }
}
