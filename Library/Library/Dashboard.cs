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
        public Dashboard()
        {
            InitializeComponent();
        }
        private bool sidebarExpanded_click = false;
        private readonly int maxSidebarWidth = 250;
        private readonly int collapsedSidebarWidth = 35;
        private void btntoggle_Click(object sender, EventArgs e)
        {
            TimerSidebar.Start();
            sidebarExpanded_click = !sidebarExpanded_click;
        }

        private void sidebarTimer_Tick(object sender, EventArgs e)
        {
        }

        private void TimerSidebar_Tick(object sender, EventArgs e)
        {
            if (sidebarExpanded_click)
            {
                pnlSidebar1.Width += 15;
                if(pnlSidebar1.Width >= maxSidebarWidth)
                {
                    TimerSidebar.Stop();
                    pnlSidebar1.Width = maxSidebarWidth;
                }
            }
            else
            {
                pnlSidebar1.Width -= 15;
                if(pnlSidebar1.Width <= collapsedSidebarWidth)
                {
                    TimerSidebar.Stop();
                    pnlSidebar1.Width = collapsedSidebarWidth;
                }
            }
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {

        }

        private void btnReports_Click(object sender, EventArgs e)
        {

        }

        private void btnMembersMng_Click(object sender, EventArgs e)
        {

        }
    }
}
