using System;
using System.Drawing;
using System.Windows.Forms;
using SistemAkademikMini.Repositories;
using SistemAkademikMini.Utils;

namespace SistemAkademikMini.Forms
{
    public class FormLogin : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private CheckBox chkShowPass;
        private Button btnLogin;
        private Button btnBatal;
        private readonly PenggunaRepository _repo = new PenggunaRepository();

        public FormLogin()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Login - Sistem Akademik Mini";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(400, 290);
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            var lblHeader = new Label
            {
                Text = "MASUK KE SISTEM",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 42, 68),
                Bounds = new Rectangle(25, 18, 340, 32)
            };

            var lblUser = new Label { Text = "Username:", Bounds = new Rectangle(25, 65, 100, 22) };
            txtUsername = new TextBox { Bounds = new Rectangle(25, 88, 335, 27), Text = "admin" };

            var lblPass = new Label { Text = "Password:", Bounds = new Rectangle(25, 125, 100, 22) };
            txtPassword = new TextBox
            {
                Bounds = new Rectangle(25, 148, 335, 27),
                UseSystemPasswordChar = true,
                Text = "admin123"
            };

            chkShowPass = new CheckBox
            {
                Text = "Tampilkan Password",
                Bounds = new Rectangle(25, 180, 180, 24)
            };
            chkShowPass.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPass.Checked;
            };

            btnLogin = new Button
            {
                Text = "Login",
                Bounds = new Rectangle(175, 212, 90, 32),
                BackColor = Color.FromArgb(24, 42, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnLogin.Click += BtnLogin_Click;

            btnBatal = new Button
            {
                Text = "Keluar",
                Bounds = new Rectangle(270, 212, 90, 32),
                FlatStyle = FlatStyle.Flat
            };
            btnBatal.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.AcceptButton = btnLogin;
            this.CancelButton = btnBatal;

            this.Controls.AddRange(new Control[]
            {
                lblHeader, lblUser, txtUsername, lblPass, txtPassword, chkShowPass, btnLogin, btnBatal
            });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username dan Password wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = _repo.Authenticate(txtUsername.Text, txtPassword.Text);
                if (user != null)
                {
                    SessionManager.Login(user);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Username atau password salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal terhubung ke MySQL XAMPP. Pastikan service MySQL berjalan dan database 'db_akademik_mini' sudah diimpor.\n\nDetail: " + ex.Message,
                    "Kesalahan Koneksi Database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
