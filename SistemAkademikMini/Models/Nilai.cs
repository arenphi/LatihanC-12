namespace SistemAkademikMini.Models
{
    public class Nilai
    {
        public int Id { get; set; }
        public int MahasiswaId { get; set; }
        public string Nim { get; set; }
        public string NamaMahasiswa { get; set; }
        public int MataKuliahId { get; set; }
        public string KodeMk { get; set; }
        public string NamaMk { get; set; }
        public double NilaiTugas { get; set; }
        public double NilaiUts { get; set; }
        public double NilaiUas { get; set; }
        public double NilaiAkhir { get; set; }
        public string Grade { get; set; }
    }
}
