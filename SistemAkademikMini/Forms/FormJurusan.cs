using System;
using System.Drawing;
using System.Windows.Forms;
using SistemAkademikMini.Models;
using SistemAkademikMini.Repositories;

namespace SistemAkademikMini.Forms
{
    public class FormJurusan : Form
    {
        private readonly JurusanRepository _repo = new JurusanRepository();
        private int _selectedId = 0;

        private TextBox txtKode;
        private TextBox txtNama;
        private ComboBox cmbJenjang;
        private TextBox txtCari;
        private Button btnSimpan;
        private Button btnUbah;
        private Button btnHapus;
        private Button btnReset;
        private DataGridView dgvJurusan;
        private ContextMenuStrip contextMenu;

        public FormJurusan()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Master Data Jurusan";
            this.Size = new Size(760, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            var grpInput = new GroupBox
            {
                Text = "Form Input Jurusan",
                Bounds = new Rectangle(12, 12, 720, 120)
            };

            var lblKode = new Label { Text = "Kode Jurusan:", Bounds = new Rectangle(15, 28, 100, 22) };
            txtKode = new TextBox { Bounds = new Rectangle(15, 52, 120, 26) };

            var lblNama = new Label { Text = "Nama Jurusan:", Bounds = new Rectangle(150, 28, 120, 22) };
            txtNama = new TextBox { Bounds = new Rectangle(150, 52, 260, 26) };

            var lblJenjang = new Label { Text = "Jenjang:", Bounds = new Rectangle(425, 28, 80, 22) };
            cmbJenjang = new ComboBox
            {
                Bounds = new Rectangle(425, 52, 95, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbJenjang.Items.AddRange(new object[] { "D3", "S1", "S2" });
            cmbJenjang.SelectedIndex = 1;

            btnSimpan = new Button { Text = "Tambah", Bounds = new Rectangle(535, 25, 80, 32), BackColor = Color.FromArgb(24, 42, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnUbah = new Button { Text = "Ubah", Bounds = new Rectangle(622, 25, 80, 32), Enabled = false };
            btnHapus = new Button { Text = "Hapus", Bounds = new Rectangle(535, 65, 80, 32), Enabled = false, BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnReset = new Button { Text = "Reset", Bounds = new Rectangle(622, 65, 80, 32) };

            btnSimpan.Click += BtnSimpan_Click;
            btnUbah.Click += BtnUbah_Click;
            btnHapus.Click += BtnHapus_Click;
            btnReset.Click += (s, e) => ResetForm();

            grpInput.Controls.AddRange(new Control[]
            {
                lblKode, txtKode, lblNama, txtNama, lblJenjang, cmbJenjang,
                btnSimpan, btnUbah, btnHapus, btnReset
            });

            var lblCari = new Label { Text = "Cari Jurusan:", Bounds = new Rectangle(14, 146, 90, 22) };
            txtCari = new TextBox { Bounds = new Rectangle(108, 143, 250, 26) };
            txtCari.TextChanged += (s, e) => LoadData(txtCari.Text);

            contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Pilih untuk Edit", null, (s, e) => SelectCurrentRow());
            contextMenu.Items.Add("Hapus Baris Ini", null, (s, e) => { SelectCurrentRow(); BtnHapus_Click(s, e); });
            contextMenu.Items.Add("Refresh Data", null, (s, e) => LoadData(txtCari.Text));

            dgvJurusan = new DataGridView
            {
                Bounds = new Rectangle(12, 178, 720, 250),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ContextMenuStrip = contextMenu
            };
            dgvJurusan.CellClick += (s, e) => SelectCurrentRow();
            dgvJurusan.CellMouseDown += DgvJurusan_CellMouseDown;

            this.Controls.AddRange(new Control[] { grpInput, lblCari, txtCari, dgvJurusan });
        }

        private void DgvJurusan_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvJurusan.ClearSelection();
                dgvJurusan.Rows[e.RowIndex].Selected = true;
                dgvJurusan.CurrentCell = dgvJurusan.Rows[e.RowIndex].Cells[0];
            }
        }

        private void LoadData(string keyword = "")
        {
            dgvJurusan.DataSource = _repo.GetAll(keyword);
            if (dgvJurusan.Columns["Id"] != null) dgvJurusan.Columns["Id"].Visible = false;
        }

        private void SelectCurrentRow()
        {
            if (dgvJurusan.CurrentRow == null) return;
            var item = dgvJurusan.CurrentRow.DataBoundItem as Jurusan;
            if (item == null) return;

            _selectedId = item.Id;
            txtKode.Text = item.KodeJurusan;
            txtNama.Text = item.NamaJurusan;
            cmbJenjang.SelectedItem = item.Jenjang;

            btnSimpan.Enabled = false;
            btnUbah.Enabled = true;
            btnHapus.Enabled = true;
        }

        private void ResetForm()
        {
            _selectedId = 0;
            txtKode.Clear();
            txtNama.Clear();
            cmbJenjang.SelectedIndex = 1;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
            txtKode.Focus();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtKode.Text) || string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Kode dan Nama Jurusan wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                _repo.Insert(new Jurusan
                {
                    KodeJurusan = txtKode.Text,
                    NamaJurusan = txtNama.Text,
                    Jenjang = cmbJenjang.SelectedItem.ToString()
                });
                LoadData(txtCari.Text);
                ResetForm();
                MessageBox.Show("Data jurusan berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                _repo.Update(new Jurusan
                {
                    Id = _selectedId,
                    KodeJurusan = txtKode.Text,
                    NamaJurusan = txtNama.Text,
                    Jenjang = cmbJenjang.SelectedItem.ToString()
                });
                LoadData(txtCari.Text);
                ResetForm();
                MessageBox.Show("Data jurusan berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;
            var confirm = MessageBox.Show("Hapus data jurusan terpilih?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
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
                    MessageBox.Show("Gagal menghapus data (pastikan tidak dipakai mahasiswa): " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
