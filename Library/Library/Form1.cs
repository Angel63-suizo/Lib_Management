using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            new Member_login().Show();
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            Admin_login lForm = new Admin_login();
            lForm.Show();


        }

        private void btnMemSignup_Click(object sender, EventArgs e)
        {
            new Member_signup().Show();
        }
    }
}
