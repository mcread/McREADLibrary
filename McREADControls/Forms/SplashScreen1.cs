using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraSplashScreen;

namespace Enterprise.Controls.Forms
{
    public partial class SplashScreen1 : SplashScreen {
        public SplashScreen1() {
            InitializeComponent();
        }

        #region Overrides

        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
            SplashScreenCommand command = (SplashScreenCommand)cmd;
            if (command == SplashScreenCommand.SetProgress)
            {
                int pos = (int)arg;
                progressBarControl1.Position = pos;
            }
            if (command == SplashScreenCommand.SetMaximumProgressCount)
            {
                int maxCount = (int)arg;
                progressBarControl1.Properties.Maximum = maxCount;
            }
            else if (command == SplashScreenCommand.SetCaption)
            {
                string caption = (string)arg;
                labelCaption.Text = caption;
            }
            else if (command == SplashScreenCommand.SetDescription)
            {
                string description = (string)arg;
                labelDescription.Text = description;
            }
        }

        #endregion

        public enum SplashScreenCommand {
            SetProgress,
            SetMaximumProgressCount,
            SetCaption,
            SetDescription
        }
    }
}