using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraGrid.Design;
using DevExpress.XtraGrid;

namespace Enterprise.Controls.Helpers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MyDesignerForm));
            ((System.ComponentModel.ISupportInitialize)(this.btnsPanel)).BeginInit();
            this.btnsPanel.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlMainForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pnlFrame)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlLeft
            // 
            this.pnlLeft.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnlLeft.MinimumSize = new System.Drawing.Size(224, 0);
            this.pnlLeft.Padding = new System.Windows.Forms.Padding(10, 22, 10, 31);
            this.pnlLeft.Size = new System.Drawing.Size(268, 758);
            // 
            // btnsPanel
            // 
            this.btnsPanel.Location = new System.Drawing.Point(268, 21);
            this.btnsPanel.Size = new System.Drawing.Size(1065, 29);
            // 
            // productLabel
            // 
            this.productLabel.Appearance.Image = ((System.Drawing.Image)(resources.GetObject("productLabel.Appearance.Image")));
            this.productLabel.Appearance.Options.UseImage = true;
            this.productLabel.ImageAlignToText = DevExpress.XtraEditors.ImageAlignToText.LeftCenter;
            this.productLabel.IndentBetweenImageAndText = 10;
            this.productLabel.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.productLabel.Padding = new System.Windows.Forms.Padding(0, 7, 0, 0);
            this.productLabel.Size = new System.Drawing.Size(190, 26);
            // 
            // pnlBottom
            // 
            this.pnlBottom.Location = new System.Drawing.Point(0, 758);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(27, 20, 33, 18);
            this.pnlBottom.Size = new System.Drawing.Size(1366, 68);
            // 
            // closeButton
            // 
            this.closeButton.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.closeButton.Size = new System.Drawing.Size(105, 36);
            // 
            // pnlMainForm
            // 
            this.pnlMainForm.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnlMainForm.Size = new System.Drawing.Size(1366, 826);
            // 
            // pnlFrame
            // 
            this.pnlFrame.Location = new System.Drawing.Point(268, 0);
            this.pnlFrame.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.pnlFrame.Padding = new System.Windows.Forms.Padding(33, 37, 33, 37);
            this.pnlFrame.Size = new System.Drawing.Size(1098, 715);
            // 
            // MyDesignerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.ClientSize = new System.Drawing.Size(1366, 826);
            this.IconOptions.ShowIcon = false;
            this.LookAndFeel.SkinName = "Visual Studio 2013 Dark";
            this.LookAndFeel.TouchScaleFactor = 1F;
            this.LookAndFeel.TouchUIMode = DevExpress.Utils.DefaultBoolean.False;
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.MinimumSize = new System.Drawing.Size(1006, 591);
            this.Name = "MyDesignerForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Controls.SetChildIndex(this.pnlMainForm, 0);
            ((System.ComponentModel.ISupportInitialize)(this.btnsPanel)).EndInit();
            this.btnsPanel.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlMainForm.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pnlFrame)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
  
    
    }
}
