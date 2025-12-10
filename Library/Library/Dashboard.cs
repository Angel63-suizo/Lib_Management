using Library.model;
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
    public partial class Dashboard : Form
    {
        private Librarian LoggedInUser;

        public Users User { get; }

        public Dashboard(Librarian user)
        {
            InitializeComponent();
            LoggedInUser = user;
        }

        public Dashboard(Users user)
        {
            User = user;
        }

        private void btntoggle_Click(object sender, EventArgs e)
        {
        }

        private void TimerSidebar_Tick(object sender, EventArgs e)
        {
        }
        private void btnProfile_Click(object sender, EventArgs e)
        {
            Profile profLib = new Profile(LoggedInUser);
            profLib.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
                );

            if (result == DialogResult.Yes)
            {

                this.Close();
                new Admin_login().Show();
            }
        }

        private void btnMembersMng_Click(object sender, EventArgs e)
        {
            ViewMember viewmem = new ViewMember(LoggedInUser);
            viewmem.Show();

            this.Close();
        }
    }
}
