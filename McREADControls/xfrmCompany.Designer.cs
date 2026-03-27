namespace Enterprise.Controls
{
    partial class xfrmCompany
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xfrmCompany));
            this.xctlCompany1 = new Enterprise.Controls.xctlCompany();
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.ribbonPage1 = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.iSave = new DevExpress.XtraBars.BarButtonItem();
            this.iClose = new DevExpress.XtraBars.BarButtonItem();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).BeginInit();
            this.panelControl0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonControl0
            // 
            this.ribbonControl0.ExpandCollapseItem.Id = 0;
            this.ribbonControl0.Location = new System.Drawing.Point(0, 150);
            this.ribbonControl0.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            // 
            // 
            // 
            this.ribbonControl0.SearchEditItem.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Left;
            this.ribbonControl0.SearchEditItem.EditWidth = 150;
            this.ribbonControl0.SearchEditItem.Id = -5000;
            this.ribbonControl0.SearchEditItem.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.ribbonControl0.Size = new System.Drawing.Size(1172, 140);
            // 
            // panelControl0
            // 
            this.panelControl0.Controls.Add(this.xctlCompany1);
            this.panelControl0.Location = new System.Drawing.Point(0, 290);
            this.panelControl0.Margin = new System.Windows.Forms.Padding(3);
            this.panelControl0.Size = new System.Drawing.Size(1172, 279);
            // 
            // ribbonStatusBar0
            // 
            this.ribbonStatusBar0.Location = new System.Drawing.Point(0, 569);
            this.ribbonStatusBar0.Margin = new System.Windows.Forms.Padding(3);
            this.ribbonStatusBar0.Size = new System.Drawing.Size(1172, 27);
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
            // progressBarControl0
            // 
            // 
            // xctlCompany1
            // 
            this.xctlCompany1.AutoScroll = true;
            this.xctlCompany1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.xctlCompany1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xctlCompany1.IsNotEmpty = false;
            this.xctlCompany1.Location = new System.Drawing.Point(3, 3);
            this.xctlCompany1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.xctlCompany1.Name = "xctlCompany1";
            this.xctlCompany1.Size = new System.Drawing.Size(1166, 273);
            this.xctlCompany1.TabIndex = 0;
            this.xctlCompany1.OnCompanyNameUpdatedEvent += new Enterprise.Controls.xctlCompany.OnCompanyNameUpdatedEventHandler(this.xctlCompany1_OnCompanyNameUpdatedEvent);
            this.xctlCompany1.Load += new System.EventHandler(this.xctlCompany1_Load);
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ApplicationButtonText = null;
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl1.ExpandCollapseItem,
            this.ribbonControl1.SearchEditItem});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.MaxItemId = 3;
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPage1});
            this.ribbonControl1.Size = new System.Drawing.Size(1172, 150);
            this.ribbonControl1.Visible = false;
            // 
            // ribbonPage1
            // 
            this.ribbonPage1.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1});
            this.ribbonPage1.Name = "ribbonPage1";
            this.ribbonPage1.Text = "Home";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.iSave);
            this.ribbonPageGroup1.ItemLinks.Add(this.iClose);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "Company Entry";
            // 
            // iSave
            // 
            this.iSave.Caption = "Save";
            this.iSave.Enabled = false;
            this.iSave.Id = 1;
            this.iSave.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.FloppyDisk;
            this.iSave.Name = "iSave";
            this.iSave.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSave_ItemClick);
            // 
            // iClose
            // 
            this.iClose.Caption = "Close";
            this.iClose.Id = 2;
            this.iClose.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources._075b_UpFolder_32x32_72;
            this.iClose.Name = "iClose";
            this.iClose.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iClose_ItemClick);
            // 
            // panelControl1
            // 
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl1.Location = new System.Drawing.Point(0, 150);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1172, 446);
            this.panelControl1.TabIndex = 3;
            this.panelControl1.Visible = false;
            // 
            // xfrmCompany
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1172, 622);
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.ribbonControl1);
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "xfrmCompany";
            this.Text = "Company Entry";
            this.OnRestoreLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnRestoreLayoutActivatedEventHandler(this.xfrmCompany_OnRestoreLayoutActivatedEvent);
            this.OnSaveLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveLayoutActivatedEventHandler(this.xfrmCompany_OnSaveLayoutActivatedEvent);
            this.OnSaveActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveActivatedEventHandler(this.xfrmCompany_OnSaveActivatedEvent);
            this.Load += new System.EventHandler(this.xfrmCompany_Load);
            this.Controls.SetChildIndex(this.ribbonControl1, 0);
            this.Controls.SetChildIndex(this.panelControl1, 0);
            this.Controls.SetChildIndex(this.ribbonStatusBar0, 0);
            this.Controls.SetChildIndex(this.ribbonControl0, 0);
            this.Controls.SetChildIndex(this.panelControl0, 0);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).EndInit();
            this.panelControl0.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.BarButtonItem iSave;
        private DevExpress.XtraBars.BarButtonItem iClose;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPage1;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        public xctlCompany xctlCompany1;
    }
}