using MySql.Data.MySqlClient;
using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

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

        public static Librarian Login(string idnumber, string password)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("sp_login_user", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_idnumber", idnumber);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string passwordHash = reader["PasswordHash"].ToString();
                        if (passwordHash == HashPassword(password))
                        {
                            return new Librarian
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                IdNumber = reader["IdNumber"].ToString(),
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

        public static bool Signup (Librarian user, string password)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("sp_register_user", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_idnumber", user.IdNumber);
                cmd.Parameters.AddWithValue("@p_passwordHash", HashPassword(password));
                cmd.Parameters.AddWithValue("@p_email", user.Email);
                cmd.Parameters.AddWithValue("@p_role", user.Role);
                cmd.Parameters.AddWithValue("@p_firstname", user.FirstName);
                cmd.Parameters.AddWithValue("@p_lastname", user.LastName);
                cmd.Parameters.AddWithValue("@p_CreateAt", user.CreatedAt);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static bool UpdateProfile(Librarian user)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("sp_update_profile", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_userId", user.UserId);
                cmd.Parameters.AddWithValue("@p_firstname", user.FirstName);
                cmd.Parameters.AddWithValue("@p_lastname", user.LastName);
                cmd.Parameters.AddWithValue("@p_phone", user.Phone);
                cmd.Parameters.AddWithValue("@p_role", user.Role);
                cmd.Parameters.AddWithValue("@p_idnumber", user.IdNumber);
                cmd.Parameters.AddWithValue("@p_createat", user.CreatedAt);


                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static List<MemberType> GetMemberTypes()
        {
            List<MemberType> list = new List<MemberType>();

            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("sp_membertype_fetch", conn))
            {
                conn.Open();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MemberType
                        {
                            memberTypeId = Convert.ToInt32(reader["MemberTypeId"]),
                            name = reader["Name"].ToString()
                        });
                    }
                }
            }
            return list;
        }
        public static bool MemberRegister(Member user, string password)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("p_member_signup", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_idnumber", user.IdNumber);
                cmd.Parameters.AddWithValue("@p_passwordHash", HashPassword(password));
                cmd.Parameters.AddWithValue("@p_firstName", user.FirstName);
                cmd.Parameters.AddWithValue("@p_lastName",user. LastName);
                cmd.Parameters.AddWithValue("@p_email", user.Email);
                cmd.Parameters.AddWithValue("@p_memberTypeId", user.memberTypeId);

                //cmd.Parameters.AddWithValue("@p_registerdate", user.registrationDate);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static Member MemberLogin(string idnumber, string password)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("p_member_login", conn))
            {
                conn.Open();
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@p_idNumber", idnumber);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string passwordHash = reader["PasswordHash"].ToString();
                        if (passwordHash == HashPassword(password))
                        {

                            return new Member
                            {
                                UserId = Convert.ToInt32(reader["UserId"]),
                                IdNumber = reader["IdNumber"].ToString(),
                                FirstName = reader["FirstName"].ToString(),
                                LastName = reader["LastName"].ToString(),
                                Email = reader["Email"].ToString(),
                                memberTypeId = Convert.ToInt32(reader["MemberTypeId"]),
                                status = reader["Status"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }
        
    }
}

