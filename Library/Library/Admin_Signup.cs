using BCrypt.Net;
using Library.adminsignup_repo;
using Library.model;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class Admin_Signup : Form
    {
        public Admin_Signup()
        {
            InitializeComponent();
            PopulateMemberTypes();
            // Optionally set:
            cmbMemberType.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Admin_login lForm = new Admin_login();
            lForm.Show();

            this.Hide();

        }

        private void btnSignup_Click(object sender, EventArgs e)
        {

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            if (cmbMemberType.SelectedValue == null || !int.TryParse(cmbMemberType.SelectedValue.ToString(), out int memberTypeId) || memberTypeId <= 0)
            {
                MessageBox.Show("Please select a valid member type.");
                return;
            }

            var member = new Member
            {
                Username = txtUsername.Text.Trim(),
                FirstName = txtFirstname.Text.Trim(),
                LastName = txtLastname.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                MemberTypeId = memberTypeId,
                CardNumber = txtCardNumber.Text.Trim()
            };

            bool success = adminsignup_repo.adminsignup_repo.RegisterMember(member, txtPassword.Text);
            MessageBox.Show(success ? "Account registered successfully!" : "Registration failed!");
            new Admin_login().Show();
            this.Close();
        }

        private void Admin_Signup_Load(object sender, EventArgs e)
        {
        }

        
        private void label3_Click(object sender, EventArgs e)
        {
            
        }

        public static bool RegisterMember(Member member, string password)
        {
            using (var conn = Database.GetConnection())
            using (var cmd = new MySqlCommand("sp_register_member", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@p_username", member.Username);
                cmd.Parameters.AddWithValue("@p_passwordHash", HashPassword(password));
                cmd.Parameters.AddWithValue("@p_firstName", member.FirstName);
                cmd.Parameters.AddWithValue("@p_lastName", member.LastName);
                cmd.Parameters.AddWithValue("@p_email", member.Email);
                cmd.Parameters.Add("@p_memberTypeId", MySqlDbType.Int32).Value = member.MemberTypeId;
                cmd.Parameters.AddWithValue("@p_cardNumber", member.CardNumber);

                conn.Open();
                cmd.ExecuteNonQuery();

                return true;
            }
        }

        private static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        private void PopulateMemberTypes()
        {
            try
            {
                var types = adminsignup_repo.adminsignup_repo.GetMemberTypes();

                cmbMemberType.DisplayMember = "TypeName";
                cmbMemberType.ValueMember = "MemberTypeId";
                cmbMemberType.DataSource = types;

                cmbMemberType.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load member types: " + ex.Message);
            }
        }
    
    }
}

