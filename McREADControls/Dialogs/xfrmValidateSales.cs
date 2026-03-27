using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using Enterprise.Types.GeneratedTypes.XPO;
using System.Windows.Forms;
using DevExpress.XtraBars;
using Enterprise.Controls;
using System.Web.UI.WebControls;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.Xpo;

namespace Enterprise.Controls.Dialogs
{
    public partial class xdlgAmountTendered : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public bool IsDoNotRestoreLayout
        {
            get;
            set;
        }
        public xdlgAmountTendered()
        {
            InitializeComponent();
            this.IsGetPermission = false;
            this.iOK.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iOK.Caption = " Validate Amount Tendered";
            this.iNew.Visibility = BarItemVisibility.Always;
            this.iNew.Caption = "Reset";
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.RestoreLayout();
          

        }
        public decimal TotalAmount
        { get; set; }

        public decimal AmountExpected
        {
            get;
            set;

        }
        private void xfrmCashCount_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout();
        }

        private void xfrmCashCount_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'enterpriseDataset.CashForm' table. You can move, or remove it, as needed.
           // this.cashFormTableAdapter.Fill(this.enterpriseDataset.CashForm);
            // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, ref this.layoutControl1);
            this.xctlCashCount2.RestoreLayout(this.Name);
            // this.cas.cashFormTableAdapter.Fill(this.enterpriseDataset.CashForm);

            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewCashForm) + " FROM CashForm  ORDER BY SortOrder ";

            this.xpDataViewCashForm.LoadData(new Session().ExecuteQuery(strSQL));

            foreach (DataViewRecord dr in this.xpDataViewCashForm)
            {
                RadioGroupItem item = new RadioGroupItem();
                item.Description = dr["Description"].ToString();
                item.Value = dr["CashType"].ToString();
                // if (item.Value =="cash")

                RadioGroupPaymentForm.Properties.Items.Add(item);
            }

            RadioGroupPaymentForm.EditValue = "cash";
            RadioGroupPaymentForm.SelectedIndex = 0;
            // RadioGroupPaymentForm.EditValue = "cash";

            if (layoutControlItemPaymentForm.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Never || RadioGroupPaymentForm.Properties.Items.Count == 1)
                RadioGroupPaymentForm.EditValue = "cash";

            //  this.xctlCashReceiptDetails1.Enabled = IsDetailsVisible;
            //  this.xctlVoucherHeader1.SetDefaultNameClass("Customer");

            // this.xctlCashReceiptDetails2.ChangeCaption();
            // this.RadioGroupPaymentForm.EditValue = "cash";

            this.xctlCashCount2.LoadRef();
            this.xctlCashCount2.ChangeTotalAmountCaption("Amount Tendered");
            this.xctlCashCount2.ResetValues();
            this.xctlCashCount2.SetTotalExpectedAmount(this.AmountExpected);
        }

        private void xfrmCashCount_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            AcceptPayment();
        }

        public string CashType
        {
            get;
            set;
        }
        private void RadioGroupPaymentForm_EditValueChanged(object sender, EventArgs e)
        {
            RadioGroup sn = sender as RadioGroup;
            CashType = sn.EditValue.ToString();
            if (sn.EditValue.ToString().TrimEnd() == "check")
            {
                this.splitContainerControlPaymentForm.PanelVisibility = SplitPanelVisibility.Panel1;

                this.xctlCheckInfo1.Enabled = true;
                this.xctlCheckInfo1.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                this.xctlCheckInfo1.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;


                this.xctlCheckInfo1.layoutControlItemBank.Text = "Bank";
                this.xctlCheckInfo1.layoutControlItemDate.Text = "Check Date";
                this.xctlCheckInfo1.layoutControlItemNumber.Text = "Check Number";
                this.xctlCheckInfo1.layoutControlItemAmount.Text = " Check Amount";
                //if (layoutControlItemTenderedAmount.Visible)
                //    this.xctlCheckInfo1.calEditCheckAmount.EditValue = AmountExpected;
                //else
                    this.xctlCheckInfo1.calEditCheckAmount.EditValue = AmountExpected;
                //  this.layoutControlGroupCheckInfo.Expanded = true;
            }
            else if (sn.EditValue.ToString().TrimEnd() == "bank")
            {
                this.splitContainerControlPaymentForm.PanelVisibility = SplitPanelVisibility.Panel1;

                this.xctlCheckInfo1.Enabled = true;
                this.xctlCheckInfo1.layoutControlItemBankCode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                this.xctlCheckInfo1.layoutControlItemBank.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                this.xctlCheckInfo1.layoutControlItemDate.Text = "Fund Transfer Date";
                this.xctlCheckInfo1.layoutControlItemBank.Text = "Receiving Bank";
                //                this.xctlCheckInfo1.lay.layoutControlItemBank.Text = "Destination Bank";          this.xctlCheckInfo1.layoutControlItemDate.Text = "Deposit Date";
                this.xctlCheckInfo1.layoutControlItemNumber.Text = "Reference Transaction Number";
                this.xctlCheckInfo1.layoutControlItemAmount.Text = " Deposit Amount";
                this.xctlCheckInfo1.calEditCheckAmount.EditValue = AmountExpected;
                //  this.layoutControlGroupCheckInfo.Expanded = true;
            }

            else
            {
                this.xctlCheckInfo1.Enabled = false;
                this.splitContainerControlPaymentForm.PanelVisibility = SplitPanelVisibility.Panel2;
            }
        }



        private void AcceptPayment()
        {
            TotalAmount = this.xctlCashCount2.TotalAmount;
            // CashRegister cashReg = new CashRegister();
            // cashReg = cashReg.Load(Enterprise.Controls.Globals.LoggedCashier.CashRegisterId);
            //  this.xctlCashCount1.Save(cashReg.TransactionLogId);
            if (TotalAmount < AmountExpected)
                MessageBox.Show("Tendered Amount Is Less Than Expected");
            else
                this.DialogResult = DialogResult.OK;

        }

        private void barCheckItemAllowCustomization_CheckedChanged(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            BarCheckItem chk = (BarCheckItem)sender;
            this.xctlCashCount2.AllowCustomization(chk.Checked);
        }

        private void xfrmCashCount_OnNewEntryActivatedEvent(object sender, EventArgs e)
        {
            this.xctlCashCount2.ResetValues();
        }

        private void xctlCashCount1_OnAmountUpdatedEvent(object sender, CashAmountUpdatedEventArgs e)
        {
            this.calcEditChange.EditValue = Convert.ToDecimal(e.AmountTendered - Convert.ToDecimal(this.calcEditTotalSales.EditValue)); 
        }

        private void xdlgAmountTendered_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {

        }

        public void SaveLayout()
        {
            McREAD.Utilities.RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\"  + this.Name, this);
           // McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
          //  McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.mcLayoutControl1);
          //  McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, this.mcLayoutControl2);
            this.xctlCashCount2.SaveLayout(this.Name);
            this.xctlCheckInfo1.SaveLayout(this.Name);
          // this.mcLayoutControl1.SaveLayoutToXML( this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
          //  this.layoutControl1.SaveAppearanceLayoutToXML( this.Name, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveLayoutToXML(this, mcLayoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this.Name, mcLayoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
          McREAD.Utilities.CFunctions.SaveLayoutToXML(this, mcLayoutControl2, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this.Name, mcLayoutControl2, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }
        public void RestoreLayout(bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.Name, this);
           // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            this.xctlCashCount2.RestoreLayout(this.Name);

            this.xctlCheckInfo1.RestoreLayout(this.Name);

            var layoutCtrl1 = this.mcLayoutControl1 as DevExpress.XtraLayout.LayoutControl;
            var layoutCtrl2 = this.mcLayoutControl2 as DevExpress.XtraLayout.LayoutControl;
            if (!IsDoNotRestoreLayout)
            {
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, ref layoutCtrl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, ref layoutCtrl2, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

            }
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(this.Name, ctl: layoutCtrl1, IsResetDefaults: false, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(this.Name, ctl: layoutCtrl2, IsResetDefaults: false, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }

        private void xdlgAmountTendered_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AcceptPayment();
            }
            if (e.KeyCode == Keys.Escape)
            {
                iClose.PerformClick();
            }
        }
    }
}
