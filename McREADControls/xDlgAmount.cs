using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using Enterprise.Types.GeneratedTypes.XPO;
namespace Enterprise.Controls
{
    public partial class xDlgAmount : Form
    {
        public decimal TotalDebitAmount
        {
            get;
            set;
        }

        public decimal TotalCreditAmount
        {
            get;
            set;
        }
        public decimal Amount
        {
            get;
            set;

        }

        public decimal Formula
        {
            get;
            set;
        }

        public bool IsCredit
        {
            get; set;
        }

        public string Description
        {
            get;
            set;
        }
        public string Particulars
        {
            get;
            set;
        }

        public bool IsPartnerAccountSelected
        {
            get;
            set;
        }

        public xDlgAmount()
        {
            InitializeComponent();
            this.Amount = 0;
            this.IsCredit = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.radioGroupAmountSide.EditValue = this.IsCredit;
        }

        private void calcEdit1_EditValueChanged(object sender, EventArgs e)
        {
            this.Amount = (decimal)this.calcEditAmount.EditValue;
        }

  


        public void ChangeLabel(string str = "Weight")
        {
            this.layoutControlItemAmount.Text = str;
        }

        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void simpleButtonOK_Click(object sender, EventArgs e)
        {
            if (this.calcEditAmount.EditValue != null)
            {
                this.Amount = Math.Round((decimal)this.calcEditAmount.EditValue,2);
                if (this.layoutControlItemOrderMode.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                    this.IsCredit = (bool)this.radioGroupAmountSide.EditValue;
                if (this.layoutControlItemParticulars.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Always)
                    if (this.textEditRemarks.EditValue != null)
                        this.Particulars = "(PhP" + this.Amount.ToString() + ") " + (string)this.textEditRemarks.EditValue;
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
            else
                this.DialogResult = System.Windows.Forms.DialogResult.None;

        }

        private void radioGroupOrderType_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.IsCredit = (bool)this.radioGroupAmountSide.EditValue;
            if (this.IsCredit)
            {
                this.Text = "[Credit Amount] : " + this.Description;
                this.calcEditAmount.EditValue = this.TotalDebitAmount - this.TotalCreditAmount;
            }
            else
                this.Text = "[Debit Amount] : " + this.Description;

        }

        private void radioGroupAmountSide_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void textEditRemarks_EditValueChanged(object sender, EventArgs e)
        {
            TextEdit txt = (TextEdit)sender;
            this.Particulars ="("+this.Amount.ToString() + ") " + (string)txt.EditValue;
        }

        public void HideParticulars()
        {
            this.layoutControlItemParticulars.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        }

        public void HideDebitCreditSide()
        {
            this.layoutControlItemOrderMode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        }

        public void ChangeText(string text)
        {
            this.Text = text;
        }

        public void SetAmount(decimal amount)
        {
            this.calcEditAmount.EditValue = amount;
        }

        public void SetPartnerAccount(int? partnerAccountId, string partnerAccountName)
        {
            this.checkEditPartnerAccountPrompt.Visible = true;
            this.layoutControlItemPartneriAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.checkEditPartnerAccountPrompt.Checked = true;
            if (string.IsNullOrEmpty(partnerAccountName))
                this.checkEditPartnerAccountPrompt.Text = ChartOfAccount.GetByAccountId(Convert.ToInt32(partnerAccountId)).AccountName;
            else
                this.checkEditPartnerAccountPrompt.Text = partnerAccountName;
        }

        public void ClearPartnerAccount()
        {
            this.layoutControlItemPartneriAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            this.checkEditPartnerAccountPrompt.Visible = false;
            this.checkEditPartnerAccountPrompt.Checked = false;            
        }

        private void checkEditPartnerAccountPrompt_CheckedChanged(object sender, EventArgs e)
        {
            this.IsPartnerAccountSelected = this.checkEditPartnerAccountPrompt.Checked;
        }
    }
}
