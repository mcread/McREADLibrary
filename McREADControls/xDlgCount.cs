using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Xpo;
using McREAD.Utilities;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.XtraEditors;

namespace Enterprise.Controls
{
    public partial class xDlgCount : Form
    {
        public bool IsDoNotGetQuantity
        {
            get;
            set;
        }
        public int? StockInventoryId
        {
            get;
            set;
        }

        public int? StockClassId
        {
            get;
            set;
        }

        public decimal QtyOrWeight
        {
            get;
            set;

        }

        public decimal? UnitPrice
        {
            get;
            set;
        }

        public decimal? UnitCost
        {
            get;
            set;
        }
        public bool IsTakeOUT
        {
            get; set;
        }
        public bool IsGetUnitPrice
        {
            get;
            set;
        }

        public bool IsAllowNoPrice
        {
            get; set;
        }

        public bool IsIgnoreCost
        {
            get; set;
        }

        public List<OrderExInclusion> ExInclusions
        {
            get;
            set;
        }
        public decimal DiscountAmount
        {
            get;
            set;
        }

        public decimal DiscountPercentage
        {
            get;
            set;
        }

        public string SerialNumbers
        {
            get;
            set;
        }

        public xDlgCount()
        {
            InitializeComponent();
            var layoutCtrl = this.layoutControl1 as DevExpress.XtraLayout.LayoutControl;

            McREAD.Utilities.CFunctions.RestoreLayoutFromXML(this.Name, ref layoutCtrl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: false);
            RegistryTools.LoadAllSettings(Application.CompanyName + "\\" + Application.ProductName, this);

            this.QtyOrWeight = 0;
            this.UnitPrice = 0;
            this.IsTakeOUT = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
            this.IsIgnoreCost = false;
            this.IsAllowNoPrice = false;

            this.radioGroupOrderType.EditValue = false;
            //this.layoutControl1.AllowCustomization = false;
            if (IsGetUnitPrice)
                this.layoutControlItemUnitPrice.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            if (Enterprise.Controls.Globals.IsFrontEndForFood)
                this.layoutControlItemOrderMode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
            else
                this.layoutControlItemOrderMode.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Never;

            this.checkEditIsAllowNoPrice.Checked = this.IsAllowNoPrice;
            this.checkEditIsIgnoreCost.Checked = this.IsIgnoreCost; 
            //this.calcEditQty.EditValue = 0;
        }

        private void calcEdit1_EditValueChanged(object sender, EventArgs e)
        {

        }

        public void SetStockOnHand(decimal onHand)
        {
            this.calcEditStockOnHand.Value = onHand;
        }


        public void ChangeLabel(string str = "Weight")
        {
            this.calcEditQty.Text = str;
        }

        private void simpleButtonCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        }

        private void simpleButtonOK_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.None;
            if (this.calcEditQty.EditValue != null)
            {
                if (Convert.ToDecimal(this.calcEditQty.EditValue) > 0)
                {
                    this.QtyOrWeight = (decimal)this.calcEditQty.EditValue;
                    this.IsTakeOUT = (bool)this.radioGroupOrderType.EditValue;
                    if (this.IsGetUnitPrice)
                    {
                        if (this.calcEditQty.EditValue != null)
                        {
                            if (Convert.ToDecimal(this.calcEditUnitPrice.EditValue) > 0 || this.IsAllowNoPrice)
                            {
                                if (this.calcEditUnitPrice.EditValue == null)
                                {
                                    if (this.IsAllowNoPrice)
                                    {
                                        this.UnitPrice = 0;
                                        this.DialogResult = System.Windows.Forms.DialogResult.OK;

                                    }
                                }
                                else
                                {
                                    this.UnitPrice = (decimal)this.calcEditUnitPrice.EditValue;
                                    if (spinEditPercentDiscount.EditValue != null)
                                        if (Convert.ToDecimal(spinEditPercentDiscount.EditValue) > 0)
                                        {
                                            this.DiscountPercentage = Convert.ToDecimal(spinEditPercentDiscount.EditValue);
                                            this.DiscountAmount = this.DiscountPercentage / 100 * Convert.ToDecimal(this.calcEditRetailPrice.EditValue) * Convert.ToDecimal(this.calcEditQty.EditValue);
                                        }

                                    this.DialogResult = System.Windows.Forms.DialogResult.OK;

                                    if (this.UnitCost > 0 && !IsIgnoreCost)
                                        if (this.UnitPrice < this.UnitCost)
                                        {
                                            MessageBox.Show("Unit Price cannot be less than unit cost");
                                            this.DialogResult = System.Windows.Forms.DialogResult.None;
                                        }
                                }
                            }
                            else
                            {
                                MessageBox.Show("Please Supply Unit Price");
                                this.calcEditUnitPrice.Focus();

                            }
                        }
                    }
                    else
                    {
                        this.DialogResult = System.Windows.Forms.DialogResult.OK;

                    }
                }
            }
        }

        private void radioGroupOrderType_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.IsTakeOUT = (bool)this.radioGroupOrderType.EditValue;
        }

        private void calcEditQty_MouseDown(object sender, MouseEventArgs e)
        {
            if (!IsDoNotGetQuantity)
            {
                if (e.Button == MouseButtons.Right)
                {
                    if (Convert.ToInt32(this.calcEditQty.EditValue) > 0)
                        this.calcEditQty.EditValue = Convert.ToInt32(this.calcEditQty.EditValue) - 1;
                }
                else
                {
                    this.calcEditQty.EditValue = Convert.ToInt32(this.calcEditQty.EditValue) + 1;

                }
            }
        }

        private void xDlgCount_DoubleClick(object sender, EventArgs e)
        {
            this.layoutControl1.AllowCustomization = true;
        }

        private void xDlgCount_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (IsResized)
            {
                var layoutCtrl = this.layoutControl1 as DevExpress.XtraLayout.LayoutControl;

                McREAD.Utilities.CFunctions.SaveLayoutToXML(this.Name, layoutCtrl, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
                RegistryTools.SaveAllSettings(Application.CompanyName + "\\" + Application.ProductName, this);
            }
        }

        public void SetRetailPrice(decimal price)
        {
            this.calcEditRetailPrice.EditValue = price;
            this.layoutControlItemSuggestedRetailPrice.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        }



        public void SetUnitCost(decimal unitCost)
        {
            this.UnitCost = unitCost;
            this.calcEditUnitCost.EditValue = unitCost;
            this.layoutControlItemUnitCost.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        }
        public void SetPercentDiscount(decimal discount)
        {
            this.DiscountPercentage = discount;
            spinEditPercentDiscount.EditValue = discount;
            this.layoutControlItemDiscount.Visibility = DevExpress.XtraLayout.Utils.LayoutVisibility.Always;
        }
        public void SetSellingPrice(decimal sellingPrice)
        {
            this.calcEditUnitPrice.EditValue = sellingPrice;
        }

        public void SetSellingPrice(SellingPrice sellingPrice)
        {
            this.calcEditUnitPrice.EditValue = sellingPrice.UnitPrice;
        }

        public void SetDescription(string desc)
        { int labelWidth=labelControlStockDescription.Width;
            this.labelControlStockDescription.Text = desc;
           // this.labelControlStockDescription.Width=labelWidth;
          //  this.labelControlStockDescription.Visible = false;
            //this.memoExEditDescription.Text = desc;
            //this.memoExEditDescription.EditValue = desc;
        }
        public void SetUnitPrice(decimal unitPrice = 0)
        {
            if (unitPrice > 0)
                this.UnitPrice = unitPrice;

            this.calcEditUnitPrice.EditValue = this.UnitPrice;
        }
        private void btnAddExclude_Click(object sender, EventArgs e)
        {
            xdlgExInclusion xdlg = new xdlgExInclusion();
            xdlg.WarehouseId = Globals.DefaultBranch.WarehouseId;
            xdlg.StockInventoryId = this.StockInventoryId;
            xdlg.StockClassId = this.StockClassId;

            xdlg.LoadData((int)this.StockInventoryId);
            xdlg.ShowDialog();
            if (xdlg.DialogResult == DialogResult.OK)
            {
                var inv = StockInventory.GetByInventoryId((int)xdlg.StockInventoryId);
                if (inv != null)
                {
                    if (ExInclusions == null)
                        ExInclusions = new List<OrderExInclusion>();
                    var ecl = new OrderExInclusion();

                }
            }
        }

        private void xDlgCount_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void layoutControl1_PopupMenuShowing(object sender, DevExpress.XtraLayout.PopupMenuShowingEventArgs e)
        {

        }
        private bool IsResized = false;
        private void xDlgCount_Resize(object sender, EventArgs e)
        {
            IsResized = true;
        }


        private void calcEditRetailPrice_EditValueChanged(object sender, EventArgs e)
        {
            var value = ((CalcEdit)sender).EditValue;
            if (value != null)
                if (Convert.ToDecimal(value) > 0)
                {
                     this.DiscountAmount = (Convert.ToDecimal(spinEditPercentDiscount.EditValue) / 100 * (decimal)value);
                   calcEditUnitPrice.EditValue = Convert.ToDecimal(value) - this.DiscountAmount;
                }
        }

        private void spinEditPercentDiscount_EditValueChanged(object sender, EventArgs e)
        {
            if (calcEditRetailPrice.EditValue != null)
                if (Convert.ToDecimal(calcEditRetailPrice.EditValue) > 0)
                {
                    this.DiscountPercentage = Convert.ToDecimal(((SpinEdit)sender).EditValue) / 100;
                    this.DiscountAmount = (Convert.ToDecimal(((SpinEdit)sender).EditValue) / 100 * (decimal)calcEditRetailPrice.EditValue); ;

                    calcEditUnitPrice.EditValue = Convert.ToDecimal(calcEditRetailPrice.EditValue) - this.DiscountAmount;
                }
        }

        private void checkEditIsAllowNoPrice_CheckedChanged(object sender, EventArgs e)
        {
            this.IsAllowNoPrice= checkEditIsAllowNoPrice.Checked;
        }

        private void checkEditIsIgnoreCost_CheckedChanged(object sender, EventArgs e)
        {
            this.IsIgnoreCost= checkEditIsIgnoreCost.Checked;   
        }

        private void labelControlStockDescription_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
