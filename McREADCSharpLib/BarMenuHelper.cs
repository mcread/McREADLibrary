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
   public static class BarMenuHelper
    {
        public static void AddBarMenuItem(Form parentForm, string[] files, Action<string> onFileSelected)
        {
            if (parentForm == null)
                throw new ArgumentNullException(nameof(parentForm));
            if (files == null || files.Length == 0)
                throw new ArgumentException("No files provided to add to the menu.", nameof(files));
            if (onFileSelected == null)
                throw new ArgumentNullException(nameof(onFileSelected));

            if (parentForm.InvokeRequired)
            {
                parentForm.Invoke(new Action(() => AddBarMenuItem(parentForm, files, onFileSelected)));
                return;
            }


            // Initialize the BarManager
            BarManager barManager = new BarManager { Form = parentForm };

            // Create the main menu bar if it doesn't already exist
            Bar mainMenu = barManager.Bars[0]; //.FirstOrDefault(b => b.BarName == "BarManager1");
            if (mainMenu == null)
            {
                mainMenu = new Bar(barManager, "Main menu")
                {
                    DockStyle = BarDockStyle.Top // Dock the menu bar at the top of the form
                };
            }

            // Create a BarSubItem for the files (Dropdown menu)
            BarSubItem fileMenuItem = new BarSubItem(barManager, "Select File");

            // Add BarButtonItems for each file
            foreach (var file in files)
            {
                var barButtonItem = new BarButtonItem(barManager, Path.GetFileName(file))
                {
                    Tag = file // Store the full file path in the Tag property
                };

                // Handle the ItemClick event
                barButtonItem.ItemClick += (sender, e) =>
                {
                    string selectedFile = e.Item.Tag.ToString();
                    onFileSelected(selectedFile); // Invoke the callback when the user clicks an item
                };

                fileMenuItem.AddItem(barButtonItem); // Add the file item to the dropdown menu
            }

            // Add the dropdown menu to the main menu bar
            if (!mainMenu.ItemLinks.Any(link => link.Item == fileMenuItem))
            {
                barManager.Items.Add(fileMenuItem); // Add the BarSubItem to the BarManager
                mainMenu.AddItem(fileMenuItem);    // Add the dropdown menu to the main menu bar
            }
        }

        public static void AddBarMenuItem(BarManager barManager, string[] files, Action<string> onFileSelected)
        {
            if (barManager == null)
                throw new ArgumentNullException(nameof(barManager));
            if (files == null || files.Length == 0)
                throw new ArgumentException("No files provided to add to the menu.", nameof(files));
            if (onFileSelected == null)
                throw new ArgumentNullException(nameof(onFileSelected));

            // Find or create the main menu bar
            Bar mainMenu = barManager.Bars.FirstOrDefault(b => b.BarName == "Main menu");
            if (mainMenu == null)
                throw new InvalidOperationException("The BarManager does not have a 'Main menu' bar.");

            // Create a BarSubItem for the files (Dropdown menu)
            BarSubItem fileMenuItem = barManager.Items.OfType<BarSubItem>()
                .FirstOrDefault(item => item.Caption == "Select File");

            if (fileMenuItem == null)
            {
                // If the menu item doesn't exist, create it
                fileMenuItem = new BarSubItem(barManager, "Select File");
                barManager.Items.Add(fileMenuItem); // Add to the BarManager
                mainMenu.AddItem(fileMenuItem);     // Add to the main menu bar
            }
            else
            {
                // Clear existing items if the menu already exists
                fileMenuItem.ItemLinks.Clear();
            }

            // Add BarButtonItems for each file
            foreach (var file in files)
            {
                var barButtonItem = new BarButtonItem(barManager, Path.GetFileName(file))
                {
                    Tag = file // Store the full file path in the Tag property
                };

                // Handle the ItemClick event
                barButtonItem.ItemClick += (sender, e) =>
                {
                    string selectedFile = e.Item.Tag.ToString();
                    onFileSelected(selectedFile); // Invoke the callback when the user clicks an item
                };

                fileMenuItem.AddItem(barButtonItem); // Add the file item to the dropdown menu
            }
        }


    }
}
