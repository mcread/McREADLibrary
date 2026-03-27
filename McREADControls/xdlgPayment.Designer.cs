namespace Enterprise.Controls
{
    partial class xdlgPayment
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
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraPrinting.Drawing.Watermark watermark1 = new DevExpress.XtraPrinting.Drawing.Watermark();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(xdlgPayment));
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.calcEditPayment = new DevExpress.XtraEditors.CalcEdit();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemTotalPayment = new DevExpress.XtraLayout.LayoutControlItem();
            this.jobBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.jobTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.JobTableAdapter();
            this.barButtonItemOK = new DevExpress.XtraBars.BarButtonItem();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.calcEditPayment.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTotalPayment)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonStatusBar1
            // 
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 207);
            this.ribbonStatusBar1.Size = new System.Drawing.Size(532, 27);
            // 
            // defaultBarAndDockingController1
            // 
            this.defaultBarAndDockingController1.Controller.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseDefaultLookAndFeel = false;
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseWindowsXPTheme = true;
            // 
            // printingSystem1
            // 
            watermark1.Id = "Watermark1";
            watermark1.Text = "MCREAD";
            this.printingSystem1.Watermarks.AddRange(new DevExpress.XtraPrinting.Drawing.Watermark[] {
            watermark1});
            // 
            // ribbonPageGroup1
            // 
            this.ribbonPageGroup1.ItemLinks.Add(this.barButtonItemOK);
            // 
            // iPrint
            // 
            this.iPrint.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iPrint.ImageOptions.LargeImage")));
            // 
            // iPrintPreview
            // 
            this.iPrintPreview.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iPrintPreview.ImageOptions.LargeImage")));
            // 
            // iNew
            // 
            this.iNew.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iNew.ImageOptions.LargeImage")));
            // 
            // iSave
            // 
            this.iSave.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iSave.ImageOptions.LargeImage")));
            // 
            // iClose
            // 
            this.iClose.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iClose.ImageOptions.LargeImage")));
            // 
            // iSaveToXML
            // 
            this.iSaveToXML.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iSaveToXML.ImageOptions.Image")));
            // 
            // iRestoreLayout
            // 
            this.iRestoreLayout.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iRestoreLayout.ImageOptions.Image")));
            // 
            // iRefresh
            // 
            this.iRefresh.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("iRefresh.ImageOptions.Image")));
            this.iRefresh.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("iRefresh.ImageOptions.LargeImage")));
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Items.AddRange(new DevExpress.XtraBars.BarItem[] {
            this.barButtonItemOK});
            this.ribbonControl1.MaxItemId = 12;
            this.ribbonControl1.Size = new System.Drawing.Size(532, 150);
            // 
            // barAndDockingController1
            // 
            this.barAndDockingController1.PropertiesBar.AllowLinkLighting = false;
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.calcEditPayment);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 150);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(532, 57);
            this.layoutControl1.TabIndex = 2;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // calcEditPayment
            // 
            this.calcEditPayment.Location = new System.Drawing.Point(126, 12);
            this.calcEditPayment.MenuManager = this.ribbonControl1;
            this.calcEditPayment.Name = "calcEditPayment";
            this.calcEditPayment.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.calcEditPayment.Properties.Appearance.Options.UseFont = true;
            this.calcEditPayment.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.calcEditPayment.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.None;
            this.calcEditPayment.Size = new System.Drawing.Size(394, 26);
            this.calcEditPayment.StyleController = this.layoutControl1;
            this.calcEditPayment.TabIndex = 4;
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemTotalPayment});
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(532, 57);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItemTotalPayment
            // 
            this.layoutControlItemTotalPayment.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemTotalPayment.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemTotalPayment.Control = this.calcEditPayment;
            this.layoutControlItemTotalPayment.CustomizationFormText = "Total Payment";
            this.layoutControlItemTotalPayment.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemTotalPayment.Name = "layoutControlItemTotalPayment";
            this.layoutControlItemTotalPayment.Size = new System.Drawing.Size(512, 37);
            this.layoutControlItemTotalPayment.Text = "Total Payment";
            // 
            // jobBindingSource
            // 
            this.jobBindingSource.DataMember = "Job";
            this.jobBindingSource.DataSource = this.enterpriseDataset;
            // 
            // enterpriseDataset
            // 
            this.enterpriseDataset.DataSetName = "EnterpriseDataset";
            this.enterpriseDataset.EnforceConstraints = false;
            this.enterpriseDataset.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // jobTableAdapter
            // 
            this.jobTableAdapter.ClearBeforeFill = true;
            // 
            // barButtonItemOK
            // 
            this.barButtonItemOK.Caption = "OK";
            this.barButtonItemOK.Id = 11;
            this.barButtonItemOK.ImageOptions.LargeImage = global::Enterprise.Controls.Properties.Resources._109_AllAnnotations_Default_32x32_721;
            this.barButtonItemOK.Name = "barButtonItemOK";
            this.barButtonItemOK.ItemClick += new DevExpress.XtraBars.ItemClickEventHandler(this.barButtonItemOK_ItemClick);
            // 
            // xdlgPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(532, 234);
            this.Controls.Add(this.layoutControl1);
            this.Name = "xdlgPayment";
            this.Text = "Total Payment Entry";
            this.OnSaveActivatedEvent += new McREAD.Utilities.rfrmGridBaseForm.OnSaveActivatedEventHandler(this.xdlgJobItem_OnSaveActivatedEvent);
            this.Load += new System.EventHandler(this.xdlgJobItem_Load);
            this.Controls.SetChildIndex(this.ribbonStatusBar1, 0);
            this.Controls.SetChildIndex(this.ribbonControl1, 0);
            this.Controls.SetChildIndex(this.layoutControl1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController1.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.calcEditPayment.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemTotalPayment)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemTotalPayment;
        private EnterpriseDataset enterpriseDataset;
        private System.Windows.Forms.BindingSource jobBindingSource;
        private EnterpriseDatasetTableAdapters.JobTableAdapter jobTableAdapter;
        private DevExpress.XtraBars.BarButtonItem barButtonItemOK;
        public DevExpress.XtraEditors.CalcEdit calcEditPayment;
    }
}