using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Enterprise.Controls.GSMSMS
{
    public partial class frmModemInfo : Form
    {
        public frmMain frmMain;

        public frmModemInfo()
        {
            InitializeComponent();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            frmMain.Enabled = true;
            Close();
        }
    }
}