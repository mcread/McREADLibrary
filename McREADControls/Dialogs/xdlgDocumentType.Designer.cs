
namespace Enterprise.Controls.Dialogs
{
    partial class xdlgDocumentType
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
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.simpleButtonDiscardSelection = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButtonSelectDocumentType = new DevExpress.XtraEditors.SimpleButton();
            this.lookUpEditDocumentType = new DevExpress.XtraEditors.LookUpEdit();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditDocumentType.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            this.SuspendLayout();
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.simpleButtonDiscardSelection);
            this.layoutControl1.Controls.Add(this.simpleButtonSelectDocumentType);
            this.layoutControl1.Controls.Add(this.lookUpEditDocumentType);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.Root;
            this.layoutControl1.Size = new System.Drawing.Size(456, 81);
            this.layoutControl1.TabIndex = 0;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // simpleButtonDiscardSelection
            // 
            this.simpleButtonDiscardSelection.Location = new System.Drawing.Point(229, 36);
            this.simpleButtonDiscardSelection.Name = "simpleButtonDiscardSelection";
            this.simpleButtonDiscardSelection.Size = new System.Drawing.Size(215, 22);
            this.simpleButtonDiscardSelection.StyleController = this.layoutControl1;
            this.simpleButtonDiscardSelection.TabIndex = 6;
            this.simpleButtonDiscardSelection.Text = "Discard Selection (Cancel)";
            this.simpleButtonDiscardSelection.Click += new System.EventHandler(this.simpleButtonDiscardSelection_Click);
            // 
            // simpleButtonSelectDocumentType
            // 
            this.simpleButtonSelectDocumentType.Location = new System.Drawing.Point(12, 36);
            this.simpleButtonSelectDocumentType.Name = "simpleButtonSelectDocumentType";
            this.simpleButtonSelectDocumentType.Size = new System.Drawing.Size(213, 22);
            this.simpleButtonSelectDocumentType.StyleController = this.layoutControl1;
            this.simpleButtonSelectDocumentType.TabIndex = 5;
            this.simpleButtonSelectDocumentType.Text = "Select DocumentType (OK)";
            this.simpleButtonSelectDocumentType.Click += new System.EventHandler(this.simpleButtonSelectDocumentType_Click);
            // 
            // lookUpEditDocumentType
            // 
            this.lookUpEditDocumentType.Location = new System.Drawing.Point(90, 12);
            this.lookUpEditDocumentType.Name = "lookUpEditDocumentType";
            this.lookUpEditDocumentType.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.lookUpEditDocumentType.Properties.DisplayMember = "DocumentTitle";
            this.lookUpEditDocumentType.Properties.NullText = "";
            this.lookUpEditDocumentType.Properties.ValueMember = "DocCode";
            this.lookUpEditDocumentType.Size = new System.Drawing.Size(354, 20);
            this.lookUpEditDocumentType.StyleController = this.layoutControl1;
            this.lookUpEditDocumentType.TabIndex = 4;
            this.lookUpEditDocumentType.EditValueChanged += new System.EventHandler(this.lookUpEditDocumentType_EditValueChanged);
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(456, 81);
            this.Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.lookUpEditDocumentType;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(436, 24);
            this.layoutControlItem1.Text = "Document Type";
            this.layoutControlItem1.TextSize = new System.Drawing.Size(75, 13);
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.simpleButtonSelectDocumentType;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 24);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(217, 37);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.simpleButtonDiscardSelection;
            this.layoutControlItem3.Location = new System.Drawing.Point(217, 24);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(219, 37);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // xdlgDocumentType
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(456, 81);
            this.Controls.Add(this.layoutControl1);
            this.Name = "xdlgDocumentType";
            this.Text = "DocumentType Selection Dialog";
            this.Load += new System.EventHandler(this.xdlgDocumentType_Load);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.lookUpEditDocumentType.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraEditors.LookUpEdit lookUpEditDocumentType;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraEditors.SimpleButton simpleButtonDiscardSelection;
        private DevExpress.XtraEditors.SimpleButton simpleButtonSelectDocumentType;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
    }
}