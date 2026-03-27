namespace Enterprise.Controls
{
    partial class xctlAgentBroker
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
            Types.NameInfo nameInfo5 = new  Types.NameInfo();
            this.radioGroupIsAgentBroker = new DevExpress.XtraEditors.RadioGroup();
            this.layoutControlItemIsAgentBroker = new DevExpress.XtraLayout.LayoutControlItem();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).BeginInit();
            this.layoutControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsAgentBroker)).BeginInit();
            this.SuspendLayout();
            // 
            // xctlNameInfo1
            // 
            nameInfo5.CommandText = null;
            nameInfo5.ConnectionString = null;
            nameInfo5.FirstName = null;
            nameInfo5.LastName = null;
            nameInfo5.MiddleName = null;
            nameInfo5.NamePrefix = null;
            nameInfo5.NameSuffix = null;
            this.xctlNameInfo1.NameDetails = nameInfo5;
            // 
            // layoutControl1
            // 
            this.layoutControl.Controls.Add(this.radioGroupIsAgentBroker);
            this.layoutControl.Controls.SetChildIndex(this.xctlNameInfo1, 0);
            this.layoutControl.Controls.SetChildIndex(this.xctlContactInfo1, 0);
            this.layoutControl.Controls.SetChildIndex(this.radioGroupIsAgentBroker, 0);
            // 
            // radioGroupIsAgentBroker
            // 
            this.radioGroupIsAgentBroker.Location = new System.Drawing.Point(102, 312);
            this.radioGroupIsAgentBroker.Name = "radioGroupIsAgentBroker";
            this.radioGroupIsAgentBroker.Size = new System.Drawing.Size(148, 31);
            this.radioGroupIsAgentBroker.StyleController = this.layoutControl;
            this.radioGroupIsAgentBroker.TabIndex = 6;
            // 
            // layoutControlItemIsAgentBroker
            // 
            this.layoutControlItemIsAgentBroker.AppearanceItemCaption.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.layoutControlItemIsAgentBroker.AppearanceItemCaption.Options.UseFont = true;
            this.layoutControlItemIsAgentBroker.Control = this.radioGroupIsAgentBroker;
            this.layoutControlItemIsAgentBroker.CustomizationFormText = "Agent Broker";
            this.layoutControlItemIsAgentBroker.Location = new System.Drawing.Point(0, 300);
            this.layoutControlItemIsAgentBroker.Name = "layoutControlItemIsAgentBroker";
            this.layoutControlItemIsAgentBroker.Size = new System.Drawing.Size(242, 35);
            this.layoutControlItemIsAgentBroker.Text = "Agent Broker";
            this.layoutControlItemIsAgentBroker.TextSize = new System.Drawing.Size(85, 18);
            this.layoutControlItemIsAgentBroker.TextToControlDistance = 5;
            // 
            // xctlAgentBroker
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.Name = "xctlAgentBroker";
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl)).EndInit();
            this.layoutControl.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItemIsAgentBroker)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DevExpress.XtraEditors.RadioGroup radioGroupIsAgentBroker;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItemIsAgentBroker;
    }
}
