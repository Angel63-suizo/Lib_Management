using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library.model
{
    internal class UserRepository
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }

        public static Users Login(string username, string password)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("sp_login_user", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_username", username);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string passwordHash = reader["PasswordHash"].ToString();
                        if (passwordHash == HashPassword(password))
                        {
                            return new Users
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Username = reader["Username"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString(),
                                Role = reader["Role"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        public static bool Signup (Users user, string password)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("sp_register_user", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_username", user.Username);
                cmd.Parameters.AddWithValue("@p_passwordHash", HashPassword(password));
                cmd.Parameters.AddWithValue("@p_email", user.Email);
                cmd.Parameters.AddWithValue("@p_role", user.Role);
                cmd.Parameters.AddWithValue("@p_CreateAt", user.CreatedAt);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static bool UpdateProfile(Users user)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("sp_update_profile", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_userId", user.UserId);
                cmd.Parameters.AddWithValue("@p_firstname", user.FirstName);
                cmd.Parameters.AddWithValue("@p_lastname", user.LastName);
                cmd.Parameters.AddWithValue("@p_phone", user.Phone);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }   
    }
}

