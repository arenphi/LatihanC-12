using System.Collections.Generic;
using MySqlConnector;
using SistemAkademikMini.Config;
using SistemAkademikMini.Models;

namespace SistemAkademikMini.Repositories
{
    public class NilaiRepository
    {
        public List<Nilai> GetAll(string keyword = "")
        {
            var list = new List<Nilai>();
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT n.id, n.mahasiswa_id, m.nim, m.nama_mahasiswa,
                                      n.mata_kuliah_id, mk.kode_mk, mk.nama_mk,
                                      n.nilai_tugas, n.nilai_uts, n.nilai_uas,
                                      n.nilai_akhir, n.grade
                               FROM nilai n
                               INNER JOIN mahasiswa m ON n.mahasiswa_id = m.id
                               INNER JOIN mata_kuliah mk ON n.mata_kuliah_id = mk.id
                               WHERE m.nim LIKE @kw OR m.nama_mahasiswa LIKE @kw OR mk.nama_mk LIKE @kw
                               ORDER BY m.nim ASC, mk.kode_mk ASC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Nilai
                            {
                                Id = reader.GetInt32("id"),
                                MahasiswaId = reader.GetInt32("mahasiswa_id"),
                                Nim = reader.GetString("nim"),
                                NamaMahasiswa = reader.GetString("nama_mahasiswa"),
                                MataKuliahId = reader.GetInt32("mata_kuliah_id"),
                                KodeMk = reader.GetString("kode_mk"),
                                NamaMk = reader.GetString("nama_mk"),
                                NilaiTugas = reader.GetDouble("nilai_tugas"),
                                NilaiUts = reader.GetDouble("nilai_uts"),
                                NilaiUas = reader.GetDouble("nilai_uas"),
                                NilaiAkhir = reader.GetDouble("nilai_akhir"),
                                Grade = reader.GetString("grade")
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Insert(Nilai n)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO nilai (mahasiswa_id, mata_kuliah_id, nilai_tugas, nilai_uts, nilai_uas, nilai_akhir, grade)
                               VALUES (@mhsId, @mkId, @tugas, @uts, @uas, @akhir, @grade)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@mhsId", n.MahasiswaId);
                    cmd.Parameters.AddWithValue("@mkId", n.MataKuliahId);
                    cmd.Parameters.AddWithValue("@tugas", n.NilaiTugas);
                    cmd.Parameters.AddWithValue("@uts", n.NilaiUts);
                    cmd.Parameters.AddWithValue("@uas", n.NilaiUas);
                    cmd.Parameters.AddWithValue("@akhir", n.NilaiAkhir);
                    cmd.Parameters.AddWithValue("@grade", n.Grade);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Nilai n)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE nilai
                               SET mahasiswa_id = @mhsId, mata_kuliah_id = @mkId,
                                   nilai_tugas = @tugas, nilai_uts = @uts, nilai_uas = @uas,
                                   nilai_akhir = @akhir, grade = @grade
                               WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", n.Id);
                    cmd.Parameters.AddWithValue("@mhsId", n.MahasiswaId);
                    cmd.Parameters.AddWithValue("@mkId", n.MataKuliahId);
                    cmd.Parameters.AddWithValue("@tugas", n.NilaiTugas);
                    cmd.Parameters.AddWithValue("@uts", n.NilaiUts);
                    cmd.Parameters.AddWithValue("@uas", n.NilaiUas);
                    cmd.Parameters.AddWithValue("@akhir", n.NilaiAkhir);
                    cmd.Parameters.AddWithValue("@grade", n.Grade);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM nilai WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
