using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SistemAkademikMini.Models;

namespace SistemAkademikMini.Forms
{
    public class FormNilaiDialog : Form
    {
        public Nilai HasilNilai { get; private set; }

        private readonly List<Mahasiswa> _listMahasiswa;
        private readonly List<MataKuliah> _listMataKuliah;
        private readonly Nilai _existingData;

        private ComboBox cmbMahasiswa;
        private ComboBox cmbMataKuliah;
        private NumericUpDown numTugas;
        private NumericUpDown numUts;
        private NumericUpDown numUas;
        private Label lblPreviewAkhir;
        private Button btnSimpan;
        private Button btnBatal;

        public FormNilaiDialog(List<Mahasiswa> listMahasiswa, List<MataKuliah> listMataKuliah)
            : this(listMahasiswa, listMataKuliah, null)
        {
        }

        public FormNilaiDialog(List<Mahasiswa> listMahasiswa, List<MataKuliah> listMataKuliah, Nilai existingData)
        {
            _listMahasiswa = listMahasiswa;
            _listMataKuliah = listMataKuliah;
            _existingData = existingData;

            InitializeUI();
            PopulateFields();
        }

        private void InitializeUI()
        {
            this.Text = _existingData == null ? "Input Nilai Mahasiswa (Dialog)" : "Edit Nilai Mahasiswa (Dialog)";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Size = new Size(440, 360);
            this.Font = new Font("Segoe UI", 9.5f);

            var lblMhs = new Label { Text = "Mahasiswa:", Bounds = new Rectangle(20, 20, 120, 22) };
            cmbMahasiswa = new ComboBox
            {
                Bounds = new Rectangle(20, 44, 380, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var lblMk = new Label { Text = "Mata Kuliah:", Bounds = new Rectangle(20, 80, 120, 22) };
            cmbMataKuliah = new ComboBox
            {
                Bounds = new Rectangle(20, 104, 380, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            var lblTugas = new Label { Text = "Nilai Tugas (30%):", Bounds = new Rectangle(20, 145, 115, 22) };
            numTugas = new NumericUpDown { Bounds = new Rectangle(20, 169, 110, 26), Minimum = 0, Maximum = 100, DecimalPlaces = 1 };

            var lblUts = new Label { Text = "Nilai UTS (30%):", Bounds = new Rectangle(155, 145, 115, 22) };
            numUts = new NumericUpDown { Bounds = new Rectangle(155, 169, 110, 26), Minimum = 0, Maximum = 100, DecimalPlaces = 1 };

            var lblUas = new Label { Text = "Nilai UAS (40%):", Bounds = new Rectangle(290, 145, 115, 22) };
            numUas = new NumericUpDown { Bounds = new Rectangle(290, 169, 110, 26), Minimum = 0, Maximum = 100, DecimalPlaces = 1 };

            numTugas.ValueChanged += (s, e) => HitungPreview();
            numUts.ValueChanged += (s, e) => HitungPreview();
            numUas.ValueChanged += (s, e) => HitungPreview();

            lblPreviewAkhir = new Label
            {
                Text = "Nilai Akhir: 0.00 | Grade: E",
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 42, 68),
                Bounds = new Rectangle(20, 215, 380, 28)
            };

            btnSimpan = new Button
            {
                Text = "Simpan Nilai",
                Bounds = new Rectangle(200, 265, 105, 34),
                BackColor = Color.FromArgb(24, 42, 68),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSimpan.Click += BtnSimpan_Click;

            btnBatal = new Button
            {
                Text = "Batal",
                Bounds = new Rectangle(312, 265, 88, 34)
            };
            btnBatal.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            this.AcceptButton = btnSimpan;
            this.CancelButton = btnBatal;

            this.Controls.AddRange(new Control[]
            {
                lblMhs, cmbMahasiswa, lblMk, cmbMataKuliah,
                lblTugas, numTugas, lblUts, numUts, lblUas, numUas,
                lblPreviewAkhir, btnSimpan, btnBatal
            });
        }

        private void PopulateFields()
        {
            cmbMahasiswa.DataSource = _listMahasiswa;
            cmbMahasiswa.DisplayMember = "NamaMahasiswa";
            cmbMahasiswa.ValueMember = "Id";

            cmbMataKuliah.DataSource = _listMataKuliah;
            cmbMataKuliah.DisplayMember = "NamaMk";
            cmbMataKuliah.ValueMember = "Id";

            if (_existingData != null)
            {
                cmbMahasiswa.SelectedValue = _existingData.MahasiswaId;
                cmbMataKuliah.SelectedValue = _existingData.MataKuliahId;
                numTugas.Value = (decimal)_existingData.NilaiTugas;
                numUts.Value = (decimal)_existingData.NilaiUts;
                numUas.Value = (decimal)_existingData.NilaiUas;
            }

            HitungPreview();
        }

        private (double akhir, string grade) CalculateFinalGrade()
        {
            double tugas = (double)numTugas.Value;
            double uts = (double)numUts.Value;
            double uas = (double)numUas.Value;

            double akhir = Math.Round((0.3 * tugas) + (0.3 * uts) + (0.4 * uas), 2);
            string grade = akhir >= 85 ? "A"
                         : akhir >= 75 ? "B"
                         : akhir >= 60 ? "C"
                         : akhir >= 50 ? "D" : "E";
            return (akhir, grade);
        }

        private void HitungPreview()
        {
            var (akhir, grade) = CalculateFinalGrade();
            lblPreviewAkhir.Text = $"Nilai Akhir: {akhir:F2}  |  Grade: {grade}";
        }

        private void BtnSimpan_Click(object sender, EventArgs e)
        {
            if (cmbMahasiswa.SelectedValue == null || cmbMataKuliah.SelectedValue == null)
            {
                MessageBox.Show("Pilih Mahasiswa dan Mata Kuliah terlebih dahulu!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (akhir, grade) = CalculateFinalGrade();

            HasilNilai = new Nilai
            {
                Id = _existingData?.Id ?? 0,
                MahasiswaId = (int)cmbMahasiswa.SelectedValue,
                MataKuliahId = (int)cmbMataKuliah.SelectedValue,
                NilaiTugas = (double)numTugas.Value,
                NilaiUts = (double)numUts.Value,
                NilaiUas = (double)numUas.Value,
                NilaiAkhir = akhir,
                Grade = grade
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
