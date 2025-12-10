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
    public partial class Admin_Signup : Form
    {
        public Admin_Signup()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Admin_login lForm = new Admin_login();
            lForm.Show();

            this.Hide();

        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            Librarian newUser = new Librarian
            {
                IdNumber = txtIdnumber.Text,
                Email = txtEmail.Text,
                FirstName = txtFirstname.Text,
                LastName = txtLastname.Text,
                Role = "Librarian"
            };

            bool success = UserRepository.Signup(newUser, txtNewPassword.Text);

            if (success)
            {
                MessageBox.Show("Account successfully created!");
                this.Hide();
                new Admin_login().Show();
            }
            else
            {
                MessageBox.Show("Signup failed. ID number may already exist.");
            }

        }

        private void Admin_Signup_Load(object sender, EventArgs e)
        {

        }
    }
}
