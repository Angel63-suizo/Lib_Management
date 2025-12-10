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
            string idnumber = txtIdnumber.Text.Trim();
            string password = txtPassword.Text.Trim();

            Librarian user = UserRepository.Login(idnumber, password);

            if (user != null)
            {
                MessageBox.Show("Login Successful", "Success");

                this.Hide();
                Dashboard dashb = new Dashboard(user);
                dashb.Show();

                new Form1().Hide();
            }
            else
            {
                MessageBox.Show("Invalid ID number or password.");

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
    }
}
