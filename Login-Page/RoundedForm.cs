using System;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace Login_Page
{
    public class RoundedForm : Form
    {
        private readonly int _cornerRadius = 20; // Adjust this value to change corner roundness

        public RoundedForm()
        {
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true; // Reduce flicker
            this.SetStyle(ControlStyles.ResizeRedraw, true); // Redraw on resize
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Only apply rounded region at runtime, not design time
            if (!this.DesignMode)
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    Rectangle rect = new Rectangle(0, 0, this.Width - 1, this.Height - 1);
                    int diameter = _cornerRadius * 2;

                    path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90); // Top-left
                    path.AddArc(rect.Width - diameter, rect.Y, diameter, diameter, 270, 90); // Top-right
                    path.AddArc(rect.Width - diameter, rect.Height - diameter, diameter, diameter, 0, 90); // Bottom-right
                    path.AddArc(rect.X, rect.Height - diameter, diameter, diameter, 90, 90); // Bottom-left
                    path.CloseFigure();

                    this.Region = new Region(path);

                    // Optional: Draw a border
                    using (Pen pen = new Pen(Color.Gray, 1))
                    {
                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }
        }

        // Draggable functionality (same as before)
        private bool _isDragging;
        private Point _lastLocation;

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && !this.DesignMode)
            {
                _isDragging = true;
                _lastLocation = e.Location;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_isDragging)
            {
                this.Location = new Point(
                    (this.Location.X - _lastLocation.X) + e.X,
                    (this.Location.Y - _lastLocation.Y) + e.Y);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isDragging = false;
        }
    }
}