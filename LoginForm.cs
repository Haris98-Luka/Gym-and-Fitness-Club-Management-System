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
            SendMessage(txtPass.Handle, 0x1501, 1, "Enter password");
            FillPicture();
        }
        private void FillPicture()
        {
            Image src = picGoku.Image;
            if (src == null) return;

            // scale the picture so its full height fits the box (this is the most "zoomed out" without empty bars)
            float scale = Math.Max((float)picGoku.Width / src.Width, (float)picGoku.Height / src.Height);
            int w = (int)(src.Width * scale);
            int h = (int)(src.Height * scale);

            Bitmap result = new Bitmap(picGoku.Width, picGoku.Height);
            using (Graphics g = Graphics.FromImage(result))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                // put the scaled picture in the middle; the extra part outside the box is cut
                g.DrawImage(src, (picGoku.Width - w) / 2, (picGoku.Height - h) / 2, w, h);
            }
            picGoku.SizeMode = PictureBoxSizeMode.Normal;
            picGoku.Image = result;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim().ToLower() == "haris naeem" && txtPass.Text == "haris@123")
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

        private void picGoku_Click(object sender, EventArgs e)
        {

        }
    }
}
