# DOKUMENTASI LATIHAN BAB 12 C# WINFORMS
## Bagian B (Soal Isian Singkat), Bagian C (Latihan Pemrograman), & Bagian D (Tugas Proyek)

**Nama:** Reynaldi Nugraha Putra (NIM: 312410278)  
**Program Studi:** Teknik Informatika — Universitas Pelita Bangsa  

---

## Bagian B: Jawaban Soal Isian Singkat

1. **Perbedaan `Show()` dan `ShowDialog()`**
   - **Interaksi Pengguna:** `Show()` membuka form secara *modeless* sehingga pengguna tetap bebas berpindah fokus ke form lain. `ShowDialog()` membuka form secara *modal* yang memblokir interaksi ke form induk hingga dialog ditutup.
   - **Eksekusi Kode:** `Show()` langsung mengeksekusi baris kode berikutnya tanpa menunggu form ditutup. `ShowDialog()` menjeda eksekusi kode pemanggil sampai form dialog mengembalikan `DialogResult`.
   - **Pembuangan Objek (*Disposal*):** Form yang dibuka dengan `Show()` otomatis di-*dispose* saat ditutup (`Close()`). Form yang dibuka dengan `ShowDialog()` tidak otomatis di-*dispose* agar properti hasilnya tetap dapat dibaca, sehingga wajib dibungkus blok `using (...)`.

2. **Empat Cara Mengirim Data Antar-Form**
   - **Konstruktor Berparameter:** Cocok untuk mengirim data awal/wajib saat form baru diinstansiasi (misalnya mengirim objek `Nilai` terpilih ke `FormNilaiDialog`).
   - **Properti Publik (`public get/set`):** Cocok untuk mengambil nilai kembalian dari form dialog setelah `ShowDialog() == DialogResult.OK`.
   - **Event & Delegate:** Cocok untuk komunikasi *real-time* atau sinkronisasi pembaruan data dari form anak ke form induk tanpa ketergantungan erat.
   - **Static Session / Shared Context (`SessionManager`):** Cocok untuk data global lintas seluruh form selama aplikasi berjalan, seperti identitas dan peran pengguna yang sedang login.

3. **Perbandingan Navigasi MDI vs `Panel + UserControl`**
   - **MDI (`IsMdiContainer = true`):**
     - *Kelebihan:* Mendukung tata letak multi-jendela otomatis (`Cascade`, `TileHorizontal`, `TileVertical`) dan pengelolaan `MdiChildren` bawaan.
     - *Kekurangan:* Tampilan jendela klasik terbatas pada gaya Windows standar dan sulit dikustomisasi secara modern.
   - **`Panel + UserControl`:**
     - *Kelebihan:* Tampilan modern fleksibel (gaya *dashboard* web/SPA) tanpa batas bingkai jendela anak.
     - *Kekurangan:* Harus mengelola siklus hidup, riwayat navigasi, dan tata letak multi-tampilan secara manual.

4. **Mengapa Konfirmasi Keluar Memeriksa `e.CloseReason == CloseReason.UserClosing`?**
   - Agar dialog konfirmasi ("Apakah Anda yakin ingin keluar?") hanya muncul ketika pengguna sendiri yang menutup form (tombol `X`, `Alt+F4`, atau `this.Close()`), dan tidak menahan proses saat Windows melakukan *shutdown* (`WindowsShutDown`), *Task Manager* (`TaskManagerClosing`), atau proses *auto-logout* terprogram.

5. **Mengapa Menyembunyikan Menu Berdasarkan Peran Belum Cukup?**
   - Menyembunyikan atau menonaktifkan tombol/menu (`Visible = false` / `Enabled = false`) hanya mengamankan lapisan antarmuka (UI). Jika suatu method dipanggil lewat *shortcut*, refleksi, atau alur kode lain, aksi sensitif tetap bisa berjalan. Oleh karena itu, perlu ditambahkan **validasi hak akses di lapisan logika/method (`SessionManager.IsAdmin`)** serta pembatasan query/otorisasi di sisi repository/database.

---

## Bagian C: Pemetaan Implementasi Latihan Pemrograman (Soal 1–5)

1. **`FormTentang` Kustom (`Forms/FormTentang.cs`):** Menampilkan nama aplikasi, `Application.ProductVersion`, nama pembuat, dan tombol Tutup; dipanggil via `Bantuan -> Tentang Aplikasi` (`F1`) dengan `ShowDialog()`.
2. **Menu Tema Saling Eksklusif (`Forms/FormMain.cs`):** Menu `Tampilan -> Tema (Terang / Gelap / Biru)` dengan tanda centang (`Checked`) saling eksklusif yang mengubah warna `BackColor` area `MdiClient` serta `StatusStrip`.
3. **Form Ganti Password Modal (`Forms/FormGantiPassword.cs`):** Memvalidasi password lama terhadap hash SHA-256 aktif, memvalidasi panjang & konfirmasi password baru dengan `ErrorProvider`, lalu memperbarui kolom `password_hash` di MySQL.
4. **Form Kelola Pengguna Khusus Admin (`Forms/FormKelolaPengguna.cs`):** Menyediakan CRUD tabel `pengguna`, reset password, dan blokir penghapusan akun yang sedang login (`_selectedId == SessionManager.CurrentUser.Id`).
5. **Fitur Auto-Logout (`Utils/IdleActivityFilter.cs` & `Forms/FormIdleWarning.cs`):** Memantau aktivitas keyboard/mouse via `IMessageFilter`; jika idle selama 5 menit (300 detik), memunculkan peringatan hitung mundur 30 detik sebelum otomatis logout.

---

## Bagian D: Diagram Alur Navigasi & Tabel Hasil Uji (14 Skenario)

```mermaid
flowchart TD
    A[Program.cs] --> B[FormSplash]
    B --> C[FormLogin]
    C -->|Batal| Z[Keluar Aplikasi]
    C -->|Login Sukses| D[FormMain MDI]
    D -->|Admin| E[FormJurusan / FormMahasiswa / FormMataKuliah / FormKelolaPengguna]
    D -->|Admin & Dosen| F[FormNilai]
    F -->|Dialog| G[FormNilaiDialog]
    D -->|Akun| H[FormGantiPassword / Ganti Pengguna]
    D -->|Idle 5 Menit| I[FormIdleWarning 30 Detik]
    I -->|Waktu Habis| C
    D -->|Tutup UserClosing| J{Konfirmasi Keluar}
    J -->|Yes| Z
```

| No | Modul / Fitur | Skenario Uji | Input / Langkah Pengujian | Hasil Diharapkan | Status |
| :--- | :--- | :--- | :--- | :--- | :--- |
| 1 | Splash Screen | Menjalankan aplikasi | Jalankan `SistemAkademikMini.exe` | `FormSplash` tampil lalu membuka `FormLogin` | Valid |
| 2 | Login | Password salah | Input `admin` / `salah` | Muncul pesan error dan tetap di `FormLogin` | Valid |
| 3 | Login & RBAC | Login sebagai Admin | Input `admin` / `admin123` | Menu `Master Data` & `Kelola Pengguna` tampil | Valid |
| 4 | Login & RBAC | Login sebagai Dosen | Input `dosen` / `dosen123` | Menu `Master Data` disembunyikan, tombol `Hapus` nilai nonaktif | Valid |
| 5 | Single Instance | Buka form master 2x | Klik `Data Jurusan` dua kali | Hanya 1 jendela `FormJurusan` terbuka | Valid |
| 6 | CRUD Master | Tambah, Ubah, Hapus | Uji input, edit, dan hapus pada Jurusan, Mahasiswa, Mata Kuliah | Data tersimpan dan sinkron di MySQL XAMPP | Valid |
| 7 | Dialog Nilai | Input & Edit via Dialog | Klik `+ Input Nilai (Dialog)` & `Edit Nilai (Dialog)` | Data dikirim lewat konstruktor dan kembali via `HasilNilai` + `DialogResult.OK` | Valid |
| 8 | ContextMenuStrip | Klik kanan grid | Klik kanan baris tabel lalu pilih `Edit` / `Refresh` | Baris terpilih otomatis dan aksi dieksekusi | Valid |
| 9 | Tema MDI | Ubah Tema Terang/Gelap/Biru | Pilih menu `Tampilan -> Tema` | Centang eksklusif berpindah, `BackColor` MDI & `StatusStrip` berubah | Valid |
| 10 | Ganti Password | Validasi `ErrorProvider` | Input password lama salah / konfirmasi beda | Ikon `ErrorProvider` muncul; jika valid, hash di MySQL terbarui | Valid |
| 11 | Kelola Pengguna | Cegah hapus akun sendiri | Pilih akun yang sedang login lalu klik `Hapus User` | Muncul peringatan keamanan dan penghapusan dibatalkan | Valid |
| 12 | Auto-Logout | Idle 5 menit + 30 detik | Biarkan aplikasi tanpa input keyboard/mouse selama 5 menit | Muncul `FormIdleWarning` 30 detik lalu otomatis logout ke `FormLogin` | Valid |
| 13 | Menu Jendela & Tentang | Cascade/Tile/Tutup Semua & F1 | Buka 2 jendela lalu pilih `Cascade`, `Tutup Semua`, dan `F1` | Tata letak berubah sesuai pilihan dan `FormTentang` tampil modal | Valid |
| 14 | FormClosing | Konfirmasi keluar | Klik tombol `X` pada `FormMain` | Muncul dialog konfirmasi `UserClosing` | Valid |
