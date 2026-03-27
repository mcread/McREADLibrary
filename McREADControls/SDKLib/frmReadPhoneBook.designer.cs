namespace Enterprise.Controls.GSMSMS
{
    partial class frmReadPhoneBook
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
            this.grpInbox = new System.Windows.Forms.GroupBox();
            this.cboPBMemory = new System.Windows.Forms.ComboBox();
            this.btnReadPhonebook = new System.Windows.Forms.Button();
            this.lblseconds = new System.Windows.Forms.Label();
            this.txtInterval = new System.Windows.Forms.TextBox();
            this.chkPBTimer = new System.Windows.Forms.CheckBox();
            this.lblPBMemory = new System.Windows.Forms.Label();
            this.lvPhonebook = new System.Windows.Forms.ListView();
            this.clIndex = new System.Windows.Forms.ColumnHeader();
            this.clName = new System.Windows.Forms.ColumnHeader();
            this.clPhone = new System.Windows.Forms.ColumnHeader();
            this.lbTrial = new System.Windows.Forms.Label();
            this.tmrReadPB = new System.Windows.Forms.Timer(this.components);
            this.grpInbox.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpInbox
            // 
            this.grpInbox.Controls.Add(this.cboPBMemory);
            this.grpInbox.Controls.Add(this.btnReadPhonebook);
            this.grpInbox.Controls.Add(this.lblseconds);
            this.grpInbox.Controls.Add(this.txtInterval);
            this.grpInbox.Controls.Add(this.chkPBTimer);
            this.grpInbox.Controls.Add(this.lblPBMemory);
            this.grpInbox.Controls.Add(this.lvPhonebook);
            this.grpInbox.Location = new System.Drawing.Point(11, 8);
            this.grpInbox.Name = "grpInbox";
            this.grpInbox.Size = new System.Drawing.Size(453, 334);
            this.grpInbox.TabIndex = 3;
            this.grpInbox.TabStop = false;
            this.grpInbox.Text = "Message Inbox";
            // 
            // cboPBMemory
            // 
            this.cboPBMemory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPBMemory.FormattingEnabled = true;
            this.cboPBMemory.Location = new System.Drawing.Point(123, 240);
            this.cboPBMemory.Name = "cboPBMemory";
            this.cboPBMemory.Size = new System.Drawing.Size(121, 21);
            this.cboPBMemory.TabIndex = 1;
            // 
            // btnReadPhonebook
            // 
            this.btnReadPhonebook.Location = new System.Drawing.Point(362, 295);
            this.btnReadPhonebook.Name = "btnReadPhonebook";
            this.btnReadPhonebook.Size = new System.Drawing.Size(75, 23);
            this.btnReadPhonebook.TabIndex = 5;
            this.btnReadPhonebook.Text = "Read";
            this.btnReadPhonebook.UseVisualStyleBackColor = true;
            this.btnReadPhonebook.Click += new System.EventHandler(this.btnReadPhonebook_Click);
            // 
            // lblseconds
            // 
            this.lblseconds.AutoSize = true;
            this.lblseconds.Location = new System.Drawing.Point(161, 273);
            this.lblseconds.Name = "lblseconds";
            this.lblseconds.Size = new System.Drawing.Size(47, 13);
            this.lblseconds.TabIndex = 7;
            this.lblseconds.Text = "seconds";
            // 
            // txtInterval
            // 
            this.txtInterval.Location = new System.Drawing.Point(131, 270);
            this.txtInterval.Name = "txtInterval";
            this.txtInterval.Size = new System.Drawing.Size(24, 20);
            this.txtInterval.TabIndex = 4;
            this.txtInterval.Text = "5";
            // 
            // chkPBTimer
            // 
            this.chkPBTimer.AutoSize = true;
            this.chkPBTimer.Location = new System.Drawing.Point(15, 270);
            this.chkPBTimer.Name = "chkPBTimer";
            this.chkPBTimer.Size = new System.Drawing.Size(110, 17);
            this.chkPBTimer.TabIndex = 3;
            this.chkPBTimer.Text = "Read Inbox every";
            this.chkPBTimer.UseVisualStyleBackColor = true;
            this.chkPBTimer.CheckedChanged += new System.EventHandler(this.chkPBTimer_CheckedChanged);
            // 
            // lblPBMemory
            // 
            this.lblPBMemory.AutoSize = true;
            this.lblPBMemory.Location = new System.Drawing.Point(12, 243);
            this.lblPBMemory.Name = "lblPBMemory";
            this.lblPBMemory.Size = new System.Drawing.Size(105, 13);
            this.lblPBMemory.TabIndex = 2;
            this.lblPBMemory.Text = "Phonebook Memory:";
            // 
            // lvPhonebook
            // 
            this.lvPhonebook.AllowColumnReorder = true;
            this.lvPhonebook.CheckBoxes = true;
            this.lvPhonebook.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.clIndex,
            this.clName,
            this.clPhone});
            this.lvPhonebook.FullRowSelect = true;
            this.lvPhonebook.GridLines = true;
            this.lvPhonebook.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvPhonebook.Location = new System.Drawing.Point(15, 19);
            this.lvPhonebook.MultiSelect = false;
            this.lvPhonebook.Name = "lvPhonebook";
            this.lvPhonebook.ShowItemToolTips = true;
            this.lvPhonebook.Size = new System.Drawing.Size(422, 208);
            this.lvPhonebook.TabIndex = 0;
            this.lvPhonebook.UseCompatibleStateImageBehavior = false;
            this.lvPhonebook.View = System.Windows.Forms.View.Details;
            // 
            // clIndex
            // 
            this.clIndex.Text = "Index";
            // 
            // clName
            // 
            this.clName.Text = "Name";
            this.clName.Width = 220;
            // 
            // clPhone
            // 
            this.clPhone.Text = "Phone";
            this.clPhone.Width = 130;
            // 
            // lbTrial
            // 
            this.lbTrial.Location = new System.Drawing.Point(11, 345);
            this.lbTrial.Name = "lbTrial";
            this.lbTrial.Size = new System.Drawing.Size(453, 32);
            this.lbTrial.TabIndex = 4;
            this.lbTrial.Text = "Note: The Trial version of Logiccode GSM SMS allows reading the text of only the " +
                "first ten contacts/callers from phonebook memory and allows reading of first 4 c" +
                "haracters of phone no.";
            // 
            // tmrReadPB
            // 
            this.tmrReadPB.Interval = 1000;
            this.tmrReadPB.Tick += new System.EventHandler(this.tmrReadPB_Tick);
            // 
            // frmReadPhoneBook
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(476, 381);
            this.Controls.Add(this.lbTrial);
            this.Controls.Add(this.grpInbox);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmReadPhoneBook";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Read Phone Book";
            this.Load += new System.EventHandler(this.frmReadPhoneBook_Load);
            this.grpInbox.ResumeLayout(false);
            this.grpInbox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.GroupBox grpInbox;
        internal System.Windows.Forms.ComboBox cboPBMemory;
        internal System.Windows.Forms.Button btnReadPhonebook;
        internal System.Windows.Forms.Label lblseconds;
        internal System.Windows.Forms.TextBox txtInterval;
        internal System.Windows.Forms.CheckBox chkPBTimer;
        internal System.Windows.Forms.Label lblPBMemory;
        internal System.Windows.Forms.ListView lvPhonebook;
        internal System.Windows.Forms.ColumnHeader clIndex;
        internal System.Windows.Forms.ColumnHeader clName;
        internal System.Windows.Forms.ColumnHeader clPhone;
        private System.Windows.Forms.Label lbTrial;
        internal System.Windows.Forms.Timer tmrReadPB;
    }
}