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
    public partial class Admin_login : Form
    {
        private readonly string connectionString =
            "Server=localhost; Port=3306; Database=library; Uid=root; Pwd=;";
        public Admin_login()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string enteredPassword = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(enteredPassword))
            {
                MessageBox.Show("Please enter both username and password.",
                                "Login Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string query = "SELECT PasswordHash FROM users WHERE username = @Username LIMIT 1";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);

                    try
                    {
                        conn.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            string storedHash = result.ToString();

                            if (BCrypt.Net.BCrypt.Verify(enteredPassword, storedHash))
                            {
                                MessageBox.Show("Login Successfull!",
                                                "Success",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Information);
                                this.Hide();
                                new Dashboard().Show();
                            }
                            else
                            {
                                MessageBox.Show("Invalid username or password.",
                                                "Login Failed",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password.",
                                                "Login Failed",
                                                MessageBoxButtons.OK,
                                                MessageBoxIcon.Error);
                        }
                    }
                    catch(MySqlException ex)
                    {
                        MessageBox.Show($"Database Error: {ex.Message}",
                                        "Connection Error",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Error);
                    }
                }
            }

        }
    }
}
