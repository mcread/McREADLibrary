using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using McREAD.Types.Generated.XPO.Enterprise;

namespace McREAD.Controls.InheritedControls
{
    public partial class BarButtonItem : DevExpress.XtraBars.BarButtonItem
    {
        public BarButtonItem()
        {
            InitializeComponent();

        }

        private void SetPermission()
        {
            //switch (GrantedPermission)
            //{
            //    case CanExecute:
            //        this.Enabled = true;
            //        break;

            //    default:
            //}
        }

        //public BarButtonItem(IContainer container)
        //{
        //    container.Add(this);

        //    InitializeComponent();
        //}

        public AccessRole?[] AccessRoles
        {
            get;
            set;
        }

        public Permission GrantedPersmission
        {
            get;
            set;
        }

    }
}
