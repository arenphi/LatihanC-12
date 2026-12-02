using System;
using System.Drawing;
using System.Windows.Forms;
using SistemAkademikMini.Models;
using SistemAkademikMini.Repositories;
using SistemAkademikMini.Utils;

namespace SistemAkademikMini.Forms
{
    public class FormNilai : Form
    {
        private readonly NilaiRepository _nilaiRepo = new NilaiRepository();
        private readonly MahasiswaRepository _mhsRepo = new MahasiswaRepository();
        private readonly MataKuliahRepository _mkRepo = new MataKuliahRepository();

        private TextBox txtCari;
        private Button btnTambahDialog;
        private Button btnEditDialog;
        private Button btnHapus;
        private DataGridView dgvNilai;
        private ContextMenuStrip contextMenu;

        public FormNilai()
        {
            InitializeUI();
            ApplyRoleRestrictions();
            LoadData();
        }

        private void InitializeUI()
        {
            this.Text = "Data Nilai Mahasiswa";
            this.Size = new Size(920, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5f);

            var lblCari = new Label { Text = "Cari Mahasiswa / MK:", Bounds = new Rectangle(14, 18, 140, 22) };
            txtCari = new TextBox { Bounds = new Rectangle(158, 15, 250, 26) };
            txtCari.TextChanged += (s, e) => LoadData(txtCari.Text);

            btnTambahDialog = new Button
            {
                Text = "+ Input Nilai (Dialog)",
                Bounds = new Rectangle(430, 13, 155, 32),
                BackColor = Color.FromArgb(24, 42, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnTambahDialog.Click += BtnTambahDialog_Click;

            btnEditDialog = new Button
            {
                Text = "Edit Nilai (Dialog)",
                Bounds = new Rectangle(595, 13, 145, 32)
            };
            btnEditDialog.Click += BtnEditDialog_Click;

            btnHapus = new Button
            {
                Text = "Hapus Nilai",
                Bounds = new Rectangle(750, 13, 110, 32),
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnHapus.Click += BtnHapus_Click;

            contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Edit Nilai via Dialog", null, BtnEditDialog_Click);
            var itemCtxHapus = new ToolStripMenuItem("Hapus Nilai", null, BtnHapus_Click);
            itemCtxHapus.Enabled = SessionManager.IsAdmin;
            contextMenu.Items.Add(itemCtxHapus);
            contextMenu.Items.Add("Refresh Data", null, (s, e) => LoadData(txtCari.Text));

            dgvNilai = new DataGridView
            {
                Bounds = new Rectangle(12, 56, 880, 395),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ContextMenuStrip = contextMenu
            };
            dgvNilai.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgvNilai.ClearSelection();
                    dgvNilai.Rows[e.RowIndex].Selected = true;
                    dgvNilai.CurrentCell = dgvNilai.Rows[e.RowIndex].Cells[0];
                }
            };

            this.Controls.AddRange(new Control[]
            {
                lblCari, txtCari, btnTambahDialog, btnEditDialog, btnHapus, dgvNilai
            });
        }

        private void ApplyRoleRestrictions()
        {
            btnHapus.Enabled = SessionManager.IsAdmin;
        }

        private void LoadData(string keyword = "")
        {
            dgvNilai.DataSource = _nilaiRepo.GetAll(keyword);
            if (dgvNilai.Columns["Id"] != null) dgvNilai.Columns["Id"].Visible = false;
            if (dgvNilai.Columns["MahasiswaId"] != null) dgvNilai.Columns["MahasiswaId"].Visible = false;
            if (dgvNilai.Columns["MataKuliahId"] != null) dgvNilai.Columns["MataKuliahId"].Visible = false;
        }

        private void BtnTambahDialog_Click(object sender, EventArgs e)
        {
            var listMhs = _mhsRepo.GetAll();
            var listMk = _mkRepo.GetAll();

            using (var dlg = new FormNilaiDialog(listMhs, listMk))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.HasilNilai != null)
                {
                    try
                    {
                        _nilaiRepo.Insert(dlg.HasilNilai);
                        LoadData(txtCari.Text);
                        MessageBox.Show("Nilai baru berhasil disimpan.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal menyimpan nilai: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnEditDialog_Click(object sender, EventArgs e)
        {
            if (dgvNilai.CurrentRow == null)
            {
                MessageBox.Show("Pilih baris nilai yang ingin diubah.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selected = dgvNilai.CurrentRow.DataBoundItem as Nilai;
            if (selected == null) return;

            var listMhs = _mhsRepo.GetAll();
            var listMk = _mkRepo.GetAll();

            using (var dlg = new FormNilaiDialog(listMhs, listMk, selected))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.HasilNilai != null)
                {
                    try
                    {
                        _nilaiRepo.Update(dlg.HasilNilai);
                        LoadData(txtCari.Text);
                        MessageBox.Show("Nilai berhasil diperbarui.", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal memperbarui nilai: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnHapus_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Hanya Admin yang dapat menghapus data nilai.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvNilai.CurrentRow == null) return;
            var selected = dgvNilai.CurrentRow.DataBoundItem as Nilai;
            if (selected == null) return;

            var confirm = MessageBox.Show(
                $"Hapus nilai {selected.NamaMk} milik {selected.NamaMahasiswa}?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                _nilaiRepo.Delete(selected.Id);
                LoadData(txtCari.Text);
            }
        }
    }
}
