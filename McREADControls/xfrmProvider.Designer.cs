namespace Enterprise.Controls
{
    partial class xfrmProvider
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
            this.xctlProvider1 = new Enterprise.Controls.xctlProvider();
            this.ribbonControl1 = new DevExpress.XtraBars.Ribbon.RibbonControl();
            this.iSaveProvider = new DevExpress.XtraBars.BarButtonItem();
            this.iClose = new DevExpress.XtraBars.BarButtonItem();
            this.ribbonPageProvider = new DevExpress.XtraBars.Ribbon.RibbonPage();
            this.ribbonPageGroup1 = new DevExpress.XtraBars.Ribbon.RibbonPageGroup();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // xctlProvider1
            // 
            this.xctlProvider1.AutoScroll = true;
            this.xctlProvider1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.xctlProvider1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xctlProvider1.IsNotEmpty = false;
            this.xctlProvider1.Location = new System.Drawing.Point(3, 3);
            this.xctlProvider1.Name = "xctlProvider1";
            this.xctlProvider1.Size = new System.Drawing.Size(1003, 379);
            this.xctlProvider1.TabIndex = 0;
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ApplicationButtonText = null;
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.ribbonControl1.ExpandCollapseItem,
            this.iSaveProvider,
            this.iClose,
            this.ribbonControl1.SearchEditItem});
            this.ribbonControl1.Location = new System.Drawing.Point(0, 0);
            this.ribbonControl1.MaxItemId = 3;
            this.ribbonControl1.Name = "ribbonControl1";
            this.ribbonControl1.Pages.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPage[] {
            this.ribbonPageProvider});
            this.ribbonControl1.Size = new System.Drawing.Size(1009, 140);
            // 
            // iSaveProvider
            // 
            this.iSaveProvider.Caption = "Save";
            this.iSaveProvider.Id = 1;
            this.iSaveProvider.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources.FloppyDisk;
            this.iSaveProvider.Name = "iSaveProvider";
            this.iSaveProvider.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iSaveProvider_ItemClick);
            // 
            // iClose
            // 
            this.iClose.Caption = "Close";
            this.iClose.Id = 2;
            this.iClose.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources._075b_UpFolder_32x32_72;
            this.iClose.Name = "iClose";
            this.iClose.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.iClose_ItemClick);
            // 
            // ribbonPageProvider
            // 
            this.ribbonPageProvider.Groups.AddRange(new DevExpress.XtraBars.Ribbon.RibbonPageGroup[] {
            this.ribbonPageGroup1});
            this.ribbonPageProvider.Name = "ribbonPageProvider";
            this.ribbonPageProvider.Text = "Home";
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.iSaveProvider);
            this.ribbonPageGroup1.ItemLinks.Add(this.iClose);
            this.ribbonPageGroup1.Name = "ribbonPageGroup1";
            this.ribbonPageGroup1.Text = "Supplier Entry";
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.xctlProvider1);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl1.Location = new System.Drawing.Point(0, 140);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1009, 385);
            this.panelControl1.TabIndex = 1;
            // 
            // xfrmProvider
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1009, 525);
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.ribbonControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "xfrmProvider";
            this.Text = "Supplier Dialog";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.xfrmProvider_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraBars.Ribbon.RibbonControl ribbonControl1;
        private DevExpress.XtraBars.Ribbon.RibbonPage ribbonPageProvider;
        private DevExpress.XtraBars.Ribbon.RibbonPageGroup ribbonPageGroup1;
        private DevExpress.XtraBars.BarButtonItem iSaveProvider;
        private DevExpress.XtraBars.BarButtonItem iClose;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        public xctlProvider xctlProvider1;
    }
}