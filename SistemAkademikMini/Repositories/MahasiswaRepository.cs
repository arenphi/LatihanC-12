using System.Collections.Generic;
using MySqlConnector;
using SistemAkademikMini.Config;
using SistemAkademikMini.Models;

namespace SistemAkademikMini.Repositories
{
    public class MahasiswaRepository
    {
        public List<Mahasiswa> GetAll(string keyword = "")
        {
            var list = new List<Mahasiswa>();
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT m.id, m.nim, m.nama_mahasiswa, m.jurusan_id,
                                      j.nama_jurusan, m.angkatan, m.status
                               FROM mahasiswa m
                               INNER JOIN jurusan j ON m.jurusan_id = j.id
                               WHERE m.nim LIKE @kw OR m.nama_mahasiswa LIKE @kw OR j.nama_jurusan LIKE @kw
                               ORDER BY m.nim ASC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Mahasiswa
                            {
                                Id = reader.GetInt32("id"),
                                Nim = reader.GetString("nim"),
                                NamaMahasiswa = reader.GetString("nama_mahasiswa"),
                                JurusanId = reader.GetInt32("jurusan_id"),
                                NamaJurusan = reader.GetString("nama_jurusan"),
                                Angkatan = reader.GetInt32("angkatan"),
                                Status = reader.GetString("status")
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Insert(Mahasiswa m)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO mahasiswa (nim, nama_mahasiswa, jurusan_id, angkatan, status)
                               VALUES (@nim, @nama, @jurusanId, @angkatan, @status)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nim", m.Nim.Trim());
                    cmd.Parameters.AddWithValue("@nama", m.NamaMahasiswa.Trim());
                    cmd.Parameters.AddWithValue("@jurusanId", m.JurusanId);
                    cmd.Parameters.AddWithValue("@angkatan", m.Angkatan);
                    cmd.Parameters.AddWithValue("@status", m.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Mahasiswa m)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE mahasiswa
                               SET nim = @nim, nama_mahasiswa = @nama, jurusan_id = @jurusanId,
                                   angkatan = @angkatan, status = @status
                               WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", m.Id);
                    cmd.Parameters.AddWithValue("@nim", m.Nim.Trim());
                    cmd.Parameters.AddWithValue("@nama", m.NamaMahasiswa.Trim());
                    cmd.Parameters.AddWithValue("@jurusanId", m.JurusanId);
                    cmd.Parameters.AddWithValue("@angkatan", m.Angkatan);
                    cmd.Parameters.AddWithValue("@status", m.Status);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM mahasiswa WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
