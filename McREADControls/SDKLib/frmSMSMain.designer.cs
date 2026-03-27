namespace Enterprise.Controls.GSMSMS
{
    partial class frmMain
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
            this.btnApplySettings = new System.Windows.Forms.Button();
            this.btnRefreshSettings = new System.Windows.Forms.Button();
            this.txtTimeout = new System.Windows.Forms.TextBox();
            this.txtSMSRetry = new System.Windows.Forms.TextBox();
            this.txtSMSDelay = new System.Windows.Forms.TextBox();
            this.cboValidity = new System.Windows.Forms.ComboBox();
            this.rbNormal = new System.Windows.Forms.RadioButton();
            this.txtMsgLength = new System.Windows.Forms.TextBox();
            this.gbMessageSettings = new System.Windows.Forms.GroupBox();
            this.txtValidityPeriod = new System.Windows.Forms.TextBox();
            this.lblEncoding = new System.Windows.Forms.Label();
            this.cboCharacter = new System.Windows.Forms.ComboBox();
            this.lblValidity = new System.Windows.Forms.Label();
            this.chkConcatenate = new System.Windows.Forms.CheckBox();
            this.chkDeliveryReport = new System.Windows.Forms.CheckBox();
            this.chkAlert = new System.Windows.Forms.CheckBox();
            this.txtPhoneNo = new System.Windows.Forms.TextBox();
            this.lblPhoneNo = new System.Windows.Forms.Label();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.txtSMSC = new System.Windows.Forms.TextBox();
            this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnReadSMS = new System.Windows.Forms.Button();
            this.btnModemInformation = new System.Windows.Forms.Button();
            this.txtTerminal = new System.Windows.Forms.TextBox();
            this.lblterminal = new System.Windows.Forms.Label();
            this.txtPin = new System.Windows.Forms.TextBox();
            this.lblIntervalRange = new System.Windows.Forms.Label();
            this.lblTimeoutRange = new System.Windows.Forms.Label();
            this.lblTimeout = new System.Windows.Forms.Label();
            this.lblSMSRetry = new System.Windows.Forms.Label();
            this.lblSMSInterval = new System.Windows.Forms.Label();
            this.lblSMSC = new System.Windows.Forms.Label();
            this.gbMiscSetting = new System.Windows.Forms.GroupBox();
            this.chkLog = new System.Windows.Forms.CheckBox();
            this.lblPIN = new System.Windows.Forms.Label();
            this.lblBaudRate = new System.Windows.Forms.Label();
            this.lblPort = new System.Windows.Forms.Label();
            this.cboFlowControl = new System.Windows.Forms.ComboBox();
            this.cboStopBits = new System.Windows.Forms.ComboBox();
            this.cboParity = new System.Windows.Forms.ComboBox();
            this.gbMsgDetail = new System.Windows.Forms.GroupBox();
            this.btnEndCall = new System.Windows.Forms.Button();
            this.btnDialCall = new System.Windows.Forms.Button();
            this.gbWapPushPara = new System.Windows.Forms.GroupBox();
            this.txtWapPushUrl = new System.Windows.Forms.TextBox();
            this.lblWapPushUrl = new System.Windows.Forms.Label();
            this.chkExpiryTime = new System.Windows.Forms.CheckBox();
            this.cboExpiryTime = new System.Windows.Forms.ComboBox();
            this.txtExpiryTime = new System.Windows.Forms.TextBox();
            this.lblAction = new System.Windows.Forms.Label();
            this.cboAction = new System.Windows.Forms.ComboBox();
            this.chkCreatedOn = new System.Windows.Forms.CheckBox();
            this.rbWapPush = new System.Windows.Forms.RadioButton();
            this.btnSendMsg = new System.Windows.Forms.Button();
            this.btnOpenUnicodeFile = new System.Windows.Forms.Button();
            this.rbUnicode = new System.Windows.Forms.RadioButton();
            this.cboDataBits = new System.Windows.Forms.ComboBox();
            this.cboBaudRate = new System.Windows.Forms.ComboBox();
            this.cboPort = new System.Windows.Forms.ComboBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.lblFlowControl = new System.Windows.Forms.Label();
            this.gbCOMSettings = new System.Windows.Forms.GroupBox();
            this.lblStopBits = new System.Windows.Forms.Label();
            this.lblParity = new System.Windows.Forms.Label();
            this.lblDatabits = new System.Windows.Forms.Label();
            this.btnUSSD = new System.Windows.Forms.Button();
            this.txtUSSD = new System.Windows.Forms.TextBox();
            this.lblUSSD = new System.Windows.Forms.Label();
            this.btnAutoDetectModem = new System.Windows.Forms.Button();
            this.btnReadPhonebook = new System.Windows.Forms.Button();
            this.gbMessageSettings.SuspendLayout();
            this.gbMiscSetting.SuspendLayout();
            this.gbMsgDetail.SuspendLayout();
            this.gbWapPushPara.SuspendLayout();
            this.gbCOMSettings.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnApplySettings
            // 
            this.btnApplySettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnApplySettings.Location = new System.Drawing.Point(119, 159);
            this.btnApplySettings.Name = "btnApplySettings";
            this.btnApplySettings.Size = new System.Drawing.Size(94, 23);
            this.btnApplySettings.TabIndex = 29;
            this.btnApplySettings.Text = "Apply Settings";
            this.btnApplySettings.UseVisualStyleBackColor = true;
            this.btnApplySettings.Click += new System.EventHandler(this.btnApplySettings_Click);
            // 
            // btnRefreshSettings
            // 
            this.btnRefreshSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnRefreshSettings.Location = new System.Drawing.Point(15, 159);
            this.btnRefreshSettings.Name = "btnRefreshSettings";
            this.btnRefreshSettings.Size = new System.Drawing.Size(94, 23);
            this.btnRefreshSettings.TabIndex = 28;
            this.btnRefreshSettings.Text = "Get Settings";
            this.btnRefreshSettings.UseVisualStyleBackColor = true;
            this.btnRefreshSettings.Click += new System.EventHandler(this.btnRefreshSettings_Click);
            // 
            // txtTimeout
            // 
            this.txtTimeout.AcceptsReturn = true;
            this.txtTimeout.BackColor = System.Drawing.SystemColors.Window;
            this.txtTimeout.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTimeout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtTimeout.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtTimeout.Location = new System.Drawing.Point(87, 72);
            this.txtTimeout.MaxLength = 0;
            this.txtTimeout.Name = "txtTimeout";
            this.txtTimeout.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTimeout.Size = new System.Drawing.Size(41, 20);
            this.txtTimeout.TabIndex = 21;
            // 
            // txtSMSRetry
            // 
            this.txtSMSRetry.AcceptsReturn = true;
            this.txtSMSRetry.BackColor = System.Drawing.SystemColors.Window;
            this.txtSMSRetry.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSMSRetry.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtSMSRetry.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtSMSRetry.Location = new System.Drawing.Point(87, 124);
            this.txtSMSRetry.MaxLength = 0;
            this.txtSMSRetry.Name = "txtSMSRetry";
            this.txtSMSRetry.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSMSRetry.Size = new System.Drawing.Size(41, 20);
            this.txtSMSRetry.TabIndex = 27;
            // 
            // txtSMSDelay
            // 
            this.txtSMSDelay.AcceptsReturn = true;
            this.txtSMSDelay.BackColor = System.Drawing.SystemColors.Window;
            this.txtSMSDelay.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSMSDelay.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtSMSDelay.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtSMSDelay.Location = new System.Drawing.Point(87, 98);
            this.txtSMSDelay.MaxLength = 0;
            this.txtSMSDelay.Name = "txtSMSDelay";
            this.txtSMSDelay.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSMSDelay.Size = new System.Drawing.Size(41, 20);
            this.txtSMSDelay.TabIndex = 24;
            // 
            // cboValidity
            // 
            this.cboValidity.BackColor = System.Drawing.SystemColors.Window;
            this.cboValidity.Cursor = System.Windows.Forms.Cursors.Default;
            this.cboValidity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboValidity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.cboValidity.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cboValidity.Location = new System.Drawing.Point(122, 123);
            this.cboValidity.Name = "cboValidity";
            this.cboValidity.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cboValidity.Size = new System.Drawing.Size(85, 21);
            this.cboValidity.TabIndex = 46;
            // 
            // rbNormal
            // 
            this.rbNormal.AutoSize = true;
            this.rbNormal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbNormal.Location = new System.Drawing.Point(12, 19);
            this.rbNormal.Name = "rbNormal";
            this.rbNormal.Size = new System.Drawing.Size(103, 17);
            this.rbNormal.TabIndex = 35;
            this.rbNormal.TabStop = true;
            this.rbNormal.Text = "7/8 Bit Message";
            this.rbNormal.UseVisualStyleBackColor = true;
            this.rbNormal.CheckedChanged += new System.EventHandler(this.rbNormal_CheckedChanged);
            // 
            // txtMsgLength
            // 
            this.txtMsgLength.AcceptsReturn = true;
            this.txtMsgLength.BackColor = System.Drawing.SystemColors.Window;
            this.txtMsgLength.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMsgLength.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtMsgLength.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtMsgLength.Location = new System.Drawing.Point(491, 149);
            this.txtMsgLength.MaxLength = 0;
            this.txtMsgLength.Name = "txtMsgLength";
            this.txtMsgLength.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtMsgLength.Size = new System.Drawing.Size(45, 20);
            this.txtMsgLength.TabIndex = 61;
            // 
            // gbMessageSettings
            // 
            this.gbMessageSettings.Controls.Add(this.cboValidity);
            this.gbMessageSettings.Controls.Add(this.txtValidityPeriod);
            this.gbMessageSettings.Controls.Add(this.lblEncoding);
            this.gbMessageSettings.Controls.Add(this.cboCharacter);
            this.gbMessageSettings.Controls.Add(this.lblValidity);
            this.gbMessageSettings.Controls.Add(this.chkConcatenate);
            this.gbMessageSettings.Controls.Add(this.chkDeliveryReport);
            this.gbMessageSettings.Controls.Add(this.chkAlert);
            this.gbMessageSettings.Location = new System.Drawing.Point(11, 49);
            this.gbMessageSettings.Name = "gbMessageSettings";
            this.gbMessageSettings.Size = new System.Drawing.Size(218, 155);
            this.gbMessageSettings.TabIndex = 38;
            this.gbMessageSettings.TabStop = false;
            this.gbMessageSettings.Text = "Message Settings";
            // 
            // txtValidityPeriod
            // 
            this.txtValidityPeriod.AcceptsReturn = true;
            this.txtValidityPeriod.BackColor = System.Drawing.SystemColors.Window;
            this.txtValidityPeriod.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtValidityPeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtValidityPeriod.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtValidityPeriod.Location = new System.Drawing.Point(91, 124);
            this.txtValidityPeriod.MaxLength = 0;
            this.txtValidityPeriod.Name = "txtValidityPeriod";
            this.txtValidityPeriod.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtValidityPeriod.Size = new System.Drawing.Size(32, 20);
            this.txtValidityPeriod.TabIndex = 45;
            // 
            // lblEncoding
            // 
            this.lblEncoding.AutoSize = true;
            this.lblEncoding.BackColor = System.Drawing.SystemColors.Control;
            this.lblEncoding.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblEncoding.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblEncoding.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblEncoding.Location = new System.Drawing.Point(6, 98);
            this.lblEncoding.Name = "lblEncoding";
            this.lblEncoding.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblEncoding.Size = new System.Drawing.Size(82, 13);
            this.lblEncoding.TabIndex = 42;
            this.lblEncoding.Text = "Encoding Type:";
            // 
            // cboCharacter
            // 
            this.cboCharacter.BackColor = System.Drawing.SystemColors.Window;
            this.cboCharacter.Cursor = System.Windows.Forms.Cursors.Default;
            this.cboCharacter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCharacter.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.cboCharacter.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cboCharacter.Location = new System.Drawing.Point(90, 96);
            this.cboCharacter.Name = "cboCharacter";
            this.cboCharacter.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cboCharacter.Size = new System.Drawing.Size(117, 21);
            this.cboCharacter.TabIndex = 43;
            // 
            // lblValidity
            // 
            this.lblValidity.BackColor = System.Drawing.SystemColors.Control;
            this.lblValidity.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblValidity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblValidity.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblValidity.Location = new System.Drawing.Point(44, 124);
            this.lblValidity.Name = "lblValidity";
            this.lblValidity.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblValidity.Size = new System.Drawing.Size(53, 17);
            this.lblValidity.TabIndex = 44;
            this.lblValidity.Text = "Validity:";
            // 
            // chkConcatenate
            // 
            this.chkConcatenate.AutoSize = true;
            this.chkConcatenate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkConcatenate.Location = new System.Drawing.Point(15, 65);
            this.chkConcatenate.Name = "chkConcatenate";
            this.chkConcatenate.Size = new System.Drawing.Size(160, 17);
            this.chkConcatenate.TabIndex = 41;
            this.chkConcatenate.Text = "Concatenate Long Message";
            this.chkConcatenate.UseVisualStyleBackColor = true;
            // 
            // chkDeliveryReport
            // 
            this.chkDeliveryReport.AutoSize = true;
            this.chkDeliveryReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkDeliveryReport.Location = new System.Drawing.Point(15, 42);
            this.chkDeliveryReport.Name = "chkDeliveryReport";
            this.chkDeliveryReport.Size = new System.Drawing.Size(99, 17);
            this.chkDeliveryReport.TabIndex = 40;
            this.chkDeliveryReport.Text = "Delivery Report";
            this.chkDeliveryReport.UseVisualStyleBackColor = true;
            // 
            // chkAlert
            // 
            this.chkAlert.AutoSize = true;
            this.chkAlert.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAlert.Location = new System.Drawing.Point(15, 19);
            this.chkAlert.Name = "chkAlert";
            this.chkAlert.Size = new System.Drawing.Size(93, 17);
            this.chkAlert.TabIndex = 39;
            this.chkAlert.Text = "Alert Message";
            this.chkAlert.UseVisualStyleBackColor = true;
            // 
            // txtPhoneNo
            // 
            this.txtPhoneNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhoneNo.Location = new System.Drawing.Point(539, 20);
            this.txtPhoneNo.Name = "txtPhoneNo";
            this.txtPhoneNo.Size = new System.Drawing.Size(154, 20);
            this.txtPhoneNo.TabIndex = 57;
            // 
            // lblPhoneNo
            // 
            this.lblPhoneNo.AutoSize = true;
            this.lblPhoneNo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneNo.Location = new System.Drawing.Point(481, 23);
            this.lblPhoneNo.Name = "lblPhoneNo";
            this.lblPhoneNo.Size = new System.Drawing.Size(58, 13);
            this.lblPhoneNo.TabIndex = 56;
            this.lblPhoneNo.Text = "Phone No:";
            // 
            // txtMessage
            // 
            this.txtMessage.AcceptsReturn = true;
            this.txtMessage.BackColor = System.Drawing.SystemColors.Window;
            this.txtMessage.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtMessage.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtMessage.Location = new System.Drawing.Point(489, 46);
            this.txtMessage.MaxLength = 0;
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMessage.Size = new System.Drawing.Size(207, 92);
            this.txtMessage.TabIndex = 58;
            this.txtMessage.Text = "Enter your Message here...\r\n";
            this.txtMessage.TextChanged += new System.EventHandler(this.txtMessage_TextChanged);
            // 
            // txtSMSC
            // 
            this.txtSMSC.AcceptsReturn = true;
            this.txtSMSC.BackColor = System.Drawing.SystemColors.Window;
            this.txtSMSC.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSMSC.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtSMSC.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtSMSC.Location = new System.Drawing.Point(87, 47);
            this.txtSMSC.MaxLength = 0;
            this.txtSMSC.Name = "txtSMSC";
            this.txtSMSC.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtSMSC.Size = new System.Drawing.Size(126, 20);
            this.txtSMSC.TabIndex = 19;
            // 
            // OpenFileDialog1
            // 
            this.OpenFileDialog1.FileName = "ofdUnicode";
            // 
            // btnReadSMS
            // 
            this.btnReadSMS.Location = new System.Drawing.Point(497, 124);
            this.btnReadSMS.Name = "btnReadSMS";
            this.btnReadSMS.Size = new System.Drawing.Size(107, 21);
            this.btnReadSMS.TabIndex = 39;
            this.btnReadSMS.Text = "Read SMS";
            this.btnReadSMS.UseVisualStyleBackColor = true;
            this.btnReadSMS.Click += new System.EventHandler(this.btnReadSMS_Click);
            // 
            // btnModemInformation
            // 
            this.btnModemInformation.Location = new System.Drawing.Point(497, 173);
            this.btnModemInformation.Name = "btnModemInformation";
            this.btnModemInformation.Size = new System.Drawing.Size(223, 21);
            this.btnModemInformation.TabIndex = 40;
            this.btnModemInformation.Text = "Get Modem Information";
            this.btnModemInformation.UseVisualStyleBackColor = true;
            this.btnModemInformation.Click += new System.EventHandler(this.btnModemInformation_Click);
            // 
            // txtTerminal
            // 
            this.txtTerminal.AcceptsReturn = true;
            this.txtTerminal.BackColor = System.Drawing.SystemColors.Window;
            this.txtTerminal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTerminal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtTerminal.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtTerminal.Location = new System.Drawing.Point(496, 31);
            this.txtTerminal.MaxLength = 0;
            this.txtTerminal.Multiline = true;
            this.txtTerminal.Name = "txtTerminal";
            this.txtTerminal.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtTerminal.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtTerminal.Size = new System.Drawing.Size(225, 83);
            this.txtTerminal.TabIndex = 38;
            this.txtTerminal.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTerminal_KeyPress);
            // 
            // lblterminal
            // 
            this.lblterminal.AutoSize = true;
            this.lblterminal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblterminal.Location = new System.Drawing.Point(492, 12);
            this.lblterminal.Name = "lblterminal";
            this.lblterminal.Size = new System.Drawing.Size(104, 13);
            this.lblterminal.TabIndex = 37;
            this.lblterminal.Text = "Sample Terminal:";
            // 
            // txtPin
            // 
            this.txtPin.AcceptsReturn = true;
            this.txtPin.BackColor = System.Drawing.SystemColors.Window;
            this.txtPin.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPin.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtPin.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtPin.Location = new System.Drawing.Point(87, 20);
            this.txtPin.MaxLength = 0;
            this.txtPin.Name = "txtPin";
            this.txtPin.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtPin.Size = new System.Drawing.Size(65, 20);
            this.txtPin.TabIndex = 17;
            // 
            // lblIntervalRange
            // 
            this.lblIntervalRange.BackColor = System.Drawing.SystemColors.Control;
            this.lblIntervalRange.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblIntervalRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblIntervalRange.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblIntervalRange.Location = new System.Drawing.Point(133, 99);
            this.lblIntervalRange.Name = "lblIntervalRange";
            this.lblIntervalRange.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblIntervalRange.Size = new System.Drawing.Size(64, 17);
            this.lblIntervalRange.TabIndex = 25;
            this.lblIntervalRange.Text = "(0 - 60 sec)";
            // 
            // lblTimeoutRange
            // 
            this.lblTimeoutRange.BackColor = System.Drawing.SystemColors.Control;
            this.lblTimeoutRange.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblTimeoutRange.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblTimeoutRange.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTimeoutRange.Location = new System.Drawing.Point(132, 72);
            this.lblTimeoutRange.Name = "lblTimeoutRange";
            this.lblTimeoutRange.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTimeoutRange.Size = new System.Drawing.Size(57, 17);
            this.lblTimeoutRange.TabIndex = 22;
            this.lblTimeoutRange.Text = "(1- 60 sec)";
            // 
            // lblTimeout
            // 
            this.lblTimeout.BackColor = System.Drawing.SystemColors.Control;
            this.lblTimeout.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblTimeout.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblTimeout.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblTimeout.Location = new System.Drawing.Point(15, 74);
            this.lblTimeout.Name = "lblTimeout";
            this.lblTimeout.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTimeout.Size = new System.Drawing.Size(65, 17);
            this.lblTimeout.TabIndex = 20;
            this.lblTimeout.Text = "Timeout:";
            this.lblTimeout.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblSMSRetry
            // 
            this.lblSMSRetry.BackColor = System.Drawing.SystemColors.Control;
            this.lblSMSRetry.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblSMSRetry.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblSMSRetry.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSMSRetry.Location = new System.Drawing.Point(15, 126);
            this.lblSMSRetry.Name = "lblSMSRetry";
            this.lblSMSRetry.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSMSRetry.Size = new System.Drawing.Size(65, 17);
            this.lblSMSRetry.TabIndex = 26;
            this.lblSMSRetry.Text = "SMS Retry:";
            this.lblSMSRetry.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblSMSInterval
            // 
            this.lblSMSInterval.BackColor = System.Drawing.SystemColors.Control;
            this.lblSMSInterval.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblSMSInterval.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblSMSInterval.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSMSInterval.Location = new System.Drawing.Point(6, 101);
            this.lblSMSInterval.Name = "lblSMSInterval";
            this.lblSMSInterval.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSMSInterval.Size = new System.Drawing.Size(75, 17);
            this.lblSMSInterval.TabIndex = 23;
            this.lblSMSInterval.Text = "SMS Interval:";
            this.lblSMSInterval.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblSMSC
            // 
            this.lblSMSC.BackColor = System.Drawing.SystemColors.Control;
            this.lblSMSC.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblSMSC.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblSMSC.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblSMSC.Location = new System.Drawing.Point(31, 49);
            this.lblSMSC.Name = "lblSMSC";
            this.lblSMSC.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblSMSC.Size = new System.Drawing.Size(49, 17);
            this.lblSMSC.TabIndex = 18;
            this.lblSMSC.Text = "SMSC:";
            this.lblSMSC.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // gbMiscSetting
            // 
            this.gbMiscSetting.BackColor = System.Drawing.SystemColors.Control;
            this.gbMiscSetting.Controls.Add(this.chkLog);
            this.gbMiscSetting.Controls.Add(this.btnApplySettings);
            this.gbMiscSetting.Controls.Add(this.btnRefreshSettings);
            this.gbMiscSetting.Controls.Add(this.txtTimeout);
            this.gbMiscSetting.Controls.Add(this.txtSMSRetry);
            this.gbMiscSetting.Controls.Add(this.txtSMSDelay);
            this.gbMiscSetting.Controls.Add(this.txtSMSC);
            this.gbMiscSetting.Controls.Add(this.txtPin);
            this.gbMiscSetting.Controls.Add(this.lblIntervalRange);
            this.gbMiscSetting.Controls.Add(this.lblTimeoutRange);
            this.gbMiscSetting.Controls.Add(this.lblTimeout);
            this.gbMiscSetting.Controls.Add(this.lblSMSRetry);
            this.gbMiscSetting.Controls.Add(this.lblSMSInterval);
            this.gbMiscSetting.Controls.Add(this.lblSMSC);
            this.gbMiscSetting.Controls.Add(this.lblPIN);
            this.gbMiscSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.gbMiscSetting.ForeColor = System.Drawing.SystemColors.ControlText;
            this.gbMiscSetting.Location = new System.Drawing.Point(257, 12);
            this.gbMiscSetting.Name = "gbMiscSetting";
            this.gbMiscSetting.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.gbMiscSetting.Size = new System.Drawing.Size(229, 216);
            this.gbMiscSetting.TabIndex = 36;
            this.gbMiscSetting.TabStop = false;
            this.gbMiscSetting.Text = "Miscellaneous Settings";
            // 
            // chkLog
            // 
            this.chkLog.AutoSize = true;
            this.chkLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkLog.Location = new System.Drawing.Point(20, 190);
            this.chkLog.Name = "chkLog";
            this.chkLog.Size = new System.Drawing.Size(91, 17);
            this.chkLog.TabIndex = 40;
            this.chkLog.Text = "Generate Log";
            this.chkLog.UseVisualStyleBackColor = true;
            this.chkLog.CheckedChanged += new System.EventHandler(this.chkLog_CheckedChanged);
            // 
            // lblPIN
            // 
            this.lblPIN.BackColor = System.Drawing.SystemColors.Control;
            this.lblPIN.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblPIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblPIN.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblPIN.Location = new System.Drawing.Point(30, 21);
            this.lblPIN.Name = "lblPIN";
            this.lblPIN.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblPIN.Size = new System.Drawing.Size(49, 17);
            this.lblPIN.TabIndex = 16;
            this.lblPIN.Text = "PIN:";
            this.lblPIN.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblBaudRate
            // 
            this.lblBaudRate.AutoSize = true;
            this.lblBaudRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBaudRate.Location = new System.Drawing.Point(16, 49);
            this.lblBaudRate.Name = "lblBaudRate";
            this.lblBaudRate.Size = new System.Drawing.Size(61, 13);
            this.lblBaudRate.TabIndex = 3;
            this.lblBaudRate.Text = "Baud Rate:";
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPort.Location = new System.Drawing.Point(48, 22);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(29, 13);
            this.lblPort.TabIndex = 1;
            this.lblPort.Text = "Port:";
            // 
            // cboFlowControl
            // 
            this.cboFlowControl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFlowControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboFlowControl.FormattingEnabled = true;
            this.cboFlowControl.Location = new System.Drawing.Point(83, 154);
            this.cboFlowControl.Name = "cboFlowControl";
            this.cboFlowControl.Size = new System.Drawing.Size(129, 21);
            this.cboFlowControl.TabIndex = 12;
            this.cboFlowControl.SelectedIndexChanged += new System.EventHandler(this.cboFlowControl_SelectedIndexChanged);
            // 
            // cboStopBits
            // 
            this.cboStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStopBits.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStopBits.FormattingEnabled = true;
            this.cboStopBits.Location = new System.Drawing.Point(83, 127);
            this.cboStopBits.Name = "cboStopBits";
            this.cboStopBits.Size = new System.Drawing.Size(129, 21);
            this.cboStopBits.TabIndex = 10;
            this.cboStopBits.SelectedIndexChanged += new System.EventHandler(this.cboStopBits_SelectedIndexChanged);
            // 
            // cboParity
            // 
            this.cboParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboParity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboParity.FormattingEnabled = true;
            this.cboParity.Location = new System.Drawing.Point(83, 100);
            this.cboParity.Name = "cboParity";
            this.cboParity.Size = new System.Drawing.Size(129, 21);
            this.cboParity.TabIndex = 8;
            this.cboParity.SelectedIndexChanged += new System.EventHandler(this.cboParity_SelectedIndexChanged);
            // 
            // gbMsgDetail
            // 
            this.gbMsgDetail.Controls.Add(this.btnEndCall);
            this.gbMsgDetail.Controls.Add(this.btnDialCall);
            this.gbMsgDetail.Controls.Add(this.gbWapPushPara);
            this.gbMsgDetail.Controls.Add(this.rbWapPush);
            this.gbMsgDetail.Controls.Add(this.btnSendMsg);
            this.gbMsgDetail.Controls.Add(this.btnOpenUnicodeFile);
            this.gbMsgDetail.Controls.Add(this.rbUnicode);
            this.gbMsgDetail.Controls.Add(this.rbNormal);
            this.gbMsgDetail.Controls.Add(this.txtMsgLength);
            this.gbMsgDetail.Controls.Add(this.gbMessageSettings);
            this.gbMsgDetail.Controls.Add(this.txtPhoneNo);
            this.gbMsgDetail.Controls.Add(this.lblPhoneNo);
            this.gbMsgDetail.Controls.Add(this.txtMessage);
            this.gbMsgDetail.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbMsgDetail.Location = new System.Drawing.Point(12, 235);
            this.gbMsgDetail.Name = "gbMsgDetail";
            this.gbMsgDetail.Size = new System.Drawing.Size(709, 217);
            this.gbMsgDetail.TabIndex = 42;
            this.gbMsgDetail.TabStop = false;
            this.gbMsgDetail.Text = "Message Details";
            // 
            // btnEndCall
            // 
            this.btnEndCall.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEndCall.Location = new System.Drawing.Point(606, 181);
            this.btnEndCall.Name = "btnEndCall";
            this.btnEndCall.Size = new System.Drawing.Size(93, 23);
            this.btnEndCall.TabIndex = 66;
            this.btnEndCall.Text = "End Call";
            this.btnEndCall.UseVisualStyleBackColor = true;
            this.btnEndCall.Click += new System.EventHandler(this.btnEndCall_Click);
            // 
            // btnDialCall
            // 
            this.btnDialCall.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDialCall.Location = new System.Drawing.Point(491, 181);
            this.btnDialCall.Name = "btnDialCall";
            this.btnDialCall.Size = new System.Drawing.Size(93, 23);
            this.btnDialCall.TabIndex = 65;
            this.btnDialCall.Text = "Dial Call";
            this.btnDialCall.UseVisualStyleBackColor = true;
            this.btnDialCall.Click += new System.EventHandler(this.btnDialCall_Click);
            // 
            // gbWapPushPara
            // 
            this.gbWapPushPara.Controls.Add(this.txtWapPushUrl);
            this.gbWapPushPara.Controls.Add(this.lblWapPushUrl);
            this.gbWapPushPara.Controls.Add(this.chkExpiryTime);
            this.gbWapPushPara.Controls.Add(this.cboExpiryTime);
            this.gbWapPushPara.Controls.Add(this.txtExpiryTime);
            this.gbWapPushPara.Controls.Add(this.lblAction);
            this.gbWapPushPara.Controls.Add(this.cboAction);
            this.gbWapPushPara.Controls.Add(this.chkCreatedOn);
            this.gbWapPushPara.Location = new System.Drawing.Point(245, 49);
            this.gbWapPushPara.Name = "gbWapPushPara";
            this.gbWapPushPara.Size = new System.Drawing.Size(229, 155);
            this.gbWapPushPara.TabIndex = 47;
            this.gbWapPushPara.TabStop = false;
            this.gbWapPushPara.Text = "WAP Push Parameters";
            // 
            // txtWapPushUrl
            // 
            this.txtWapPushUrl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtWapPushUrl.Location = new System.Drawing.Point(61, 20);
            this.txtWapPushUrl.Name = "txtWapPushUrl";
            this.txtWapPushUrl.Size = new System.Drawing.Size(151, 20);
            this.txtWapPushUrl.TabIndex = 49;
            // 
            // lblWapPushUrl
            // 
            this.lblWapPushUrl.AutoSize = true;
            this.lblWapPushUrl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWapPushUrl.Location = new System.Drawing.Point(11, 23);
            this.lblWapPushUrl.Name = "lblWapPushUrl";
            this.lblWapPushUrl.Size = new System.Drawing.Size(32, 13);
            this.lblWapPushUrl.TabIndex = 48;
            this.lblWapPushUrl.Text = "URL:";
            // 
            // chkExpiryTime
            // 
            this.chkExpiryTime.AutoSize = true;
            this.chkExpiryTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkExpiryTime.Location = new System.Drawing.Point(14, 123);
            this.chkExpiryTime.Name = "chkExpiryTime";
            this.chkExpiryTime.Size = new System.Drawing.Size(57, 17);
            this.chkExpiryTime.TabIndex = 53;
            this.chkExpiryTime.Text = "Expiry:";
            this.chkExpiryTime.UseVisualStyleBackColor = true;
            // 
            // cboExpiryTime
            // 
            this.cboExpiryTime.BackColor = System.Drawing.SystemColors.Window;
            this.cboExpiryTime.Cursor = System.Windows.Forms.Cursors.Default;
            this.cboExpiryTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboExpiryTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.cboExpiryTime.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cboExpiryTime.Location = new System.Drawing.Point(115, 120);
            this.cboExpiryTime.Name = "cboExpiryTime";
            this.cboExpiryTime.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cboExpiryTime.Size = new System.Drawing.Size(97, 21);
            this.cboExpiryTime.TabIndex = 55;
            // 
            // txtExpiryTime
            // 
            this.txtExpiryTime.AcceptsReturn = true;
            this.txtExpiryTime.BackColor = System.Drawing.SystemColors.Window;
            this.txtExpiryTime.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtExpiryTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtExpiryTime.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtExpiryTime.Location = new System.Drawing.Point(81, 121);
            this.txtExpiryTime.MaxLength = 0;
            this.txtExpiryTime.Name = "txtExpiryTime";
            this.txtExpiryTime.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtExpiryTime.Size = new System.Drawing.Size(34, 20);
            this.txtExpiryTime.TabIndex = 54;
            // 
            // lblAction
            // 
            this.lblAction.AutoSize = true;
            this.lblAction.BackColor = System.Drawing.SystemColors.Control;
            this.lblAction.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblAction.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblAction.Location = new System.Drawing.Point(11, 49);
            this.lblAction.Name = "lblAction";
            this.lblAction.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblAction.Size = new System.Drawing.Size(40, 13);
            this.lblAction.TabIndex = 50;
            this.lblAction.Text = "Action:";
            // 
            // cboAction
            // 
            this.cboAction.BackColor = System.Drawing.SystemColors.Window;
            this.cboAction.Cursor = System.Windows.Forms.Cursors.Default;
            this.cboAction.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.cboAction.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cboAction.Location = new System.Drawing.Point(61, 46);
            this.cboAction.Name = "cboAction";
            this.cboAction.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cboAction.Size = new System.Drawing.Size(153, 21);
            this.cboAction.TabIndex = 51;
            // 
            // chkCreatedOn
            // 
            this.chkCreatedOn.AutoSize = true;
            this.chkCreatedOn.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkCreatedOn.Location = new System.Drawing.Point(14, 97);
            this.chkCreatedOn.Name = "chkCreatedOn";
            this.chkCreatedOn.Size = new System.Drawing.Size(63, 17);
            this.chkCreatedOn.TabIndex = 52;
            this.chkCreatedOn.Text = "Created";
            this.chkCreatedOn.UseVisualStyleBackColor = true;
            // 
            // rbWapPush
            // 
            this.rbWapPush.AutoSize = true;
            this.rbWapPush.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbWapPush.Location = new System.Drawing.Point(245, 21);
            this.rbWapPush.Name = "rbWapPush";
            this.rbWapPush.Size = new System.Drawing.Size(121, 17);
            this.rbWapPush.TabIndex = 37;
            this.rbWapPush.TabStop = true;
            this.rbWapPush.Text = "Wap Push Message";
            this.rbWapPush.UseVisualStyleBackColor = true;
            this.rbWapPush.CheckedChanged += new System.EventHandler(this.rbWapPush_CheckedChanged);
            // 
            // btnSendMsg
            // 
            this.btnSendMsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSendMsg.Location = new System.Drawing.Point(624, 148);
            this.btnSendMsg.Name = "btnSendMsg";
            this.btnSendMsg.Size = new System.Drawing.Size(75, 23);
            this.btnSendMsg.TabIndex = 62;
            this.btnSendMsg.Text = "Send SMS";
            this.btnSendMsg.UseVisualStyleBackColor = true;
            this.btnSendMsg.Click += new System.EventHandler(this.btnSendMsg_Click);
            // 
            // btnOpenUnicodeFile
            // 
            this.btnOpenUnicodeFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpenUnicodeFile.Location = new System.Drawing.Point(546, 148);
            this.btnOpenUnicodeFile.Name = "btnOpenUnicodeFile";
            this.btnOpenUnicodeFile.Size = new System.Drawing.Size(69, 23);
            this.btnOpenUnicodeFile.TabIndex = 60;
            this.btnOpenUnicodeFile.Text = "Browse";
            this.btnOpenUnicodeFile.UseVisualStyleBackColor = true;
            this.btnOpenUnicodeFile.Click += new System.EventHandler(this.btnOpenUnicodeFile_Click);
            // 
            // rbUnicode
            // 
            this.rbUnicode.AutoSize = true;
            this.rbUnicode.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbUnicode.Location = new System.Drawing.Point(120, 20);
            this.rbUnicode.Name = "rbUnicode";
            this.rbUnicode.Size = new System.Drawing.Size(111, 17);
            this.rbUnicode.TabIndex = 59;
            this.rbUnicode.TabStop = true;
            this.rbUnicode.Text = "Unicode Message";
            this.rbUnicode.UseVisualStyleBackColor = true;
            this.rbUnicode.CheckedChanged += new System.EventHandler(this.rbUnicode_CheckedChanged);
            // 
            // cboDataBits
            // 
            this.cboDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDataBits.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDataBits.FormattingEnabled = true;
            this.cboDataBits.Location = new System.Drawing.Point(83, 73);
            this.cboDataBits.Name = "cboDataBits";
            this.cboDataBits.Size = new System.Drawing.Size(129, 21);
            this.cboDataBits.TabIndex = 6;
            this.cboDataBits.SelectedIndexChanged += new System.EventHandler(this.cboDataBits_SelectedIndexChanged);
            // 
            // cboBaudRate
            // 
            this.cboBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBaudRate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboBaudRate.FormattingEnabled = true;
            this.cboBaudRate.Location = new System.Drawing.Point(83, 46);
            this.cboBaudRate.Name = "cboBaudRate";
            this.cboBaudRate.Size = new System.Drawing.Size(129, 21);
            this.cboBaudRate.TabIndex = 4;
            this.cboBaudRate.SelectedIndexChanged += new System.EventHandler(this.cboBaudRate_SelectedIndexChanged);
            // 
            // cboPort
            // 
            this.cboPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPort.FormattingEnabled = true;
            this.cboPort.Location = new System.Drawing.Point(83, 19);
            this.cboPort.Name = "cboPort";
            this.cboPort.Size = new System.Drawing.Size(129, 21);
            this.cboPort.TabIndex = 2;
            this.cboPort.SelectedIndexChanged += new System.EventHandler(this.cboPort_SelectedIndexChanged);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(155, 181);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(57, 23);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOpen
            // 
            this.btnOpen.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpen.Location = new System.Drawing.Point(92, 181);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(57, 23);
            this.btnOpen.TabIndex = 13;
            this.btnOpen.Text = "Open";
            this.btnOpen.UseVisualStyleBackColor = true;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // lblFlowControl
            // 
            this.lblFlowControl.AutoSize = true;
            this.lblFlowControl.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFlowControl.Location = new System.Drawing.Point(9, 157);
            this.lblFlowControl.Name = "lblFlowControl";
            this.lblFlowControl.Size = new System.Drawing.Size(68, 13);
            this.lblFlowControl.TabIndex = 11;
            this.lblFlowControl.Text = "Flow Control:";
            // 
            // gbCOMSettings
            // 
            this.gbCOMSettings.Controls.Add(this.btnOpen);
            this.gbCOMSettings.Controls.Add(this.btnClose);
            this.gbCOMSettings.Controls.Add(this.lblFlowControl);
            this.gbCOMSettings.Controls.Add(this.lblStopBits);
            this.gbCOMSettings.Controls.Add(this.lblParity);
            this.gbCOMSettings.Controls.Add(this.lblDatabits);
            this.gbCOMSettings.Controls.Add(this.lblBaudRate);
            this.gbCOMSettings.Controls.Add(this.lblPort);
            this.gbCOMSettings.Controls.Add(this.cboFlowControl);
            this.gbCOMSettings.Controls.Add(this.cboStopBits);
            this.gbCOMSettings.Controls.Add(this.cboParity);
            this.gbCOMSettings.Controls.Add(this.cboDataBits);
            this.gbCOMSettings.Controls.Add(this.cboBaudRate);
            this.gbCOMSettings.Controls.Add(this.cboPort);
            this.gbCOMSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbCOMSettings.Location = new System.Drawing.Point(12, 12);
            this.gbCOMSettings.Name = "gbCOMSettings";
            this.gbCOMSettings.Size = new System.Drawing.Size(228, 217);
            this.gbCOMSettings.TabIndex = 35;
            this.gbCOMSettings.TabStop = false;
            this.gbCOMSettings.Text = "Serial Port Settings";
            // 
            // lblStopBits
            // 
            this.lblStopBits.AutoSize = true;
            this.lblStopBits.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStopBits.Location = new System.Drawing.Point(25, 132);
            this.lblStopBits.Name = "lblStopBits";
            this.lblStopBits.Size = new System.Drawing.Size(52, 13);
            this.lblStopBits.TabIndex = 9;
            this.lblStopBits.Text = "Stop Bits:";
            // 
            // lblParity
            // 
            this.lblParity.AutoSize = true;
            this.lblParity.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblParity.Location = new System.Drawing.Point(41, 103);
            this.lblParity.Name = "lblParity";
            this.lblParity.Size = new System.Drawing.Size(36, 13);
            this.lblParity.TabIndex = 7;
            this.lblParity.Text = "Parity:";
            // 
            // lblDatabits
            // 
            this.lblDatabits.AutoSize = true;
            this.lblDatabits.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDatabits.Location = new System.Drawing.Point(24, 76);
            this.lblDatabits.Name = "lblDatabits";
            this.lblDatabits.Size = new System.Drawing.Size(53, 13);
            this.lblDatabits.TabIndex = 5;
            this.lblDatabits.Text = "Data Bits:";
            // 
            // btnUSSD
            // 
            this.btnUSSD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.btnUSSD.Location = new System.Drawing.Point(634, 203);
            this.btnUSSD.Name = "btnUSSD";
            this.btnUSSD.Size = new System.Drawing.Size(86, 25);
            this.btnUSSD.TabIndex = 31;
            this.btnUSSD.Text = "Dial USSD";
            this.btnUSSD.UseVisualStyleBackColor = true;
            this.btnUSSD.Click += new System.EventHandler(this.btnUSSD_Click);
            // 
            // txtUSSD
            // 
            this.txtUSSD.AcceptsReturn = true;
            this.txtUSSD.BackColor = System.Drawing.SystemColors.Window;
            this.txtUSSD.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtUSSD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.txtUSSD.ForeColor = System.Drawing.SystemColors.WindowText;
            this.txtUSSD.Location = new System.Drawing.Point(542, 206);
            this.txtUSSD.MaxLength = 0;
            this.txtUSSD.Name = "txtUSSD";
            this.txtUSSD.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtUSSD.Size = new System.Drawing.Size(84, 20);
            this.txtUSSD.TabIndex = 30;
            // 
            // lblUSSD
            // 
            this.lblUSSD.AutoSize = true;
            this.lblUSSD.BackColor = System.Drawing.SystemColors.Control;
            this.lblUSSD.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblUSSD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.lblUSSD.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblUSSD.Location = new System.Drawing.Point(499, 208);
            this.lblUSSD.Name = "lblUSSD";
            this.lblUSSD.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblUSSD.Size = new System.Drawing.Size(40, 13);
            this.lblUSSD.TabIndex = 43;
            this.lblUSSD.Text = "USSD:";
            this.lblUSSD.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnAutoDetectModem
            // 
            this.btnAutoDetectModem.Location = new System.Drawing.Point(497, 148);
            this.btnAutoDetectModem.Name = "btnAutoDetectModem";
            this.btnAutoDetectModem.Size = new System.Drawing.Size(223, 21);
            this.btnAutoDetectModem.TabIndex = 45;
            this.btnAutoDetectModem.Text = "Auto Detect Modem";
            this.btnAutoDetectModem.UseVisualStyleBackColor = true;
            this.btnAutoDetectModem.Click += new System.EventHandler(this.btnAutoDetectModem_Click);
            // 
            // btnReadPhonebook
            // 
            this.btnReadPhonebook.Location = new System.Drawing.Point(614, 124);
            this.btnReadPhonebook.Name = "btnReadPhonebook";
            this.btnReadPhonebook.Size = new System.Drawing.Size(107, 21);
            this.btnReadPhonebook.TabIndex = 46;
            this.btnReadPhonebook.Text = "Read Phonebook";
            this.btnReadPhonebook.UseVisualStyleBackColor = true;
            this.btnReadPhonebook.Click += new System.EventHandler(this.btnReadPhonebook_Click);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 465);
            this.Controls.Add(this.btnReadPhonebook);
            this.Controls.Add(this.btnAutoDetectModem);
            this.Controls.Add(this.btnUSSD);
            this.Controls.Add(this.txtUSSD);
            this.Controls.Add(this.lblUSSD);
            this.Controls.Add(this.btnReadSMS);
            this.Controls.Add(this.btnModemInformation);
            this.Controls.Add(this.txtTerminal);
            this.Controls.Add(this.lblterminal);
            this.Controls.Add(this.gbMiscSetting);
            this.Controls.Add(this.gbMsgDetail);
            this.Controls.Add(this.gbCOMSettings);
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "LC SMS C# 2005 Demo";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmMain_FormClosed);
            this.gbMessageSettings.ResumeLayout(false);
            this.gbMessageSettings.PerformLayout();
            this.gbMiscSetting.ResumeLayout(false);
            this.gbMiscSetting.PerformLayout();
            this.gbMsgDetail.ResumeLayout(false);
            this.gbMsgDetail.PerformLayout();
            this.gbWapPushPara.ResumeLayout(false);
            this.gbWapPushPara.PerformLayout();
            this.gbCOMSettings.ResumeLayout(false);
            this.gbCOMSettings.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button btnApplySettings;
        internal System.Windows.Forms.Button btnRefreshSettings;
        public System.Windows.Forms.TextBox txtTimeout;
        public System.Windows.Forms.TextBox txtSMSRetry;
        public System.Windows.Forms.TextBox txtSMSDelay;
        public System.Windows.Forms.ComboBox cboValidity;
        internal System.Windows.Forms.RadioButton rbNormal;
        public System.Windows.Forms.TextBox txtMsgLength;
        internal System.Windows.Forms.GroupBox gbMessageSettings;
        public System.Windows.Forms.TextBox txtValidityPeriod;
        public System.Windows.Forms.Label lblEncoding;
        public System.Windows.Forms.ComboBox cboCharacter;
        public System.Windows.Forms.Label lblValidity;
        internal System.Windows.Forms.CheckBox chkConcatenate;
        internal System.Windows.Forms.CheckBox chkDeliveryReport;
        internal System.Windows.Forms.CheckBox chkAlert;
        internal System.Windows.Forms.TextBox txtPhoneNo;
        internal System.Windows.Forms.Label lblPhoneNo;
        public System.Windows.Forms.TextBox txtMessage;
        public System.Windows.Forms.TextBox txtSMSC;
        internal System.Windows.Forms.OpenFileDialog OpenFileDialog1;
        internal System.Windows.Forms.Button btnReadSMS;
        internal System.Windows.Forms.Button btnModemInformation;
        public System.Windows.Forms.TextBox txtTerminal;
        internal System.Windows.Forms.Label lblterminal;
        public System.Windows.Forms.TextBox txtPin;
        public System.Windows.Forms.Label lblIntervalRange;
        public System.Windows.Forms.Label lblTimeoutRange;
        public System.Windows.Forms.Label lblTimeout;
        public System.Windows.Forms.Label lblSMSRetry;
        public System.Windows.Forms.Label lblSMSInterval;
        public System.Windows.Forms.Label lblSMSC;
        public System.Windows.Forms.GroupBox gbMiscSetting;
        public System.Windows.Forms.Label lblPIN;
        internal System.Windows.Forms.Label lblBaudRate;
        internal System.Windows.Forms.Label lblPort;
        internal System.Windows.Forms.ComboBox cboFlowControl;
        internal System.Windows.Forms.ComboBox cboStopBits;
        internal System.Windows.Forms.ComboBox cboParity;
        internal System.Windows.Forms.GroupBox gbMsgDetail;
        internal System.Windows.Forms.GroupBox gbWapPushPara;
        internal System.Windows.Forms.TextBox txtWapPushUrl;
        internal System.Windows.Forms.Label lblWapPushUrl;
        internal System.Windows.Forms.CheckBox chkExpiryTime;
        public System.Windows.Forms.ComboBox cboExpiryTime;
        public System.Windows.Forms.TextBox txtExpiryTime;
        public System.Windows.Forms.Label lblAction;
        public System.Windows.Forms.ComboBox cboAction;
        internal System.Windows.Forms.CheckBox chkCreatedOn;
        internal System.Windows.Forms.RadioButton rbWapPush;
        internal System.Windows.Forms.Button btnSendMsg;
        internal System.Windows.Forms.Button btnOpenUnicodeFile;
        internal System.Windows.Forms.RadioButton rbUnicode;
        internal System.Windows.Forms.ComboBox cboDataBits;
        internal System.Windows.Forms.ComboBox cboBaudRate;
        internal System.Windows.Forms.ComboBox cboPort;
        internal System.Windows.Forms.Button btnClose;
        internal System.Windows.Forms.Button btnOpen;
        internal System.Windows.Forms.Label lblFlowControl;
        internal System.Windows.Forms.GroupBox gbCOMSettings;
        internal System.Windows.Forms.Label lblStopBits;
        internal System.Windows.Forms.Label lblParity;
        internal System.Windows.Forms.Label lblDatabits;
        internal System.Windows.Forms.Button btnUSSD;
        public System.Windows.Forms.TextBox txtUSSD;
        public System.Windows.Forms.Label lblUSSD;
        internal System.Windows.Forms.CheckBox chkLog;
        internal System.Windows.Forms.Button btnAutoDetectModem;
        internal System.Windows.Forms.Button btnEndCall;
        internal System.Windows.Forms.Button btnDialCall;
        internal System.Windows.Forms.Button btnReadPhonebook;
    }
}

