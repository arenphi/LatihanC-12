using System;
using System.Drawing;
using System.Windows.Forms;

namespace SistemAkademikMini.Forms
{
    public class FormTentang : Form
    {
        public FormTentang()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Tentang Aplikasi";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(430, 270);
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            var lblApp = new Label
            {
                Text = "Sistem Akademik Mini",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 42, 68),
                Bounds = new Rectangle(25, 22, 370, 30)
            };

            var lblVer = new Label
            {
                Text = $"Versi Aplikasi: {Application.ProductVersion}",
                Bounds = new Rectangle(25, 60, 370, 22)
            };

            var lblAuthor = new Label
            {
                Text = "Pembuat: Reynaldi Nugraha Putra (NIM 312410278)\nProgram Studi Teknik Informatika - Universitas Pelita Bangsa",
                Bounds = new Rectangle(25, 90, 370, 45)
            };

            var lblTech = new Label
            {
                Text = "Teknologi: C# .NET 8 Windows Forms (MDI) & MySQL (XAMPP)",
                ForeColor = Color.DimGray,
                Bounds = new Rectangle(25, 145, 370, 24)
            };

            var btnTutup = new Button
            {
                Text = "Tutup",
                Bounds = new Rectangle(305, 185, 90, 32),
                BackColor = Color.FromArgb(24, 42, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTutup.Click += (s, e) => this.Close();

            this.AcceptButton = btnTutup;
            this.CancelButton = btnTutup;

            this.Controls.AddRange(new Control[] { lblApp, lblVer, lblAuthor, lblTech, btnTutup });
        }
    }
}
