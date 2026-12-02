using System.Collections.Generic;
using MySqlConnector;
using SistemAkademikMini.Config;
using SistemAkademikMini.Models;

namespace SistemAkademikMini.Repositories
{
    public class MataKuliahRepository
    {
        public List<MataKuliah> GetAll(string keyword = "")
        {
            var list = new List<MataKuliah>();
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT id, kode_mk, nama_mk, sks, semester
                               FROM mata_kuliah
                               WHERE kode_mk LIKE @kw OR nama_mk LIKE @kw
                               ORDER BY semester ASC, kode_mk ASC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new MataKuliah
                            {
                                Id = reader.GetInt32("id"),
                                KodeMk = reader.GetString("kode_mk"),
                                NamaMk = reader.GetString("nama_mk"),
                                Sks = reader.GetInt32("sks"),
                                Semester = reader.GetInt32("semester")
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Insert(MataKuliah mk)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO mata_kuliah (kode_mk, nama_mk, sks, semester)
                               VALUES (@kode, @nama, @sks, @semester)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kode", mk.KodeMk.Trim());
                    cmd.Parameters.AddWithValue("@nama", mk.NamaMk.Trim());
                    cmd.Parameters.AddWithValue("@sks", mk.Sks);
                    cmd.Parameters.AddWithValue("@semester", mk.Semester);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(MataKuliah mk)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE mata_kuliah
                               SET kode_mk = @kode, nama_mk = @nama, sks = @sks, semester = @semester
                               WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", mk.Id);
                    cmd.Parameters.AddWithValue("@kode", mk.KodeMk.Trim());
                    cmd.Parameters.AddWithValue("@nama", mk.NamaMk.Trim());
                    cmd.Parameters.AddWithValue("@sks", mk.Sks);
                    cmd.Parameters.AddWithValue("@semester", mk.Semester);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM mata_kuliah WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
