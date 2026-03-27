namespace Enterprise.ControlsV171
{
    partial class xctlGridBiometricDevices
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gridControl1 = new  Enterprise.Controls.DerivedClasses.McGridControl();
            this.xpCollection1 = new DevExpress.Xpo.XPCollection(this.components);
            this.Session1 = new DevExpress.Xpo.Session(this.components);
            this.gridView1 = new  Enterprise.Controls.DerivedClasses.McGridView();
            this.colLocation = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colMachine_ID = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colIP_Address = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colTCP_PortNumber = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colMAC_Address = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colConnectionType = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colSerialPortNumber = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colBaudRate = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colLastAccess = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colLastUser_ID = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colLastTimeLog = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colHandleNumber = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colStatus = new Enterprise.Controls.DerivedClasses.McGridColumn();
            this.colDeviceSerialNumber = new Enterprise.Controls.DerivedClasses.McGridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpCollection1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Session1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // gridControl1
            // 
            this.gridControl1.DataSource = this.xpCollection1;
            this.gridControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridControl1.Location = new System.Drawing.Point(0, 0);
            this.gridControl1.MainView = this.gridView1;
            this.gridControl1.Name = "gridControl1";
            this.gridControl1.Size = new System.Drawing.Size(921, 454);
            this.gridControl1.TabIndex = 0;
            this.gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.gridView1});
            // 
            // xpCollection1
            // 
            this.xpCollection1.DisplayableProperties = "Machine_ID;ConnectionType;IP_Address;MAC_Address;DeviceSerialNumber;TCP_PortNumbe" +
    "r;SerialPortNumber;BaudRate;Location;LastAccess;LastUser_ID;LastTimeLog;HandleNu" +
    "mber;Status";
            this.xpCollection1.ObjectType = typeof(Enterprise.Types.Generated.XPO.Timekeeping.Machine);
            this.xpCollection1.Session = this.Session1;
            // 
            // gridView1
            // 
            this.gridView1.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.gridView1.Appearance.ColumnFilterButtonActive.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.ColumnFilterButtonActive.Options.UseFont = true;
            this.gridView1.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.gridView1.Appearance.DetailTip.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.DetailTip.Options.UseFont = true;
            this.gridView1.Appearance.Empty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.Empty.Options.UseFont = true;
            this.gridView1.Appearance.EvenRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.EvenRow.Options.UseFont = true;
            this.gridView1.Appearance.FilterCloseButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.FilterCloseButton.Options.UseFont = true;
            this.gridView1.Appearance.FilterPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.FilterPanel.Options.UseFont = true;
            this.gridView1.Appearance.FixedLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.FixedLine.Options.UseFont = true;
            this.gridView1.Appearance.FocusedCell.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.FocusedCell.Options.UseFont = true;
            this.gridView1.Appearance.FocusedRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold);
            this.gridView1.Appearance.FocusedRow.Options.UseFont = true;
            this.gridView1.Appearance.FooterPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.FooterPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.GroupButton.Options.UseFont = true;
            this.gridView1.Appearance.GroupFooter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.GroupFooter.Options.UseFont = true;
            this.gridView1.Appearance.GroupPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.GroupPanel.Options.UseFont = true;
            this.gridView1.Appearance.GroupRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.GroupRow.Options.UseFont = true;
            this.gridView1.Appearance.HeaderPanel.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.HeaderPanel.Options.UseFont = true;
            this.gridView1.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.HideSelectionRow.Options.UseFont = true;
            this.gridView1.Appearance.HorzLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.HorzLine.Options.UseFont = true;
            this.gridView1.Appearance.OddRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.OddRow.Options.UseFont = true;
            this.gridView1.Appearance.Preview.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.Preview.Options.UseFont = true;
            this.gridView1.Appearance.Row.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.Row.Options.UseFont = true;
            this.gridView1.Appearance.RowSeparator.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.RowSeparator.Options.UseFont = true;
            this.gridView1.Appearance.SelectedRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.SelectedRow.Options.UseFont = true;
            this.gridView1.Appearance.TopNewRow.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.TopNewRow.Options.UseFont = true;
            this.gridView1.Appearance.VertLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.VertLine.Options.UseFont = true;
            this.gridView1.Appearance.ViewCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.gridView1.Appearance.ViewCaption.Options.UseFont = true;
            this.gridView1.Columns.AddRange(new Enterprise.Controls.DerivedClasses.McGridColumn[] {
            this.colLocation,
            this.colMachine_ID,
            this.colIP_Address,
            this.colTCP_PortNumber,
            this.colMAC_Address,
            this.colConnectionType,
            this.colSerialPortNumber,
            this.colBaudRate,
            this.colLastAccess,
            this.colLastUser_ID,
            this.colLastTimeLog,
            this.colHandleNumber,
            this.colStatus,
            this.colDeviceSerialNumber});
            this.gridView1.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.gridView1.GridControl = this.gridControl1;
            this.gridView1.Name = "gridView1";
            this.gridView1.OptionsBehavior.Editable = false;
            this.gridView1.OptionsSelection.MultiSelect = true;
            this.gridView1.OptionsView.EnableAppearanceEvenRow = true;
            this.gridView1.OptionsView.EnableAppearanceOddRow = true;
            this.gridView1.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.gridView1_FocusedRowChanged);
            // 
            // colLocation
            // 
            this.colLocation.FieldName = "Location";
            this.colLocation.Name = "colLocation";
            this.colLocation.Visible = true;
            this.colLocation.VisibleIndex = 0;
            this.colLocation.Width = 131;
            // 
            // colMachine_ID
            // 
            this.colMachine_ID.Caption = "Device#";
            this.colMachine_ID.FieldName = "Machine_ID";
            this.colMachine_ID.Name = "colMachine_ID";
            this.colMachine_ID.Visible = true;
            this.colMachine_ID.VisibleIndex = 1;
            this.colMachine_ID.Width = 54;
            // 
            // colIP_Address
            // 
            this.colIP_Address.FieldName = "IP_Address";
            this.colIP_Address.Name = "colIP_Address";
            this.colIP_Address.Visible = true;
            this.colIP_Address.VisibleIndex = 2;
            this.colIP_Address.Width = 87;
            // 
            // colTCP_PortNumber
            // 
            this.colTCP_PortNumber.FieldName = "TCP_PortNumber";
            this.colTCP_PortNumber.Name = "colTCP_PortNumber";
            this.colTCP_PortNumber.Visible = true;
            this.colTCP_PortNumber.VisibleIndex = 3;
            this.colTCP_PortNumber.Width = 81;
            // 
            // colMAC_Address
            // 
            this.colMAC_Address.FieldName = "MAC_Address";
            this.colMAC_Address.Name = "colMAC_Address";
            this.colMAC_Address.Visible = true;
            this.colMAC_Address.VisibleIndex = 4;
            this.colMAC_Address.Width = 54;
            // 
            // colConnectionType
            // 
            this.colConnectionType.FieldName = "ConnectionType";
            this.colConnectionType.Name = "colConnectionType";
            this.colConnectionType.Visible = true;
            this.colConnectionType.VisibleIndex = 5;
            this.colConnectionType.Width = 54;
            // 
            // colSerialPortNumber
            // 
            this.colSerialPortNumber.FieldName = "SerialPortNumber";
            this.colSerialPortNumber.Name = "colSerialPortNumber";
            // 
            // colBaudRate
            // 
            this.colBaudRate.FieldName = "BaudRate";
            this.colBaudRate.Name = "colBaudRate";
            // 
            // colLastAccess
            // 
            this.colLastAccess.FieldName = "LastAccess";
            this.colLastAccess.Name = "colLastAccess";
            this.colLastAccess.Visible = true;
            this.colLastAccess.VisibleIndex = 6;
            this.colLastAccess.Width = 54;
            // 
            // colLastUser_ID
            // 
            this.colLastUser_ID.FieldName = "LastUser_ID";
            this.colLastUser_ID.Name = "colLastUser_ID";
            this.colLastUser_ID.Visible = true;
            this.colLastUser_ID.VisibleIndex = 7;
            this.colLastUser_ID.Width = 54;
            // 
            // colLastTimeLog
            // 
            this.colLastTimeLog.FieldName = "LastTimeLog";
            this.colLastTimeLog.Name = "colLastTimeLog";
            this.colLastTimeLog.Visible = true;
            this.colLastTimeLog.VisibleIndex = 8;
            this.colLastTimeLog.Width = 54;
            // 
            // colHandleNumber
            // 
            this.colHandleNumber.FieldName = "HandleNumber";
            this.colHandleNumber.Name = "colHandleNumber";
            // 
            // colStatus
            // 
            this.colStatus.FieldName = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.Visible = true;
            this.colStatus.VisibleIndex = 9;
            this.colStatus.Width = 69;
            // 
            // colDeviceSerialNumber
            // 
            this.colDeviceSerialNumber.Caption = "SN#";
            this.colDeviceSerialNumber.FieldName = "DeviceSerialNumber";
            this.colDeviceSerialNumber.Name = "colDeviceSerialNumber";
            this.colDeviceSerialNumber.Visible = true;
            this.colDeviceSerialNumber.VisibleIndex = 10;
            // 
            // xctlGridBiometricDevices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gridControl1);
            this.Name = "xctlGridBiometricDevices";
            this.Size = new System.Drawing.Size(921, 454);
            ((System.ComponentModel.ISupportInitialize)(this.gridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xpCollection1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Session1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Enterprise.Controls.DerivedClasses.McGridControl gridControl1;
        private Enterprise.Controls.DerivedClasses.McGridView gridView1;
        private DevExpress.Xpo.XPCollection xpCollection1;
        private DevExpress.Xpo.Session Session1;
        private Enterprise.Controls.DerivedClasses.McGridColumn colMachine_ID;
        private Enterprise.Controls.DerivedClasses.McGridColumn colConnectionType;
        private Enterprise.Controls.DerivedClasses.McGridColumn colIP_Address;
        private Enterprise.Controls.DerivedClasses.McGridColumn colMAC_Address;
        private Enterprise.Controls.DerivedClasses.McGridColumn colTCP_PortNumber;
        private Enterprise.Controls.DerivedClasses.McGridColumn colSerialPortNumber;
        private Enterprise.Controls.DerivedClasses.McGridColumn colBaudRate;
        private Enterprise.Controls.DerivedClasses.McGridColumn colLocation;
        private Enterprise.Controls.DerivedClasses.McGridColumn colLastAccess;
        private Enterprise.Controls.DerivedClasses.McGridColumn colLastUser_ID;
        private Enterprise.Controls.DerivedClasses.McGridColumn colLastTimeLog;
        private Enterprise.Controls.DerivedClasses.McGridColumn colHandleNumber;
        private Enterprise.Controls.DerivedClasses.McGridColumn colStatus;
        private Enterprise.Controls.DerivedClasses.McGridColumn colDeviceSerialNumber;
    }
}
