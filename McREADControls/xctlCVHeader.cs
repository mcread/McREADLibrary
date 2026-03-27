using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlCVHeader : DevExpress.XtraEditors.XtraUserControl
    {
        public xctlCVHeader()
        {
            InitializeComponent();
            this.layoutControl1.SetLayoutControlDefaultOptions();
        }

        public Bank Bank
        {
            get;
            set;
        }

        public int BankId
        {
            get;
            set;
        }

        public string CheckNo
        {
            get;
            set;
        }

        public DateTime CheckDate
        {
            get;
            set;
        }

        public decimal CheckAmount
        {
            get;
            set;
        }

        public string Payee
        {
            get;
            set;
        }
        public int TransactionId
        {
            get;
            set;
        }

        public string DocCode
        {
            get;
            set;
        }

        public int ContactId
        {
            get;
            set;
        }
        public int CustomerId
        {
            get;
            set;
        }
        public int PersonnelId
        {
            get;
            set;
        }
        public int ProviderId
        {
            get;
            set;
        }
        public string VoucherHeaderName
        {
            get;
            set;
        }

        public int VoucherId
        {
            get;
            set;
        }

        public int DocumentId
        {
            get;
            set;
        }

        public string DocNo
        {
            get;
            set;
        }

        private void xctlCVHeader_Load(object sender, EventArgs e)
        {
            this.bankTableAdapter.FillByCheckingOnly(this.enterpriseDataset.Bank);
            this.DocCode = Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode;
            this.documentInfoViewTableAdapter.FillByDocCode(this.enterpriseDataset.DocumentInfoView, this.DocCode);
            DocumentType docTyp = new DocumentType();
            this.lookUpEdit1.Properties.NullText = docTyp.GetNextDocNo(this.DocCode);
        }


        private void lookUpEditBank_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lok = sender as LookUpEdit;
            if (lok.EditValue != null)
            {
                this.BankId = Convert.ToInt32(lok.EditValue);
                this.Bank = new Bank();
                this.Bank = this.Bank.Session.GetObjectByKey(this.Bank.ClassInfo, this.BankId) as Bank;
                this.CheckNo = this.Bank.LastCheckNumber;
            }
        }

        private void textEditPayee_EditValueChanged(object sender, EventArgs e)
        {
            this.Payee = textEditPayee.EditValue.ToString();
        }

        private void dateEditCheckDate_EditValueChanged(object sender, EventArgs e)
        {
            this.CheckDate = this.dateEditCheckDate.DateTime; 
        }

        private void textEdit1_EditValueChanged(object sender, EventArgs e)
        {
            this.CheckNo = this.textEditCheckNo.EditValue.ToString();
        }

        private void textEdit2_EditValueChanged(object sender, EventArgs e)
        {
            this.CheckAmount = Convert.ToDecimal(calEditCheckAmount.EditValue); 
        }

        private void lookUpEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }


        
    }
}
