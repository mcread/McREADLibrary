using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DevExpress.Xpo;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors;
using DevExpress.DataAccess.DataFederation;

namespace Enterprise.Controls
{
    public partial class xctlCashReceiptDocument : DerivedClasses.McControl
    {

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnDocCodeChangedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnDocCodeChangedEventHandler OnDocCodeChangedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnDocCodeChangedEvent()
        {
            // Raise the event by using the () operator.
            if (OnDocCodeChangedEvent != null)
                OnDocCodeChangedEvent(this, new EventArgs());
        }

        public string DocCode
        {
            get;
            set;
        }
        public xctlCashReceiptDocument()
        {
            InitializeComponent();
        }

        private void radioGroupCashDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RadioGroup source = sender as RadioGroup;
            if (source.EditValue != null)
                this.DocCode = Convert.ToString(source.EditValue);
        }

        private void xctlCashReceiptDocument_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewCashReceiptDocumerntType) + " FROM DocumentType WHERE IsCashReceiptDocument=1 AND IsActive=1";
                var viewData = new Session().ExecuteQuery(strSQL);
                this.xpDataViewCashReceiptDocumerntType.LoadData(viewData);

                // this.layoutControlGroupCheckInfo.Expanded = false;
                foreach (DataViewRecord dr in this.xpDataViewCashReceiptDocumerntType)
                {
                    RadioGroupItem item = new RadioGroupItem();
                    item.Description = dr["DocCode"].ToString();
                    item.Value = dr["DocCode"].ToString();
                    item.Tag = dr["DocumentTitle"];
                    
                    // if (item.Value =="cash")
                    //if (item.Value.ToString() == DocumentTypeCodes.CashSalesInvoiceDocumentCode)
                    //    item.Enabled = false;

                    this.radioGroupCashDocType.Properties.Items.Add(item);
                }

            }
        }

        private void radioGroupCashDocType_EditValueChanged(object sender, EventArgs e)
        {
            RadioGroup sndr = (RadioGroup)sender;
            if (sndr.EditValue != null)
            {
                this.DocCode = sndr.EditValue.ToString().Trim();
                RaiseOnDocCodeChangedEvent();

            }

        }

        private void radioGroupCashDocType_MouseHover(object sender, EventArgs e)
        {
            
        }

        public void ChangeNonBIRDocStatus(bool isEnabled)
        {
            foreach (RadioGroupItem item in this.radioGroupCashDocType.Properties.Items)
            {
                if (item.Description == "AR" ) //|| item.Description == "CR")
                    item.Enabled = !isEnabled;
                else
                    item.Enabled = isEnabled;
            }
        }

        private void radioGroupCashDocType_Properties_MouseHover(object sender, EventArgs e)
        {

        }
    }
}
