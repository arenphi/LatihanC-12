using System;
using System.Drawing;
using System.Windows.Forms;
using SistemAkademikMini.Models;
using SistemAkademikMini.Repositories;
using SistemAkademikMini.Utils;

namespace SistemAkademikMini.Forms
{
    public class FormKelolaPengguna : Form
    {
        private readonly PenggunaRepository _repo = new PenggunaRepository();
        private int _selectedId = 0;

        private TextBox txtUsername;
        private TextBox txtNamaLengkap;
        private ComboBox cmbRole;
        private TextBox txtPasswordAwal;
        private TextBox txtCari;
        private Button btnTambah;
        private Button btnUbah;
        private Button btnResetPass;
        private Button btnHapus;
        private Button btnClear;
        private DataGridView dgvPengguna;

        public FormKelolaPengguna()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Kelola Pengguna (Khusus Admin)";
            this.Size = new Size(840, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            var grpInput = new GroupBox
            {
                Text = "Data Akun Pengguna",
                Bounds = new Rectangle(12, 12, 800, 145)
            };

            var lblUser = new Label { Text = "Username:", Bounds = new Rectangle(15, 25, 100, 22) };
            txtUsername = new TextBox { Bounds = new Rectangle(15, 48, 160, 26) };

            var lblNama = new Label { Text = "Nama Lengkap:", Bounds = new Rectangle(190, 25, 130, 22) };
            txtNamaLengkap = new TextBox { Bounds = new Rectangle(190, 48, 230, 26) };

            var lblRole = new Label { Text = "Peran (Role):", Bounds = new Rectangle(435, 25, 100, 22) };
            cmbRole = new ComboBox
            {
                Bounds = new Rectangle(435, 48, 120, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRole.Items.AddRange(new object[] { "Admin", "Dosen" });
            cmbRole.SelectedIndex = 1;

            var lblPass = new Label { Text = "Password (Baru / Reset):", Bounds = new Rectangle(15, 82, 180, 22) };
            txtPasswordAwal = new TextBox { Bounds = new Rectangle(15, 105, 220, 26), UseSystemPasswordChar = true };

            btnTambah = new Button { Text = "Tambah User", Bounds = new Rectangle(575, 24, 100, 32), BackColor = Color.FromArgb(24, 42, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnUbah = new Button { Text = "Ubah Profil", Bounds = new Rectangle(682, 24, 100, 32), Enabled = false };
            btnResetPass = new Button { Text = "Reset Password", Bounds = new Rectangle(575, 64, 100, 32), Enabled = false };
            btnHapus = new Button { Text = "Hapus User", Bounds = new Rectangle(682, 64, 100, 32), Enabled = false, BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnClear = new Button { Text = "Reset Form", Bounds = new Rectangle(575, 104, 207, 30) };

            btnTambah.Click += BtnTambah_Click;
            btnUbah.Click += BtnUbah_Click;
            btnResetPass.Click += BtnResetPass_Click;
            btnHapus.Click += BtnHapus_Click;
            btnClear.Click += (s, e) => ResetForm();

            grpInput.Controls.AddRange(new Control[]
            {
                lblUser, txtUsername, lblNama, txtNamaLengkap, lblRole, cmbRole,
                lblPass, txtPasswordAwal, btnTambah, btnUbah, btnResetPass, btnHapus, btnClear
            });

            var lblCari = new Label { Text = "Cari Pengguna:", Bounds = new Rectangle(14, 172, 105, 22) };
            txtCari = new TextBox { Bounds = new Rectangle(122, 169, 250, 26) };
            txtCari.TextChanged += (s, e) => LoadData(txtCari.Text);

            dgvPengguna = new DataGridView
            {
                Bounds = new Rectangle(12, 204, 800, 245),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvPengguna.CellClick += (s, e) => SelectCurrentRow();

            this.Controls.AddRange(new Control[] { grpInput, lblCari, txtCari, dgvPengguna });
        }

        private void LoadData(string keyword = "")
        {
            dgvPengguna.DataSource = _repo.GetAll(keyword);
            if (dgvPengguna.Columns["Id"] != null) dgvPengguna.Columns["Id"].Visible = false;
            if (dgvPengguna.Columns["PasswordHash"] != null) dgvPengguna.Columns["PasswordHash"].HeaderText = "Password Hash (SHA-256)";
        }

        private void SelectCurrentRow()
        {
            if (dgvPengguna.CurrentRow == null) return;
            var u = dgvPengguna.CurrentRow.DataBoundItem as Pengguna;
            if (u == null) return;

            _selectedId = u.Id;
            txtUsername.Text = u.Username;
            txtNamaLengkap.Text = u.NamaLengkap;
            cmbRole.SelectedItem = u.Role;
            txtPasswordAwal.Clear();

            btnTambah.Enabled = false;
            btnUbah.Enabled = true;
            btnResetPass.Enabled = true;
            btnHapus.Enabled = true;
        }

        private void ResetForm()
        {
            _selectedId = 0;
            txtUsername.Clear();
            txtNamaLengkap.Clear();
            cmbRole.SelectedIndex = 1;
            txtPasswordAwal.Clear();

            btnTambah.Enabled = true;
            btnUbah.Enabled = false;
            btnResetPass.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void BtnTambah_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin) return;
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtNamaLengkap.Text) || txtPasswordAwal.Text.Length < 6)
            {
                MessageBox.Show("Username, Nama Lengkap, dan Password (min. 6 karakter) wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _repo.Insert(new Pengguna
                {
                    Username = txtUsername.Text,
                    NamaLengkap = txtNamaLengkap.Text,
                    Role = cmbRole.SelectedItem.ToString()
                }, txtPasswordAwal.Text);

                LoadData(txtCari.Text);
                ResetForm();
                MessageBox.Show("Pengguna baru berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambah pengguna: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUbah_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin || _selectedId == 0) return;
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtNamaLengkap.Text))
            {
                MessageBox.Show("Username dan Nama Lengkap wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _repo.UpdateProfile(new Pengguna
                {
                    Id = _selectedId,
                    Username = txtUsername.Text,
                    NamaLengkap = txtNamaLengkap.Text,
                    Role = cmbRole.SelectedItem.ToString()
                });

                LoadData(txtCari.Text);
                ResetForm();
                MessageBox.Show("Profil pengguna diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah profil: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnResetPass_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin || _selectedId == 0) return;
            if (string.IsNullOrWhiteSpace(txtPasswordAwal.Text) || txtPasswordAwal.Text.Length < 6)
            {
                MessageBox.Show("Masukkan password baru minimal 6 karakter pada kolom Password!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPasswordAwal.Focus();
                return;
            }

            try
            {
                _repo.UpdatePassword(_selectedId, txtPasswordAwal.Text);
                LoadData(txtCari.Text);
                txtPasswordAwal.Clear();
                MessageBox.Show("Password pengguna berhasil di-reset.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal reset password: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin || _selectedId == 0) return;

            // Pencegahan menghapus akun yang sedang login (Ketentuan C Soal 4)
            if (SessionManager.CurrentUser != null && _selectedId == SessionManager.CurrentUser.Id)
            {
                MessageBox.Show("Anda tidak dapat menghapus akun yang sedang digunakan untuk login!", "Peringatan Keamanan", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            var confirm = MessageBox.Show("Yakin ingin menghapus akun pengguna ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(_selectedId);
                    LoadData(txtCari.Text);
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus pengguna: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
