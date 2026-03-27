namespace Enterprise.Controls
{
    partial class SimpleButton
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
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripMenuItemStock = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemAssignHotKey = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemAssignButtonColor = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItemAssignImage = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemStock,
            this.toolStripMenuItemAssignHotKey,
            this.toolStripMenuItemAssignButtonColor,
            this.toolStripMenuItemAssignImage});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 92);
            // 
            // toolStripMenuItemStock
            // 
            this.toolStripMenuItemStock.Name = "toolStripMenuItemStock";
            this.toolStripMenuItemStock.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItemStock.Text = "Assign Stock";
            // 
            // toolStripMenuItemAssignHotKey
            // 
            this.toolStripMenuItemAssignHotKey.Name = "toolStripMenuItemAssignHotKey";
            this.toolStripMenuItemAssignHotKey.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItemAssignHotKey.Text = "Assign Hot Key";
            // 
            // toolStripMenuItemAssignButtonColor
            // 
            this.toolStripMenuItemAssignButtonColor.Name = "toolStripMenuItemAssignButtonColor";
            this.toolStripMenuItemAssignButtonColor.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItemAssignButtonColor.Text = "Assign Button Color";
            // 
            // toolStripMenuItemAssignImage
            // 
            this.toolStripMenuItemAssignImage.Name = "toolStripMenuItemAssignImage";
            this.toolStripMenuItemAssignImage.Size = new System.Drawing.Size(180, 22);
            this.toolStripMenuItemAssignImage.Text = "Assign Image";
            // 
            // SimpleButton
            // 
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemStock;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemAssignHotKey;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemAssignButtonColor;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItemAssignImage;
    }
}
