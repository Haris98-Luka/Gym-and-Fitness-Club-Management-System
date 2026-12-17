using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
namespace Gym_and_Fitness_Club_Management_System_1
{
    
    public partial class LoginForm : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);
        public LoginForm()
        {
            InitializeComponent();
            SendMessage(txtUser.Handle, 0x1501, 1, "Enter username");
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim().ToLower() == "admin" && txtPass.Text == "admin123")
            {
                lblMsg.Text = "";
                Form1 dashboard = new Form1();
                dashboard.FormClosed += (s, args) => this.Close();
                this.Hide();
                dashboard.Show();
            }
            else
            {
                lblMsg.Text = "Wrong username or password!";
                txtPass.Clear();
                txtPass.Focus();
            }
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }
    }
}
