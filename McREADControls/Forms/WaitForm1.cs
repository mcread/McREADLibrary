using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraWaitForm;

namespace Enterprise.Controls.Forms
{
    public partial class WaitForm1 : WaitForm
    {
        public WaitForm1()
        {
            InitializeComponent();
            this.progressPanel1.AutoHeight = true;
        }


        #region Overrides
        public override void ProcessCommand(Enum cmd, object arg = null)
        {
            base.ProcessCommand(cmd, arg);
            WaitFormCommand command = (WaitFormCommand)cmd;

            if (command == WaitFormCommand.SetCaption)
            {
                string caption = (string)arg;
                SetCaption(caption);
            }
            else if (command == WaitFormCommand.SetDescription)
            {
                string description = (string)arg;
                SetDescription(description);
            }
            else if (command == WaitFormCommand.SetTypeToLine)
                SetProgressTypeToLine();
            else if (command == WaitFormCommand.SetTypeToLine)
                SetProgressTypeToRing();
        }
        public override void SetCaption(string caption)
        {
            base.SetCaption(caption);
            this.progressPanel1.Caption = caption;
        }
        public override void SetDescription(string description)
        {
            base.SetDescription(description);
            this.progressPanel1.Description = description;
        }

        public void SetProgressTypeToLine()
        {
            this.progressPanel1.WaitAnimationType = DevExpress.Utils.Animation.WaitingAnimatorType.Line;
        }
        public void SetProgressTypeToRing()
        {
            this.progressPanel1.WaitAnimationType = DevExpress.Utils.Animation.WaitingAnimatorType.Ring;
        }
        #endregion

        public enum WaitFormCommand
        {
            SetCaption,
            SetDescription,
            SetTypeToLine,
            SetTypeToRing
        }
    }
}