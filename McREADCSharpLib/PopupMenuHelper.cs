using DevExpress.XtraBars;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace McREAD.Utilities
{
    public static class PopupMenuHelper
    {
        /// <summary>
        /// Displays a DevExpress Popup Menu with the given list of files.
        /// </summary>
        /// <param name="parentForm">The parent form where the popup will be shown.</param>
        /// <param name="files">The list of file paths to display in the popup menu.</param>
        /// <param name="onFileSelected">Action to invoke when a file is selected.</param>
        public static void ShowPopupMenu(Form parentForm, string[] files, Action<string> onFileSelected)
        {
            if (parentForm == null)
                throw new ArgumentNullException(nameof(parentForm));

            if (files == null || files.Length == 0)
                throw new ArgumentException("No files provided to display in the popup menu.", nameof(files));

            if (onFileSelected == null)
                throw new ArgumentNullException(nameof(onFileSelected));

            if (files.Length == 1)
            {
                // If only one file, directly process it
                onFileSelected(files[0]);
                return;
            }

            if (parentForm.InvokeRequired)
            {
                parentForm.Invoke(new Action(() => ShowPopupMenu(parentForm, files, onFileSelected)));
                return;
            }

            // Initialize the BarManager and PopupMenu
            BarManager barManager = new BarManager
            {
                Form = parentForm
            };
            PopupMenu popupMenu = new PopupMenu(barManager);

            // Add files to the popup menu
            foreach (var file in files)
            {
                var barButtonItem = new BarButtonItem(barManager, Path.GetFileName(file))
                {
                    Tag = file // Store full file path in the Tag
                };

                // Add click event handler
                barButtonItem.ItemClick += (sender, e) =>
                {
                    string selectedFile = e.Item.Tag.ToString();
                    onFileSelected(selectedFile); // Invoke the callback with the selected file
                };

                popupMenu.AddItem(barButtonItem);
            }

            // Calculate the center of the parent form
            int centerX = parentForm.Left + parentForm.Width / 2;
            int centerY = parentForm.Top + parentForm.Height / 2;

            // Display the popup menu at the center position
             if (Control.MouseButtons == MouseButtons.None)
            {
                popupMenu.ShowPopup(new System.Drawing.Point(centerX, centerY));
              //popupMenu.ShowPopup(Cursor.Position);
            }
        }


    }
}
