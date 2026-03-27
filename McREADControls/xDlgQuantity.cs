using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Enterprise.Controls
{
    public partial class xDlgQuantity : Form
    {
        public decimal Quantity
        {
            get;
            set;

        }
   

        public xDlgQuantity()
        {
            InitializeComponent();
            this.Quantity = 0;
            //this.IsTakeOUT = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           // this.radioGroupOrderType.EditValue = false;
        }

        private void calcEdit1_EditValueChanged(object sender, EventArgs e)
        {
            this.Quantity = (int)this.calcEditQty.EditValue;
        }



        public void ChangeLabel(string str = "Weight")
        {
            this.calcEditQty.Text = str;
        }

        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void simpleButtonOK_Click(object sender, EventArgs e)
        {
            if (this.calcEditQty.EditValue != null)
            {
                this.Quantity = (decimal)this.calcEditQty.EditValue;
               // this.IsTakeOUT = (bool)this.radioGroupOrderType.EditValue;
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else
                this.DialogResult = System.Windows.Forms.DialogResult.None;

        }

    }
}
