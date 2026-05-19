using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PhongKhamYTe.Controls
{
    public class StatusBadge : Label
    {
        public enum BadgeStatus
        {
            ChoKham,      // Chờ khám - Orange
            DaKham,       // Đã khám - Green
            DangKham,     // Đang khám - Blue
            Huy,          // Hủy - Red
            KhongDen,     // Không đến - Red
            DoiLich,      // Dời lịch - Gray
            SanSang,      // Sẵn sàng - Green (for doctor status)
            Ban,          // Bận - Yellow (for doctor status)
            Nghi          // Nghỉ - Red (for doctor status)
        }

        private BadgeStatus status = BadgeStatus.ChoKham;
        private int borderRadius = 4;

        public BadgeStatus Status
        {
            get => status;
            set
            {
                status = value;
                UpdateAppearance();
            }
        }

        public int BorderRadius
        {
            get => borderRadius;
            set
            {
                borderRadius = value;
                this.Invalidate();
            }
        }

        public StatusBadge()
        {
            this.AutoSize = false;
            this.Size = new Size(100, 24);
            this.TextAlign = ContentAlignment.MiddleCenter;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.SetStyle(ControlStyles.UserPaint | 
                         ControlStyles.AllPaintingInWmPaint | 
                         ControlStyles.OptimizedDoubleBuffer, true);
            UpdateAppearance();
        }

        private void UpdateAppearance()
        {
            switch (status)
            {
                case BadgeStatus.ChoKham:
                    this.BackColor = Color.FromArgb(255, 243, 224); // Light orange
                    this.ForeColor = Color.FromArgb(230, 81, 0);    // Dark orange
                    this.Text = "Chờ khám";
                    break;

                case BadgeStatus.DaKham:
                    this.BackColor = Color.FromArgb(232, 245, 233); // Light green
                    this.ForeColor = Color.FromArgb(46, 125, 50);   // Dark green
                    this.Text = "Đã khám";
                    break;

                case BadgeStatus.DangKham:
                    this.BackColor = Color.FromArgb(227, 242, 253); // Light blue
                    this.ForeColor = Color.FromArgb(21, 101, 192);  // Dark blue
                    this.Text = "Đang khám";
                    break;

                case BadgeStatus.Huy:
                    this.BackColor = Color.FromArgb(255, 235, 238); // Light red
                    this.ForeColor = Color.FromArgb(198, 40, 40);   // Dark red
                    this.Text = "Hủy";
                    break;

                case BadgeStatus.KhongDen:
                    this.BackColor = Color.FromArgb(255, 235, 238); // Light red
                    this.ForeColor = Color.FromArgb(198, 40, 40);   // Dark red
                    this.Text = "Không đến";
                    break;

                case BadgeStatus.DoiLich:
                    this.BackColor = Color.FromArgb(245, 245, 245); // Light gray
                    this.ForeColor = Color.FromArgb(97, 97, 97);    // Dark gray
                    this.Text = "Dời lịch";
                    break;

                case BadgeStatus.SanSang:
                    this.BackColor = Color.FromArgb(232, 245, 233); // Light green
                    this.ForeColor = Color.FromArgb(46, 125, 50);   // Dark green
                    this.Text = "🟢 Sẵn sàng";
                    break;

                case BadgeStatus.Ban:
                    this.BackColor = Color.FromArgb(255, 248, 225); // Light yellow
                    this.ForeColor = Color.FromArgb(245, 124, 0);   // Dark yellow
                    this.Text = "🟡 Bận";
                    break;

                case BadgeStatus.Nghi:
                    this.BackColor = Color.FromArgb(255, 235, 238); // Light red
                    this.ForeColor = Color.FromArgb(198, 40, 40);   // Dark red
                    this.Text = "🔴 Nghỉ";
                    break;
            }

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);

            if (borderRadius > 0)
            {
                using (GraphicsPath path = GetFigurePath(rect, borderRadius))
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    this.Region = new Region(path);
                    graphics.FillPath(brush, path);
                }
            }
            else
            {
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    graphics.FillRectangle(brush, rect);
                }
            }

            // Draw text
            TextRenderer.DrawText(
                graphics,
                this.Text,
                this.Font,
                rect,
                this.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter
            );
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
