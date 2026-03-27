namespace Enterprise.Controls
{
    partial class xfrmCustomer
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xfrmCustomer));
            this.xctlCustomer1 = new Enterprise.Controls.xctlCustomer();
            this.iSave = new DevExpress.XtraBars.BarButtonItem();
            this.iClose = new DevExpress.XtraBars.BarButtonItem();
            this.iSaveCustomer = new DevExpress.XtraBars.BarButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).BeginInit();
            this.panelControl0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // barAndDockingController0
            // 
            this.barAndDockingController0.PropertiesBar.AllowLinkLighting = false;
            // 
            // defaultBarAndDockingController0
            // 
            this.defaultBarAndDockingController0.Controller.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.defaultBarAndDockingController0.Controller.LookAndFeel.UseDefaultLookAndFeel = false;
            this.defaultBarAndDockingController0.Controller.LookAndFeel.UseWindowsXPTheme = true;
            // 
            // bsiUtil
            // 
            this.bsiUtil.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.Image")));
            this.bsiUtil.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.LargeImage")));
            // 
            // ribbonPageGroup0
            // 
            this.ribbonPageGroup0.ItemLinks.Add(this.iSaveCustomer);
            // 
            // ribbonControl0
            // 
            this.ribbonControl0.ExpandCollapseItem.Id = 0;
            this.ribbonControl0.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.iSaveCustomer});
            this.ribbonControl0.MaxItemId = 21;
            // 
            // 
            // 
            this.ribbonControl0.SearchEditItem.AccessibleName = "Search Item";
            this.ribbonControl0.SearchEditItem.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Left;
            this.ribbonControl0.SearchEditItem.EditWidth = 150;
            this.ribbonControl0.SearchEditItem.Id = -5000;
            this.ribbonControl0.SearchEditItem.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.ribbonControl0.Size = new System.Drawing.Size(1186, 150);
            // 
            // panelControl0
            // 
            this.panelControl0.Controls.Add(this.xctlCustomer1);
            this.panelControl0.Size = new System.Drawing.Size(1186, 528);
            // 
            // ribbonStatusBar0
            // 
            this.ribbonStatusBar0.Location = new System.Drawing.Point(0, 678);
            this.ribbonStatusBar0.Size = new System.Drawing.Size(1186, 27);
            // 
            // progressBarControl0
            // 
            // 
            // xctlCustomer1
            // 
            this.xctlCustomer1.AutoScroll = true;
            this.xctlCustomer1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.xctlCustomer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xctlCustomer1.IsNotEmpty = false;
            this.xctlCustomer1.Location = new System.Drawing.Point(2, 2);
            this.xctlCustomer1.Name = "xctlCustomer1";
            this.xctlCustomer1.Size = new System.Drawing.Size(1182, 524);
            this.xctlCustomer1.TabIndex = 0;
            this.xctlCustomer1.OnCustomerNameUpdatedEvent += new Enterprise.Controls.xctlCustomer.OnCustomerNameUpdatedEventHandler(this.xctlCustomer1_OnCustomerNameUpdatedEvent);
            // 
            // iSave
            // 
            this.iSave.Name = "iSave";
            // 
            // iClose
            // 
            this.iClose.Name = "iClose";
            // 
            // iSaveCustomer
            // 
            this.iSaveCustomer.Caption = "Save Customer";
            this.iSaveCustomer.Id = 20;
            this.iSaveCustomer.ImageOptions.Image = global::Enterprise.Controls.Properties.Resources.FloppyDisk;
            this.iSaveCustomer.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.FloppyDisk;
            this.iSaveCustomer.Name = "iSaveCustomer";
            this.iSaveCustomer.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSaveCustomer_ItemClick);
            // 
            // xfrmCustomer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1186, 727);
            this.Name = "xfrmCustomer";
            this.Text = "Customer Entry";
            this.OnRestoreLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnRestoreLayoutActivatedEventHandler(this.xfrmCustomer_OnRestoreLayoutActivatedEvent);
            this.OnSaveLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveLayoutActivatedEventHandler(this.xfrmCustomer_OnSaveLayoutActivatedEvent);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).EndInit();
            this.panelControl0.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public xctlCustomer xctlCustomer1;
        private DevExpress.XtraBars.BarButtonItem iSaveCustomer;
        private DevExpress.XtraBars.BarButtonItem iSave;
        private DevExpress.XtraBars.BarButtonItem iClose;
        //private DevExpress.XtraBars.BarButtonItem iSave;
        //private DevExpress.XtraBars.BarButtonItem iClose;
    }
}