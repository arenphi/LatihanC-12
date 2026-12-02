using System;
using System.Drawing;
using System.Windows.Forms;
using SistemAkademikMini.Models;
using SistemAkademikMini.Repositories;

namespace SistemAkademikMini.Forms
{
    public class FormMataKuliah : Form
    {
        private readonly MataKuliahRepository _repo = new MataKuliahRepository();
        private int _selectedId = 0;

        private TextBox txtKode;
        private TextBox txtNama;
        private NumericUpDown numSks;
        private NumericUpDown numSemester;
        private TextBox txtCari;
        private Button btnSimpan;
        private Button btnUbah;
        private Button btnHapus;
        private Button btnReset;
        private DataGridView dgvMk;
        private ContextMenuStrip contextMenu;

        public FormMataKuliah()
        {
            InitializeUI();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Master Data Mata Kuliah";
            this.Size = new Size(780, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            var grpInput = new GroupBox
            {
                Text = "Form Input Mata Kuliah",
                Bounds = new Rectangle(12, 12, 740, 125)
            };

            var lblKode = new Label { Text = "Kode MK:", Bounds = new Rectangle(15, 28, 80, 22) };
            txtKode = new TextBox { Bounds = new Rectangle(15, 52, 110, 26) };

            var lblNama = new Label { Text = "Nama Mata Kuliah:", Bounds = new Rectangle(140, 28, 140, 22) };
            txtNama = new TextBox { Bounds = new Rectangle(140, 52, 240, 26) };

            var lblSks = new Label { Text = "SKS:", Bounds = new Rectangle(395, 28, 50, 22) };
            numSks = new NumericUpDown { Bounds = new Rectangle(395, 52, 60, 26), Minimum = 1, Maximum = 6, Value = 3 };

            var lblSemester = new Label { Text = "Semester:", Bounds = new Rectangle(470, 28, 70, 22) };
            numSemester = new NumericUpDown { Bounds = new Rectangle(470, 52, 65, 26), Minimum = 1, Maximum = 8, Value = 5 };

            btnSimpan = new Button { Text = "Tambah", Bounds = new Rectangle(555, 25, 80, 32), BackColor = Color.FromArgb(24, 42, 68), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnUbah = new Button { Text = "Ubah", Bounds = new Rectangle(642, 25, 80, 32), Enabled = false };
            btnHapus = new Button { Text = "Hapus", Bounds = new Rectangle(555, 65, 80, 32), Enabled = false, BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnReset = new Button { Text = "Reset", Bounds = new Rectangle(642, 65, 80, 32) };

            btnSimpan.Click += BtnSimpan_Click;
            btnUbah.Click += BtnUbah_Click;
            btnHapus.Click += BtnHapus_Click;
            btnReset.Click += (s, e) => ResetForm();

            grpInput.Controls.AddRange(new Control[]
            {
                lblKode, txtKode, lblNama, txtNama, lblSks, numSks, lblSemester, numSemester,
                btnSimpan, btnUbah, btnHapus, btnReset
            });

            var lblCari = new Label { Text = "Cari Mata Kuliah:", Bounds = new Rectangle(14, 152, 110, 22) };
            txtCari = new TextBox { Bounds = new Rectangle(128, 149, 250, 26) };
            txtCari.TextChanged += (s, e) => LoadData(txtCari.Text);

            contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Edit Mata Kuliah", null, (s, e) => SelectCurrentRow());
            contextMenu.Items.Add("Hapus Mata Kuliah", null, (s, e) => { SelectCurrentRow(); BtnHapus_Click(s, e); });
            contextMenu.Items.Add("Refresh", null, (s, e) => LoadData(txtCari.Text));

            dgvMk = new DataGridView
            {
                Bounds = new Rectangle(12, 184, 740, 245),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ContextMenuStrip = contextMenu
            };
            dgvMk.CellClick += (s, e) => SelectCurrentRow();
            dgvMk.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgvMk.ClearSelection();
                    dgvMk.Rows[e.RowIndex].Selected = true;
                    dgvMk.CurrentCell = dgvMk.Rows[e.RowIndex].Cells[0];
                }
            };

            this.Controls.AddRange(new Control[] { grpInput, lblCari, txtCari, dgvMk });
        }

        private void LoadData(string keyword = "")
        {
            dgvMk.DataSource = _repo.GetAll(keyword);
            if (dgvMk.Columns["Id"] != null) dgvMk.Columns["Id"].Visible = false;
        }

        private void SelectCurrentRow()
        {
            if (dgvMk.CurrentRow == null) return;
            var mk = dgvMk.CurrentRow.DataBoundItem as MataKuliah;
            if (mk == null) return;

            _selectedId = mk.Id;
            txtKode.Text = mk.KodeMk;
            txtNama.Text = mk.NamaMk;
            numSks.Value = mk.Sks;
            numSemester.Value = mk.Semester;

            btnSimpan.Enabled = false;
            btnUbah.Enabled = true;
            btnHapus.Enabled = true;
        }

        private void ResetForm()
        {
            _selectedId = 0;
            txtKode.Clear();
            txtNama.Clear();
            numSks.Value = 3;
            numSemester.Value = 5;

            btnSimpan.Enabled = true;
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
            txtKode.Focus();
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtKode.Text) || string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Kode dan Nama Mata Kuliah wajib diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            try
            {
                _repo.Insert(new MataKuliah
                {
                    KodeMk = txtKode.Text,
                    NamaMk = txtNama.Text,
                    Sks = (int)numSks.Value,
                    Semester = (int)numSemester.Value
                });
                LoadData(txtCari.Text);
                ResetForm();
                MessageBox.Show("Mata kuliah berhasil ditambahkan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                _repo.Update(new MataKuliah
                {
                    Id = _selectedId,
                    KodeMk = txtKode.Text,
                    NamaMk = txtNama.Text,
                    Sks = (int)numSks.Value,
                    Semester = (int)numSemester.Value
                });
                LoadData(txtCari.Text);
                ResetForm();
                MessageBox.Show("Mata kuliah berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengubah data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (_selectedId == 0) return;
            var confirm = MessageBox.Show("Hapus mata kuliah terpilih?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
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
                    MessageBox.Show("Gagal menghapus data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
