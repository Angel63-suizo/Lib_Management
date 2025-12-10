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
using Library.model;

namespace Library
{
    public partial class Admin_login : Form
    {
        public Admin_login()
        {
            InitializeComponent();
            txtPassword.PasswordChar = '*';
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            Users user = adminlogin_repo.adminlogin_repo.Login(username, password);

            if (user == null)
            {
                MessageBox.Show("Invalid username or password!");
                return;
            }
   

            if (user.Role == "Librarian")
            {
                Dashboard lib = new Dashboard((Librarian)user);
                lib.Show();
                this.Hide();
                return;
            }

            if (user.Role == "Member")
            {
                MemberDashboard mem = new MemberDashboard((Member)user);
                mem.Show();
                this.Hide();
                return;
            }
        }
        private void lblSignup_Click(object sender, EventArgs e)
        {

        }

        private void lblLogin_Click(object sender, EventArgs e)
        {
            Admin_Signup signup = new Admin_Signup();
            signup.Show();
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        { 
        }
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '*';
        }

    }

}
