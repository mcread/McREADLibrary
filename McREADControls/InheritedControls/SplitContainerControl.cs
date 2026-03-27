using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.Design;

namespace Enterprise.Controls.InheritedControls
{
    [ToolboxItem(true)]
    [Designer(typeof(ControlDesigner))]
    public partial class SplitContainerControl : DevExpress.XtraEditors.SplitContainerControl
    {
        public SplitContainerControl()
        {
            InitializeComponent();
        }

        //public SplitContainerControl(IContainer container)
        //{
        //    container.Add(this);

        //    InitializeComponent();
        //}
    }
}
