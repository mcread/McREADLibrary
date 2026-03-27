using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;


namespace Enterprise.Controls
{
    public partial class xdlgPayment : McREAD.Utilities.rfrmGridBaseForm
    {
        public xdlgPayment()
        {
            InitializeComponent();
        }

        public Job JobItem;

        private void xdlgJobItem_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.Job' table. You can move, or remove it, as needed.
          //  this.jobTableAdapter.Fill(this.enterpriseDataset.Job);
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
  
        }

        private void xdlgJobItem_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            //if (this.lookUpEditJobIem.Text != "")
            //{

            //    Job job = new Job();
            //    job.JobDescription = this.lookUpEditJobIem.Text;
            //    job.Save();
            //    this.JobItem = job;
            //    this.DialogResult = System.Windows.Forms.DialogResult.OK;
                 
            //}
            //this.Close();
      }

        private void lookUpEditJobIem_GetNotInListValue(object sender, DevExpress.XtraEditors.Controls.GetNotInListValueEventArgs e)
        {
            
        }

        private void barButtonItemOK_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.Close();
        }
    }
}
