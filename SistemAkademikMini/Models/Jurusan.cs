namespace SistemAkademikMini.Models
{
    public class Jurusan
    {
        public int Id { get; set; }
        public string KodeJurusan { get; set; }
        public string NamaJurusan { get; set; }
        public string Jenjang { get; set; }

        public override string ToString()
        {
            return $"{KodeJurusan} - {NamaJurusan} ({Jenjang})";
        }
    }
}
