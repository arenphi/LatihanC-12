namespace SistemAkademikMini.Models
{
    public class Pengguna
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string NamaLengkap { get; set; }
        public string Role { get; set; } // "Admin" atau "Dosen"
    }
}
