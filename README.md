# Latihan Bab 12 C# Windows Forms & Tugas Proyek (MySQL XAMPP)

Repository ini berisi implementasi lengkap **Latihan Bab 12 Pemrograman Visual C# (.NET 8.0 Windows Forms)** yang mencakup:
- **Bagian B**: Jawaban Soal Isian Singkat 1–5 (`docs/Jawaban_Bagian_B_dan_Laporan_Proyek.md`).
- **Bagian C**: Latihan Pemrograman 1–5 (`FormTentang`, Tema MDI Terang/Gelap/Biru, `FormGantiPassword` + `ErrorProvider`, `FormKelolaPengguna` khusus Admin, dan Auto-Logout 5 menit idle + peringatan 30 detik).
- **Bagian D**: Tugas Proyek Aplikasi Desktop Terpadu **Sistem Akademik Mini** dengan arsitektur **Model–Repository** dan database **MySQL (XAMPP)**.

## Cara Menjalankan & Push ke GitHub

1. **Impor Database MySQL XAMPP**
   - Jalankan **Apache** dan **MySQL** pada XAMPP Control Panel.
   - Buka `http://localhost/phpmyadmin` dan impor file `database/db_akademik_mini.sql`.
2. **Jalankan Proyek C#**
   - Buka `LatihanC-12.sln` di **Visual Studio 2022** lalu tekan **F5**, atau jalankan lewat terminal:
     ```bash
     dotnet run --project SistemAkademikMini/SistemAkademikMini.csproj
     ```
3. **Push ke Repository GitHub (`https://github.com/arenphi/LatihanC-12.git`)**
   - Jalankan skrip PowerShell `push_to_github.ps1` di folder root proyek:
     ```powershell
     powershell -ExecutionPolicy Bypass -File .\push_to_github.ps1
     ```

## Akun Uji Coba Default
| Peran | Username | Password | Hak Akses |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `admin123` | Akses penuh Master Data, Kelola Pengguna, & Nilai |
| **Dosen** | `dosen` | `dosen123` | Hanya Input & Edit Nilai |
