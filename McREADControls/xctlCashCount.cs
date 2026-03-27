using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Controls.Helpers;

namespace Enterprise.Controls
{
    public partial class xctlCashCount : UserControl
    {
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnAmountUpdatedEventHandler(object sender, CashAmountUpdatedEventArgs e);

        // Declare the event.
        public event OnAmountUpdatedEventHandler OnAmountUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnAmountUpdatedEvent()
        {
            CashAmountUpdatedEventArgs arg = new Enterprise.Controls.CashAmountUpdatedEventArgs();
            arg.AmountTendered = Convert.ToDecimal(this.TotalAmount);
            // Raise the event by using the () operator.
            if (OnAmountUpdatedEvent != null)
                OnAmountUpdatedEvent(this, arg);
        }

        public xctlCashCount()
        {
            InitializeComponent();
            TotalAmount = 0;
            this.layoutControl1.AllowCustomization = true;
            HideSpinEdits(false);
            this.layoutControl1.SetLayoutControlDefaultOptions();

        }

        public void AllowCustomization(bool state)
        {
            this.layoutControl1.AllowCustomization = state;
        }
        private void spinEdit1_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            // LayoutControlItem itm = (LayoutControlItem) spin.st;
            // itm.Text = (string((decimal)spin.EditValue * (decimal) spin.Tag);
        }

        public void LoadRef()
        {
            // this.RestoreLayout();
            foreach (Control child in this.layoutControl1.Controls)
            {
                // Restore the child's value.
                switch (child.GetType().Name)
                {
                    case "TextBox":
                    case "SimpleButton":
                        Controls.SimpleButton btn = (Controls.SimpleButton)child;
                        btn.AccessRoleAllowed = AccessRoles.Accounting;
                        btn.LoadButtonDefs(this.Name);
                        break;
                }
            }


            //       string strSQL = "SELECT " +
            //McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockInventoryLookup) + " FROM StockInventoryLookup WHERE WarehouseId=" + this.WarehouseId + " AND IsForSale=1";
            //       var viewData = new Session().ExecuteQuery(strSQL);
            //       this.xpDataViewStockInventoryLookup.LoadData(viewData);

            //  this.stockInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.StockInventoryLookUp);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.F9))
            {
            }
            else if (keyData == (Keys.F2))
            {
            }
            else if (keyData == (Keys.F10))
            {
                var xDlg = new xDlgCount();
                xDlg.ShowDialog();
                if (xDlg.DialogResult == DialogResult.OK)
                {

                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }


        public decimal TotalAmount
        {
            get;
            set;
        }

        public decimal AmountTendered
        { get; set; }

        public decimal Change
        { get; set; }
        public void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        {
            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "." + this.Name, ref this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            McREAD.Utilities.CFunctions.RestoreAppearanceLayoutFromXML(name + "." + this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }

        public void SaveLayout(string name)
        {
            McREAD.Utilities.CFunctions.SaveLayoutToXML(name + "." + this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(name + "." + this.Name, this.layoutControl1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        }
        private decimal TotalBill1000 = 0;
        private decimal TotalBill500 = 0;
        private decimal TotalBill200 = 0;
        private decimal TotalBill100 = 0;
        private decimal TotalBill50 = 0;
        private decimal TotalBill20 = 0;
        private decimal TotalBill10 = 0;
        private decimal TotalBill5 = 0;
        private decimal TotalBill1 = 0;
        private decimal TotalBill025 = 0;
        private decimal TotalBill010 = 0;
        private decimal TotalBill005 = 0;

        private void spinEditbill1000_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill1000 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill1000.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill500_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill500 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill500.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill200_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill200 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill200.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill100_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill100 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill100.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill50_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill50 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill50.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill20_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill20 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill20.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill10_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill10 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill10.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill5_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill5 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill5.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill025_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill025 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill025.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill1_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill1 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill1.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill005_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill005 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill005.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private void spinEditbill010_EditValueChanged(object sender, EventArgs e)
        {
            SpinEdit spin = (SpinEdit)sender;
            if (spin != null)
            {
                TotalBill010 = Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag);
                this.calcEditTotalAmount.EditValue = GetTotalAmount();
                this.layoutControlItembill010.Text = (Convert.ToDecimal(spin.EditValue) * Convert.ToDecimal(spin.Tag)).ToString();
            }
        }

        private Decimal GetTotalAmount()
        {
            TotalAmount = TotalBill1000 + TotalBill500 + TotalBill200 + TotalBill100 + TotalBill50 + TotalBill20 + TotalBill10 + TotalBill5 + TotalBill1 + TotalBill025 + TotalBill010 + TotalBill005;
            //this.calcEditTotalAmount.EditValue = TotalAmount;
            RaiseOnAmountUpdatedEvent();
            return TotalAmount;
        }

        public void Save(CashRegister cashRegister)
        {
            Enterprise.Types.GeneratedTypes.XPO.CashCount count = new Types.GeneratedTypes.XPO.CashCount();
            count.Bill1000 = Convert.ToInt32(this.spinEditbill1000.EditValue);
            count.Bill500 = Convert.ToInt32(this.spinEditbill500.EditValue);
            count.Bill200 = Convert.ToInt32(this.spinEditbill200.EditValue);
            count.Bill100 = Convert.ToInt32(this.spinEditbill100.EditValue);
            count.Bill50 = Convert.ToInt32(this.spinEditbill50.EditValue);
            count.Bill20 = Convert.ToInt32(this.spinEditbill20.EditValue);
            count.Bill10 = Convert.ToInt32(this.spinEditbill10.EditValue);
            count.Bill5 = Convert.ToInt32(this.spinEditbill5.EditValue);
            count.Bill1 = Convert.ToInt32(this.spinEditbill1.EditValue);
            count.Bill025 = Convert.ToInt32(this.spinEditbill025.EditValue);
            count.Bill010 = Convert.ToInt32(this.spinEditbill010.EditValue);
            count.Bill005 = Convert.ToInt32(this.spinEditbill005.EditValue);
            count.TotalAmount = this.TotalAmount;
            count.PersonnelId = Globals.LoggedPersonnel.PersonnelId;
            count.TimeStamp = DateTime.Now;
            count.CashRegisterId = Convert.ToInt32(cashRegister.CashRegisterId);
            count.TransactionLogId = cashRegister.TransactionLogId;
            count.Save();
            count.Reload();

        }

        public void LoadValues(CashCount count)
        {
            this.spinEditbill1000.EditValue = count.Bill1000;
            this.spinEditbill500.EditValue = count.Bill500;
            this.spinEditbill200.EditValue = count.Bill200;
            this.spinEditbill100.EditValue = count.Bill100;
            this.spinEditbill50.EditValue = count.Bill50;
            this.spinEditbill20.EditValue = count.Bill20;
            this.spinEditbill10.EditValue = count.Bill10;
            this.spinEditbill5.EditValue = count.Bill5;
            this.spinEditbill1.EditValue = count.Bill1;
            this.spinEditbill025.EditValue = count.Bill025;
            this.spinEditbill010.EditValue = count.Bill010;
            this.spinEditbill005.EditValue = count.Bill005;
        }

        public void ResetValues()
        {
            this.spinEditbill1000.EditValue = 0;
            this.spinEditbill500.EditValue = 0;
            this.spinEditbill200.EditValue = 0;
            this.spinEditbill100.EditValue = 0;
            this.spinEditbill50.EditValue = 0;
            this.spinEditbill20.EditValue = 0;
            this.spinEditbill10.EditValue = 0;
            this.spinEditbill5.EditValue = 0;
            this.spinEditbill1.EditValue = 0;
            this.spinEditbill025.EditValue = 0;
            this.spinEditbill010.EditValue = 0;
            this.spinEditbill005.EditValue = 0;
        }
        private void layoutControlItembill1000_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill1000.EditValue) > 0)
                    this.spinEditbill1000.EditValue = Convert.ToInt32(this.spinEditbill1000.EditValue) - 1;
            }
            else
            {
                this.spinEditbill1000.EditValue = Convert.ToInt32(this.spinEditbill1000.EditValue) + 1;

            }
        }

        public void HideSpinEdits(bool status)
        {
            this.spinEditbill1000.Visible = status;
            this.spinEditbill500.Visible = status;
            this.spinEditbill200.Visible = status;
            this.spinEditbill100.Visible = status;
            this.spinEditbill50.Visible = status;
            this.spinEditbill20.Visible = status;
            this.spinEditbill10.Visible = status;
            this.spinEditbill5.Visible = status;
            this.spinEditbill1.Visible = status;
            this.spinEditbill025.Visible = status;
            this.spinEditbill010.Visible = status;
            this.spinEditbill005.Visible = status;
        }

        private void layoutControlItembill500_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill500.EditValue) > 0)
                    this.spinEditbill500.EditValue = Convert.ToInt32(this.spinEditbill500.EditValue) - 1;
            }
            else
            {
                this.spinEditbill500.EditValue = Convert.ToInt32(this.spinEditbill500.EditValue) + 1;

            }
        }

        private void layoutControlItembill200_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill200.EditValue) > 0)
                    this.spinEditbill200.EditValue = Convert.ToInt32(this.spinEditbill200.EditValue) - 1;
            }
            else
            {
                this.spinEditbill200.EditValue = Convert.ToInt32(this.spinEditbill200.EditValue) + 1;

            }
        }

        private void layoutControlItembill100_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill100.EditValue) > 0)
                    this.spinEditbill100.EditValue = Convert.ToInt32(this.spinEditbill100.EditValue) - 1;
            }
            else
            {
                this.spinEditbill100.EditValue = Convert.ToInt32(this.spinEditbill100.EditValue) + 1;

            }
        }

        private void layoutControlItembill50_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill50.EditValue) > 0)
                    this.spinEditbill50.EditValue = Convert.ToInt32(this.spinEditbill50.EditValue) - 1;
            }
            else
            {
                this.spinEditbill50.EditValue = Convert.ToInt32(this.spinEditbill50.EditValue) + 1;

            }
        }

        private void layoutControlItembill20_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill20.EditValue) > 0)
                    this.spinEditbill20.EditValue = Convert.ToInt32(this.spinEditbill20.EditValue) - 1;
            }
            else
            {
                this.spinEditbill20.EditValue = Convert.ToInt32(this.spinEditbill20.EditValue) + 1;

            }
        }

        private void layoutControlItembill10_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill10.EditValue) > 0)
                    this.spinEditbill10.EditValue = Convert.ToInt32(this.spinEditbill10.EditValue) - 1;
            }
            else
            {
                this.spinEditbill10.EditValue = Convert.ToInt32(this.spinEditbill10.EditValue) + 1;

            }
        }

        private void layoutControlItembill5_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill5.EditValue) > 0)
                    this.spinEditbill5.EditValue = Convert.ToInt32(this.spinEditbill5.EditValue) - 1;
            }
            else
            {
                this.spinEditbill5.EditValue = Convert.ToInt32(this.spinEditbill5.EditValue) + 1;

            }
        }

        private void layoutControlItembill1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill1.EditValue) > 0)
                    this.spinEditbill1.EditValue = Convert.ToInt32(this.spinEditbill1.EditValue) - 1;
            }
            else
            {
                this.spinEditbill1.EditValue = Convert.ToInt32(this.spinEditbill1.EditValue) + 1;

            }
        }

        private void layoutControlItembill025_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill025.EditValue) > 0)
                    this.spinEditbill025.EditValue = Convert.ToInt32(this.spinEditbill025.EditValue) - 1;
            }
            else
            {
                this.spinEditbill025.EditValue = Convert.ToInt32(this.spinEditbill025.EditValue) + 1;

            }
        }

        private void layoutControlItembill010_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill010.EditValue) > 0)
                    this.spinEditbill010.EditValue = Convert.ToInt32(this.spinEditbill010.EditValue) - 1;
            }
            else
            {
                this.spinEditbill010.EditValue = Convert.ToInt32(this.spinEditbill010.EditValue) + 1;

            }
        }

        private void layoutControlItembill005_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (Convert.ToInt32(this.spinEditbill005.EditValue) > 0)
                    this.spinEditbill005.EditValue = Convert.ToInt32(this.spinEditbill005.EditValue) - 1;
            }
            else
            {
                this.spinEditbill005.EditValue = Convert.ToInt32(this.spinEditbill005.EditValue) + 1;

            }
        }

        public void ChangeTotalAmountCaption(string caption)
        {
            this.layoutControlItemTotalAmount.Text = caption;
        }

        private void xctlCashCount_Enter(object sender, EventArgs e)
        {
            this.calcEditTotalAmount.Focus();
        }

        private void calcEditTotalAmount_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            if (calc.EditValue != null)
            {
                this.TotalAmount = Convert.ToDecimal(calc.EditValue);
                this.calcEditChangeAmount.EditValue = this.TotalAmount - Convert.ToDecimal(this.calcEditTotalSales.EditValue);
            }
        }

        public void SetTotalExpectedAmount(decimal amount)
        {
            this.calcEditTotalAmount.EditValue = amount;
        }
    }
}
