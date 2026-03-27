using DevExpress.XtraReports.UI;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;

namespace Enterprise.Reports.Accounting
{
    public partial class xrptIncomeStatement : DevExpress.XtraReports.UI.XtraReport
    {
        public xrptIncomeStatement()
        {
            InitializeComponent();
        }

        public decimal NetIncome
        {
            get;
            set;
        }
        public Personnel approvedBy1
        { get; set; }
        public Personnel approvedBy2
        { get; set; }
        public Personnel preparedBy
        { get; set; }
        public Personnel checkedBy
        { get; set; }

        private void EndingBalance_1_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel label = sender as XRLabel;
            DataRowView row = this.GetCurrentRow() as DataRowView; // ..calculatedFieldEndingBalance.GetValue;
            if (Convert.ToString(row["AccountFamilyName"]) == "EXPENSE")
            {
                if (!Convert.IsDBNull(row["DebitBalance"]))
                {
                    label.Text = Convert.ToDecimal(row["DebitBalance"]).ToString("N2", CultureInfo.InvariantCulture);
                    label.Value = Convert.ToDecimal(row["DebitBalance"]);
                }
            }
            else if (Convert.ToString(row["AccountFamilyName"]) == "INCOME")
            {
                if (!Convert.IsDBNull(row["CreditBalance"]))
                {
                    label.Text = Convert.ToDecimal(row["CreditBalance"]).ToString("N2", CultureInfo.InvariantCulture);
                    label.Value = Convert.ToDecimal(row["CreditBalance"]);
                }
            }
        }


        private void xrPictureBoxPreparedBy_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void xrPictureBoxApprovedBy1_BeforePrint(object sender, CancelEventArgs e)
        {
            if (approvedBy1 != null)
            {
                (sender as XRPictureBox).Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(approvedBy1.Signature);
                (sender as XRPictureBox).Visible = true;
            }
        }

        private void xrPictureBoxApprovedBy2_BeforePrint(object sender, CancelEventArgs e)
        {
            if (approvedBy2 != null)
            {
                (sender as XRPictureBox).Image = McREAD.Utilities.MoreFunctions.ByteArrayToImage(approvedBy2.Signature);
                (sender as XRPictureBox).Visible = true;
            }
        }

        private void xrPictureBoxCheckedBy_BeforePrint(object sender, CancelEventArgs e)
        {

        }

        private void xrLabelNetIncome_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel label = sender as XRLabel;
            label.Text = NetIncome.ToString("N2");
        }
    }
}
