using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BCrypt.Net;

namespace Library
{
    public partial class Admin_Signup : Form
    {
        private readonly string connectionString =
           "Server=localhost; Port=3306; Database=library; Uid=root; Pwd=;";
        public Admin_Signup()
        {
            InitializeComponent();
            txtNewPassword.PasswordChar = '*';
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Admin_login lForm = new Admin_login();
            lForm.Show();

            this.Hide();

        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text;
            string username = txtNewUsername.Text.Trim();
            string password = txtNewPassword.Text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("All fields are reuired.",
                                "Input Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
            
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                if (IsEmailTaken(email, conn))
                {
                    MessageBox.Show("Email already exist please use another.",
                                "Signup Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                    return;
                }

                string query = "INSERT INTO users (Email, Username, PasswordHash) VALUES (@Email, @Username, @PasswordHash)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Passwordhash", passwordHash);

                    try
                    {
                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Signup Successful! you can now login.",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            this.Close();
                        }
                    }
                    catch (MySqlException ex)
                    {
                        MessageBox.Show($"Database Error: {ex.Message}.",
                                "Signup Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                    }
                }
            }
                
        }

        private bool IsEmailTaken(string email, MySqlConnection conn)
        {
            string checkQuery = "SELECT COUNT(Email) FROM users WHERE Email = @Email";
            using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
            {
                checkCmd.Parameters.AddWithValue("@Email", email);

                try
                {
                    conn.Open();
                    long count = (long)checkCmd.ExecuteScalar();
                    conn.Close();
                    return count > 0;
                }
                catch(MySqlException ex)
                {
                    return true;
                }
            }
        }
    }
}
