-- ==========================================================
-- SKRIP SQL DATABASE: SISTEM AKADEMIK MINI (MySQL / XAMPP)
-- ==========================================================

CREATE DATABASE IF NOT EXISTS db_akademik_mini
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE db_akademik_mini;

DROP TABLE IF EXISTS nilai;
DROP TABLE IF EXISTS mahasiswa;
DROP TABLE IF EXISTS mata_kuliah;
DROP TABLE IF EXISTS jurusan;
DROP TABLE IF EXISTS pengguna;

CREATE TABLE pengguna (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash CHAR(64) NOT NULL,
    nama_lengkap VARCHAR(100) NOT NULL,
    role ENUM('Admin', 'Dosen') NOT NULL DEFAULT 'Dosen'
) ENGINE=InnoDB;

CREATE TABLE jurusan (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kode_jurusan VARCHAR(15) NOT NULL UNIQUE,
    nama_jurusan VARCHAR(100) NOT NULL,
    jenjang ENUM('D3', 'S1', 'S2') NOT NULL DEFAULT 'S1'
) ENGINE=InnoDB;

CREATE TABLE mahasiswa (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nim VARCHAR(20) NOT NULL UNIQUE,
    nama_mahasiswa VARCHAR(100) NOT NULL,
    jurusan_id INT NOT NULL,
    angkatan INT NOT NULL,
    status ENUM('Aktif', 'Cuti', 'Lulus') NOT NULL DEFAULT 'Aktif',
    CONSTRAINT fk_mahasiswa_jurusan
        FOREIGN KEY (jurusan_id) REFERENCES jurusan(id)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE mata_kuliah (
    id INT AUTO_INCREMENT PRIMARY KEY,
    kode_mk VARCHAR(15) NOT NULL UNIQUE,
    nama_mk VARCHAR(100) NOT NULL,
    sks INT NOT NULL,
    semester INT NOT NULL
) ENGINE=InnoDB;

CREATE TABLE nilai (
    id INT AUTO_INCREMENT PRIMARY KEY,
    mahasiswa_id INT NOT NULL,
    mata_kuliah_id INT NOT NULL,
    nilai_tugas DOUBLE NOT NULL DEFAULT 0,
    nilai_uts DOUBLE NOT NULL DEFAULT 0,
    nilai_uas DOUBLE NOT NULL DEFAULT 0,
    nilai_akhir DOUBLE NOT NULL DEFAULT 0,
    grade CHAR(2) NOT NULL,
    CONSTRAINT uq_nilai_mhs_mk UNIQUE (mahasiswa_id, mata_kuliah_id),
    CONSTRAINT fk_nilai_mahasiswa
        FOREIGN KEY (mahasiswa_id) REFERENCES mahasiswa(id)
        ON UPDATE CASCADE
        ON DELETE CASCADE,
    CONSTRAINT fk_nilai_matakuliah
        FOREIGN KEY (mata_kuliah_id) REFERENCES mata_kuliah(id)
        ON UPDATE CASCADE
        ON DELETE RESTRICT
) ENGINE=InnoDB;

-- Akun Default:
-- 1) admin / admin123 (Role: Admin)
-- 2) dosen / dosen123 (Role: Dosen)
INSERT INTO pengguna (username, password_hash, nama_lengkap, role) VALUES
('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 'Administrator Akademik', 'Admin'),
('dosen', '6a43336baf50915c0042ba1ccecc7c75072763569bf8ad735bd7f6b4419ceb67', 'Dosen Pengampu TI', 'Dosen');

INSERT INTO jurusan (kode_jurusan, nama_jurusan, jenjang) VALUES
('TI', 'Teknik Informatika', 'S1'),
('SI', 'Sistem Informasi', 'S1'),
('MI', 'Manajemen Informatika', 'D3');

INSERT INTO mahasiswa (nim, nama_mahasiswa, jurusan_id, angkatan, status) VALUES
('312410278', 'Reynaldi Nugraha Putra', 1, 2024, 'Aktif'),
('312410279', 'Alya Rahmawati', 1, 2024, 'Aktif'),
('312410280', 'Dimas Pratama', 2, 2024, 'Aktif');

INSERT INTO mata_kuliah (kode_mk, nama_mk, sks, semester) VALUES
('TIF501', 'Pemrograman Visual C#', 3, 5),
('TIF502', 'Basis Data Lanjut', 3, 5),
('TIF503', 'Arsitektur Perangkat Lunak', 3, 5);

INSERT INTO nilai (mahasiswa_id, mata_kuliah_id, nilai_tugas, nilai_uts, nilai_uas, nilai_akhir, grade) VALUES
(1, 1, 90, 88, 92, 90.2, 'A'),
(2, 1, 82, 78, 80, 80.0, 'B');
