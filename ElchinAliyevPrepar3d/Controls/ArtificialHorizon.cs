using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ElchinAliyevPrepar3d.Helpers;

namespace ElchinAliyevPrepar3d.Controls
{
    public class ArtificialHorizon : Control
    {
        private float _pitchUp, _rollRight;

        public ArtificialHorizon()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Theme.Card;
        }

        public void SetAttitude(double simPitch, double simBank)
        {
            _pitchUp = (float)-simPitch;
            _rollRight = (float)-simBank;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float size = Math.Min(Width, Height) - 20;
            if (size < 60) return;
            float r = size / 2, cx = Width / 2f, cy = Height / 2f;
            float scale = r / 30f; 

            var state = g.Save();
            using (var clip = new GraphicsPath())
            {
                clip.AddEllipse(cx - r, cy - r, size, size);
                g.SetClip(clip);
            }
            g.TranslateTransform(cx, cy);
            g.RotateTransform(-_rollRight);
            g.TranslateTransform(0, _pitchUp * scale);

            float far = size * 5;
            using (var sky = new SolidBrush(Color.FromArgb(35, 125, 210)))
                g.FillRectangle(sky, -far, -far, far * 2, far);
            using (var ground = new SolidBrush(Color.FromArgb(125, 82, 45)))
                g.FillRectangle(ground, -far, 0, far * 2, far);

            using (var pen = new Pen(Color.White, 2))
            using (var font = new Font("Segoe UI", 8))
            {
                g.DrawLine(pen, -far, 0, far, 0);
                for (int p = -90; p <= 90; p += 10)
                {
                    if (p == 0) continue;
                    float y = -p * scale, half = r * 0.25f;
                    g.DrawLine(pen, -half, y, half, y);
                    g.DrawString(Math.Abs(p).ToString(), font, Brushes.White, half + 4, y - 8);
                }
            }
            g.Restore(state);

            using (var pen = new Pen(Theme.Warning, 4))
            {
                g.DrawLine(pen, cx - r * 0.55f, cy, cx - r * 0.2f, cy);
                g.DrawLine(pen, cx + r * 0.2f, cy, cx + r * 0.55f, cy);
                g.DrawEllipse(pen, cx - 4, cy - 4, 8, 8);
            }
            using (var ring = new Pen(Theme.Muted, 3))
                g.DrawEllipse(ring, cx - r, cy - r, size, size);
        }
    }
}