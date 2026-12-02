using System.Collections.Generic;
using MySqlConnector;
using SistemAkademikMini.Config;
using SistemAkademikMini.Models;

namespace SistemAkademikMini.Repositories
{
    public class JurusanRepository
    {
        public List<Jurusan> GetAll(string keyword = "")
        {
            var list = new List<Jurusan>();
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT id, kode_jurusan, nama_jurusan, jenjang
                               FROM jurusan
                               WHERE kode_jurusan LIKE @kw OR nama_jurusan LIKE @kw
                               ORDER BY kode_jurusan ASC";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Jurusan
                            {
                                Id = reader.GetInt32("id"),
                                KodeJurusan = reader.GetString("kode_jurusan"),
                                NamaJurusan = reader.GetString("nama_jurusan"),
                                Jenjang = reader.GetString("jenjang")
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Insert(Jurusan j)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO jurusan (kode_jurusan, nama_jurusan, jenjang)
                               VALUES (@kode, @nama, @jenjang)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kode", j.KodeJurusan.Trim());
                    cmd.Parameters.AddWithValue("@nama", j.NamaJurusan.Trim());
                    cmd.Parameters.AddWithValue("@jenjang", j.Jenjang);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Update(Jurusan j)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE jurusan
                               SET kode_jurusan = @kode, nama_jurusan = @nama, jenjang = @jenjang
                               WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", j.Id);
                    cmd.Parameters.AddWithValue("@kode", j.KodeJurusan.Trim());
                    cmd.Parameters.AddWithValue("@nama", j.NamaJurusan.Trim());
                    cmd.Parameters.AddWithValue("@jenjang", j.Jenjang);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM jurusan WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
