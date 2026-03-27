using DevExpress.XtraReports.UI;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;

namespace Enterprise.Reports.Accounting
{
    public partial class xrptBalanceSheet : DevExpress.XtraReports.UI.XtraReport
    {
        public xrptBalanceSheet()
        {
            InitializeComponent();
        }

        private void EndingBalance_1_BeforePrint(object sender, CancelEventArgs e)
        {
            XRLabel label = sender as XRLabel;
            DataRowView row = this.GetCurrentRow() as DataRowView; // ..calculatedFieldEndingBalance.GetValue;
            if (Convert.ToString(row["AccountFamilyName"]) == "ASSET")
            {
                if (!Convert.IsDBNull(row["DebitBalance"]))
                {
                    label.Text = Convert.ToDecimal(row["DebitBalance"]).ToString("N2", CultureInfo.InvariantCulture);
                    label.Value = Convert.ToDecimal(row["DebitBalance"]);

                }
            }
            else if (Convert.ToString(row["AccountFamilyName"]) == "LIABILITY")
            {
                if (!Convert.IsDBNull(row["CreditBalance"]))
                {
                    label.Text = Convert.ToDecimal(row["CreditBalance"]).ToString("N2", CultureInfo.InvariantCulture);
                    label.Value = Convert.ToDecimal(row["CreditBalance"]);
                }
            }
        }
   
    
    }
}
