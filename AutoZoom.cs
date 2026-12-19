using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Gym_and_Fitness_Club_Management_System_1
{
    // Makes a page "zoom" when the window is maximized:
    // every control (and its font) is scaled by the same factor, and the page stays in the middle.
    public class AutoZoom
    {
        private class Item
        {
            public Control Ctl;
            public Rectangle Bounds;     // the size and place the designer gave it
            public float FontSize;       // the font size the designer gave it
            public Font OurFont;         // the font we made (so we can dispose it later)
        }

        private Control root;
        private Size baseSize;
        private List<Item> items = new List<Item>();
        private float lastZoom = 1f;

        // call this at the END of the page constructor, when all controls are already in place
        public AutoZoom(Control page)
        {
            root = page;
            baseSize = page.Size;
            Remember(page);
            page.Resize += (s, e) => Apply();
        }

        private void Remember(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // docked controls already fill their space by themselves
                if (c.Dock == DockStyle.None)
                {
                    Item it = new Item();
                    it.Ctl = c;
                    it.Bounds = c.Bounds;
                    it.FontSize = c.Font.Size;
                    items.Add(it);
                }
                Remember(c);
            }
        }

        private void Apply()
        {
            if (root.Width < 100 || root.Height < 100) return;

            // the same zoom for width and height, so pictures do not get stretched
            float zoom = Math.Min(root.Width / (float)baseSize.Width, root.Height / (float)baseSize.Height);
            if (zoom < 0.5f) zoom = 0.5f;

            // move everything to the middle if there is extra space on the sides
            int offsetX = (int)((root.Width - baseSize.Width * zoom) / 2f);
            if (offsetX < 0) offsetX = 0;

            root.SuspendLayout();
            foreach (Item it in items)
            {
                Control c = it.Ctl;
                int x = (int)(it.Bounds.X * zoom);
                int y = (int)(it.Bounds.Y * zoom);
                int w = (int)(it.Bounds.Width * zoom);
                int h = (int)(it.Bounds.Height * zoom);

                // only the controls placed directly on the page are shifted to the middle
                if (c.Parent == root) x += offsetX;

                c.Bounds = new Rectangle(x, y, w, h);

                // make the text bigger too (only when the zoom really changed)
                if (Math.Abs(zoom - lastZoom) > 0.005f)
                {
                    Font old = it.OurFont;
                    it.OurFont = new Font(c.Font.FontFamily, Math.Max(6f, it.FontSize * zoom), c.Font.Style);
                    c.Font = it.OurFont;
                    if (old != null) old.Dispose();
                }
            }
            root.ResumeLayout(true);
            lastZoom = zoom;
        }
    }
}