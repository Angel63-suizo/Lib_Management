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
        private Librarian LoggedInUser;
        public Profile(Librarian user)
        {
            InitializeComponent();
            LoggedInUser = user;
            LoadProfile();
        }

        private void LoadProfile()
        {
        }

        private void btnProfSave_Click(object sender, EventArgs e)
        {
         /*   LoggedInUser.FirstName = lblUsername.Text.Trim();
            LoggedInUser.LastName = lblUsername.Text.Trim();
            

            bool updated = UserRepository.UpdateProfile(LoggedInUser);

            if (updated)
                MessageBox.Show("Profile updated successfully!");
            else
                MessageBox.Show("Update failed.");*/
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

        private void Profile_Load(object sender, EventArgs e)
        {
            lblUsername.Text = LoggedInUser.IdNumber;
            lblfirstname.Text = LoggedInUser.FirstName;
            lbllastname.Text = LoggedInUser.LastName;
        }
    }
}
