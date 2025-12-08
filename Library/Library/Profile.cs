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
    public partial class Profile : Form
    {
        private Users LoggedInUser;
        public Profile(Users user)
        {
            InitializeComponent();
            LoggedInUser = user;
            LoadProfile();
        }

        private void LoadProfile()
        {
            lblUsername.Text = LoggedInUser.Username;
            txtFirstName.Text = LoggedInUser.FirstName;
            txtLastName.Text = LoggedInUser.LastName;
            txtPhone.Text = LoggedInUser.Phone;
        }

        private void btnProfSave_Click(object sender, EventArgs e)
        {
            LoggedInUser.FirstName = txtFirstName.Text.Trim();
            LoggedInUser.LastName = txtLastName.Text.Trim();
            LoggedInUser.Phone = txtPhone.Text.Trim();

            bool updated = UserRepository.UpdateProfile(LoggedInUser);

            if (updated)
                MessageBox.Show("Profile updated successfully!");
            else
                MessageBox.Show("Update failed.");
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
        }

        private void btnProfClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProfilePic_Click(object sender, EventArgs e)
        {
        }
    }
}
