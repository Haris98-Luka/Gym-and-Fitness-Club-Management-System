using System;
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

            SetupChart();

            // put the caption on top of the animated picture
            lblNoPain.Parent = picDumbbell;
            lblNoPain.BackColor = Color.Transparent;
            lblNoPain.Location = new Point(0, picDumbbell.Height - 46);

            // change the quote every 3.5 seconds
            timerQuote.Interval = 3500;
            timerQuote.Tick += timerQuote_Tick;
            timerQuote.Start();
        }

        private void timerQuote_Tick(object sender, EventArgs e)
        {
            quoteIndex = (quoteIndex + 1) % quotes.Length;
            lblQuote.Text = quotes[quoteIndex];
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

            // sample numbers for now (later they will come from the database)
            Series s = new Series("Members");
            s.ChartType = SeriesChartType.Column;
            s.IsValueShownAsLabel = true;
            s.LabelForeColor = Color.White;
            s.Font = new Font("Impact", 12f);
            s["PointWidth"] = "0.6";

            string[] names = { "Basic", "Silver", "Gold", "Platinum" };
            int[] counts = { 4, 7, 5, 3 };
            Color[] colors =
            {
                Color.FromArgb(255, 70, 50), Color.FromArgb(255, 150, 30),
                Color.FromArgb(255, 205, 70), Color.FromArgb(235, 60, 110)
            };
            for (int i = 0; i < names.Length; i++)
            {
                int index = s.Points.AddXY(names[i], counts[i]);
                s.Points[index].Color = colors[i];
            }
            chartPlans.Series.Add(s);
        }
    }
}