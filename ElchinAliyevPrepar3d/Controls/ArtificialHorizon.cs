
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ElchinAliyevPrepar3d.Helpers;

namespace ElchinAliyevPrepar3d.Controls
{
    public class ArtificialHorizon : Control
    {
        private float _currentPitchUp;
        private float _currentRollRight;

        private float _targetPitchUp;
        private float _targetRollRight;

        private readonly Timer _animationTimer;

        private const float Smoothing = 0.18f;

        public ArtificialHorizon()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Theme.Card;

            _animationTimer = new Timer
            {
                Interval = 16
            };

            _animationTimer.Tick += AnimationTimer_Tick;
        }

        public void SetAttitude(double simPitch, double simBank)
        {
            _targetPitchUp = (float)-simPitch;
            _targetRollRight = (float)-simBank;

            if (!_animationTimer.Enabled)
                _animationTimer.Start();
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            float pitchDifference =
                _targetPitchUp - _currentPitchUp;

            _currentPitchUp += pitchDifference * Smoothing;

            float rollDifference =
                _targetRollRight - _currentRollRight;

            while (rollDifference > 180)
                rollDifference -= 360;

            while (rollDifference < -180)
                rollDifference += 360;

            _currentRollRight += rollDifference * Smoothing;

            if (Math.Abs(_targetPitchUp - _currentPitchUp) < 0.01f &&
                Math.Abs(rollDifference) < 0.01f)
            {
                _currentPitchUp = _targetPitchUp;
                _currentRollRight = _targetRollRight;

                _animationTimer.Stop();
            }

            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float size = Math.Min(Width, Height) - 20;

            if (size < 60)
                return;

            float r = size / 2;
            float cx = Width / 2f;
            float cy = Height / 2f;

            float scale = r / 30f;

            var state = g.Save();

            using (var clip = new GraphicsPath())
            {
                clip.AddEllipse(
                    cx - r,
                    cy - r,
                    size,
                    size
                );

                g.SetClip(clip);
            }

            g.TranslateTransform(cx, cy);

            g.RotateTransform(-_currentRollRight);

            g.TranslateTransform(
                0,
                _currentPitchUp * scale
            );

            float far = size * 5;

            using (var sky = new SolidBrush(
                Color.FromArgb(35, 125, 210)))
            {
                g.FillRectangle(
                    sky,
                    -far,
                    -far,
                    far * 2,
                    far
                );
            }

            using (var ground = new SolidBrush(
                Color.FromArgb(125, 82, 45)))
            {
                g.FillRectangle(
                    ground,
                    -far,
                    0,
                    far * 2,
                    far
                );
            }

            using (var pen = new Pen(Color.White, 2))
            using (var font = new Font("Segoe UI", 8))
            {
                g.DrawLine(
                    pen,
                    -far,
                    0,
                    far,
                    0
                );

                for (int p = -90; p <= 90; p += 10)
                {
                    if (p == 0)
                        continue;

                    float y = -p * scale;
                    float half = r * 0.25f;

                    g.DrawLine(
                        pen,
                        -half,
                        y,
                        half,
                        y
                    );

                    g.DrawString(
                        Math.Abs(p).ToString(),
                        font,
                        Brushes.White,
                        half + 4,
                        y - 8
                    );
                }
            }

            g.Restore(state);

            using (var pen = new Pen(Theme.Warning, 4))
            {
                g.DrawLine(
                    pen,
                    cx - r * 0.55f,
                    cy,
                    cx - r * 0.2f,
                    cy
                );

                g.DrawLine(
                    pen,
                    cx + r * 0.2f,
                    cy,
                    cx + r * 0.55f,
                    cy
                );

                g.DrawEllipse(
                    pen,
                    cx - 4,
                    cy - 4,
                    8,
                    8
                );
            }

            using (var ring = new Pen(Theme.Muted, 3))
            {
                g.DrawEllipse(
                    ring,
                    cx - r,
                    cy - r,
                    size,
                    size
                );
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animationTimer.Stop();
                _animationTimer.Dispose();
            }

            base.Dispose(disposing);
        }
    }
}
