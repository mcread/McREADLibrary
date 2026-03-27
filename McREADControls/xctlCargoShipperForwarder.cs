using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors;
using Enterprise.Controls.Helpers;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Types.Generated.XPO.Database;

namespace Enterprise.Controls
{
    public partial class xctlCargoShipperForwarder : Enterprise.Controls.DerivedClasses.McControl
    {
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnComputeFreightCostEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnComputeFreightCostEventHandler OnComputeFreightCostEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnComputeFreightCostEvent()
        {
            // Raise the event by using the () operator.
            if (OnComputeFreightCostEvent != null)
                OnComputeFreightCostEvent(this, new EventArgs());
        }

        public VoucherHeader VoucherHeader
        {
            get; set;
        }

        public decimal TotalAmount
        { get; set; }

        public decimal FreightOutCost
        { get; set; }
        public Enterprise.Types.GeneratedTypes.XPO.Provider Shipper
        {
            get;
            set;
        }

        public DocumentInfoView ExpenseDocumentInfo
        {
            get;
            set;
        }

        public bool IsDoNotChargeAsPayable
        {
            get
            {
                return this.checkEditIsDoNotChargeAsPayable.Checked;
            }
            set
            {
                this.checkEditIsDoNotChargeAsPayable.Checked = value;
            }
        }

        public xctlCargoShipperForwarder()
        {
            InitializeComponent();
            this.layoutControl.SetLayoutControlDefaultOptions();

        }

        public void LoadFreightData(int voucherHeaderId, StockReceipt stockReceipt)
        {
            var vHeader = VoucherHeader.GetByVoucherId(voucherHeaderId);
            if (vHeader != null)
            {
                if (vHeader.ProviderId != null)
                    this.SetShipper((int)vHeader.ProviderId);
                // this.TotalAmount = stockReceipt.FreightCharge;
                this.calcEditTotalAmount.EditValue = vHeader.TotalAmount; // stockReceipt.FreightCharge;
                if (vHeader.TotalAmount != stockReceipt.FreightCharge)
                {
                    stockReceipt.FreightCharge = vHeader.TotalAmount;
                }

                this.textEditReferenceDoc.EditValue = vHeader.DocReference;

                var pos = vHeader.Particulars.IndexOf("=>");
                if (pos > 0)
                {
                    this.textEditRemarks.EditValue = vHeader.Particulars.Substring(pos + 3);
                }
                else
                    this.textEditRemarks.EditValue = vHeader.Particulars.Trim();

            }
        }


        private Controls.Forms.xfrmVoucherEntry2 xfrm;
        private void simpleButtonDetails_Click(object sender, EventArgs e)
        {
            xfrm = new Forms.xfrmVoucherEntry2(Enterprise.Controls.DocumentTypeCodes.AccountsPayableDocumentCode);
            xfrm.xctlVoucherHeader21.SetDefaultNameClass("Supplier");
            //xfrm.DefaultNameClass = "Supplier";
            if (this.lookUpEditShipper.EditValue != null)
                if (this.lookUpEditShipper.EditValue.ToString() != string.Empty)
                    xfrm.xctlVoucherHeader21.ProviderId = Convert.ToInt32(this.lookUpEditShipper.EditValue);
            xfrm.formName = "ShippingDetails";
            xfrm.Tag = this.Tag;
            xfrm.Text = "Shipping / Forwarder Billing Details";

            //  xfrm.xctlVoucherHeader1.Tag = this.Tag;
            //   xfrm.xctlCashReceiptDetails1.Tag = this.Tag;
            //xfrm.MdiParent = this;
            xfrm.WindowState = FormWindowState.Normal;
            xfrm.ShowDialog();
            // if (xfrm.DialogResult== DialogResult.OK)
            {
                this.TotalAmount = Convert.ToDecimal(xfrm.xctlAccountDetails1.TotalAmount);
                RaiseOnComputeFreightCostEvent();
            }
        }


        public void SetShipper(int providerId, bool IsFromOutside = true)
        {

            this.lookUpEditShipper.EditValue = Convert.ToInt64(providerId);
            this.lookUpEditShipper.Refresh();


            // Shipper = Enterprise.Types.GeneratedTypes.XPO.Provider.GetByProviderId(providerId);
        }

        private void xctlCargoShipperForwarder_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                Enterprise.Controls.Globals.ProviderClass = "S";
                this.lookUpEditShipper.Properties.DataSource = Globals.ProviderLookUp;
            }
        }

        //public new void SaveLayout(string nameSpace, bool IsSaveToCommon = false)
        //{
        //    // base.SaveLayout(nameSpace + this.Name.ToString());
        //    McREAD.Utilities.CFunctions.SaveLayoutToXML(nameSpace + this.Name.ToString(), this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        //}

        //public new void RestoreLayout(string nameSpace, bool IsRestoreFromCommon = false)
        //{
        //    //base.RestoreLayout(nameSpace + this.Name.ToString());
        //     McREAD.Utilities.CFunctions.RestoreLayoutFromXML(nameSpace + this.Name.ToString(), ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        //}

        private void calcEditTotalAmount_Leave(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            if (calc.EditValue != null)
            {
                TotalAmount = Convert.ToDecimal(calc.EditValue);
                RaiseOnComputeFreightCostEvent();
            }
        }

        private void lookUpEditShipper_EditValueChanged(object sender, EventArgs e)
        {
            SearchLookUpEdit lok = sender as SearchLookUpEdit;
            if (lok.EditValue != null)
            {
                Shipper = Enterprise.Types.GeneratedTypes.XPO.Provider.GetByProviderId(Convert.ToInt32(lok.EditValue));

            }
        }


        private void checkEditIsDoNotChargeAsPayable_CheckedChanged(object sender, EventArgs e)
        {
            CheckEdit chk = (CheckEdit)sender;
            this.lookUpEdiVoucherNumber.Enabled = chk.Checked;
            if (chk.Checked && xpDataViewDocumentInfo.Count == 0)
            {
                LoadDocInfo($"'{Enterprise.Controls.DocumentTypeCodes.PettyCashVoucherDocumentCode}','{Enterprise.Controls.DocumentTypeCodes.GeneralJournalDocumentCode}'");
            }
        }


        public void LoadDocInfo(string docCode)
        {
            this.xpDataViewDocumentInfo.WhereClause = $"HostBranchId={Enterprise.Controls.Globals.DefaultBranch.BranchId} AND DocCode IN ('" + docCode + "')"; 
            this.xpDataViewDocumentInfo.LoadData();
        }

        private void lookUpEdiVoucherNumber_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit source = sender as McSearchLookUpEdit;
            if (source.EditValue != null)
                ExpenseDocumentInfo = DocumentInfoView.GetByDocumentId(Convert.ToInt32(source.EditValue));
        }

        private void calcEditFreightOutCost_EditValueChanged(object sender, EventArgs e)
        {
            if (((CalcEdit)(sender)).EditValue != null)
                this.FreightOutCost = (Decimal)((CalcEdit)(sender)).EditValue;
        }

        private void calcEditTotalAmount_EditValueChanged(object sender, EventArgs e)
        {
            this.TotalAmount = Convert.ToDecimal(((CalcEdit)sender).EditValue);
        }


        public void ClearFields()
        {
            this.lookUpEditShipper.EditValue = null;
            this.calcEditTotalAmount.EditValue = 0;
            this.textEditReferenceDoc.EditValue = string.Empty;
            this.textEditRemarks.EditValue = string.Empty;
            this.checkEditIsDoNotChargeAsPayable.Checked = false;
            this.lookUpEdiVoucherNumber.EditValue = null;
            this.calcEditFreightOutCost.EditValue = 0;
        }

        public void EnableControls(bool isEnable)
        {
            this.lookUpEditShipper.Enabled = isEnable;
            this.calcEditTotalAmount.Enabled = isEnable;
            this.textEditReferenceDoc.Enabled = isEnable;
            this.textEditRemarks.Enabled = isEnable;
            this.checkEditIsDoNotChargeAsPayable.Enabled = isEnable;
            this.lookUpEdiVoucherNumber.Enabled = isEnable && this.checkEditIsDoNotChargeAsPayable.Checked;
            this.calcEditFreightOutCost.Enabled = isEnable;
            this.simpleButtonBillingDetails.Enabled = isEnable;

        }

        private void xctlEntityType2_OnEntityTypeChangedEvent(object sender, EventArgs e)
        {

        }
    }
}
