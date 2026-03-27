namespace McREAD.Utilities
{
    partial class xfrmPanelForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.sidePanelTop = new DevExpress.XtraEditors.SidePanel();
            this.sidePanelBottom = new DevExpress.XtraEditors.SidePanel();
            this.sidePanelLeft = new DevExpress.XtraEditors.SidePanel();
            this.sidePanelRight = new DevExpress.XtraEditors.SidePanel();
            this.panelControl = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl)).BeginInit();
            this.SuspendLayout();
            // 
            // sidePanelTop
            // 
            this.sidePanelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.sidePanelTop.Location = new System.Drawing.Point(9, 9);
            this.sidePanelTop.Name = "sidePanelTop";
            this.sidePanelTop.Size = new System.Drawing.Size(1240, 23);
            this.sidePanelTop.TabIndex = 0;
            this.sidePanelTop.Text = "sidePanel1";
            // 
            // sidePanelBottom
            // 
            this.sidePanelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.sidePanelBottom.Location = new System.Drawing.Point(9, 633);
            this.sidePanelBottom.Name = "sidePanelBottom";
            this.sidePanelBottom.Size = new System.Drawing.Size(1240, 23);
            this.sidePanelBottom.TabIndex = 1;
            this.sidePanelBottom.Text = "sidePanel2";
            // 
            // sidePanelLeft
            // 
            this.sidePanelLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidePanelLeft.Location = new System.Drawing.Point(9, 32);
            this.sidePanelLeft.Name = "sidePanelLeft";
            this.sidePanelLeft.Size = new System.Drawing.Size(75, 601);
            this.sidePanelLeft.TabIndex = 2;
            this.sidePanelLeft.Text = "sidePanel3";
            // 
            // sidePanelRight
            // 
            this.sidePanelRight.Dock = System.Windows.Forms.DockStyle.Right;
            this.sidePanelRight.Location = new System.Drawing.Point(1174, 32);
            this.sidePanelRight.Name = "sidePanelRight";
            this.sidePanelRight.Size = new System.Drawing.Size(75, 601);
            this.sidePanelRight.TabIndex = 3;
            this.sidePanelRight.Text = "sidePanel4";
            // 
            // panelControl
            // 
            this.panelControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelControl.Location = new System.Drawing.Point(84, 32);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(1090, 601);
            this.panelControl.TabIndex = 4;
            // 
            // xfrmPanelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1258, 665);
            this.Controls.Add(this.panelControl);
            this.Controls.Add(this.sidePanelRight);
            this.Controls.Add(this.sidePanelLeft);
            this.Controls.Add(this.sidePanelBottom);
            this.Controls.Add(this.sidePanelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.IconOptions.ShowIcon = false;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "xfrmPanelForm";
            this.Padding = new System.Windows.Forms.Padding(9);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            ((System.ComponentModel.ISupportInitialize)(this.panelControl)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        protected DevExpress.XtraEditors.SidePanel sidePanelTop;
        protected DevExpress.XtraEditors.SidePanel sidePanelBottom;
        protected DevExpress.XtraEditors.SidePanel sidePanelLeft;
        protected DevExpress.XtraEditors.SidePanel sidePanelRight;
        protected DevExpress.XtraEditors.PanelControl panelControl;
    }
}
