using System;
using System.Drawing;
using System.Windows.Forms;
using SistemAkademikMini.Models;
using SistemAkademikMini.Repositories;

namespace SistemAkademikMini.Forms
{
    public class FormMahasiswa : Form
    {
        private readonly MahasiswaRepository _mhsRepo = new MahasiswaRepository();
        private readonly JurusanRepository _jurusanRepo = new JurusanRepository();
        private int _selectedId = 0;

        private TextBox txtNim;
        private TextBox txtNama;
        private ComboBox cmbJurusan;
        private NumericUpDown numAngkatan;
        private ComboBox cmbStatus;
        private TextBox txtCari;
        private Button btnSimpan;
        private Button btnUbah;
        private Button btnHapus;
        private Button btnReset;
        private DataGridView dgvMahasiswa;
        private ContextMenuStrip contextMenu;

        public FormMahasiswa()
        {
            InitializeUI();
            LoadJurusanCombo();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Master Data Mahasiswa";
            this.Size = new Size(860, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            var grpInput = new GroupBox
            {
                Text = "Form Input Mahasiswa",
                Bounds = new Rectangle(12, 12, 820, 145)
            };

            var lblNim = new Label { Text = "NIM:", Bounds = new Rectangle(15, 25, 80, 22) };
            txtNim = new TextBox { Bounds = new Rectangle(15, 48, 140, 26) };

            var lblNama = new Label { Text = "Nama Lengkap:", Bounds = new Rectangle(170, 25, 120, 22) };
            txtNama = new TextBox { Bounds = new Rectangle(170, 48, 250, 26) };

            var lblJurusan = new Label { Text = "Jurusan:", Bounds = new Rectangle(435, 25, 100, 22) };
            cmbJurusan = new ComboBox
            {
                Bounds = new Rectangle(435, 48, 210, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var lblAngkatan = new Label { Text = "Angkatan:", Bounds = new Rectangle(15, 82, 80, 22) };
            numAngkatan = new NumericUpDown
            {
                Bounds = new Rectangle(15, 105, 100, 26),
                Minimum = 2015,
                Maximum = 2035,
                Value = 2024
            };

            var lblStatus = new Label { Text = "Status:", Bounds = new Rectangle(130, 82, 80, 22) };
            cmbStatus = new ComboBox
            {
                Bounds = new Rectangle(130, 105, 130, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new object[] { "Aktif", "Cuti", "Lulus" });
            cmbStatus.SelectedIndex = 0;

            btnSimpan = new Button { Text = "Tambah", Bounds = new Rectangle(660, 28, 140, 32), BackColor = Color.FromArgb(24, 42, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnUbah = new Button { Text = "Ubah", Bounds = new Rectangle(660, 66, 68, 32), Enabled = false };
            btnHapus = new Button { Text = "Hapus", Bounds = new Rectangle(732, 66, 68, 32), Enabled = false, BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnReset = new Button { Text = "Reset Form", Bounds = new Rectangle(660, 104, 140, 30) };

            btnSimpan.Click += BtnSimpan_Click;
            btnUbah.Click += BtnUbah_Click;
            btnHapus.Click += BtnHapus_Click;
            btnReset.Click += (s, e) => ResetForm();

            grpInput.Controls.AddRange(new Control[]
            {
                lblNim, txtNim, lblNama, txtNama, lblJurusan, cmbJurusan,
                lblAngkatan, numAngkatan, lblStatus, cmbStatus,
                btnSimpan, btnUbah, btnHapus, btnReset
            });

            var lblCari = new Label { Text = "Cari NIM/Nama:", Bounds = new Rectangle(14, 172, 105, 22) };
            txtCari = new TextBox { Bounds = new Rectangle(122, 169, 260, 26) };
            txtCari.TextChanged += (s, e) => LoadData(txtCari.Text);

            contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Edit Mahasiswa", null, (s, e) => SelectCurrentRow());
            contextMenu.Items.Add("Hapus Mahasiswa", null, (s, e) => { SelectCurrentRow(); BtnHapus_Click(s, e); });
            contextMenu.Items.Add("Refresh Tabel", null, (s, e) => LoadData(txtCari.Text));

            dgvMahasiswa = new DataGridView
            {
                Bounds = new Rectangle(12, 204, 820, 265),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ContextMenuStrip = contextMenu
            };
            dgvMahasiswa.CellClick += (s, e) => SelectCurrentRow();
            dgvMahasiswa.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgvMahasiswa.ClearSelection();
                    dgvMahasiswa.Rows[e.RowIndex].Selected = true;
                    dgvMahasiswa.CurrentCell = dgvMahasiswa.Rows[e.RowIndex].Cells[0];
                }
            };

            this.Controls.AddRange(new Control[] { grpInput, lblCari, txtCari, dgvMahasiswa });
        }

        private void LoadJurusanCombo()
        {
            cmbJurusan.DataSource = _jurusanRepo.GetAll();
            cmbJurusan.DisplayMember = "NamaJurusan";
            cmbJurusan.ValueMember = "Id";
        }

        private void LoadData(string keyword = "")
        {
            dgvMahasiswa.DataSource = _mhsRepo.GetAll(keyword);
            if (dgvMahasiswa.Columns["Id"] != null) dgvMahasiswa.Columns["Id"].Visible = false;
            if (dgvMahasiswa.Columns["JurusanId"] != null) dgvMahasiswa.Columns["JurusanId"].Visible = false;
        }

        private void SelectCurrentRow()
        {
            if (dgvMahasiswa.CurrentRow == null) return;
            var m = dgvMahasiswa.CurrentRow.DataBoundItem as Mahasiswa;
            if (m == null) return;

            _selectedId = m.Id;
            txtNim.Text = m.Nim;
            txtNama.Text = m.NamaMahasiswa;
            cmbJurusan.SelectedValue = m.JurusanId;
            numAngkatan.Value = m.Angkatan;
            cmbStatus.SelectedItem = m.Status;

            btnSimpan.Enabled = false;
            btnUbah.Enabled = true;
            btnHapus.Enabled = true;
        }

        private void ResetForm()
        {
            _selectedId = 0;
            txtNim.Clear();
            txtNama.Clear();
            if (cmbJurusan.Items.Count > 0) cmbJurusan.SelectedIndex = 0;
            numAngkatan.Value = 2024;
            cmbStatus.SelectedIndex = 0;

            btnSimpan.Enabled = true;
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
            txtNim.Focus();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtNim.Text) || string.IsNullOrWhiteSpace(txtNama.Text) || cmbJurusan.SelectedValue == null)
            {
                MessageBox.Show("NIM, Nama Mahasiswa, dan Jurusan wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                _mhsRepo.Insert(new Mahasiswa
                {
                    Nim = txtNim.Text,
                    NamaMahasiswa = txtNama.Text,
                    JurusanId = (int)cmbJurusan.SelectedValue,
                    Angkatan = (int)numAngkatan.Value,
                    Status = cmbStatus.SelectedItem.ToString()
                });
                LoadData(txtCari.Text);
                ResetForm();
                MessageBox.Show("Data mahasiswa berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUbah_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0 || !ValidateInput()) return;
            try
            {
                _mhsRepo.Update(new Mahasiswa
                {
                    Id = _selectedId,
                    Nim = txtNim.Text,
                    NamaMahasiswa = txtNama.Text,
                    JurusanId = (int)cmbJurusan.SelectedValue,
                    Angkatan = (int)numAngkatan.Value,
                    Status = cmbStatus.SelectedItem.ToString()
                });
                LoadData(txtCari.Text);
                ResetForm();
                MessageBox.Show("Data mahasiswa berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;
            var confirm = MessageBox.Show("Hapus data mahasiswa terpilih?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    _mhsRepo.Delete(_selectedId);
                    LoadData(txtCari.Text);
                    ResetForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Gagal menghapus data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
