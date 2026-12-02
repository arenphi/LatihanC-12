namespace SistemAkademikMini.Models
{
    public class MataKuliah
    {
        public int Id { get; set; }
        public string KodeMk { get; set; }
        public string NamaMk { get; set; }
        public int Sks { get; set; }
        public int Semester { get; set; }

        public override string ToString()
        {
            return $"{KodeMk} - {NamaMk} ({Sks} SKS)";
        }
    }
}
