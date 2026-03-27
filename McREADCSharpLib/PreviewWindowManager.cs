using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace McREAD.Utilities
{

    public enum PreviewLayoutMode
    {
        Cascaded,   // Diagonal stagger
        SideBySide, // Vertical stack
        Tiled       // Grid pattern (optional)
    }

    public class PreviewWindowManager
    {
        private readonly List<Form> _openForms = new List<Form>();
        private Point _nextPosition;
        private Size _formSize = new Size(1000, 700);
        private int _margin = 20;
        private int _offset = 30;

        public PreviewLayoutMode LayoutMode { get; set; } = PreviewLayoutMode.Cascaded;

        public void AddForm(Form form)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Size = _formSize;

            // Set position based on layout mode
          //  form.Location = GetNextPosition(form);

            form.FormClosed += (s, e) => _openForms.Remove(form);
            _openForms.Add(form);

            // Double-click to maximize
            form.MouseDoubleClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    form.WindowState = form.WindowState == FormWindowState.Maximized
                        ? FormWindowState.Normal
                        : FormWindowState.Maximized;
                }
            };
        }

        private Point GetNextPosition(Form form)
        {
            var workingArea = Screen.PrimaryScreen.WorkingArea;

            switch (LayoutMode)
            {
                case PreviewLayoutMode.Cascaded:
                    return GetCascadedPosition(workingArea);

                case PreviewLayoutMode.SideBySide:
                    return GetSideBySidePosition(workingArea);

                default:
                    return new Point(_margin, _margin);
            }
        }

        private Point GetCascadedPosition(Rectangle workingArea)
        {
            // Start from top-right
            if (_openForms.Count == 0)
            {
                _nextPosition = new Point(
                    workingArea.Right - _formSize.Width - _margin,
                    workingArea.Top + _margin);
                return _nextPosition;
            }

            // Move down and left
            _nextPosition = new Point(
                _nextPosition.X - _offset,
                _nextPosition.Y + _offset);

            // Reset if out of space
            if (_nextPosition.X < workingArea.Left + _margin ||
                _nextPosition.Y > workingArea.Bottom - _formSize.Height)
            {
                _nextPosition = new Point(
                    workingArea.Right - _formSize.Width - _margin,
                    workingArea.Top + _margin);
            }

            return _nextPosition;
        }

        private Point GetSideBySidePosition(Rectangle workingArea)
        {
            if (_openForms.Count == 0)
            {
                _nextPosition = new Point(
                    workingArea.Right - _formSize.Width - _margin,
                    workingArea.Top + _margin);
                return _nextPosition;
            }

            // Stack vertically on right
            _nextPosition = new Point(
                workingArea.Right - _formSize.Width - _margin,
                _nextPosition.Y + _formSize.Height + _margin);

            // Reset if at bottom
            if (_nextPosition.Y > workingArea.Bottom - _formSize.Height)
            {
                _nextPosition = new Point(
                    workingArea.Right - (_formSize.Width * 2) - (_margin * 2),
                    workingArea.Top + _margin);
            }

            return _nextPosition;
        }

        public void BringAllToFront()
        {
            foreach (var form in _openForms)
            {
                form.BringToFront();
            }
        }
    }
}
