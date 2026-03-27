namespace Enterprise.Controls.Forms.Helpers
{
    partial class PivotGridAppearanceForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PivotGridAppearanceForm));
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).BeginInit();
            this.panelControl0.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // ribbonControl0
            // 
            this.ribbonControl0.ExpandCollapseItem.Id = 0;
            this.ribbonControl0.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.ribbonControl0.OptionsMenuMinWidth = 283;
            // 
            // 
            // 
            this.ribbonControl0.SearchEditItem.Alignment = DevExpress.XtraBars.BarItemLinkAlignment.Left;
            this.ribbonControl0.SearchEditItem.EditWidth = 150;
            this.ribbonControl0.SearchEditItem.Id = -5000;
            this.ribbonControl0.SearchEditItem.ImageOptions.AllowGlyphSkinning = DevExpress.Utils.DefaultBoolean.True;
            this.ribbonControl0.Size = new System.Drawing.Size(511, 150);
            // 
            // panelControl0
            // 
            this.panelControl0.Controls.Add(this.propertyGrid1);
            this.panelControl0.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.panelControl0.Size = new System.Drawing.Size(511, 196);
            // 
            // ribbonStatusBar0
            // 
            this.ribbonStatusBar0.Location = new System.Drawing.Point(0, 346);
            this.ribbonStatusBar0.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.ribbonStatusBar0.Size = new System.Drawing.Size(511, 27);
            // 
            // barAndDockingController0
            // 
            this.barAndDockingController0.PropertiesBar.AllowLinkLighting = false;
            // 
            // defaultBarAndDockingController0
            // 
            this.defaultBarAndDockingController0.Controller.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            this.defaultBarAndDockingController0.Controller.LookAndFeel.UseDefaultLookAndFeel = false;
            this.defaultBarAndDockingController0.Controller.LookAndFeel.UseWindowsXPTheme = true;
            // 
            // bsiUtil
            // 
            this.bsiUtil.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.Image")));
            this.bsiUtil.ImageOptions.LargeImage = ((System.Drawing.Image)(resources.GetObject("bsiUtil.ImageOptions.LargeImage")));
            // 
            // progressBarControl0
            // 
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.propertyGrid1.Location = new System.Drawing.Point(2, 2);
            this.propertyGrid1.Name = "propertyGrid1";
            this.propertyGrid1.Size = new System.Drawing.Size(507, 192);
            this.propertyGrid1.TabIndex = 0;
            // 
            // PivotGridAppearanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(511, 395);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "PivotGridAppearanceForm";
            this.Text = "GridViewApperancesForm";
            this.TopMost = true;
            this.OnRestoreLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnRestoreLayoutActivatedEventHandler(this.PivotGridAppearanceForm_OnRestoreLayoutActivatedEvent);
            this.OnSaveLayoutActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveLayoutActivatedEventHandler(this.PivotGridAppearanceForm_OnSaveLayoutActivatedEvent);
            this.OnSaveActivatedEvent += new McREAD.Utilities.xfrmBaseForm.OnSaveActivatedEventHandler(this.GridViewApperancesForm_OnSaveActivatedEvent);
            this.Load += new System.EventHandler(this.PivotGridAppearanceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ribbonControl0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl0)).EndInit();
            this.panelControl0.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.barAndDockingController0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.defaultBarAndDockingController0.Controller)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.printingSystem0)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.progressBarControl0.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PropertyGrid propertyGrid1;
    }
}