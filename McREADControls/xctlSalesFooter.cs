using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;

namespace Enterprise.Controls
{
    public partial class xctlSalesFooter : Enterprise.Controls.DerivedClasses.McControl    {

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnAmountTenderedEventHandler(object sender, AmountTenderedEventArgs e);

        // Declare the event.
        public event OnAmountTenderedEventHandler OnAmountTenderedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        AmountTenderedEventArgs AmountTenderedEventArgs = null;
        protected virtual void RaiseOnAmountTenderedEvent()
        {
            // Raise the event by using the () operator.
            if (OnAmountTenderedEvent != null)
                OnAmountTenderedEvent(this, AmountTenderedEventArgs);
        }

        double totalVAT_OutputAmount;
        double totalPriceTaxExcluded;
        double totalPriceTaxIncluded;

        private string _CashierName;
        public string CashierName
        {
            get { return _CashierName; }
            set
            {
                _CashierName = value;
                this.textEditCashier.Text = value;
                this.textEditCashier.EditValue = value;
                this.textEditCashier.Refresh();
            }
        }

        private double _ChangeAmount;
        public double ChangeAmount
        {
            get { return _ChangeAmount; }
            set
            {
                _ChangeAmount = value;
                this.textEditChange.EditValue = string.Format("{0:n2}", value);
            }
        }

        private double _TenderedAmount;
        public double TenderedAmount
        {
            get { return _TenderedAmount; }
            set
            {
                _TenderedAmount = value;
            }
        }

        private double _NetSales;
        public double NetSales
        {
            get { return _NetSales; }
            set
            {
                _NetSales = value;
                this.textEditNetSales.EditValue = string.Format("{0:n2}",value);
            }
        }

        private double _TotalDiscount;
        public double TotalDiscount
        {
            get { return _TotalDiscount; }
            set
            {
                _TotalDiscount = value;
                this.textEditTotalDiscount.EditValue = string.Format("{0:n2}", value);
            }
        }


        private double _TotalZeroRatedSales;
        public double TotalZeroRatedSales
        {
            get { return _TotalZeroRatedSales; }
            set
            {
                _TotalZeroRatedSales = value;
                this.textEditZeroRatedSales.EditValue = string.Format("{0:n2}", value);
            }
        }


        private double _TotalItems;
        public double TotalItems
        {
            get { return _TotalItems; }
            set
            {
                _TotalItems = value;
                this.textEditTotalItems.EditValue = string.Format("{0:n2}", value);

            }
        }
        private double _TotalCost;
        public double TotalCost
        {
            get { return _TotalCost; }
            set
            {
                _TotalCost = value;
            }
        }

        private double _GrossSales;
        public double GrossSales
        {
            get { return _GrossSales; }
            set
            {
                _GrossSales = value;
                this.textEditTotalSales.EditValue = string.Format("{0:n2}", value); 
                this.NetSales = this.GrossSales - this.TotalDiscount + Convert.ToDouble(VATAfterDiscount);
            }
        }




        public double TotalPriceTaxIncluded
        {
            get { return totalPriceTaxIncluded; }
            set
            {
                totalPriceTaxIncluded = value;
            }
        }

        public double TotalPriceTaxExcluded
        {
            get { return totalPriceTaxExcluded; }
            set
            {
                totalPriceTaxExcluded = value;
                this.calcEditVATableSales.EditValue = value;
            }
        }

        public double TotalVAT_OutputAmount
        {
            get { return totalVAT_OutputAmount; }
            set
            {
                totalVAT_OutputAmount = value;
                this.calcEditVATAmount.EditValue = value;
            }
        }

        public void SetVATExemptSales(decimal amount)
        {
            this.textEditVATExemptSales.EditValue = amount;
        }

        public void SetGrossSales(decimal amount)
        {
            this.textEditTotalSales.EditValue = amount;
        }
        public double VATAfterDiscount
        {
            get;
            set;
        }

        public double VATBeforeDiscount
        {
            get;
            set;
        }

        public xctlSalesFooter()
        {
            InitializeComponent();
           
        }

        private void calcEditAmountTendered_EditValueChanged(object sender, EventArgs e)
        {
            this.TenderedAmount = Convert.ToDouble(this.calcEditAmountTendered.Value);
            this.ChangeAmount = Convert.ToDouble(this.calcEditAmountTendered.Value) - this.NetSales;
        }

        private void calcEditAmountTendered_DoubleClick(object sender, EventArgs e)
        {
            this.calcEditAmountTendered.EditValue = Convert.ToDouble(this.textEditNetSales.Text);
            this.TenderedAmount = Convert.ToDouble(this.calcEditAmountTendered.EditValue);
        }

        private void calcEditAmountTendered_Leave(object sender, EventArgs e)
        {
            this.TenderedAmount = Convert.ToDouble(this.calcEditAmountTendered.EditValue);

        }


        public new void RestoreLayout(string nameSpace)
        {
            base.RestoreLayout(nameSpace + this.Name.ToString());
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(nameSpace + this.Name.ToString(), ref this.layoutControl1);
        }
   

        public new void  SaveLayout(string nameSpace)
        {
            base.SaveLayout(nameSpace + this.Name.ToString());
            //McREAD.Utilities.CFunctions.SaveLayoutToXML(nameSpace + this.Name.ToString(), this.layoutControl1);
        }

        public void ClearEntries()
        {
            this.TotalCost = 0;
            this.TotalCost = 0;
            this.TotalItems = 0;
            this.TenderedAmount = 0;
            this.GrossSales = 0;
            this.ChangeAmount = 0;
            this.NetSales = 0;
            this.calcEditAmountTendered.EditValue = null;
            //this.textEditCashier.EditValue = null;
            this.textEditChange.EditValue = null;
            this.textEditNetSales.EditValue = null;
            this.textEditSaleTransId.EditValue = null;
            this.textEditTotalDiscount.EditValue = null;
            this.textEditTotalItems.EditValue = null;
            this.textEditTotalSales.EditValue = null;
            this.textEditVATExemptSales.EditValue = null;
            this.textEditZeroRatedSales.EditValue = null;
        }

        private void calcEditAmountTendered_Click(object sender, EventArgs e)
        {
            GetAmountTendered();
        }

        public void GetAmountTendered()
        {
            Dialogs.xdlgAmountTendered dlg = new Dialogs.xdlgAmountTendered();
            dlg.AmountExpected = Convert.ToDecimal(this.NetSales);
            //dlg.calcEditTotalSales.EditValue = this.NetSales;
            dlg.xctlCashCount2.ChangeTotalAmountCaption("Amount Tendered");
            // dlg.xctlCashCount1.calcEditTotalAmount.EditValue = this.NetSales;
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                AmountTenderedEventArgs = new AmountTenderedEventArgs();
                AmountTenderedEventArgs.PaymentInfo = new PaymentInfo();
                AmountTenderedEventArgs.PaymentInfo.CashType = dlg.CashType.Trim();
                this.calcEditAmountTendered.EditValue = Convert.ToDouble(dlg.TotalAmount);
                if (dlg.CashType.ToLower().Trim() == "cash")
                {
                    AmountTenderedEventArgs.PaymentInfo.AmountTendered = Convert.ToDouble(dlg.TotalAmount);
                }
                if (dlg.CashType.ToLower().Trim() == "check")
                {
                    AmountTenderedEventArgs.PaymentInfo.CheckAmount = Convert.ToDecimal(dlg.TotalAmount);
                    AmountTenderedEventArgs.PaymentInfo.CheckDate = dlg.xctlCheckInfo1.CheckDate;
                    AmountTenderedEventArgs.PaymentInfo.CheckNO = dlg.xctlCheckInfo1.CheckNo;
                    AmountTenderedEventArgs.PaymentInfo.PayingBank = dlg.xctlCheckInfo1.PayingBank;
                }
                if (dlg.CashType.ToLower().Trim() == "bank")
                {
                    AmountTenderedEventArgs.PaymentInfo.DepositAmount = Convert.ToDecimal(dlg.TotalAmount);
                    AmountTenderedEventArgs.PaymentInfo.DepositDate = dlg.xctlCheckInfo1.CheckDate;
                    AmountTenderedEventArgs.PaymentInfo.ReferenceTransactionNumber = dlg.xctlCheckInfo1.CheckNo;
                    AmountTenderedEventArgs.PaymentInfo.ReceivingBank = dlg.xctlCheckInfo1.Bank;
                }
                if (dlg.CashType.ToLower().Trim() == "card")
                {

                }
                RaiseOnAmountTenderedEvent();
                // this.ChangeAmount = Convert.ToDouble(dlg.calcEditChange.EditValue);
                // this.calcEditActualCashCount.EditValue = dlg.TotalAmount;

            }
        }

        public void DisableTendered()
        {
            this.layoutControlItemTenderedAmount.Enabled = false;
            this.calcEditAmountTendered.Enabled = false;
            //this.layoutControl1.Refresh();
        }
        public void EnableTendered()
        {
            this.layoutControlItemTenderedAmount.Enabled = true;
            this.calcEditAmountTendered.Enabled =true;
          //this.layoutControl1.Refresh();
        }
        public void HideTendered()
        {
            this.layoutControlItemTenderedAmount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            this.layoutControl.Refresh();
        }
        public void ShowTendered()
        {
            this.layoutControlItemTenderedAmount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.layoutControl.Refresh();
        }

        public void HideChange()
        {
            this.layoutControlItemChange.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
            this.layoutControl.Refresh();
        }

        public void ShowChange()
        {
            this.layoutControlItemChange.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            this.layoutControl.Refresh();
        }
        public void DisableChange()
        {
            this.layoutControlItemChange.Enabled = false;
            this.textEditChange.Enabled = false;
        }
        public void EnableChange()
        {
            this.layoutControlItemChange.Enabled = true;
            this.textEditChange.Enabled = true;

        }

        private void xctlSalesFooter_Load(object sender, EventArgs e)
        {
            if (Enterprise.Controls.Globals.LoggedCashier != null)
            {
                this.CashierName = Enterprise.Controls.Globals.LoggedPersonnel.PersonName;
            }
        }

        public bool IsValid()
        {
            if (GrossSales > 0 && NetSales > 0)
                return true;
            else
                return false;
        }
        public void SetLayoutItemVisibility(SalesItemUpdatedEventArgs e)
        {          
                foreach (var item in layoutControl.Items)
                {
                    if (item.GetType() == typeof(LayoutControlGroup))
                    {
                        LayoutControlGroup itmm = (LayoutControlGroup)item;

                        foreach (var itm in itmm.Items)
                        {
                            if (itm.GetType() == typeof(LayoutControlItem))
                            {
                                LayoutControlItem lci = (LayoutControlItem)itm;
                                if (lci != null)
                                {
                                    if (lci.Name.Contains("ZeroRatedSales"))
                                    {
                                        this.textEditZeroRatedSales.EditValue = e.ZeroRatedSales;
                                    if (e.ZeroRatedSales > 0)
                                            lci.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                        else
                                            lci.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                                        continue;
                                    }
                                    if (lci.Name.Contains("VATExemptSales"))
                                    {
                                   this.textEditVATExemptSales.EditValue = e.VATExemptSales;
                                    if (e.VATExemptSales > 0)
                                            lci.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                        else
                                            lci.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                                        continue;
                                    }
                                    if (lci.Name.Contains("VATableSales"))
                                    {
                                    this.calcEditVATableSales.EditValue = e.VATableSales;
                                    if (e.VATableSales > 0)
                                            lci.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                        else
                                            lci.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                                        continue;
                                    }
                                if (lci.Name.Contains("VATAmount"))
                                {
                                    this.calcEditVATAmount.EditValue = e.VATAmount;
                                    if (e.VATAmount > 0)
                                        lci.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
                                    else
                                        lci.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;
                                    continue;
                                }
                                //if (itx.Control is DevExpress.XtraLayout.LayoutControl)
                                //{
                                //    //((LayoutControl)itm.Control).BackColor);
                                //    int bColor = (int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + item.ToString() + itm.ToString() + itx.Name + ".BackColor", ((LayoutControl)itx.Control).BackColor.ToArgb());
                                //    ((LayoutControl)itx.Control).BackColor = Color.FromArgb((int)bColor);
                                //}
                                //else
                                //{
                                //    if (itx.Control is BaseEdit)
                                //        itx.Control.BackColor = Color.FromArgb((int)GetSetting(app_name, child.GetType().Namespace + "." + parent.Name + "." + child.Name + item.ToString() + itm.ToString() + itx.ControlName + ".BackColor", itx.Control.BackColor.ToArgb()));

                                //}
                            }
                            }
                        }
                    }
                }
        }
    }
}


