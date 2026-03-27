namespace Enterprise.Controls.Dialogs
{
    partial class xdlgPOS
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
            this.xctlPOS1 = new Enterprise.Controls.Sales.xctlPOS();
            this.SuspendLayout();
            // 
            // xctlPOS1
            // 
            this.xctlPOS1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.xctlPOS1.BranchIdColumn = null;
            this.xctlPOS1.DateColumn = null;
            this.xctlPOS1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xctlPOS1.EndDate = new System.DateTime(((long)(0)));
            this.xctlPOS1.IsInCustomization = false;
            this.xctlPOS1.IsRestoreFromCommon = false;
            this.xctlPOS1.IsSaveToCommon = false;
            this.xctlPOS1.Location = new System.Drawing.Point(0, 0);
            this.xctlPOS1.Margin = new System.Windows.Forms.Padding(2);
            this.xctlPOS1.Name = "xctlPOS1";
            this.xctlPOS1.ParentFormName = null;
            this.xctlPOS1.SelectedHostBranchIds = null;
            this.xctlPOS1.Size = new System.Drawing.Size(792, 60);
            this.xctlPOS1.StartDate = new System.DateTime(((long)(0)));
            this.xctlPOS1.strAND = null;
            this.xctlPOS1.strRange = null;
            this.xctlPOS1.strWhere = null;
            this.xctlPOS1.TabIndex = 0;
            this.xctlPOS1.XML_LayoutPath = null;
            this.xctlPOS1.OnCommandPromptEditValueChangedEvent += new Enterprise.Controls.Sales.xctlPOS.OnCommandPromptEditValueChangedEventHandler(this.xctlPOS1_OnCommandPromptEditValueChangedEvent);
            // 
            // xdlgPOS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(792, 60);
            this.Controls.Add(this.xctlPOS1);
            this.IsKeyboardInputDeviceActive = true;
            this.Name = "xdlgPOS";
            this.Text = "BMIS Command Prompt";
            this.OnKeyboardInputActivatedEvent += new McREAD.Utilities.xtraForm.OnKeyboardInputActivatedEventHandler(this.xdlgPOS_OnKeyboardInputActivatedEvent);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.xdlgPOS_FormClosing);
            this.Load += new System.EventHandler(this.xdlgPOS_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.xdlgPOS_KeyDown);
            this.Move += new System.EventHandler(this.xdlgPOS_Move);
            this.Resize += new System.EventHandler(this.xdlgPOS_Resize);
            this.ResumeLayout(false);

        }

        #endregion

        private Sales.xctlPOS xctlPOS1;
    }
}