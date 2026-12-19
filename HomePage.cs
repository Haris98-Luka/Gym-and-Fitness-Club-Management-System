using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace Gym_and_Fitness_Club_Management_System_1
{
    public partial class HomePage : UserControl
    {
        // the motivation lines that change every few seconds
        private string[] quotes =
        {
            "NO PAIN, NO GAIN!",
            "YOUR LIMITS EXIST ONLY IN YOUR MIND. GO BEYOND!",
            "TRAIN LIKE A SAIYAN, FIGHT LIKE A WARRIOR!",
            "SWEAT NOW, SHINE LATER. POWER UP!",
            "TODAY'S PAIN IS TOMORROW'S POWER LEVEL OVER 9000!"
        };
        private int quoteIndex = 0;

        private Timer timerQuote = new Timer();

        public HomePage()
        {
            InitializeComponent();

            // the Visual Studio designer must not touch the database
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            SetupChart();
            LoadNumbers();

            // put the caption on top of the animated picture
            lblNoPain.Parent = picDumbbell;
            lblNoPain.BackColor = Color.Transparent;
            lblNoPain.Location = new Point(0, picDumbbell.Height - 46);

            // change the quote every 3.5 seconds
            timerQuote.Interval = 3500;
            timerQuote.Tick += timerQuote_Tick;
            timerQuote.Start();
            new AutoZoom(this);
        }

        private void timerQuote_Tick(object sender, EventArgs e)
        {
            quoteIndex = (quoteIndex + 1) % quotes.Length;
            lblQuote.Text = quotes[quoteIndex];
        }

        // puts the real numbers from the database into the 5 cards
        private void LoadNumbers()
        {

            try
            {
                lblValue1.Text = Db.Scalar("SELECT COUNT(*) FROM Members").ToString();          // Total Members
                label4.Text = Db.Scalar("SELECT COUNT(*) FROM Trainers").ToString();            // Trainers
                label2.Text = Db.Scalar("SELECT COUNT(*) FROM MembershipPlans").ToString();     // Membership Plans
                label6.Text = "Rs." + Total("SELECT SUM(Amount) FROM Fees WHERE Status = 'Paid'");     // Fees Collected
                label8.Text = "Rs." + Total("SELECT SUM(Amount) FROM Fees WHERE Status = 'Pending'");  // Fees Pending
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error:\n\n" + ex.Message + "\n\nDid you run GymDB.sql? Is the server name in Db.cs correct?");
            }
        }

        // SUM gives NULL when there are no rows, so we show 0 in that case
        private string Total(string sql)
        {
            object result = Db.Scalar(sql);
            if (result == null || result == DBNull.Value) return "0";
            return Convert.ToDecimal(result).ToString("0");
        }

        private void SetupChart()
        {
            Color dark = Color.FromArgb(22, 10, 18);
            Color gray = Color.FromArgb(175, 155, 165);

            // remove what Visual Studio added by default
            chartPlans.Series.Clear();
            chartPlans.ChartAreas.Clear();
            chartPlans.Legends.Clear();
            chartPlans.Titles.Clear();

            chartPlans.BackColor = dark;
            chartPlans.BorderlineColor = Color.FromArgb(225, 20, 20);
            chartPlans.BorderlineDashStyle = ChartDashStyle.Solid;
            chartPlans.BorderlineWidth = 2;

            Title title = new Title("MEMBERS PER PLAN");
            title.Font = new Font("Impact", 14f);
            title.ForeColor = Color.White;
            chartPlans.Titles.Add(title);

            ChartArea area = new ChartArea("main");
            area.BackColor = dark;
            area.AxisX.LabelStyle.ForeColor = gray;
            area.AxisY.LabelStyle.ForeColor = gray;
            area.AxisX.LineColor = gray;
            area.AxisY.LineColor = gray;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(50, 255, 255, 255);
            area.AxisX.Interval = 1;
            chartPlans.ChartAreas.Add(area);

            Series s = new Series("Members");
            s.ChartType = SeriesChartType.Column;
            s.IsValueShownAsLabel = true;
            s.LabelForeColor = Color.White;
            s.Font = new Font("Impact", 12f);
            s["PointWidth"] = "0.6";

            Color[] colors =
            {
                Color.FromArgb(255, 70, 50), Color.FromArgb(255, 150, 30),
                Color.FromArgb(255, 205, 70), Color.FromArgb(235, 60, 110)
            };

            try
            {
                // for every plan, count how many members use it
                DataTable plans = Db.Query("SELECT PlanId, PlanName FROM MembershipPlans");
                int i = 0;
                foreach (DataRow row in plans.Rows)
                {
                    int howMany = Convert.ToInt32(Db.Scalar("SELECT COUNT(*) FROM Members WHERE PlanId = " + row["PlanId"]));
                    int index = s.Points.AddXY(row["PlanName"].ToString(), howMany);
                    s.Points[index].Color = colors[i % colors.Length];
                    i++;
                }
            }
            catch { }

            chartPlans.Series.Add(s);
        }

        // the designer file needs this empty method, please do not delete it
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}