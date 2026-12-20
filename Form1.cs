using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;

namespace Gym_and_Fitness_Club_Management_System_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // the gym photo behind every page
            gymPhoto = contentPanel.BackgroundImage;
            contentPanel.Resize += (s, e) => UpdateBackground();
            UpdateBackground();

            // less flicker when the window is resized
            DoubleBuffered = true;
            typeof(Panel).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, contentPanel, new object[] { true });
            btnMinimize.Click += (s, e) => WindowState = FormWindowState.Minimized;
            btnMaximize.Click += (s, e) => ToggleMaximize();
            btnLogout.Click += (s, e) => Application.Restart();   // closes the app and opens the login screen again
            btnPlans.Click += (s, e) => ShowPage(new TablePage("MEMBERSHIP PLANS", "Plan", "MembershipPlans", "PlanId",
    "SELECT PlanId, PlanName, DurationMonths, Price, Description FROM MembershipPlans"), btnPlans);

            btnTrainers.Click += (s, e) => ShowPage(new TablePage("TRAINERS", "Trainer", "Trainers", "TrainerId",
                "SELECT TrainerId, FullName, Phone, Specialization, Salary, JoinDate FROM Trainers"), btnTrainers);

            btnFees.Click += (s, e) => ShowPage(new TablePage("FEES", "Fee", "Fees", "FeeId",
                "SELECT f.FeeId, m.FullName AS MemberName, f.Amount, f.PaymentDate, f.PaymentMethod, f.Status, f.ForMonth " +
                "FROM Fees f JOIN Members m ON m.MemberId = f.MemberId"), btnFees);

            btnEquipment.Click += (s, e) => ShowPage(new TablePage("EQUIPMENT", "Equipment", "Equipment", "EquipmentId",
                "SELECT EquipmentId, EquipmentName, Category, Quantity, PurchaseDate, Cost, Status FROM Equipment"), btnEquipment);

            btnAttendance.Click += (s, e) => ShowPage(new TablePage("ATTENDANCE", "Attendance", "Attendance", "AttendanceId",
                "SELECT a.AttendanceId, m.FullName AS MemberName, a.AttendDate, a.CheckIn, a.CheckOut " +
                "FROM Attendance a JOIN Members m ON m.MemberId = a.MemberId ORDER BY a.AttendDate DESC"), btnAttendance);

            btnClasses.Click += (s, e) => ShowPage(new TablePage("CLASSES", "Class", "GymClasses", "ClassId",
                "SELECT c.ClassId, c.ClassName, t.FullName AS TrainerName, c.ClassDay, c.StartTime, c.DurationMin, c.Capacity " +
                "FROM GymClasses c JOIN Trainers t ON t.TrainerId = c.TrainerId"), btnClasses);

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
        private Image gymPhoto;    // the original picture

        // makes the photo cover the whole panel without stretching it
        private void UpdateBackground()
        {
            if (gymPhoto == null || contentPanel.Width < 10 || contentPanel.Height < 10) return;

            float scale = Math.Max((float)contentPanel.Width / gymPhoto.Width, (float)contentPanel.Height / gymPhoto.Height);
            float w = gymPhoto.Width * scale, h = gymPhoto.Height * scale;

            Bitmap bmp = new Bitmap(contentPanel.Width, contentPanel.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(gymPhoto, (contentPanel.Width - w) / 2f, (contentPanel.Height - h) / 2f, w, h);
            }

            Image old = contentPanel.BackgroundImage;
            contentPanel.BackgroundImageLayout = ImageLayout.None;
            contentPanel.BackgroundImage = bmp;
            if (old != null && old != gymPhoto) old.Dispose();   // free the previous size
        }
        private void ToggleMaximize()
        {
            if (WindowState == FormWindowState.Maximized)
            {
                WindowState = FormWindowState.Normal;
            }
            else
            {
                // a window without a border would cover the taskbar, so we tell it to stay above it
                MaximizedBounds = Screen.FromControl(this).WorkingArea;
                WindowState = FormWindowState.Maximized;
            }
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

        private void contentPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}
