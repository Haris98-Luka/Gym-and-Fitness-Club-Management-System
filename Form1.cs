using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gym_and_Fitness_Club_Management_System_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private Button activeButton;

        private void ShowPage(UserControl page, Button clicked)
        {
            // remove the old page and show the new one
            contentPanel.Controls.Clear();
            page.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(page);

            // make the old button normal again
            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(18, 10, 16);
                activeButton.ForeColor = Color.FromArgb(175, 155, 165);
            }

            // make the clicked button red
            clicked.BackColor = Color.FromArgb(225, 20, 20);
            clicked.ForeColor = Color.White;
            activeButton = clicked;
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ShowPage(new HomePage(), btnDashboard);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowPage(new MembersPage(), btnMembers);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowPage(new HomePage(), btnDashboard);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }

}
