using System;
using System.Drawing;
using System.Windows.Forms;
using SistemAkademikMini.Repositories;
using SistemAkademikMini.Utils;

namespace SistemAkademikMini.Forms
{
    public class FormGantiPassword : Form
    {
        private readonly PenggunaRepository _repo = new PenggunaRepository();
        private readonly ErrorProvider _errorProvider = new ErrorProvider();

        private TextBox txtPassLama;
        private TextBox txtPassBaru;
        private TextBox txtKonfirmasi;
        private Button btnSimpan;
        private Button btnBatal;

        public FormGantiPassword()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text = "Ganti Password Pengguna";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(410, 290);
            this.Font = new Font("Segoe UI", 9.5f);

            _errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;

            var lblLama = new Label { Text = "Password Lama:", Bounds = new Rectangle(25, 20, 150, 22) };
            txtPassLama = new TextBox { Bounds = new Rectangle(25, 44, 330, 26), UseSystemPasswordChar = true };

            var lblBaru = new Label { Text = "Password Baru (min. 6 karakter):", Bounds = new Rectangle(25, 80, 220, 22) };
            txtPassBaru = new TextBox { Bounds = new Rectangle(25, 104, 330, 26), UseSystemPasswordChar = true };

            var lblKonf = new Label { Text = "Konfirmasi Password Baru:", Bounds = new Rectangle(25, 140, 200, 22) };
            txtKonfirmasi = new TextBox { Bounds = new Rectangle(25, 164, 330, 26), UseSystemPasswordChar = true };

            btnSimpan = new Button
            {
                Text = "Simpan",
                Bounds = new Rectangle(165, 205, 90, 32),
                BackColor = Color.FromArgb(24, 42, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSimpan.Click += BtnSimpan_Click;

            btnBatal = new Button { Text = "Batal", Bounds = new Rectangle(265, 205, 90, 32) };
            btnBatal.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.AcceptButton = btnSimpan;
            this.CancelButton = btnBatal;

            this.Controls.AddRange(new Control[]
            {
                lblLama, txtPassLama, lblBaru, txtPassBaru, lblKonf, txtKonfirmasi, btnSimpan, btnBatal
            });
        }

        private bool ValidateInput()
        {
            _errorProvider.Clear();
            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtPassLama.Text))
            {
                _errorProvider.SetError(txtPassLama, "Password lama wajib diisi.");
                valid = false;
            }
            else if (!SecurityHelper.VerifyHash(txtPassLama.Text, SessionManager.CurrentUser.PasswordHash))
            {
                _errorProvider.SetError(txtPassLama, "Password lama tidak sesuai.");
                valid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPassBaru.Text) || txtPassBaru.Text.Length < 6)
            {
                _errorProvider.SetError(txtPassBaru, "Password baru minimal 6 karakter.");
                valid = false;
            }

            if (txtKonfirmasi.Text != txtPassBaru.Text)
            {
                _errorProvider.SetError(txtKonfirmasi, "Konfirmasi password tidak cocok.");
                valid = false;
            }

            return valid;
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                _repo.UpdatePassword(SessionManager.CurrentUser.Id, txtPassBaru.Text);
                SessionManager.CurrentUser.PasswordHash = SecurityHelper.ComputeSha256Hash(txtPassBaru.Text);
                MessageBox.Show("Password berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memperbarui password: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
