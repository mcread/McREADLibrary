using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.XtraGrid.Views.Grid;
using McREAD.Utilities;
using Enterprise.Controls;
using Enterprise.Controls.Helpers;
using Enterprise.Controls.Tools;

namespace Enterprise.Controls.Forms
{
    public partial class xfrmVoucherEntry2 : Enterprise.Controls.Forms.xfrmBaseForm
    {
        public xfrmVoucherEntry2()
        {
            InitializeComponent();
            //this.tscrnAccountDialog1.InstanceName = "xfrmVoucher21";
            this.tscrnAccountDialog1.InstanceName = "xfrmVoucher22";


        }
  public xfrmVoucherEntry2(string docCode)
        {
            InitializeComponent();
            //this.tscrnAccountDialog1.InstanceName = "xfrmVoucher21";
            this.tscrnAccountDialog1.InstanceName = "xfrmVoucher22";
            this.xctlVoucherHeader21.DocCode = docCode;

        }
        public string formName
        {
            get;
            set;
        }

        public string DefaultNameClass
        {
            get
            {
                return Convert.ToString( this.xctlVoucherHeader21.GetDefaultNameClass());                
            }
            set
            {
                this.xctlVoucherHeader21.SetDefaultNameClass(value);
            }
        }

        VoucherHeader voucherHeader;
        public bool IsDetailsVisible
        {
            get;
            set;
        }


        private void simpleButtonClose_Click(object sender, EventArgs e)
        {
            this.xctlVoucherHeader21.SaveLayout(this.Name.ToString());
            // this.SaveLayout(this.formName);

            this.Dispose();
            this.Close();
        }
      

      


        //private void RadioGroupPaymentForm_EditValueChanged(object sender, EventArgs e)
        //{
        //    RadioGroup sn = sender as RadioGroup;
        //    if (sn.EditValue.ToString().TrimEnd() == "check")
        //    {
        //        this.xctlCheckInfo1.Enabled = true;
        //        this.xctlCheckInfo1.layoutControlItemBank.Text = "Bank";
        //        this.xctlCheckInfo1.layoutControlItemDate.Text = "Check Date";
        //        this.xctlCheckInfo1.layoutControlItemNumber.Text = "Check Number";
        //        this.xctlCheckInfo1.layoutControlItemAmount.Text = " Check Amount";
        //        if (layoutControlItemTenderedAmount.Visible)
        //            this.xctlCheckInfo1.calEditCheckAmount.EditValue = this.textEditAmountTenderd.EditValue;
        //        else
        //            this.xctlCheckInfo1.calEditCheckAmount.EditValue = this.xctlAccountDetails1.colCredit.SummaryItem.SummaryValue.ToString();
        //        //  this.layoutControlGroupCheckInfo.Expanded = true;
        //    }
        //    else if (sn.EditValue.ToString().TrimEnd() == "bank")
        //    {
        //        this.xctlCheckInfo1.Enabled = true;
        //        this.xctlCheckInfo1.layoutControlItemBank.Text = "Receiving Bank";
        //        //                this.xctlCheckInfo1.lay.layoutControlItemBank.Text = "Destination Bank";          this.xctlCheckInfo1.layoutControlItemDate.Text = "Deposit Date";
        //        this.xctlCheckInfo1.layoutControlItemNumber.Text = "Reference Transaction Number";
        //        this.xctlCheckInfo1.layoutControlItemAmount.Text = " Deposit Amount";
        //        this.xctlCheckInfo1.calEditCheckAmount.EditValue = this.textEditAmountTenderd.EditValue;
        //        //  this.layoutControlGroupCheckInfo.Expanded = true;
        //    }

        //    else
        //    {
        //        this.xctlCheckInfo1.Enabled = false;
        //        // this.layoutControlGroupCheckInfo.Expanded = false;

        //    }
        //}

        protected internal void

            xctlVoucherHeader21_OnCustomerSelectedEvent(object sender, EventArgs e)
        {
            // this.xctlAccountDetails1.ClearPaymentItems();
            // this.xctlCashReceiptDetails2.ClearPaymentItems();
            Enterprise.Controls.xfrmVoucher.CustomerSelectedEventHandler(ref this.xctlVoucherHeader21, ref xctlAccountDetails1);



            this.xctlAccountDetails1.Enabled = true;
        }

        private void iClose_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            this.xctlVoucherHeader21.SaveLayout(this.Name.ToString());
            this.SaveLayout(this.Name.ToString());
            this.Close();
        }
        private bool IsValidate = Enterprise.Controls.Globals.CanApproveCR();

        //public void SetDefaultPaymentForm(string payForm)
        //{
        //    this.RadioGroupPaymentForm.EditValue = payForm;
        //}

        private void xfrmExpensesEntry_OnSaveActivatedEvent(object sender, EventArgs e)
        {
            if (this.xctlVoucherHeader21.IsValid())
                if (MessageBox.Show("About to validate entry", "Validate Expenses Entry", MessageBoxButtons.OKCancel) == System.Windows.Forms.DialogResult.OK)
                {
                    Session session = new Session();
                    using (Session UoW = new Session())
                    {
                        UoW.BeginTrackingChanges();
                        try
                        {
                            //  this.xctlAccountDetails1.AddPaymentItem((int)Enterprise.Controls.Globals.CompanyAccountSetup.CashOnHandId,(decimal)this.xctlAccountDetails1.colDebit.SummaryItem.SummaryValue, remarks: this.xctlVoucherHeader21.Particulars);

                            this.xctlVoucherHeader21.Tag = Enterprise.Controls.Globals.LoggedPersonnel;
                            this.xctlVoucherHeader21.GetActiveBranchCompanyAccountingSetup();
                            if (this.xctlVoucherHeader21.Particulars == null)
                                this.xctlVoucherHeader21.Particulars = "Expenses Entry";

                            voucherHeader = this.xctlVoucherHeader21.Save(this.xctlVoucherHeader21.DocCode + " Entry", IsValidate);
                            voucherHeader.Particulars = voucherHeader.VoucherNumber + ", " + voucherHeader.Particulars;
                            //CashReceipt cashReceipt = this.xctlVoucherHeader21.GetCashReceipHeader(voucherHeader);
                            //cashReceipt.Amount = Convert.ToDecimal(this.xctlAccountDetails1.colCredit.SummaryItem.SummaryValue);
                            //cashReceipt.AmountTendered = Convert.ToDecimal(this.textEditAmountTenderd.EditValue);
                            //cashReceipt.ChangeAmount = Convert.ToDecimal(this.textEditChangeAmount.EditValue);
                            //cashReceipt.CashType = this.RadioGroupPaymentForm.EditValue.ToString();
                            //cashReceipt.DocReference = this.xctlVoucherHeader21.DocReference;
                            //cashReceipt.Save();


                            //this.xctlAccountDetails1.SaveCashReceiptDetail(cashReceipt.CashReceiptId, voucherHeader);
                            //if (xctlCheckInfo1.CheckAmount > 0 && this.RadioGroupPaymentForm.EditValue.ToString().TrimEnd() == "check")
                            //{
                            //    this.xctlAccountDetails1.saveVoucherDetail(voucherHeader, Convert.ToDecimal(this.xctlAccountDetails1.colCredit.SummaryItem.SummaryValue), this.xctlAccountDetails1.AccountingSetup.CashOnHandId, this.xctlVoucherHeader21.JournalHeader);
                            //    this.xctlCheckInfo1.SaveCheckReceipt(cashReceipt);
                            //}
                            //else if (xctlCheckInfo1.CheckAmount > 0 && this.RadioGroupPaymentForm.EditValue.ToString().TrimEnd() == "bank")
                            //{
                            //    int bankAccountId = this.xctlCheckInfo1.Bank.AccountId;
                            //    this.xctlAccountDetails1.saveVoucherDetail(voucherHeader, Convert.ToDecimal(this.xctlAccountDetails1.colCredit.SummaryItem.SummaryValue), Convert.ToInt32(bankAccountId), this.xctlVoucherHeader21.JournalHeader);
                            //    this.xctlCheckInfo1.SaveBankDeposit(cashReceipt);
                            //}
                            //else
                            //this.xctlAccountDetails1.saveVoucherDetail((voucherHeader, Convert.ToDecimal(this.xctlAccountDetails1.colDebit.SummaryItem.SummaryValue), Convert.ToInt32(this.xctlVoucherHeader21.CreditAccountId), this.xctlVoucherHeader21.JournalHeader);

                            voucherHeader.MarkValidated(Enterprise.Controls.Globals.LoggedPersonnel, DateTime.Now);

                            using (Enterprise.Controls.xctlAccountDetails xdtls = new Controls.xctlAccountDetails() { Tag = this.Tag as Personnel })
                            {
                                xdtls.LoadEntries(Convert.ToInt32(voucherHeader.VoucherId));
                                xdtls.UpdateSubsidiaryLedgers(ref voucherHeader, session: session);
                            }

                            //if (this.checkEditAdjustment.Checked)
                            //{
                            //    this.xctlVoucherHeader21.DocCode = "JV";
                            //    this.xctlVoucherHeader21.VoucherId = 0;
                            //    this.xctlVoucherHeader21.Particulars = "Adjustment..." + this.lookUpEditAccount.Text;
                            //    VoucherHeader adjVoucherHeader = this.xctlVoucherHeader21.Save(" JV Entry", IsValidate);
                            //    adjVoucherHeader.Particulars = adjVoucherHeader.VoucherNumber + ", " + this.lookUpEditAccount.Text;
                            //    this.xctlCashReceiptDetails2.saveVoucherDetail(adjVoucherHeader, Convert.ToDecimal(this.xctlCashReceiptDetails2.colCredit.SummaryItem.SummaryValue), Convert.ToInt32(this.lookUpEditAccount.EditValue), this.xctlVoucherHeader21.JournalHeader);
                            //    this.xctlCashReceiptDetails2.SaveAdjustment(cashReceipt.CashReceiptId, adjVoucherHeader);
                            //    this.xctlVoucherHeader21.VoucherId = 0;
                            //    adjVoucherHeader = null;
                            //}


                            if (!IsByPassCashRegister)
                                if (Enterprise.Controls.Globals.LoggedCashier != null)
                                {

                                    Enterprise.Controls.Globals.CashRegisterCashOUT(cashRegisterId: (int)Enterprise.Controls.Globals.DefaultBranch.CashRegisterId, CashOutAmount: Convert.ToDecimal(this.xctlAccountDetails1.colDebit.SummaryItem.SummaryValue), voucherHeader: voucherHeader);
                                    //CashRegister cashRegister = CashRegister.GetByCashRegisterId(Convert.ToInt32(Enterprise.Controls.Globals.DefaultBranch.CashRegisterId), session);
                                    //if (cashRegister.IsOpen)
                                    //{
                                    //    CashRegisterTransactionDetail cashTransDetail = new Types.GeneratedTypes.XPO.CashRegisterTransactionDetail(session);
                                    //    cashTransDetail.DeductCash(Enterprise.Controls.Globals.LoggedCashier.CashierId, Convert.ToDecimal(this.xctlAccountDetails1.colDebit.SummaryItem.SummaryValue), ref cashRegister, voucherHeader);
                                    //}
                                }

                            this.iSave.Enabled = false;

                            if (IsValidate)
                            {
                                this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                this.iPrintPreview.Enabled = true;
                                this.iPrint.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                                this.iPrint.Enabled = true;
                            }
                            MessageBox.Show("Save Successfully!");
                            this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
                            this.DialogResult = System.Windows.Forms.DialogResult.OK;

                            //UoW.CommitChanges();
                            //this.Close();
                            //MessageBox.Show("Sales Entry Edited Successfully");
                        }
                        catch (Exception err)
                        {
                            MessageBox.Show(err.Message);
                            new Session().RollbackTransaction();

                        }
                    }
                }

        }

        ReportTool reportTool = new ReportTool();   

        private void xfrmExpensesEntry_OnPrintPreviewActivatedEvent(object sender, EventArgs e)
        {

           // Enterprise.Controls.xfrmVoucher xfrmv = new Controls.xfrmVoucher();
            reportTool.PrintVoucher(Convert.ToInt32(voucherHeader.VoucherId), false, false, "rptVoucher3.rpt", false, true);
           // xfrmv = null;



        }

        private void xfrmExpensesEntry_OnPrintActivatedEvent(object sender, EventArgs e)
        {
           // Enterprise.Controls.xfrmVoucher xfrmv = new Controls.xfrmVoucher();
            reportTool.PrintVoucher(Convert.ToInt32(voucherHeader.VoucherId), false, true, "rptVoucher3.rpt");
            //xfrmv = null;

        }

        private void iPrintPreview_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void xctlVoucherHeader21_OnVoucherIdSelectedEvent(object sender, EventArgs e)
        {
            this.xctlAccountDetails1.LoadEntries(Convert.ToInt32(this.xctlVoucherHeader21.VoucherId));

        }


        public void RestoreLayout(XtraForm frm)
        {
           // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frm, ref this.layoutControlCashRcpt);

        }
        public void RestoreLayout(string frmName)
        {
           // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(frmName, ref this.layoutControlCashRcpt);
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + frmName, this);
            this.tscrnAccountDialog1.RestoreLayout(frmName);
            this.xctlVoucherHeader21.RestoreLayout(frmName);

        }
        public void SaveLayout(string frmName)
        {
           // McREAD.Utilities.CFunctions.SaveLayoutToXML(frmName, this.layoutControlCashRcpt);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + frmName, this);
            this.tscrnAccountDialog1.SaveLayout(frmName+this.tscrnAccountDialog1.InstanceName+this.tscrnAccountDialog1);
            this.xctlVoucherHeader21.SaveLayout(frmName);

        }

        public void SaveLayout(XtraForm frm)
        {
           // McREAD.Utilities.CFunctions.SaveLayoutToXML(formName, this.layoutControlCashRcpt);
            RegistryTools.SaveChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + this.formName, this);
            this.tscrnAccountDialog1.SaveLayout(this.formName);
            this.xctlVoucherHeader21.SaveLayout(this.formName);

        }

        private void xfrmExpensesEntry_OnSaveLayoutActivatedEvent(object sender, EventArgs e)
        {
            this.SaveLayout(this.formName);
        }

        private void xctlVoucherHeader21_OnPersonnelSelectedEvent(object sender, EventArgs e)
        {
            Enterprise.Controls.xfrmVoucher.PersonnelSelectedEventHandler(ref this.xctlVoucherHeader21, ref this.xctlAccountDetails1);

            this.xctlAccountDetails1.Enabled = true;

        }

        private void xctlVoucherHeader21_OnContactSelectedEvent(object sender, EventArgs e)
        {
            Enterprise.Controls.xfrmVoucher.ContactSelectedEventHandler(ref this.xctlVoucherHeader21, ref this.xctlAccountDetails1);
            this.xctlAccountDetails1.Enabled = true;

        }

        private void xfrmExpensesEntry_OnNewEntryActivatedEvent(object sender, EventArgs e)
        {
            this.InitComponent();
            RestoreLayout(this.formName);
            //this.xctlCheckInfo1.RestoreLayout(this.Name.ToString());
            //this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Panel1;
            //this.xctlVoucherHeader21.RestoreLayout(this.Name.ToString());
            //this.xctlCheckInfo1.ShowBankCodes(true);
            this.xctlVoucherHeader21.GetActiveBranchCompanyAccountingSetup();
            //this.cashFormTableAdapter.Fill(this.enterpriseDataset.CashForm);
            //this.xctlCheckInfo1.layoutControlItemPayee.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            this.xctlVoucherHeader21.ClearEntries();
            this.xctlVoucherHeader21.layoutControlItemDocNo.Text = "Voucher No.";
            this.xctlVoucherHeader21.DocCode = Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode;
            this.xctlVoucherHeader21.GetNextDocNo();
            //this.xctlAccountDetails1.AccountingSetup = new CompanyAccountingSetup();
            this.xctlAccountDetails1.AccountingSetup = Enterprise.Controls.Globals.CompanyAccountSetup;
            this.tscrnAccountDialog1.ClearEntries();
            this.xctlAccountDetails1.ClearItems();
            //this.xctlCashReceiptDetails2.ClearPaymentItems();
            //this.xctlCheckInfo1.ClearEntries();

            this.xctlAccountDetails1.Tag = this.Tag;
            //this.xctlCashReceiptDetails2.AccountingSetup = this.xctlCashReceiptDetails2.AccountingSetup.Load(this.xctlVoucherHeader21.Company.CompanyId);
            // this.xctlCashReceiptDetails2.Tag = this.Tag;
            this.iSave.Enabled = true;
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iPrint.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            // this.layoutControlGroupCheckInfo.Expanded = false;
            //foreach (DataRow dr in this.enterpriseDataset.CashForm)
            //{
            //    RadioGroupItem item = new RadioGroupItem();
            //    item.Description = dr["Description"].ToString();
            //    item.Value = dr["CashType"].ToString();
            //    // if (item.Value =="cash")

            //    RadioGroupPaymentForm.Properties.Items.Add(item);
            //}

            this.xctlAccountDetails1.Enabled = false;
            this.xctlVoucherHeader21.SetDefaultNameClass("Personnel");
            //this.checkEditAdjustment.Checked = false;
            this.xctlVoucherHeader21.VoucherId = 0;
            // this.layoutControlGroupCheckInfo.Expanded = false;
            //RadioGroupPaymentForm.Properties.Items.Clear();

            //foreach (DataRow dr in this.enterpriseDataset.CashForm)
            //{
            //    RadioGroupItem item = new RadioGroupItem();
            //    item.Description = dr["Description"].ToString();
            //    item.Value = dr["CashType"].ToString();
            //    // if (item.Value =="cash")

            //    RadioGroupPaymentForm.Properties.Items.Add(item);
            //}

            //this.xctlCashReceiptDetails2.ChangeCaption();
            //this.RadioGroupPaymentForm.EditValue = "cash";
            // this.xctlCashReceiptDetails2.Visible=false;
            //radioGroupAdjust.Properties.Items.Clear();
            // XPCollection adjsItems = new XPCollection(new Session(), typeof(AdjustItems));
            //foreach (AdjustItems item in adjsItems)
            //{
            //    RadioGroupItem adjitem = new RadioGroupItem();
            //    adjitem.Description = item.AccountName;
            //    adjitem.Value = item.AccountId;
            //    // if (item.Value =="cash")

            //    this.radioGroupAdjust.Properties.Items.Add(adjitem);
            //}
            //RadioGroupItem adjItem = new RadioGroupItem();
            //adjItem.Description = "Others[Specify]";
            //adjItem.Value = 0;
            //this.radioGroupAdjust.Properties.Items.Add(adjItem);

        }



        public void InitComponent()
        {
            //this.InitComponent();
            //this.xctlVoucherHeader21.InitComponent();
            //this.xctlAccountDetails1.InitComponent();
            //this.xctlCheckInfo1.InitComponent();
        }

        //private void checkEditAdjustment_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (checkEditAdjustment.Checked)
        //    {
        //        //// this.xctlAccountDetails1.DeductItems(VATpercentage);
        //        //this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Both;
        //        //this.xctlCashReceiptDetails2.DeductItems(this.xctlAccountDetails1.enterpriseDataset.AccountTransactionDetail.Rows);
        //        //this.layoutControlItemAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        //        // this.xctlAccountDetails1.DeductItems(VATpercentage);

        //        this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Both;
        //        //this.xctlCashReceiptDetails2.DeductItems(this.xctlAccountDetails1.enterpriseDataset.AccountTransactionDetail.Rows);
        //        //  this.layoutControlItemAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        //        this.radioGroupAdjust.Visible = true;
        //        this.radioGroupAdjust.Enabled = true;
        //        this.layoutControlItemAdjust.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        //        radioGroupAdjust.Visible = true;

        //    }
        //    else
        //    {
        //        this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Panel1;
        //        this.layoutControlItemAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //        this.layoutControlItemAdjust.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
        //        this.radioGroupAdjust.Visible = false;
        //        this.radioGroupAdjust.Enabled = false;
        //    }

        //}

        //private void radioGroupAdjust_SelectedIndexChanged(object sender, EventArgs e)
        //{

        //}

        //private void radioGroupAdjust_EditValueChanged(object sender, EventArgs e)
        //{
        //    RadioGroup item = sender as RadioGroup;
        //    if (Convert.ToSingle(item.EditValue) == 0)
        //    {
        //        this.layoutControlItemAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        //    }
        //    else
        //    {
        //        // AdjustItems adjItem = new Session().GetObjectByKey(typeof(AdjustItems), Convert.ToInt32(item.EditValue), true) as AdjustItems;
        //        lookUpEditAccount.EditValue = item.EditValue;
        //    }
        //}

        public void EnableDetails()
        {
            this.xctlAccountDetails1.Enabled = true;

        }

        private void tscrnAccountDialog1_OnAccountConfirmedUpdatedEvent(object sender, AccountDialogEventArgs e)
        {
            if (this.tscrnAccountDialog1.ActiveButton.AccountId > 0)
            {
                if (this.tscrnAccountDialog1.ActiveButton.IsCredit)
                    this.xctlAccountDetails1.AddCreditItem((int)this.tscrnAccountDialog1.ActiveButton.AccountId, this.tscrnAccountDialog1.ActiveButton.Amount, contactId: e.ContactId, customerId: e.CustomerId, providerId: e.ProviderId, personnelId: e.PersonnelId, additionalInfo: e.SubsidiaryName, remarks: e.Remarks);
                else
                    this.xctlAccountDetails1.AddDebitItem((int)this.tscrnAccountDialog1.ActiveButton.AccountId, this.tscrnAccountDialog1.ActiveButton.Amount, contactId: e.ContactId, customerId: e.CustomerId, providerId: e.ProviderId, personnelId: e.PersonnelId, additionalInfo: e.SubsidiaryName, remarks: e.Remarks);

                if (e.Remarks != "")
                    if (this.xctlVoucherHeader21.Particulars != null)
                        this.xctlVoucherHeader21.PutParticulars(this.xctlVoucherHeader21.Particulars.Trim() + ", " + e.Remarks);
                    else
                        this.xctlVoucherHeader21.PutParticulars(e.Remarks);
            }
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // SplitContainerControl cntrl = (SplitContainerControl)sender;
            //this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Panel1;
        }

        private void verticalToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripMenuItemPanel2_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            // cntrl.Panel2.Visible = !cntrl.Panel2.Visible;
           // this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Panel2;
            //  this.splitContainerControlAccountDetails.Panel2.Visible = !this.splitContainerControlAccountDetails.Panel2.Visible;

        }
        private bool IsByPassCashRegister = false;
        private void repositoryItemCheckEditByPassCashRegister_CheckedChanged(object sender, EventArgs e)
        {
            CheckEdit chk = (CheckEdit)sender;
            IsByPassCashRegister = chk.Checked;
        }

        private void xctlVoucherHeader21_OnProviderSelectedEvent(object sender, EventArgs e)
        {
            Enterprise.Controls.xfrmVoucher.ProviderSelecteEventHandler(ref this.xctlVoucherHeader21, ref this.xctlAccountDetails1);
            this.xctlAccountDetails1.Enabled = true;
        }

        private void xctlVoucherHeader21_OnTransactionDateChangedEvent(object sender, EventArgs e)
        {
        }

        private void xfrmVoucherEntry2_Load(object sender, EventArgs e)
        {
            RegistryTools.LoadChildSettings(Application.CompanyName + "\\" + Application.ProductName + "\\" + formName, this);

            //this.xctlAccountDetails1.SetChartOfAccountFilter("[AccountFamilyName]='EXPENSES'");

            // TODO: This line of code loads data into the 'enterpriseDataset.ChartOfAccount' table. You can move, or remove it, as needed.
            // this.chartOfAccountTableAdapter.Fill(this.enterpriseDataset.ChartOfAccount);
            // TODO: This line of code loads data into the 'enterpriseDataset.CashForm' table. You can move, or remove it, as needed.
            // this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Panel1;
            RestoreLayout(this.formName.ToString());
            //this.xctlCheckInfo1.RestoreLayout(this.Name.ToString());
            this.xctlVoucherHeader21.RestoreLayout(this.formName.ToString());
            //this.xctlCheckInfo1.ShowBankCodes(true);
            this.xctlVoucherHeader21.GetActiveBranchCompanyAccountingSetup();

            // this.cashFormTableAdapter.Fill(this.enterpriseDataset.CashForm);
            //this.xctlCheckInfo1.layoutControlItemPayee.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            this.xctlVoucherHeader21.layoutControlItemDocNo.Text = "Voucher No.";
            if (this.xctlVoucherHeader21.DocCode == null)
                this.xctlVoucherHeader21.DocCode = Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode;
            this.xctlVoucherHeader21.GetNextDocNo();
            //this.xctlAccountDetails1.ChangeCaption("Expense Item/s");
            //s.xctlAccountDetails1.colDebit.Caption = "Amount";
            this.xctlAccountDetails1.colCredit.Visible = true;
            this.xctlAccountDetails1.colDebit.Visible = true;
            this.xctlAccountDetails1.AccountingSetup = Enterprise.Controls.Globals.CompanyAccountSetup;
            //this.xctlAccountDetails1.AccountingSetup = this.xctlAccountDetails1.AccountingSetup.Load(this.xctlVoucherHeader21.Company.CompanyId);
            this.xctlAccountDetails1.Tag = this.Tag;
            this.tscrnAccountDialog1.LoadRef(this.formName);
            //this.xctlCashReceiptDetails2.AccountingSetup = new CompanyAccountingSetup();
            //this.xctlCashReceiptDetails2.AccountingSetup = this.xctlCashReceiptDetails2.AccountingSetup.Load(this.xctlVoucherHeader21.Company.CompanyId);
            //this.xctlCashReceiptDetails2.Tag = this.Tag;
            this.iSave.Enabled = true;
            this.iSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            this.iPrint.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iPrintPreview.Visibility = DevExpress.XtraBars.BarItemVisibility.Never;
            this.iNew.Visibility = DevExpress.XtraBars.BarItemVisibility.Always;
            // this.layoutControlGroupCheckInfo.Expanded = false;
            //foreach (DataRow dr in this.enterpriseDataset.CashForm)
            //{
            //    RadioGroupItem item = new RadioGroupItem();
            //    item.Description = dr["Description"].ToString();
            //    item.Value = dr["CashType"].ToString();
            //    // if (item.Value =="cash")

            //    RadioGroupPaymentForm.Properties.Items.Add(item);
            //}
            // RadioGroupPaymentForm.EditValue = "cash";

            //if (layoutControlItemPaymentForm.Visibility == DevExpress.XtraLayout.Utils.LayoutVisibility.Never || RadioGroupPaymentForm.Properties.Items.Count == 1)
            //    RadioGroupPaymentForm.EditValue = "cash";
            this.xctlAccountDetails1.Enabled = IsDetailsVisible;
            this.xctlVoucherHeader21.SetDefaultNameClass("Supplier");

            // this.xctlCashReceiptDetails2.ChangeCaption();
            //this.RadioGroupPaymentForm.EditValue = "cash";
            // this.xctlCashReceiptDetails2.Visible=false;
            //radioGroupAdjust.Properties.Items.Clear();
            //XPCollection adjsItems = new XPCollection(new Session(), typeof(AdjustItems));

            //foreach (AdjustItems item in adjsItems)
            //{
            //    RadioGroupItem adjitem = new RadioGroupItem();
            //    adjitem.Description = item.AccountName;
            //    adjitem.Value = item.AccountId;
            //    // if (item.Value =="cash")
            //    this.radioGroupAdjust.Properties.Items.Add(adjitem);
            //}

            //RadioGroupItem adjItem = new RadioGroupItem();
            //adjItem.Description = "Others[Specify]";
            //adjItem.Value = 0;
            //this.radioGroupAdjust.Properties.Items.Add(adjItem);
            //this.radioGroupAdjust.Enabled = false;
            //this.layoutControlItemAdjust.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            //this.layoutControlItemAccount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

        }

        private void xctlCashReceiptDetails2_OnBothSidesBalancedUpdatedEvent(object sender, EventArgs e)
        {
            this.iSave.Enabled = true;
            this.iSaveValidate.Enabled = true;
            this.xctlVoucherHeader21.TotalAmount = this.xctlAccountDetails1.TotalAmount;

        }

        private void xctlAccountDetails1_OnCheckIssuanceEnabledEvent(object sender, EventArgs e)
        {
            //this.layoutControlGroupCVFooter.Expanded = true;
            this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Both;
            if (this.xctlAccountDetails1.bank.AccountType == "CHECKING" && (this.xctlVoucherHeader21.DocCode == Enterprise.Controls.DocumentTypeCodes.CheckVoucherDocumentCode || this.xctlVoucherHeader21.DocCode == "FT"))
            {
                this.splitContainerControlAccountDetails.PanelVisibility = DevExpress.XtraEditors.SplitPanelVisibility.Both;
                if (this.xctlVoucherHeader21.VoucherHeader != null)
                {
                    CheckRegister check = CheckRegister.GetByVoucherId(this.xctlVoucherHeader21.VoucherHeader.VoucherId);
                    if (check != null)
                    {
                        this.xctlCheckInfo1.Bank = this.xctlAccountDetails1.bank;
                        this.xctlCheckInfo1.CheckAmount = this.xctlAccountDetails1.CheckAmount;
                        this.xctlCheckInfo1.Payee = this.xctlVoucherHeader21.VoucherHeaderName;
                        this.xctlCheckInfo1.CheckNo = check.CheckNumber;// this.xctlCheckInfo1.Bank.LastCheckNumber;
                        this.xctlCheckInfo1.CheckDate = check.CheckDate;
                        this.xctlCheckInfo1.BankId = this.xctlCheckInfo1.Bank.BankId;
                    }
                    else
                    {
                        this.xctlCheckInfo1.Bank = this.xctlAccountDetails1.bank;
                        this.xctlCheckInfo1.CheckAmount = this.xctlAccountDetails1.CheckAmount;
                        this.xctlCheckInfo1.Payee = this.xctlVoucherHeader21.VoucherHeaderName;
                        this.xctlCheckInfo1.CheckNo = "";// this.xctlCheckInfo1.Bank.LastCheckNumber;
                        this.xctlCheckInfo1.CheckDate = this.xctlVoucherHeader21.TransactionDate;
                        this.xctlCheckInfo1.BankId = this.xctlCheckInfo1.Bank.BankId;
                    }

                }
                else
                {
                    this.xctlCheckInfo1.Bank = this.xctlAccountDetails1.bank;
                    this.xctlCheckInfo1.CheckAmount = this.xctlAccountDetails1.CheckAmount;
                    this.xctlCheckInfo1.Payee = this.xctlVoucherHeader21.VoucherHeaderName;
                    this.xctlCheckInfo1.CheckNo = this.xctlCheckInfo1.Bank.LastCheckNumber.GetStringPart() + (this.xctlCheckInfo1.Bank.LastCheckNumber.GetNumberPart() + 1).ToString().PadLeft(this.xctlCheckInfo1.Bank.NumberOfCheckDigits - this.xctlCheckInfo1.Bank.LastCheckNumber.GetStringPart().Length, '0');
                    this.xctlCheckInfo1.CheckDate = this.xctlVoucherHeader21.TransactionDate;
                    this.xctlCheckInfo1.BankId = this.xctlCheckInfo1.Bank.BankId;
                }
                this.xctlCheckInfo1.Display();
            }

        }

        private void xctlAccountDetails1_OnVoucherDetailSavedEvent(object sender, EventArgs e)
        {
           Enterprise.Controls.xfrmVoucher.VoucherDetailsSavedEventHandler(e);
        }

        private void xctlAccountDetails1_OnCheckIssuanceDisabledEvent(object sender, EventArgs e)
        {
            this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Panel1;
        }

        private void xctlAccountDetails1_OnBothSidesNotBalancedUpdatedEvent(object sender, EventArgs e)
        {
            if (this.xctlVoucherHeader21.IsAccountInitialization)
                this.iSave.Enabled = true;
            else
                this.iSave.Enabled = false;
            this.iSaveValidate.Enabled = false;
            this.splitContainerControlAccountDetails.PanelVisibility = SplitPanelVisibility.Panel1;

        }

        private void tscrnAccountDialog1_Load(object sender, EventArgs e)
        {

        }

        private void xfrmVoucherEntry2_OnRestoreLayoutActivatedEvent(object sender, EventArgs e)
        {

        }
    }
}
