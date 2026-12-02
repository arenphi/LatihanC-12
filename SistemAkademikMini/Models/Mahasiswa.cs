namespace SistemAkademikMini.Models
{
    public class Mahasiswa
    {
        public int Id { get; set; }
        public string Nim { get; set; }
        public string NamaMahasiswa { get; set; }
        public int JurusanId { get; set; }
        public string NamaJurusan { get; set; }
        public int Angkatan { get; set; }
        public string Status { get; set; }

        public override string ToString()
        {
            return $"{Nim} - {NamaMahasiswa}";
        }
    }
}
