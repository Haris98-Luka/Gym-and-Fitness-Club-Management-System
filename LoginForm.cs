using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Gym_and_Fitness_Club_Management_System_1
{
    public partial class LoginForm : Form
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, string lParam);

        // ---------- aura (red glow around the card) ----------
        private Timer auraTimer = new Timer();
        private Stopwatch clock = Stopwatch.StartNew();
        private double lastTick = 0;
        private float time = 0f;
        private Random rnd = new Random();

        private class Ember { public float X, Y, Speed, Size, Life, Drift; }
        private List<Ember> embers = new List<Ember>();

        // ---------- vanish (the card breaks into small squares) ----------
        private bool vanishing = false;
        private float vanishP = 0f;          // 0 = card is whole, 1 = card is gone
        private Bitmap cardImage;            // a photo of the card
        private Point cardPos;
        private const int Tile = 10;         // size of one small square
        private int tilesX, tilesY;
        private float[] tileStart, tileVx, tileRise;

        public LoginForm()
        {
            InitializeComponent();
            // connect the buttons again (the first line removes the old connection, so it never runs twice)
            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;
            lblClose.Click -= lblClose_Click;
            lblClose.Click += lblClose_Click;
            AcceptButton = btnLogin;    // the Enter key also logs in

            LinkLabel lnkForgot = new LinkLabel();
            lnkForgot.Text = "Forgot Password?";
            lnkForgot.SetBounds(518, 485, 370, 22);
            lnkForgot.TextAlign = ContentAlignment.MiddleCenter;
            lnkForgot.LinkColor = Color.FromArgb(255, 200, 70);
            lnkForgot.BackColor = Color.Transparent;
            lnkForgot.LinkClicked += (s, e) =>
            {
                using (ForgotForm form = new ForgotForm()) form.ShowDialog(this);
            };
            pnlCard.Controls.Add(lnkForgot);

            SendMessage(txtUser.Handle, 0x1501, 1, "Enter username");
            SendMessage(txtPass.Handle, 0x1501, 1, "Enter password");
            FillPicture();

            // smooth drawing without flicker
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            DoubleBuffered = true;

            auraTimer.Interval = 33;
            auraTimer.Tick += AuraTimer_Tick;
            auraTimer.Start();
        }

        // ---------------------------------------------------------------- picture
        private void FillPicture()
        {
            Image src = picGoku.Image;
            if (src == null) return;

            // scale the picture so its full height fits the box
            float scale = Math.Max((float)picGoku.Width / src.Width, (float)picGoku.Height / src.Height);
            int w = (int)(src.Width * scale);
            int h = (int)(src.Height * scale);

            Bitmap result = new Bitmap(picGoku.Width, picGoku.Height);
            using (Graphics g = Graphics.FromImage(result))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(src, (picGoku.Width - w) / 2, (picGoku.Height - h) / 2, w, h);
            }
            picGoku.SizeMode = PictureBoxSizeMode.Normal;
            picGoku.Image = result;
        }

        // ---------------------------------------------------------------- login
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (vanishing) return;

            bool ok;
            try
            {
                ok = Auth.CheckLogin(txtUser.Text.Trim().ToLower(), txtPass.Text);
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Database error!";
                MessageBox.Show("Database error:\n\n" + ex.Message);
                return;
            }

            if (ok)
            {
                lblMsg.Text = "";
                StartVanish();
            }
            else
            {
                lblMsg.Text = "Wrong username or password!";
                txtPass.Clear();
                txtPass.Focus();
            }
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // ---------------------------------------------------------------- animation clock
        private void AuraTimer_Tick(object sender, EventArgs e)
        {
            double now = clock.Elapsed.TotalSeconds;
            float dt = (float)Math.Min(0.1, now - lastTick);
            lastTick = now;
            time += dt;

            UpdateEmbers(dt);

            if (vanishing)
            {
                vanishP += dt / 1.6f;               // the vanish takes about 1.6 seconds
                if (vanishP >= 1f)
                {
                    FinishVanish();
                    return;
                }
            }
            Invalidate();
        }

        // small sparks that rise from the edges of the card
        private void UpdateEmbers(float dt)
        {
            Rectangle c = pnlCard.Bounds;

            if (!vanishing && embers.Count < 90 && rnd.NextDouble() < dt * 60)
            {
                // a random point on the border of the card
                float t = (float)rnd.NextDouble() * 2 * (c.Width + c.Height);
                float px, py;
                if (t < c.Width) { px = c.Left + t; py = c.Top; }
                else if (t < c.Width + c.Height) { px = c.Right; py = c.Top + (t - c.Width); }
                else if (t < 2 * c.Width + c.Height) { px = c.Right - (t - c.Width - c.Height); py = c.Bottom; }
                else { px = c.Left; py = c.Bottom - (t - 2 * c.Width - c.Height); }

                Ember em = new Ember();
                em.X = px; em.Y = py;
                em.Speed = 30f + (float)rnd.NextDouble() * 70f;
                em.Size = 2f + (float)rnd.NextDouble() * 3f;
                em.Drift = ((float)rnd.NextDouble() - 0.5f) * 40f;
                em.Life = 1f;
                embers.Add(em);
            }

            for (int i = embers.Count - 1; i >= 0; i--)
            {
                Ember em = embers[i];
                em.Y -= em.Speed * dt;
                em.X += em.Drift * dt;
                em.Life -= dt * 0.55f;
                if (em.Life <= 0f) embers.RemoveAt(i);
            }
        }

        // ---------------------------------------------------------------- drawing
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            // we paint everything ourselves in OnPaint
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.FromArgb(12, 8, 14));
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // the aura slowly fades away while the card vanishes
            float strength = vanishing ? (1f - vanishP) : 1f;

            DrawAura(g, strength);
            DrawEmbers(g, strength);
            if (vanishing) DrawVanish(g);
        }

        // 8 soft layers of red light, each one a bit bigger and with a moving, wavy edge
        private void DrawAura(Graphics g, float strength)
        {
            Rectangle card = pnlCard.Bounds;
            float cx = card.X + card.Width / 2f, cy = card.Y + card.Height / 2f;
            float hw = card.Width / 2f, hh = card.Height / 2f;

            int points = 72;
            float pulse = 0.5f + 0.5f * (float)Math.Sin(time * 2.2f);   // slow breathing, 0..1

            for (int layer = 7; layer >= 0; layer--)      // the biggest layer is drawn first
            {
                PointF[] pts = new PointF[points];
                for (int i = 0; i < points; i++)
                {
                    double a = i * 2 * Math.PI / points;

                    // a point on a rounded rectangle that has the size of the card
                    double cs = Math.Cos(a), sn = Math.Sin(a);
                    float px = cx + hw * (float)(Math.Sign(cs) * Math.Pow(Math.Abs(cs), 0.25));
                    float py = cy + hh * (float)(Math.Sign(sn) * Math.Pow(Math.Abs(sn), 0.25));

                    // the direction that points away from the card
                    float dx = (px - cx) / hw, dy = (py - cy) / hh;
                    float len = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (len < 0.0001f) len = 1f;
                    dx /= len; dy /= len;

                    // how far this point is pushed out: a fixed part + a moving wave (the flame)
                    float wave = (float)(Math.Sin(i * 0.55 + time * 3.1 + layer * 0.8) * 0.6 +
                                         Math.Sin(i * 1.3 - time * 4.3 + layer) * 0.4);
                    float push = layer * 9f + (3f + layer * 0.9f) * wave;
                    push *= 0.9f + 0.1f * pulse;

                    pts[i] = new PointF(px + dx * push, py + dy * push);
                }

                // inner layers are orange, outer layers are deep red
                Color c = Mix(Color.FromArgb(255, 95, 25), Color.FromArgb(215, 10, 25), layer / 7f);
                int alpha = (int)((28 + 10 * pulse) * strength);

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddClosedCurve(pts, 0.5f);
                    using (SolidBrush b = new SolidBrush(Color.FromArgb(alpha, c)))
                        g.FillPath(b, path);
                }
            }
        }

        private void DrawEmbers(Graphics g, float strength)
        {
            using (SolidBrush b = new SolidBrush(Color.White))
            {
                foreach (Ember em in embers)
                {
                    int alpha = (int)(230 * em.Life * strength);
                    if (alpha < 0) alpha = 0;
                    b.Color = Color.FromArgb(alpha, 255, 140, 60);
                    g.FillEllipse(b, em.X - em.Size / 2f, em.Y - em.Size / 2f, em.Size, em.Size);
                }
            }
        }

        private static Color Mix(Color a, Color b, float t)
        {
            return Color.FromArgb(
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
        }

        // ---------------------------------------------------------------- vanish
        private void StartVanish()
        {
            // take a photo of the card with everything that is inside it
            cardImage = new Bitmap(pnlCard.Width, pnlCard.Height);
            pnlCard.DrawToBitmap(cardImage, new Rectangle(0, 0, pnlCard.Width, pnlCard.Height));
            cardPos = pnlCard.Location;

            // cut the photo into small squares; each one gets its own start time and direction
            tilesX = (cardImage.Width + Tile - 1) / Tile;
            tilesY = (cardImage.Height + Tile - 1) / Tile;
            int count = tilesX * tilesY;
            tileStart = new float[count];
            tileVx = new float[count];
            tileRise = new float[count];

            for (int ty = 0; ty < tilesY; ty++)
            {
                for (int tx = 0; tx < tilesX; tx++)
                {
                    int i = ty * tilesX + tx;
                    float fromBottom = 1f - (float)ty / tilesY;               // bottom squares go first
                    tileStart[i] = fromBottom * 0.5f + (float)rnd.NextDouble() * 0.12f;
                    tileVx[i] = ((float)rnd.NextDouble() - 0.5f) * 160f;      // left or right
                    tileRise[i] = 60f + (float)rnd.NextDouble() * 140f;       // how high it flies
                }
            }

            pnlCard.Visible = false;     // the real card is hidden, we draw its photo instead
            vanishing = true;
            vanishP = 0f;
        }

        private void DrawVanish(Graphics g)
        {
            const float duration = 0.38f;   // every square moves for this part of the whole time

            for (int ty = 0; ty < tilesY; ty++)
            {
                int runStart = -1;    // squares that did not start yet are drawn together, in one piece

                for (int tx = 0; tx <= tilesX; tx++)
                {
                    bool waiting = false, finished = false;
                    float t = 0f;

                    if (tx < tilesX)
                    {
                        t = (vanishP - tileStart[ty * tilesX + tx]) / duration;
                        waiting = t < 0f;
                        finished = t >= 1f;
                    }

                    if (tx < tilesX && waiting)
                    {
                        if (runStart < 0) runStart = tx;
                        continue;
                    }

                    if (runStart >= 0)
                    {
                        DrawPiece(g, ty, runStart, tx - runStart);
                        runStart = -1;
                    }
                    if (tx < tilesX && !finished) DrawFlyingSquare(g, ty, tx, t);
                }
            }
        }

        private void lblClose_Click_1(object sender, EventArgs e)
        {

        }

        // draws "count" squares of one row as one picture, exactly where they were
        private void DrawPiece(Graphics g, int ty, int tx, int count)
        {
            int sx = tx * Tile, sy = ty * Tile;
            int sw = Math.Min(count * Tile, cardImage.Width - sx);
            int sh = Math.Min(Tile, cardImage.Height - sy);
            g.DrawImage(cardImage, new Rectangle(cardPos.X + sx, cardPos.Y + sy, sw, sh),
                new Rectangle(sx, sy, sw, sh), GraphicsUnit.Pixel);
        }

        // one square that flies up and gets smaller
        private void DrawFlyingSquare(Graphics g, int ty, int tx, float t)
        {
            int i = ty * tilesX + tx;
            int sx = tx * Tile, sy = ty * Tile;
            int sw = Math.Min(Tile, cardImage.Width - sx);
            int sh = Math.Min(Tile, cardImage.Height - sy);

            float size = 1f - t;                               // 1 = full size, 0 = gone
            float cx = cardPos.X + sx + sw / 2f + tileVx[i] * t;
            float cy = cardPos.Y + sy + sh / 2f - tileRise[i] * t * t;
            float w = Math.Max(1f, sw * size), h = Math.Max(1f, sh * size);

            g.DrawImage(cardImage, new RectangleF(cx - w / 2f, cy - h / 2f, w, h),
                new RectangleF(sx, sy, sw, sh), GraphicsUnit.Pixel);
        }

        // ---------------------------------------------------------------- open the dashboard
        private void FinishVanish()
        {
            auraTimer.Stop();

            Form1 dashboard = new Form1();
            dashboard.Opacity = 0;                       // invisible at first
            dashboard.FormClosed += (s, a) => Close();
            Hide();
            dashboard.Show();

            // the transition: the dashboard slowly fades in
            Timer fade = new Timer();
            fade.Interval = 15;
            fade.Tick += (s, a) =>
            {
                if (dashboard.Opacity < 1) dashboard.Opacity += 0.07;
                if (dashboard.Opacity >= 1)
                {
                    dashboard.Opacity = 1;
                    fade.Stop();
                    fade.Dispose();
                }
            };
            fade.Start();
        }
    }
}