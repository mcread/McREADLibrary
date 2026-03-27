namespace Enterprise.Controls
{
    partial class xdlgJobItem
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
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.jobBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.enterpriseDataset = new Enterprise.Controls.EnterpriseDataset();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItemJobItem = new DevExpress.XtraLayout.LayoutControlItem();
            this.jobTableAdapter = new Enterprise.Controls.EnterpriseDatasetTableAdapters.JobTableAdapter();
            this.lookUpEditJobIem = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemJobItem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditJobIem.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonStatusBar1
            // 
            this.ribbonStatusBar1.Location = new System.Drawing.Point(0, 276);
            this.ribbonStatusBar1.Size = new System.Drawing.Size(641, 27);
            // 
            // defaultBarAndDockingController1
            // 
            // 
            // 
            // 
            this.defaultBarAndDockingController1.Controller.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseDefaultLookAndFeel = false;
            this.defaultBarAndDockingController1.Controller.LookAndFeel.UseWindowsXPTheme = true;
            // 
            // printingSystem1
            // 
            this.printingSystem1.Watermark.Text = "MCREAD";
            // 
            // ribbonControl1
            // 
            this.ribbonControl1.ExpandCollapseItem.Id = 0;
            this.ribbonControl1.Size = new System.Drawing.Size(641, 142);
            // 
            // barAndDockingController1
            // 
            this.barAndDockingController1.PropertiesBar.AllowLinkLighting = false;
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.lookUpEditJobIem);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 142);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(641, 134);
            this.layoutControl1.TabIndex = 2;
            this.layoutControl1.Text = "layoutControl1";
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
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItemJobItem});
            this.layoutControlGroup1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Size = new System.Drawing.Size(641, 134);
            this.layoutControlGroup1.Text = "layoutControlGroup1";
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItemJobItem
            // 
            this.layoutControlItemJobItem.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemJobItem.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemJobItem.Control = this.lookUpEditJobIem;
            this.layoutControlItemJobItem.CustomizationFormText = "Job Item Description";
            this.layoutControlItemJobItem.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItemJobItem.Name = "layoutControlItemJobItem";
            this.layoutControlItemJobItem.Size = new System.Drawing.Size(621, 114);
            this.layoutControlItemJobItem.Text = "Job Item Description";
            this.layoutControlItemJobItem.TextSize = new System.Drawing.Size(147, 19);
            // 
            // jobTableAdapter
            // 
            this.jobTableAdapter.ClearBeforeFill = true;
            // 
            // lookUpEditJobIem
            // 
            this.lookUpEditJobIem.Location = new System.Drawing.Point(163, 12);
            this.lookUpEditJobIem.MenuManager = this.ribbonControl1;
            this.lookUpEditJobIem.Name = "lookUpEditJobIem";
            this.lookUpEditJobIem.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lookUpEditJobIem.Properties.Appearance.Options.UseFont = true;
            this.lookUpEditJobIem.Size = new System.Drawing.Size(466, 26);
            this.lookUpEditJobIem.StyleController = this.layoutControl1;
            this.lookUpEditJobIem.TabIndex = 4;
            // 
            // xdlgJobItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(641, 303);
            this.Controls.Add(this.layoutControl1);
            this.Name = "xdlgJobItem";
            this.Text = "xdlgJobItem";
            this.OnSaveActivatedEvent += new McREAD.Utilities.rfrmGridBaseForm.OnSaveActivatedEventHandler(this.xdlgJobItem_OnSaveActivatedEvent);
            this.Load += new System.EventHandler(this.xdlgJobItem_Load);
            this.Controls.SetChildIndex(this.ribbonStatusBar1, 0);
            this.Controls.SetChildIndex(this.ribbonControl1, 0);
            this.Controls.SetChildIndex(this.layoutControl1, 0);
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.enterpriseDataset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemJobItem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditJobIem.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemJobItem;
        private EnterpriseDataset enterpriseDataset;
        private System.Windows.Forms.BindingSource jobBindingSource;
        private EnterpriseDatasetTableAdapters.JobTableAdapter jobTableAdapter;
        private DevExpress.XtraEditors.TextEdit lookUpEditJobIem;
    }
}