using DevExpress.XtraBars;
using DevExpress.XtraPrinting;
using McREAD.Utilities.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace McREAD.Utilities
{
    public partial class rfrmBaseForm : DevExpress.XtraEditors.XtraForm 
    {
        private BarManager barManager;
        private BarSubItem submenuCaptions;
        private BarButtonItem btnChangeCaption;
        private FormCaptionManager _captionManager;
        private Bar barToolbar;

        public rfrmBaseForm()
        {
            InitializeComponent();
            this.iClose.Tag = this.Tag;
            this.iNew.Tag = this.Tag;
            this.iRefresh.Tag = this.Tag;
            this.iPrint.Tag = this.Tag;
            this.iPrintPreview.Tag = this.Tag;
            this.iSave.Tag = this.Tag;

          
        }

        public void InitFormCaptions(Form form)
        {
            #region InitFormCaption
            //// Initialize caption manager
            //_captionManager = new FormCaptionManager(this);

            //// Load existing captions
            //_captionManager.LoadFormCaptions();

            //// Initialize the caption menu button
            //InitializeCaptionMenuButton();

            InitializeBarManager(form);
            _captionManager = new FormCaptionManager(form);
            _captionManager.LoadCaptions();
            UpdateCaptionMenu();

            #endregion "InitFormCaption


        }


        public void ShowCaptionMenun()
        {

        }
        //    public McREAD.Utilities.CFunctions cfunctions = new CFunctions();
        // Declare the delegate (if using non-generic pattern).

        public delegate void OnRefreshDataActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnRefreshDataActivatedEventHandler OnRefreshDataActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnRefreshDataActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnRefreshDataActivatedEvent != null)
                OnRefreshDataActivatedEvent(this, new EventArgs());
        }

        
        public delegate void OnRestoreLayoutActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnRestoreLayoutActivatedEventHandler OnRestoreLayoutActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnRestoreLayoutActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnRestoreLayoutActivatedEvent != null)
                OnRestoreLayoutActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSaveLayoutActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSaveLayoutActivatedEventHandler OnSaveLayoutActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSaveLayoutActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSaveLayoutActivatedEvent != null)
                OnSaveLayoutActivatedEvent(this, new EventArgs());
        }


        // Declare the delegate (if using non-generic pattern).
        public delegate void OnSaveActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnSaveActivatedEventHandler OnSaveActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnSaveActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnSaveActivatedEvent!=null)
            OnSaveActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPrintActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPrintActivatedEventHandler OnPrintActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPrintActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPrintActivatedEvent != null)
                OnPrintActivatedEvent(this, new EventArgs());
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnPrintPreviewActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnPrintPreviewActivatedEventHandler OnPrintPreviewActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnPrintPreviewActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnPrintPreviewActivatedEvent != null)
                OnPrintPreviewActivatedEvent(this, new EventArgs());
        }


        public delegate void OnNewEntryActivatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnNewEntryActivatedEventHandler OnNewEntryActivatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnNewEntryActivatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnNewEntryActivatedEvent != null)
                OnNewEntryActivatedEvent(this, new EventArgs());
        }


        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.Close();
        }

        private void iPrint_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnPrintActivatedEvent();
        }

        private void iPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnPrintPreviewActivatedEvent();
        }

        private void iSave_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnSaveActivatedEvent();
        }

        //public void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm,  DevExpress.XtraGrid.Views.Grid.GridView grd)
        //{
        //    McREAD.Utilities.CFunctions.SaveLayoutToXML(frm, grd);
        //}
        public void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm,  DevExpress.XtraGrid.Views.Grid.GridView grd)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frm, grd);
        }

        private void iSaveToXML_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnSaveLayoutActivatedEvent();
        }

        private void iRestoreLayout_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnRestoreLayoutActivatedEvent();
        }

        private void iRefresh_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnRefreshDataActivatedEvent();
        }

        private void barCheckItemTopMost_CheckedChanged(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.TopMost = this.barCheckItemTopMost.Checked;

        }

        public void restoreRibbonLayout()

        {
            //Xtraform frm = this as Xtraform;
            McREAD.Utilities.CFunctions.RestoreRibbonLayoutFromXML(this , ref this.ribbonControl1);
  
        }

        public void SaveRibbonLayout()
        {
          McREAD.Utilities.CFunctions.SaveRibbonLayoutToXML(this, this.ribbonControl1);
  
        }

        private void iNew_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            RaiseOnNewEntryActivatedEvent();
        }

        /*
        public void ChangeFormCaption()
        {
            // Create a simple input dialog
            string newCaption = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new Form Caption:",
                "Change Form Caption",
                this.Text,
                -1, -1);

            if (!string.IsNullOrEmpty(newCaption))
            {
                this.Text = newCaption;
                SaveFormCaption();
                MessageBox.Show($"Form caption changed to: {newCaption}", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
  
        
        public void SaveFormCaption()
        {
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument();
            System.Xml.XmlDeclaration xmlDeclaration = doc.CreateXmlDeclaration("1.0", "UTF-8", null);
            XmlElement root = doc.DocumentElement;
            doc.InsertBefore(xmlDeclaration, root);
            XmlElement rootEl = doc.CreateElement(string.Empty, "Caption", string.Empty);



            XmlElement level1 = doc.CreateElement(string.Empty, "FormCaption", string.Empty);
            level1.SetAttribute("Title", Convert.ToString(this.Text));
            //level1.SetAttribute("Value", Convert.ToString(ctl.Value));
            //if (ctl.CheckState == CheckState.Checked)
            //    level1.SetAttribute("Checked", Convert.ToString(true));
            //else
            //    level1.SetAttribute("Checked", Convert.ToString(false));

            //level1.SetAttribute("Enabled", Convert.ToString(ctl.Enabled.ToString()));

            rootEl.AppendChild(level1);


            doc.AppendChild(rootEl);

            McREAD.Utilities.CFunctions.SaveXML(doc, "FormCaption");

        }

        public void ReadFormCaption()
        {
            XmlDocument xDoc = McREAD.Utilities.CFunctions.LoadXML("FormCaption");
            if (xDoc != null)
                if (xDoc.HasChildNodes)
                {

                    foreach (XmlNode entry in xDoc.DocumentElement.ChildNodes)
                    {
                        this.Text = Convert.ToString(entry.Attributes["Title"]?.InnerText);
                        break;
                    }
                }
        }

        private void iChangeFormCaption_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            ChangeFormCaption();
        }


        private void ShowCaptionSelectionMenu(Control parentControl, Point location)
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            // Add existing captions
            foreach (var caption in _captionManager.Captions)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(caption.Title);

                // Add checkmark for current caption
                if (caption.Title == this.Text)
                {
                    item.Checked = true;
                }

                // Add submenu for each caption
                item.DropDownItems.Add(new ToolStripMenuItem("Apply", null, (s, e) =>
                {
                    ApplyCaption(caption.Title);
                }));

                item.DropDownItems.Add(new ToolStripMenuItem("Set as Default", null, (s, e) =>
                {
                    _captionManager.SetDefaultCaption(caption.Title);
                    MessageBox.Show($"'{caption.Title}' set as default caption.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }));

                item.DropDownItems.Add(new ToolStripMenuItem("Delete", null, (s, e) =>
                {
                    if (MessageBox.Show($"Delete caption '{caption.Title}'?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _captionManager.DeleteCaption(caption.Title);
                        _captionManager.SaveFormCaptions();

                        // If current caption was deleted, apply default
                        if (caption.Title == this.Text)
                        {
                            var defaultCaption = _captionManager.Captions.FirstOrDefault(c => c.IsDefault)
                                ?? _captionManager.Captions.FirstOrDefault();
                            if (defaultCaption != null)
                            {
                                this.Text = defaultCaption.Title;
                            }
                        }

                        ShowCaptionSelectionMenu(parentControl, location); // Refresh menu
                    }
                }));

                menu.Items.Add(item);
            }

            // Add separator
            if (_captionManager.Captions.Count > 0)
            {
                menu.Items.Add(new ToolStripSeparator());
            }

            // Add "Add New Caption" option
            ToolStripMenuItem addNewItem = new ToolStripMenuItem("Add New Caption...");
            addNewItem.Click += (s, e) =>
            {
                string newCaption = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter new Form Caption:",
                    "Add New Caption",
                    "",
                    -1, -1);

                if (!string.IsNullOrEmpty(newCaption))
                {
                    string description = Microsoft.VisualBasic.Interaction.InputBox(
                        "Enter description (optional):",
                        "Caption Description",
                        "",
                        -1, -1);

                    _captionManager.AddCaption(newCaption, description);
                    _captionManager.SaveFormCaptions();

                    // Ask if user wants to apply now
                    if (MessageBox.Show($"Apply '{newCaption}' now?", "Apply Caption",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        ApplyCaption(newCaption);
                    }
                }
            };
            menu.Items.Add(addNewItem);

            // Show the menu
            menu.Show(parentControl, location);
        }

        private Button btnCaptionMenu;
        private FormCaptionManager _captionManager;

        private void InitializeCaptionMenuButton()
        {
            btnCaptionMenu = new Button
            {
                Text = "Form Captions ▼",
                Location = new Point(10, 30), // Adjust position as needed
                Size = new Size(120, 25),
                FlatStyle = FlatStyle.Flat
            };

            btnCaptionMenu.Click += (s, e) =>
            {
                ShowCaptionSelectionMenu(btnCaptionMenu, new Point(0, btnCaptionMenu.Height));
            };

            this.Controls.Add(btnCaptionMenu);
        }

        private void ApplyCaption(string title)
        {
            this.Text = title;
            _captionManager.SetCurrentCaption(title);
            _captionManager.SaveFormCaptions();

            MessageBox.Show($"Form caption changed to: {title}", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        public void ChangeFormCaption()
        {
            // Create a simple input dialog
            string newCaption = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new Form Caption:",
                "Change Form Caption",
                this.Text,
                -1, -1);

            if (!string.IsNullOrEmpty(newCaption))
            {
                // Check if caption already exists
                var existingCaption = _captionManager.Captions.FirstOrDefault(c => c.Title == newCaption);

                if (existingCaption != null)
                {
                    // Caption exists, ask if want to apply it
                    var result = MessageBox.Show($"Caption '{newCaption}' already exists. Apply it?",
                        "Caption Exists", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        ApplyCaption(newCaption);
                    }
                }
                else
                {
                    // New caption, add it
                    string description = Microsoft.VisualBasic.Interaction.InputBox(
                        "Enter description (optional):",
                        "Caption Description",
                        "",
                        -1, -1);

                    _captionManager.AddCaption(newCaption, description);
                    ApplyCaption(newCaption);
                }
            }
        }
        */

        private void InitializeBarManager(Form form)
        {
            barManager = new BarManager();
            barManager.Form = form;

            // Create toolbar
            barToolbar = new Bar();
            barToolbar.BarName = "Toolbar";
            barToolbar.DockStyle = BarDockStyle.Top;
            barToolbar.Text = "Toolbar";

            // Create submenu for captions
            submenuCaptions = new BarSubItem(barManager, "Form Captions");
            submenuCaptions.Glyph = DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/forward_16x16.png");

            // Add "Add New" button to submenu
            BarButtonItem btnAddNew = new BarButtonItem(barManager, "Add New Caption...");
            btnAddNew.Glyph = DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/add_16x16.png");
            btnAddNew.ItemClick += BtnAddNew_ItemClick;
            submenuCaptions.AddItem(btnAddNew);

            // Add separator
            //submenuCaptions.AddItem(new BarItemSeparator());

            // Create change caption button
            btnChangeCaption = new BarButtonItem(barManager, "Change Current Caption");
            btnChangeCaption.Glyph = DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/editname_16x16.png");
            btnChangeCaption.ItemClick += BtnChangeCaption_ItemClick;

            // Add items to toolbar
            barToolbar.AddItem(submenuCaptions);
            barToolbar.AddItem(btnChangeCaption);

            // Add toolbar to manager
            barManager.Bars.Add(barToolbar);
        }

        private void UpdateCaptionMenu()
        {
            // Clear existing caption items (keep the first two)
            while (submenuCaptions.ItemLinks.Count > 2)
            {
                submenuCaptions.ItemLinks.RemoveAt(2);
            }

            // Add captions
            foreach (var caption in _captionManager.Captions.OrderByDescending(c => c.DateCreated))
            {
                BarButtonItem captionItem = new BarButtonItem(barManager, caption.Title);

                if (caption.Title == this.Text)
                {
                    captionItem.Glyph = DevExpress.Images.ImageResourceCache.Default.GetImage("images/state/check_16x16.png");
                }

                captionItem.Tag = caption;
                captionItem.DropDownEnabled = true;

                // Create popup menu for this caption
                PopupMenu popupMenu = new PopupMenu(barManager);

                // Apply button
                BarButtonItem applyItem = new BarButtonItem(barManager, "Apply");
                applyItem.Glyph = DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/apply_16x16.png");
                applyItem.ItemClick += (s, e) => ApplyCaption(caption.Title);

                // Default button
                BarButtonItem defaultItem = new BarButtonItem(barManager,
                    caption.IsDefault ? "Default (Current)" : "Set as Default");
                defaultItem.Glyph = DevExpress.Images.ImageResourceCache.Default.GetImage("images/state/priority-default_16x16.png");
                defaultItem.Enabled = !caption.IsDefault;
                defaultItem.ItemClick += (s, e) =>
                {
                    _captionManager.SetDefaultCaption(caption.Title);
                    UpdateCaptionMenu();
                };

                // Delete button
                BarButtonItem deleteItem = new BarButtonItem(barManager, "Delete");
                deleteItem.Glyph = DevExpress.Images.ImageResourceCache.Default.GetImage("images/actions/deletelist_16x16.png");
                deleteItem.ItemClick += (s, e) =>
                {
                    if (MessageBox.Show($"Delete caption '{caption.Title}'?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _captionManager.DeleteCaption(caption.Title);
                        _captionManager.SaveCaptions();

                        if (caption.Title == this.Text)
                        {
                            var defaultCaption = _captionManager.Captions.FirstOrDefault(c => c.IsDefault)
                                ?? _captionManager.Captions.FirstOrDefault();
                            if (defaultCaption != null)
                            {
                                this.Text = defaultCaption.Title;
                            }
                        }

                        UpdateCaptionMenu();
                    }
                };

                popupMenu.AddItem(applyItem);
                popupMenu.AddItem(defaultItem);
                //popupMenu.AddItem(new BarItemSeparator());
                popupMenu.AddItem(deleteItem);

                captionItem.DropDownControl = popupMenu;
                submenuCaptions.AddItem(captionItem);
            }
        }

        private void BtnAddNew_ItemClick(object sender, ItemClickEventArgs e)
        {
            string newCaption = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter new Form Caption:",
                "Add New Caption",
                "",
                -1, -1);

            if (!string.IsNullOrEmpty(newCaption))
            {
                string description = Microsoft.VisualBasic.Interaction.InputBox(
                    "Enter description (optional):",
                    "Caption Description",
                    "",
                    -1, -1);

                _captionManager.AddCaption(newCaption, description);
                _captionManager.SaveCaptions();

                if (MessageBox.Show($"Apply '{newCaption}' now?", "Apply Caption",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ApplyCaption(newCaption);
                }

                UpdateCaptionMenu();
            }
        }

        private void BtnChangeCaption_ItemClick(object sender, ItemClickEventArgs e)
        {
           // ChangeFormCaption();
        }

        private void ApplyCaption(string title)
        {
            this.Text = title;
            _captionManager.SetCurrentCaption(title);
            _captionManager.SaveCaptions();
            UpdateCaptionMenu();

            MessageBox.Show($"Form caption changed to: {title}", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void iChangeFormCaption_ItemClick(object sender, ItemClickEventArgs e)
        {
            
        }
    }
}
