using System.Collections.Generic;
using MySqlConnector;
using SistemAkademikMini.Config;
using SistemAkademikMini.Models;
using SistemAkademikMini.Utils;

namespace SistemAkademikMini.Repositories
{
    public class PenggunaRepository
    {
        public Pengguna Authenticate(string username, string plainPassword)
        {
            string passwordHash = SecurityHelper.ComputeSha256Hash(plainPassword);

            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT id, username, password_hash, nama_lengkap, role
                               FROM pengguna
                               WHERE username = @username AND password_hash = @hash
                               LIMIT 1";

                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username.Trim());
                    cmd.Parameters.AddWithValue("@hash", passwordHash);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Pengguna
                            {
                                Id = reader.GetInt32("id"),
                                Username = reader.GetString("username"),
                                PasswordHash = reader.GetString("password_hash"),
                                NamaLengkap = reader.GetString("nama_lengkap"),
                                Role = reader.GetString("role")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public List<Pengguna> GetAll(string keyword = "")
        {
            var list = new List<Pengguna>();
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"SELECT id, username, password_hash, nama_lengkap, role
                               FROM pengguna
                               WHERE username LIKE @kw OR nama_lengkap LIKE @kw OR role LIKE @kw
                               ORDER BY id ASC";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@kw", $"%{keyword.Trim()}%");
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new Pengguna
                            {
                                Id = reader.GetInt32("id"),
                                Username = reader.GetString("username"),
                                PasswordHash = reader.GetString("password_hash"),
                                NamaLengkap = reader.GetString("nama_lengkap"),
                                Role = reader.GetString("role")
                            });
                        }
                    }
                }
            }
            return list;
        }

        public void Insert(Pengguna p, string plainPassword)
        {
            string hash = SecurityHelper.ComputeSha256Hash(plainPassword);
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"INSERT INTO pengguna (username, password_hash, nama_lengkap, role)
                               VALUES (@user, @hash, @nama, @role)";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@user", p.Username.Trim());
                    cmd.Parameters.AddWithValue("@hash", hash);
                    cmd.Parameters.AddWithValue("@nama", p.NamaLengkap.Trim());
                    cmd.Parameters.AddWithValue("@role", p.Role);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProfile(Pengguna p)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = @"UPDATE pengguna
                               SET username = @user, nama_lengkap = @nama, role = @role
                               WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", p.Id);
                    cmd.Parameters.AddWithValue("@user", p.Username.Trim());
                    cmd.Parameters.AddWithValue("@nama", p.NamaLengkap.Trim());
                    cmd.Parameters.AddWithValue("@role", p.Role);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdatePassword(int userId, string newPlainPassword)
        {
            string newHash = SecurityHelper.ComputeSha256Hash(newPlainPassword);
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = "UPDATE pengguna SET password_hash = @hash WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    cmd.Parameters.AddWithValue("@hash", newHash);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Delete(int id)
        {
            using (var conn = DbConnection.GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM pengguna WHERE id = @id";
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
