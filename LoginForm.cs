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
    }
}
