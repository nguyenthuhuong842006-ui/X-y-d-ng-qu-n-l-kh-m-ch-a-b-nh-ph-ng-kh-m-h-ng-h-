using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PhongKhamYTe.Controls
{
    /// <summary>
    /// Loading overlay control that displays a semi-transparent panel with a spinner
    /// Used to indicate background operations and prevent user interaction during processing
    /// </summary>
    public class LoadingOverlay : Panel
    {
        private Timer animationTimer;
        private int rotationAngle = 0;
        private const int SPINNER_SIZE = 48;
        private const int SPINNER_THICKNESS = 4;
        private Label lblMessage;
        private string loadingMessage = "Đang xử lý...";

        /// <summary>
        /// Gets or sets the loading message displayed below the spinner
        /// </summary>
        public string LoadingMessage
        {
            get => loadingMessage;
            set
            {
                loadingMessage = value;
                if (lblMessage != null)
                {
                    lblMessage.Text = value;
                }
            }
        }

        public LoadingOverlay()
        {
            // Set up the overlay panel
            this.BackColor = Color.FromArgb(128, 0, 0, 0); // Semi-transparent black
            this.Dock = DockStyle.Fill;
            this.Visible = false;
            this.BringToFront();

            // Set up double buffering for smooth animation
            this.SetStyle(ControlStyles.UserPaint |
                         ControlStyles.AllPaintingInWmPaint |
                         ControlStyles.OptimizedDoubleBuffer, true);

            // Create loading message label
            lblMessage = new Label
            {
                Text = loadingMessage,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                AutoSize = true,
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblMessage);

            // Set up animation timer
            animationTimer = new Timer
            {
                Interval = 30 // ~33 FPS for smooth animation
            };
            animationTimer.Tick += AnimationTimer_Tick;

            // Center the label when the overlay is resized
            this.Resize += LoadingOverlay_Resize;
        }

        /// <summary>
        /// Shows the loading overlay with optional custom message
        /// </summary>
        /// <param name="message">Optional custom loading message</param>
        public void Show(string message = null)
        {
            if (message != null)
            {
                LoadingMessage = message;
            }

            this.Visible = true;
            this.BringToFront();
            animationTimer.Start();
            
            // Disable parent form controls to prevent interaction
            if (this.Parent is Form parentForm)
            {
                parentForm.Enabled = false;
            }
        }

        /// <summary>
        /// Hides the loading overlay
        /// </summary>
        public new void Hide()
        {
            animationTimer.Stop();
            this.Visible = false;
            
            // Re-enable parent form controls
            if (this.Parent is Form parentForm)
            {
                parentForm.Enabled = true;
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            rotationAngle = (rotationAngle + 10) % 360;
            this.Invalidate(); // Trigger repaint
        }

        private void LoadingOverlay_Resize(object sender, EventArgs e)
        {
            // Center the message label
            if (lblMessage != null)
            {
                lblMessage.Location = new Point(
                    (this.Width - lblMessage.Width) / 2,
                    (this.Height / 2) + SPINNER_SIZE + 20
                );
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;

            // Calculate spinner position (centered)
            int centerX = this.Width / 2;
            int centerY = this.Height / 2;
            Rectangle spinnerRect = new Rectangle(
                centerX - SPINNER_SIZE / 2,
                centerY - SPINNER_SIZE / 2,
                SPINNER_SIZE,
                SPINNER_SIZE
            );

            // Draw the spinner
            DrawSpinner(graphics, spinnerRect, rotationAngle);
        }

        private void DrawSpinner(Graphics graphics, Rectangle rect, int angle)
        {
            // Draw circular spinner with gradient effect
            using (Pen pen = new Pen(Color.White, SPINNER_THICKNESS))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                // Draw multiple arcs with decreasing opacity for trail effect
                for (int i = 0; i < 8; i++)
                {
                    int arcAngle = angle - (i * 45);
                    int opacity = 255 - (i * 30);
                    if (opacity < 50) opacity = 50;

                    pen.Color = Color.FromArgb(opacity, Color.White);
                    
                    // Draw arc segment
                    graphics.DrawArc(pen, rect, arcAngle, 30);
                }
            }

            // Draw center circle for better visual
            using (SolidBrush centerBrush = new SolidBrush(Color.FromArgb(100, Color.White)))
            {
                int centerSize = 8;
                Rectangle centerRect = new Rectangle(
                    rect.X + (rect.Width - centerSize) / 2,
                    rect.Y + (rect.Height - centerSize) / 2,
                    centerSize,
                    centerSize
                );
                graphics.FillEllipse(centerBrush, centerRect);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (animationTimer != null)
                {
                    animationTimer.Stop();
                    animationTimer.Dispose();
                }
                if (lblMessage != null)
                {
                    lblMessage.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// Creates and adds a LoadingOverlay to the specified form
        /// </summary>
        /// <param name="parentForm">The form to add the overlay to</param>
        /// <returns>The created LoadingOverlay instance</returns>
        public static LoadingOverlay CreateForForm(Form parentForm)
        {
            LoadingOverlay overlay = new LoadingOverlay();
            parentForm.Controls.Add(overlay);
            overlay.BringToFront();
            return overlay;
        }
    }
}
