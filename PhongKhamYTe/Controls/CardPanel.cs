using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PhongKhamYTe.Controls
{
    public class CardPanel : Panel
    {
        private int borderRadius = 8;
        private Color shadowColor = Color.FromArgb(50, 0, 0, 0);
        private int shadowSize = 5;
        private int shadowOffsetX = 0;
        private int shadowOffsetY = 2;

        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                borderRadius = value;
                this.Invalidate();
            }
        }

        public Color ShadowColor
        {
            get => shadowColor;
            set
            {
                shadowColor = value;
                this.Invalidate();
            }
        }

        public int ShadowSize
        {
            get => shadowSize;
            set
            {
                shadowSize = value;
                this.Invalidate();
            }
        }

        public int ShadowOffsetX
        {
            get => shadowOffsetX;
            set
            {
                shadowOffsetX = value;
                this.Invalidate();
            }
        }

        public int ShadowOffsetY
        {
            get => shadowOffsetY;
            set
            {
                shadowOffsetY = value;
                this.Invalidate();
            }
        }

        public CardPanel()
        {
            this.BackColor = Color.White;
            this.Padding = new Padding(10);
            this.SetStyle(ControlStyles.UserPaint | 
                         ControlStyles.AllPaintingInWmPaint | 
                         ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Draw shadow
            if (shadowSize > 0)
            {
                Rectangle shadowRect = new Rectangle(
                    shadowOffsetX + shadowSize,
                    shadowOffsetY + shadowSize,
                    this.Width - shadowSize * 2,
                    this.Height - shadowSize * 2
                );

                using (GraphicsPath shadowPath = GetFigurePath(shadowRect, borderRadius))
                using (PathGradientBrush shadowBrush = new PathGradientBrush(shadowPath))
                {
                    shadowBrush.CenterColor = shadowColor;
                    shadowBrush.SurroundColors = new Color[] { Color.Transparent };
                    shadowBrush.FocusScales = new PointF(0.8f, 0.8f);
                    graphics.FillPath(shadowBrush, shadowPath);
                }
            }

            // Draw card background
            Rectangle cardRect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
            using (GraphicsPath cardPath = GetFigurePath(cardRect, borderRadius))
            using (SolidBrush cardBrush = new SolidBrush(this.BackColor))
            {
                this.Region = new Region(cardPath);
                graphics.FillPath(cardBrush, cardPath);
            }
        }

        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
