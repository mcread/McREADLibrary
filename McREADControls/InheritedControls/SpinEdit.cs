using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace Enterprise.Controls.InheritedControls
{
    public partial class SpinEdit : Component
    {
        public SpinEdit()
        {
            InitializeComponent();
        }

        public SpinEdit(IContainer container)
        {
            container.Add(this);

            InitializeComponent();
        }
    }
}
