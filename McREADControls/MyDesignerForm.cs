using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid.Design;
using DevExpress.XtraGrid;


namespace Enterprise.Controls
{
    public class MyDesignerForm : frmDesigner
    {

        public MyDesignerForm()
        {
            ShowInTaskbar = false;
        }

        public override void Initialize()
        {
            base.Initialize();
            Text = "<<<<<<<<<<<<<<< CUSTOM FORM >>>>>>>>>>>>>>>";
            NavBar.Visible = false;
        }

        private void InitializeComponent()
        {
            this.pnlMainForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlFrame)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.Size = new System.Drawing.Size(230, 625);
            // 
            // pnlBottom
            // 
            this.pnlBottom.Location = new System.Drawing.Point(0, 625);
            // 
            // pnlMainForm
            // 
            this.pnlMainForm.Size = new System.Drawing.Size(990, 680);
            // 
            // pnlFrame
            // 
            this.pnlFrame.Size = new System.Drawing.Size(760, 588);
            this.pnlFrame.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlFrame_Paint);
            // 
            // MyDesignerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(990, 680);
            this.LookAndFeel.SkinName = "Visual Studio 2013 Dark";
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.MinimumSize = new System.Drawing.Size(1006, 591);
            this.Name = "MyDesignerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Controls.SetChildIndex(this.pnlMainForm, 0);
            this.pnlMainForm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlFrame)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void pnlFrame_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
