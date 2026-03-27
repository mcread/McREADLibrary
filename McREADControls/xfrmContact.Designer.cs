namespace Enterprise.UI.Dialogs
{
    partial class xfrmContact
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
            this.simpleButtonExit = new DevExpress.XtraEditors.SimpleButton();
            this.simpleButtonSave = new DevExpress.XtraEditors.SimpleButton();
            this.xctlContact1 = new Enterprise.Controls.xctlAgentBroker();
            this.SuspendLayout();
            // 
            // simpleButtonExit
            // 
            this.simpleButtonExit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.simpleButtonExit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.simpleButtonExit.Location = new System.Drawing.Point(875, 144);
            this.simpleButtonExit.Name = "simpleButtonExit";
            this.simpleButtonExit.Size = new System.Drawing.Size(87, 79);
            this.simpleButtonExit.TabIndex = 4;
            this.simpleButtonExit.Text = "Exit";
            // 
            // simpleButtonSave
            // 
            this.simpleButtonSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.simpleButtonSave.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.simpleButtonSave.Location = new System.Drawing.Point(875, 44);
            this.simpleButtonSave.Name = "simpleButtonSave";
            this.simpleButtonSave.Size = new System.Drawing.Size(87, 79);
            this.simpleButtonSave.TabIndex = 3;
            this.simpleButtonSave.Text = "Save";
            this.simpleButtonSave.Click += new System.EventHandler(this.simpleButtonSave_Click);
            // 
            // xctlContact1
            // 
            this.xctlContact1.Location = new System.Drawing.Point(12, 12);
            this.xctlContact1.Name = "xctlContact1";
            this.xctlContact1.Size = new System.Drawing.Size(801, 249);
            this.xctlContact1.TabIndex = 2;
            // 
            // xfrmContact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 285);
            this.Controls.Add(this.simpleButtonExit);
            this.Controls.Add(this.simpleButtonSave);
            this.Controls.Add(this.xctlContact1);
            this.Name = "xfrmContact";
            this.Text = "Name Dialog";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.xfrmContact_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.xctlAgentBroker xctlContact1;
        private DevExpress.XtraEditors.SimpleButton simpleButtonExit;
        private DevExpress.XtraEditors.SimpleButton simpleButtonSave;
    }
}