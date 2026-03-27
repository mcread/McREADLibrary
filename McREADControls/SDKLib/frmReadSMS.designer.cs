namespace Enterprise.Controls.GSMSMS
{
    partial class frmReadSMS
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
            this.clIndex = new System.Windows.Forms.ColumnHeader();
            this.clMessage = new System.Windows.Forms.ColumnHeader();
            this.lblMessageMemory = new System.Windows.Forms.Label();
            this.lvInbox = new System.Windows.Forms.ListView();
            this.clSendersNo = new System.Windows.Forms.ColumnHeader();
            this.clTime = new System.Windows.Forms.ColumnHeader();
            this.clSMSC = new System.Windows.Forms.ColumnHeader();
            this.clPartInfo = new System.Windows.Forms.ColumnHeader();
            this.tmrReadInbox = new System.Windows.Forms.Timer(this.components);
            this.chkInboxConcatenate = new System.Windows.Forms.CheckBox();
            this.cboMsgMemory = new System.Windows.Forms.ComboBox();
            this.btnDeleteSMS = new System.Windows.Forms.Button();
            this.btnReadSMS = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpInbox = new System.Windows.Forms.GroupBox();
            this.lblseconds = new System.Windows.Forms.Label();
            this.txtInterval = new System.Windows.Forms.TextBox();
            this.chkInboxTimer = new System.Windows.Forms.CheckBox();
            this.lbTrial = new System.Windows.Forms.Label();
            this.grpInbox.SuspendLayout();
            this.SuspendLayout();
            // 
            // clIndex
            // 
            this.clIndex.Text = "Index";
            this.clIndex.Width = 40;
            // 
            // clMessage
            // 
            this.clMessage.Text = "Message";
            this.clMessage.Width = 220;
            // 
            // lblMessageMemory
            // 
            this.lblMessageMemory.AutoSize = true;
            this.lblMessageMemory.Location = new System.Drawing.Point(12, 211);
            this.lblMessageMemory.Name = "lblMessageMemory";
            this.lblMessageMemory.Size = new System.Drawing.Size(93, 13);
            this.lblMessageMemory.TabIndex = 2;
            this.lblMessageMemory.Text = "Message Memory:";
            // 
            // lvInbox
            // 
            this.lvInbox.AllowColumnReorder = true;
            this.lvInbox.CheckBoxes = true;
            this.lvInbox.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clIndex,
            this.clMessage,
            this.clSendersNo,
            this.clTime,
            this.clSMSC,
            this.clPartInfo});
            this.lvInbox.FullRowSelect = true;
            this.lvInbox.GridLines = true;
            this.lvInbox.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvInbox.Location = new System.Drawing.Point(15, 19);
            this.lvInbox.MultiSelect = false;
            this.lvInbox.Name = "lvInbox";
            this.lvInbox.ShowItemToolTips = true;
            this.lvInbox.Size = new System.Drawing.Size(398, 178);
            this.lvInbox.TabIndex = 0;
            this.lvInbox.UseCompatibleStateImageBehavior = false;
            this.lvInbox.View = System.Windows.Forms.View.Details;
            // 
            // clSendersNo
            // 
            this.clSendersNo.Text = "Sender\'s Phone";
            this.clSendersNo.Width = 130;
            // 
            // clTime
            // 
            this.clTime.DisplayIndex = 4;
            this.clTime.Text = "Time";
            this.clTime.Width = 120;
            // 
            // clSMSC
            // 
            this.clSMSC.DisplayIndex = 3;
            this.clSMSC.Text = "SMSC";
            this.clSMSC.Width = 120;
            // 
            // clPartInfo
            // 
            this.clPartInfo.Text = "Part Info";
            this.clPartInfo.Width = 120;
            // 
            // tmrReadInbox
            // 
            this.tmrReadInbox.Interval = 1000;
            this.tmrReadInbox.Tick += new System.EventHandler(this.tmrReadInbox_Tick);
            // 
            // chkInboxConcatenate
            // 
            this.chkInboxConcatenate.AutoSize = true;
            this.chkInboxConcatenate.Location = new System.Drawing.Point(15, 240);
            this.chkInboxConcatenate.Name = "chkInboxConcatenate";
            this.chkInboxConcatenate.Size = new System.Drawing.Size(177, 17);
            this.chkInboxConcatenate.TabIndex = 2;
            this.chkInboxConcatenate.Text = "Merge Concatenated Messages";
            this.chkInboxConcatenate.UseVisualStyleBackColor = true;
            // 
            // cboMsgMemory
            // 
            this.cboMsgMemory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMsgMemory.FormattingEnabled = true;
            this.cboMsgMemory.Location = new System.Drawing.Point(111, 208);
            this.cboMsgMemory.Name = "cboMsgMemory";
            this.cboMsgMemory.Size = new System.Drawing.Size(121, 21);
            this.cboMsgMemory.TabIndex = 1;
            // 
            // btnDeleteSMS
            // 
            this.btnDeleteSMS.Location = new System.Drawing.Point(258, 295);
            this.btnDeleteSMS.Name = "btnDeleteSMS";
            this.btnDeleteSMS.Size = new System.Drawing.Size(75, 23);
            this.btnDeleteSMS.TabIndex = 6;
            this.btnDeleteSMS.Text = "Delete";
            this.btnDeleteSMS.UseVisualStyleBackColor = true;
            this.btnDeleteSMS.Click += new System.EventHandler(this.btnDeleteSMS_Click);
            // 
            // btnReadSMS
            // 
            this.btnReadSMS.Location = new System.Drawing.Point(177, 295);
            this.btnReadSMS.Name = "btnReadSMS";
            this.btnReadSMS.Size = new System.Drawing.Size(75, 23);
            this.btnReadSMS.TabIndex = 5;
            this.btnReadSMS.Text = "Read";
            this.btnReadSMS.UseVisualStyleBackColor = true;
            this.btnReadSMS.Click += new System.EventHandler(this.btnReadSMS_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(339, 295);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(75, 23);
            this.btnClear.TabIndex = 7;
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // grpInbox
            // 
            this.grpInbox.Controls.Add(this.cboMsgMemory);
            this.grpInbox.Controls.Add(this.btnDeleteSMS);
            this.grpInbox.Controls.Add(this.btnReadSMS);
            this.grpInbox.Controls.Add(this.btnClear);
            this.grpInbox.Controls.Add(this.lblseconds);
            this.grpInbox.Controls.Add(this.txtInterval);
            this.grpInbox.Controls.Add(this.chkInboxTimer);
            this.grpInbox.Controls.Add(this.chkInboxConcatenate);
            this.grpInbox.Controls.Add(this.lblMessageMemory);
            this.grpInbox.Controls.Add(this.lvInbox);
            this.grpInbox.Location = new System.Drawing.Point(12, 13);
            this.grpInbox.Name = "grpInbox";
            this.grpInbox.Size = new System.Drawing.Size(432, 334);
            this.grpInbox.TabIndex = 2;
            this.grpInbox.TabStop = false;
            this.grpInbox.Text = "Message Inbox";
            // 
            // lblseconds
            // 
            this.lblseconds.AutoSize = true;
            this.lblseconds.Location = new System.Drawing.Point(161, 266);
            this.lblseconds.Name = "lblseconds";
            this.lblseconds.Size = new System.Drawing.Size(47, 13);
            this.lblseconds.TabIndex = 7;
            this.lblseconds.Text = "seconds";
            // 
            // txtInterval
            // 
            this.txtInterval.Location = new System.Drawing.Point(131, 263);
            this.txtInterval.Name = "txtInterval";
            this.txtInterval.Size = new System.Drawing.Size(24, 20);
            this.txtInterval.TabIndex = 4;
            this.txtInterval.Text = "5";
            // 
            // chkInboxTimer
            // 
            this.chkInboxTimer.AutoSize = true;
            this.chkInboxTimer.Location = new System.Drawing.Point(15, 263);
            this.chkInboxTimer.Name = "chkInboxTimer";
            this.chkInboxTimer.Size = new System.Drawing.Size(110, 17);
            this.chkInboxTimer.TabIndex = 3;
            this.chkInboxTimer.Text = "Read Inbox every";
            this.chkInboxTimer.UseVisualStyleBackColor = true;
            this.chkInboxTimer.CheckedChanged += new System.EventHandler(this.chkInboxTimer_CheckedChanged);
            // 
            // lbTrial
            // 
            this.lbTrial.Location = new System.Drawing.Point(11, 352);
            this.lbTrial.Name = "lbTrial";
            this.lbTrial.Size = new System.Drawing.Size(441, 32);
            this.lbTrial.TabIndex = 4;
            this.lbTrial.Text = "Note: The Trial version of Logiccode GSM SMS allows reading the text of only the " +
                "first ten SMS from Inbox memory and allows reading of first 4 characters of SMS " +
                "sender\'s phone no.";
            // 
            // frmReadSMS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(456, 385);
            this.Controls.Add(this.lbTrial);
            this.Controls.Add(this.grpInbox);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadSMS";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read SMS";
            this.Load += new System.EventHandler(this.frmReadSMS_Load);
            this.grpInbox.ResumeLayout(false);
            this.grpInbox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.ColumnHeader clIndex;
        internal System.Windows.Forms.ColumnHeader clMessage;
        internal System.Windows.Forms.Label lblMessageMemory;
        internal System.Windows.Forms.ListView lvInbox;
        internal System.Windows.Forms.ColumnHeader clSendersNo;
        internal System.Windows.Forms.ColumnHeader clTime;
        internal System.Windows.Forms.ColumnHeader clSMSC;
        internal System.Windows.Forms.Timer tmrReadInbox;
        internal System.Windows.Forms.CheckBox chkInboxConcatenate;
        internal System.Windows.Forms.ComboBox cboMsgMemory;
        internal System.Windows.Forms.Button btnDeleteSMS;
        internal System.Windows.Forms.Button btnReadSMS;
        internal System.Windows.Forms.Button btnClear;
        internal System.Windows.Forms.GroupBox grpInbox;
        internal System.Windows.Forms.Label lblseconds;
        internal System.Windows.Forms.TextBox txtInterval;
        internal System.Windows.Forms.CheckBox chkInboxTimer;
        private System.Windows.Forms.ColumnHeader clPartInfo;
        private System.Windows.Forms.Label lbTrial;
    }
}