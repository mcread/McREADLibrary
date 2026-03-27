namespace Enterprise.Controls.Dialogs
{
    partial class xdlgAskForDate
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
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.mcLayoutControl1 = new Enterprise.Controls.DerivedClasses.McLayoutControl();
            this.textEditRefDoc = new DevExpress.XtraEditors.TextEdit();
            this.simpleButtonCancel = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButtonOK = new DevExpress.XtraEditors.SimpleButton();
            this.dateNavigator1 = new DevExpress.XtraScheduler.DateNavigator();
            this.Root = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem2 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItem3 = new DevExpress.XtraLayout.LayoutControlItem();
            this.layoutControlItemRef = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.mcLayoutControl1)).BeginInit();
            this.mcLayoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.textEditRefDoc.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateNavigator1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateNavigator1.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemRef)).BeginInit();
            this.SuspendLayout();
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.mcLayoutControl1);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(267, 292);
            this.panelControl1.TabIndex = 2;
            // 
            // mcLayoutControl1
            // 
            this.mcLayoutControl1.Controls.Add(this.textEditRefDoc);
            this.mcLayoutControl1.Controls.Add(this.simpleButtonCancel);
            this.mcLayoutControl1.Controls.Add(this.simpleButtonOK);
            this.mcLayoutControl1.Controls.Add(this.dateNavigator1);
            this.mcLayoutControl1.CurrentLayoutControlItem = null;
            this.mcLayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mcLayoutControl1.Location = new System.Drawing.Point(2, 2);
            this.mcLayoutControl1.Name = "mcLayoutControl1";
            this.mcLayoutControl1.OptionsCustomizationForm.ShowPropertyGrid = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreAppearanceItemCaption = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreAppearanceTabPage = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreGroupEnabled = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreGroupPadding = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreGroupSpacing = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreLayoutGroupAppearanceGroup = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreLayoutItemEnabled = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreLayoutItemPadding = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreLayoutItemSpacing = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreRootGroupPadding = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreRootGroupSpacing = true;
            this.mcLayoutControl1.OptionsSerialization.RestoreTabbedGroupPadding = true;
            this.mcLayoutControl1.OptionsSerialization.StoreAppearance = DevExpress.Utils.DefaultBoolean.True;
            this.mcLayoutControl1.OptionsSerialization.StoreEnabledState = DevExpress.Utils.DefaultBoolean.True;
            this.mcLayoutControl1.OptionsSerialization.StorePrintOptions = DevExpress.Utils.DefaultBoolean.True;
            this.mcLayoutControl1.OptionsSerialization.StoreSpaceOptions = DevExpress.Utils.DefaultBoolean.True;
            this.mcLayoutControl1.OptionsSerialization.StoreText = DevExpress.Utils.DefaultBoolean.True;
            this.mcLayoutControl1.ParentFormName = null;
            this.mcLayoutControl1.Root = this.Root;
            this.mcLayoutControl1.Size = new System.Drawing.Size(263, 288);
            this.mcLayoutControl1.TabIndex = 2;
            this.mcLayoutControl1.Text = "mcLayoutControl1";
            // 
            // textEditRefDoc
            // 
            this.textEditRefDoc.Location = new System.Drawing.Point(66, 230);
            this.textEditRefDoc.Name = "textEditRefDoc";
            this.textEditRefDoc.Size = new System.Drawing.Size(185, 20);
            this.textEditRefDoc.StyleController = this.mcLayoutControl1;
            this.textEditRefDoc.TabIndex = 6;
            // 
            // simpleButtonCancel
            // 
            this.simpleButtonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.simpleButtonCancel.Location = new System.Drawing.Point(133, 254);
            this.simpleButtonCancel.Name = "simpleButtonCancel";
            this.simpleButtonCancel.Size = new System.Drawing.Size(118, 22);
            this.simpleButtonCancel.StyleController = this.mcLayoutControl1;
            this.simpleButtonCancel.TabIndex = 5;
            this.simpleButtonCancel.Text = "Cancel";
            // 
            // simpleButtonOK
            // 
            this.simpleButtonOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButtonOK.Location = new System.Drawing.Point(12, 254);
            this.simpleButtonOK.Name = "simpleButtonOK";
            this.simpleButtonOK.Size = new System.Drawing.Size(117, 22);
            this.simpleButtonOK.StyleController = this.mcLayoutControl1;
            this.simpleButtonOK.TabIndex = 4;
            this.simpleButtonOK.Text = "OK";
            this.simpleButtonOK.Click += new System.EventHandler(this.simpleButtonOK_Click);
            // 
            // dateNavigator1
            // 
            this.dateNavigator1.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateNavigator1.Appearance.Options.UseFont = true;
            this.dateNavigator1.CalendarAppearance.CalendarHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateNavigator1.CalendarAppearance.CalendarHeader.Options.UseFont = true;
            this.dateNavigator1.CalendarAppearance.WeekNumber.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateNavigator1.CalendarAppearance.WeekNumber.Options.UseFont = true;
            this.dateNavigator1.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.dateNavigator1.CellPadding = new System.Windows.Forms.Padding(2);
            this.dateNavigator1.DateTime = new System.DateTime(2022, 8, 11, 0, 0, 0, 0);
            this.dateNavigator1.EditValue = new System.DateTime(2022, 8, 11, 0, 0, 0, 0);
            this.dateNavigator1.FirstDayOfWeek = System.DayOfWeek.Sunday;
            this.dateNavigator1.Location = new System.Drawing.Point(12, 12);
            this.dateNavigator1.Margin = new System.Windows.Forms.Padding(4);
            this.dateNavigator1.Name = "dateNavigator1";
            this.dateNavigator1.Size = new System.Drawing.Size(239, 214);
            this.dateNavigator1.StyleController = this.mcLayoutControl1;
            this.dateNavigator1.TabIndex = 1;
            this.dateNavigator1.DoubleClick += new System.EventHandler(this.dateNavigator1_Click);
            // 
            // Root
            // 
            this.Root.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.Root.GroupBordersVisible = false;
            this.Root.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1,
            this.layoutControlItem2,
            this.layoutControlItem3,
            this.layoutControlItemRef});
            this.Root.Name = "Root";
            this.Root.Size = new System.Drawing.Size(263, 288);
            this.Root.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.dateNavigator1;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(243, 218);
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // layoutControlItem2
            // 
            this.layoutControlItem2.Control = this.simpleButtonOK;
            this.layoutControlItem2.Location = new System.Drawing.Point(0, 242);
            this.layoutControlItem2.Name = "layoutControlItem2";
            this.layoutControlItem2.Size = new System.Drawing.Size(121, 26);
            this.layoutControlItem2.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem2.TextVisible = false;
            // 
            // layoutControlItem3
            // 
            this.layoutControlItem3.Control = this.simpleButtonCancel;
            this.layoutControlItem3.Location = new System.Drawing.Point(121, 242);
            this.layoutControlItem3.Name = "layoutControlItem3";
            this.layoutControlItem3.Size = new System.Drawing.Size(122, 26);
            this.layoutControlItem3.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem3.TextVisible = false;
            // 
            // layoutControlItemRef
            // 
            this.layoutControlItemRef.Control = this.textEditRefDoc;
            this.layoutControlItemRef.Location = new System.Drawing.Point(0, 218);
            this.layoutControlItemRef.Name = "layoutControlItemRef";
            this.layoutControlItemRef.Size = new System.Drawing.Size(243, 24);
            this.layoutControlItemRef.Text = "Ref Doc:";
            this.layoutControlItemRef.TextSize = new System.Drawing.Size(42, 13);
            this.layoutControlItemRef.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            // 
            // xdlgAskForDate
            // 
            this.Appearance.Options.UseFont = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(267, 292);
            this.Controls.Add(this.panelControl1);
            this.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "xdlgAskForDate";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Date";
            this.Load += new System.EventHandler(this.xdlgAskForDate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.mcLayoutControl1)).EndInit();
            this.mcLayoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.textEditRefDoc.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateNavigator1.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dateNavigator1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Root)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemRef)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.DerivedClasses.McLayoutControl mcLayoutControl1;
        public DevExpress.XtraEditors.TextEdit textEditRefDoc;
        private DevExpress.XtraEditors.SimpleButton simpleButtonCancel;
        private DevExpress.XtraEditors.SimpleButton simpleButtonOK;
        private DevExpress.XtraLayout.LayoutControlGroup Root;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem2;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem3;
        public DevExpress.XtraLayout.LayoutControlItem layoutControlItemRef;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        public DevExpress.XtraScheduler.DateNavigator dateNavigator1;
    }
}