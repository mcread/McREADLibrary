using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using Enterprise.Types.GeneratedTypes.XPO;
using System.Drawing.Printing;
using System.Runtime.InteropServices;
using McREAD.Utilities;
using Enterprise.Controls.Helpers;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout.Customization.Behaviours;

namespace Enterprise.Controls
{
    public partial class tscrnStockDialog : XtraUserControl
    {

        public int? CustomerId
        { get; set; }

        public int? ProviderId
        { get; set; }

        public int? PersonnelId
        { get; set; }
        public int? ContactId
        { get; set; }
        public int? MemberId
        { get; set; }
        public int? BranchId
        { get; set; }
  public int? ClientId
        { get; set; }
        public bool IsDealer
        {
            get;
            set;
        }

        public XPCollection SellingPriceSetupList
        {
            get;
            set;
        }

        public SellingPriceSetup SellingPriceSetup
        {
            get;
            set;
        }

        public Session session
        {
            get;
            set;
        }

        public decimal PercentDiscount
        {
            get;
            set;
        }

        public decimal DiscountAmount
        {
            get;
            set;
        }


        //Declare eventArgs
        StockOutEventArgs stockOutEventArgs = new StockOutEventArgs();

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnStockConfirmedUpdatedEventHandler(object sender, StockOutEventArgs e);

        // Declare the event.
        public event OnStockConfirmedUpdatedEventHandler OnStockConfirmedUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnStockConfirmedUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnStockConfirmedUpdatedEvent != null)
                OnStockConfirmedUpdatedEvent(this, stockOutEventArgs);
        }
  public delegate void OnStockEntryAbortedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnStockEntryAbortedEventHandler OnStockEntryAbortedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnStockEntryAbortedEvent()
        {
            // Raise the event by using the () operator.
            if (OnStockEntryAbortedEvent != null)
                OnStockEntryAbortedEvent(this, new EventArgs());
        }    // Declare the delegate (if using non-generic pattern).
        public delegate void OnExInclusionConfirmedUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnExInclusionConfirmedUpdatedEventHandler OnExInclusionConfirmedUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnExInclusionConfirmedUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnExInclusionConfirmedUpdatedEvent != null)
                OnExInclusionConfirmedUpdatedEvent(this, new EventArgs());
        }

        public string InstanceName
        {
            get;
            set;
        }

        
        public int PageId
        {
            get { return pageId; }
            set
            {
                pageId = value;
            }
        }
        

        public int StockInventoryId
        {
            get;
            set;
        }
        public int WarehouseId
        {
            get;
            set;
        }

        string rootName;
        private int _TransactionId;
        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }

        public bool IsSpecific
        {
            get;
            set;
        }

        public tscrnStockDialog()
        {
            InitializeComponent();
            this.layoutControl1.SetLayoutControlDefaultOptions();
            
         
        }

        static int LastPageId
        {
            get;
            set;
        }

        public void RestoreLayout(string rootName, bool IsRestoreFromCommon = false)
        {
            this.RootName = rootName;
           this.layoutControl1.RestoreLayout(rootName + "." + this.InstanceName + this.PageId.ToString(),  settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
        }
        
        public string RootName
        {
            get { return rootName; }
            set
            {
                rootName = value;
            }
        }

        public int? SubsidiaryAccountId { get; set; }

        public void SaveLayout(string rootName, bool IsSaveToCommon = false)
        {
            this.rootName = rootName;
           this.layoutControl1.SaveLayout(rootName + "." + this.InstanceName+this.PageId.ToString(), settingsFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
        }
        public void LoadRef()
        {
            //this.RestoreLayout();
            //this.RestoreLayout(this.rootName);
            foreach (Control child in this.layoutControl1.Controls)
            {
                // Restore the child's value.
                switch (child.GetType().Name)
                {
                    case "TextBox":
                    case "SimpleButton":
                        Controls.SimpleButton btn = (Controls.SimpleButton)child;
                        btn.ButtonClear();
                        btn.AccessRoleAllowed = AccessRoles.Inventory;
                        btn.LoadButtonDefs(this.InstanceName, this.PageId);
                        break;
                }
            }
            //       string strSQL = "SELECT " +
            //McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStockInventoryLookup) + " FROM StockInventoryLookup WHERE WarehouseId=" + this.WarehouseId + " AND IsForSale=1";
            //       var viewData = new Session().ExecuteQuery(strSQL);
            //       this.xpDataViewStockInventoryLookup.LoadData(viewData);

            //  this.stockInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.StockInventoryLookUp);
        }


        public void LoadRef(SimpleButton button)
        {
            int destId = Convert.ToInt32(button.DestinationPageId);
            int homeId = Convert.ToInt32(button.PageId);
            //this.RestoreLayout();
            this.RestoreLayout(this.rootName);
            foreach (Control child in this.layoutControl1.Controls)
            {
                // Restore the child's value.
                switch (child.GetType().Name)
                {
                    case "TextBox":
                    case "SimpleButton":
                        Controls.SimpleButton btn = (Controls.SimpleButton)child;
                        btn.ButtonClear();
                        btn.AccessRoleAllowed |= AccessRoles.Inventory;
                        if (btn.Name.GetNumberPart() == 0)
                        {
                            //if (button.PageId == 0)
                            //    btn.LoadButtonDefs(this.InstanceName,Convert.ToInt32(btn.PageId));
                            //else
                            //{
                            btn.PageId = destId; // button.DestinationPageId;
                            btn.DestinationPageId = homeId;// button.PageId;
                            btn.Text = "BACK";
                            btn.IsPageGroup = true;
                            // }
                        }
                        else
                            btn.LoadButtonDefs(this.InstanceName, this.PageId);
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

        private void GetQtyOrWeight()
        {
            decimal sellingPrice = 0;
            if (ActiveButton != null)
                if (ActiveButton.Stock != null)
                {
                    xDlgCount dlg = new xDlgCount();
                    dlg.Text += " - " + ActiveButton.Stock.Description;
                    dlg.StockInventoryId = ActiveButton.StockInventoryId;
                    dlg.StockClassId = ActiveButton.StockClassId;
                    dlg.SetDescription(ActiveButton.Stock.Description.Trim() + (ActiveButton.Stock.IsItemTracked ? " SN: " + ActiveButton.SerialNumbers : ""));

                    dlg.SetStockOnHand(ActiveButton.StockInventory.OnHand);
                    if (this.ActiveButton.Stock != null)
                    {
                        decimal addedCost = 0;
                        if (this.ActiveButton.Stock.IsItemTracked)
                        {
                            if (this.ActiveButton.SerialNumbers != null)
                            {
                                dlg.SetUnitCost(Convert.ToDecimal(ActiveButton.UnitCost + ActiveButton.FreightUnitCost));

                                dlg.QtyOrWeight = this.ActiveButton.Quantity;
                                dlg.calcEditQty.EditValue = dlg.QtyOrWeight; ;
                                dlg.calcEditQty.Properties.ReadOnly = true;
                                dlg.calcEditQty.Enabled = false;
                                dlg.IsDoNotGetQuantity = true;


                            }

                        }
                        else
                            dlg.SetUnitCost(Convert.ToDecimal(ActiveButton.UnitCost + ActiveButton.StockInventory.AddedCost));

                    }

                    BuyerDiscount buyerDiscount = null;
                    buyerDiscount = BuyerDiscount.GetByStockClassIdAndBranchId(Convert.ToInt32(ActiveButton.Stock.StockClassId), Enterprise.Controls.Globals.DefaultBranch.BranchId);
                    if (buyerDiscount == null)
                    {
                        buyerDiscount = BuyerDiscount.GetByBuyerIsDealerAndBranchId(Convert.ToBoolean(this.IsDealer), Enterprise.Controls.Globals.DefaultBranch.BranchId);
                        if (buyerDiscount != null)
                        {
                            PercentDiscount = buyerDiscount.DiscountRate;
                            var unitPriceDiscount = (Convert.ToDecimal(ActiveButton.StockInventory.RetailPrice) * buyerDiscount.DiscountRate);
                            // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], Convert.ToDecimal(retailPrice) - unitPriceDiscount);
                            // drs["Discount"] = BuyerDiscount.PercentDiscount * 100;
                            //  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPriceDiscount"], unitPriceDiscount);
                        }

                    }
                    if (IsDealer)
                    {
                        dlg.UnitPrice = ActiveButton.StockInventory.WholesalePrice;
                    }
                    else
                        dlg.UnitPrice = ActiveButton.StockInventory.RetailPrice;
                    if (PercentDiscount > 0)
                        dlg.SetPercentDiscount(PercentDiscount * 100);
                    if (ActiveButton.StockInventory.RetailPrice > 0)
                        dlg.SetRetailPrice(ActiveButton.StockInventory.RetailPrice);
                    dlg.SetUnitPrice();
                   

                    if ((ActiveButton.StockInventory.RetailPrice == 0 && !IsDealer) || !Enterprise.Controls.Globals.IsFrontEndForFood)
                        dlg.IsGetUnitPrice = true;

                    if (ActiveButton.StockInventoryId > 0 && !IsDealer)
                    {
                        if (CustomerId != null)
                            sellingPrice = SellingPrice.GetByCustomerIdAndStockInventory((int)CustomerId, ActiveButton.StockInventory);
                        if (MemberId != null)
                            sellingPrice = SellingPrice.GetByMemberIdAndStockInventory((int)MemberId, ActiveButton.StockInventory);
                        if (BranchId != null)
                            sellingPrice = SellingPrice.GetByBranchIdAndStockInventory((int)BranchId, ActiveButton.StockInventory);
                        if (PersonnelId != null)
                            sellingPrice = SellingPrice.GetByPersonnelIdAndStockInventory((int)PersonnelId, ActiveButton.StockInventory);
                        if (ContactId != null)
                            sellingPrice = SellingPrice.GetByContactIdAndStockInventory((int)ContactId, ActiveButton.StockInventory);
                        if (ProviderId != null)
                            sellingPrice = SellingPrice.GetByProviderIdAndStockInventory((int)ProviderId, ActiveButton.StockInventory);


                        if (sellingPrice != 0)
                            dlg.SetSellingPrice(sellingPrice);
                    }
                    dlg.ShowDialog();
                    if (dlg.DialogResult == DialogResult.OK)
                    {
                        this.ActiveButton.IsIgnoreCost = dlg.IsIgnoreCost;
                        this.ActiveButton.IsTakeOUT = dlg.IsTakeOUT;
                        this.ActiveButton.Quantity = (decimal)dlg.QtyOrWeight;
                        if (dlg.IsGetUnitPrice)
                        {
                            this.ActiveButton.UnitPrice = dlg.UnitPrice;
                            // this.ActiveButton.StockInventory.RetailPrice = Convert.ToDecimal(dlg.UnitPrice);
                        }
                        this.DiscountAmount = dlg.DiscountAmount;
                        this.PercentDiscount = dlg.DiscountPercentage;

                        stockOutEventArgs.StockInventoryId = (int)ActiveButton.StockInventoryId;
                        stockOutEventArgs.Quantity = ActiveButton.Quantity;
                        stockOutEventArgs.UnitPrice = Convert.ToDecimal(dlg.UnitPrice);
                        stockOutEventArgs.DiscountAmount = dlg.DiscountAmount;
                        stockOutEventArgs.PercentDiscount = dlg.DiscountPercentage;
                        stockOutEventArgs.IsTakeOUT = dlg.IsTakeOUT;
                        stockOutEventArgs.IsIgnoreCost = dlg.IsIgnoreCost;
                        stockOutEventArgs.Stock = this.ActiveButton.Stock;
                        stockOutEventArgs.SerialNumbers = this.ActiveButton.SerialNumbers;
                        RaiseOnStockConfirmedUpdatedEvent();
                    }
                    if (ActiveButton.IsOther)
                    {
                        ActiveButton.IsOther = false;
                        ActiveButton.StockInventoryId = 0;
                        ActiveButton.StockInventory = null;
                        ActiveButton.Stock = null;
                    }
                    if (dlg.DialogResult == DialogResult.Cancel)
                        RaiseOnStockEntryAbortedEvent();


                }
        }
  
        
        private void simpleButton_Click(object sender, EventArgs e)
        {
            if (this.ActiveButton != null)
            {
                if (!ActiveButton.IsPageGroup)
                {
                    if (this.ActiveButton.StockInventoryId == 0 && this.ActiveButton.AccountId == null && this.ActiveButton.StockClassId == null && this.ActiveButton.StockCategoryId == null && this.ActiveButton.Text != "N/A")
                    {
                        GetInventorySaleItem();
                    }
                    else
                    {
                        if (ActiveButton.StockInventory != null)
                            ActiveButton.Stock = Stock.GetByStockId(Convert.ToInt32(ActiveButton.StockInventory.StockId));
                    }
                    //             GetQtyOrWeight();
                }
                else
                {
                    //if (this.PageId == ActiveButton.DestinationPageId)
                    //{
                    if (ActiveButton.StockClassId != null)
                    {
                        if (dlg != null)
                            if (dlg.StockClassId != ActiveButton.StockClassId)
                                dlg = null;

                        GetInventorySaleItem(stockClassId: ActiveButton.StockClassId);

                    }
                    else if (ActiveButton.StockCategoryId != null)
                    {
                        if (dlg != null)
                            if (dlg.StockCategoryId != ActiveButton.StockCategoryId)
                                dlg = null;
                      
                        GetInventorySaleItem(stockCategoryId: ActiveButton.StockCategoryId);

                    }
                    //}
                    else if (ActiveButton.IsPageGroup)
                    {
                        this.PageId = Convert.ToInt32(ActiveButton.DestinationPageId);
                        if (this.pageId == 0)
                            this.LoadRef();
                        else
                            this.LoadRef(ActiveButton);
                    }
                }

                if (this.ActiveButton.StockInventory != null)
                {
                    this.ActiveButton.UnitCost = ActiveButton.StockInventory.UnitCost;
                   
                    if (ActiveButton.Stock != null)
                        if (ActiveButton.Stock.IsItemTracked)
                        {
                            decimal unitPrice = 0;
                            decimal unitCost = 0;

                            int itemCount = 0;
                            var serialNumbers = ""; // gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                            decimal freightCost = 0;

                            ActiveButton.SerialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock: ActiveButton.Stock, StockInventoryId: ActiveButton.StockInventory.StockInventoryId, serialNumbers: serialNumbers, itemCount: out itemCount, unitPrice: out unitPrice, unitCost: out unitCost, freightCost: out freightCost);

                            //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                            ActiveButton.Quantity = itemCount;
                            ActiveButton.UnitPrice = unitPrice;
                            ActiveButton.UnitCost = unitCost;
                            ActiveButton.FreightUnitCost = freightCost;
                            //ActiveButton.AverageUnitCost = 


                            //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                            //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                            //if (this.currentBranch != null)
                            //    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                        }
                }
                GetQtyOrWeight();
            }
        }



        private void assignProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //   var control = sender ;
            xdlgStockInventory dlg = new Enterprise.Controls.xdlgStockInventory();
            dlg.WarehouseId = Globals.DefaultBranch.WarehouseId;
            dlg.LoadData();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                if (ActiveButton != null)
                {
                    ActiveButton.StockInventoryId = (int)dlg.StockInventoryId;
                    ActiveButton.SaveButtonDefs(this.InstanceName, this.PageId);
                }
            }
        }

        public SimpleButton ActiveButton;
        private void stock00_Enter(object sender, EventArgs e)
        {
            ActiveButton = sender as SimpleButton;
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActiveButton.ClearAssignment(this.InstanceName);
        }


        private void assignColorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                this.ActiveButton.ButtonColor = dlg.Color;
                this.ActiveButton.SetButtonBackColor(dlg.Color, this.InstanceName);
            }
        }

        private void assignBackColor2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ColorDialog dlg = new ColorDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                this.ActiveButton.ButtonColor = dlg.Color;
                this.ActiveButton.SetButtonBackColor2(dlg.Color, this.InstanceName);

            }
        }

        private void assignOtherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ActiveButton.SetAsOtherStocks(this.InstanceName, this.pageId);
        }


        int pageId = 0;
        private void byStockToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Dialogs.xdlgStockClass dlg = new Dialogs.xdlgStockClass();
            dlg.LoadData();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                if (ActiveButton != null)
                {
                    // ActiveButton.StockInventoryId = (int)dlg.StockInventoryId;
                    ActiveButton.IsPageGroup = true;
                    ActiveButton.Text = dlg.ClassName;
                    ActiveButton.StockClassId = dlg.StockClassId;
                    ActiveButton.SaveButtonDefs(pageId, dlg.StockClassId, dlg.ClassName, this.InstanceName);
                }
            }
        }

        public void LoadButtons(int stockClassId)
        {
            using (McREAD.Utilities.MoreFunctions.BeginSuspendlock(this.layoutControl1))
            {
                     Globals.CurrentStockClassId = stockClassId;
                Globals.CurrentWarehouseId = Globals.DefaultBranch.WarehouseId;

                foreach (StockInventory stockInv in Globals.StockInventoryList)
                {
                    Stock stock = (Stock)Globals.StockList.Lookup(Convert.ToInt32(stockInv.StockId));
                    if (stock != null)
                        if (stock.StockClassId == stockClassId)
                        {
                            foreach (Control child in this.layoutControl1.Controls)
                            {
                                if (child is Controls.SimpleButton)
                                {
                                    Controls.SimpleButton btn = (Controls.SimpleButton)child;
                                    if (!btn.IsAlreadyAssigned && !btn.IsPageGroup)
                                    {
                                        btn.LoadButtonDefsFromStockInventoryId(stockInv.StockInventoryId);
                                        btn.IsAlreadyAssigned = true;
                                        btn.Enabled = true;

                                        btn = null;
                                        break;
                                    }
                                }

                            }
                        }
                }

                foreach (Control child in this.layoutControl1.Controls)
                {
                    if (child is Controls.SimpleButton)
                    {
                        Controls.SimpleButton btn = (Controls.SimpleButton)child;
                        if (!btn.IsAlreadyAssigned && !btn.IsPageGroup)
                        {
                            btn.Visible = false;
                            btn.Enabled = false;

                            btn.Invalidate();

                            // break;
                        }
                    }

                }

            }

        }

        private void layoutControl1_ShowCustomization(object sender, EventArgs e)
        {
            //this.layoutControl1.   this.SuspendLayout();
            foreach (Control child in this.layoutControl1.Controls)
            {
                // Restore the child's value.
                switch (child.GetType().Name)
                {
                    case "TextBox":
                    case "SimpleButton":
                        Controls.SimpleButton btn = (Controls.SimpleButton)child;
                        if (!btn.Visible)
                            btn.Visible = true;
                        break;
                }
            }
            this.layoutControl1.Refresh();
        }
        int counter = 0;
        private void layoutControl1_Paint(object sender, PaintEventArgs e)
        {
            counter++;
        }

        public void ClearButtons(string btnName)
        {
            foreach (Control child in this.layoutControl1.Controls)
            {
                if (child is Controls.SimpleButton)
                {
                    Controls.SimpleButton btn = (Controls.SimpleButton)child;
                    if (btn.Name != btnName)
                        btn.ButtonClear();
                    btn = null;
                }

            }
        }

        int nPage = 0;

        private void byPageNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveButton != null)
            {
                string buttonCaption = "Page " + ActiveButton.DestinationPageId.ToString();
                FormHelper.InputBox("Button Caption", "Enter Button Caption", ref buttonCaption);

                // this.PageId = ButtonAssignment.GetLastPageId()+1;
                // ActiveButton.StockInventoryId = (int)dlg.StockInventoryId;
                ActiveButton.DestinationPageId = ButtonAssignment.GetLastPageId() + 1;
                ActiveButton.IsPageGroup = true;
                ActiveButton.Text = buttonCaption;
                ActiveButton.StockClassId = null;
                //ActiveButton.PageId = this.PageId;
                ActiveButton.SaveButtonDefs(this.InstanceName, Convert.ToInt32(this.PageId));
            }
     
        
        }

        private void GetInventorySaleItem(int? stockClassId = null, int? stockCategoryId = null, int? stockFamilyId = null)
        {
          
            if (dlg == null)
            {
                dlg = new Enterprise.Controls.xdlgStockInventory();

                dlg.WarehouseId = Globals.DefaultBranch.WarehouseId;
                if (stockClassId != null)
                {
                    dlg.StockClassId = stockClassId;
                    if (SellingPriceSetupList != null)
                        foreach (SellingPriceSetup sellingPriceSetup in SellingPriceSetupList)
                            if (sellingPriceSetup.StockClassId != null)
                                if (sellingPriceSetup.StockClassId == stockClassId)
                                {
                                    dlg.PercentDiscount = sellingPriceSetup.PercentageDiscountFromSRP;
                      
                                }
                }
                if (stockCategoryId != null)
                {
                    dlg.StockCategoryId = stockCategoryId;
                    if (SellingPriceSetupList != null)
                        foreach (SellingPriceSetup sellingPriceSetup in SellingPriceSetupList)
                            if (sellingPriceSetup.StockCategoryId != null)
                                if (sellingPriceSetup.StockCategoryId == stockCategoryId)
                                {
                                    dlg.PercentDiscount = sellingPriceSetup.PercentageDiscountFromSRP;
                                }
                }
                if (stockFamilyId != null)
                    dlg.StockFamilyId = stockFamilyId;

                if (SellingPriceSetupList==null)
                {
                    if (SellingPriceSetup != null)
                        dlg.PercentDiscount = SellingPriceSetup.PercentageDiscountFromSRP;
                }

                PercentDiscount = dlg.PercentDiscount;

                dlg.LoadData();
            }

            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                ActiveButton.StockInventoryId = (int)dlg.StockInventoryId;
                this.StockInventoryId = (int)ActiveButton.StockInventoryId;
                ActiveButton.StockInventory = StockInventory.GetByInventoryId((int)this.StockInventoryId);
                ActiveButton.StockInventory.WholesalePrice = dlg.SelectedDiscountedPrice;
                ActiveButton.Stock = Stock.GetByStockId(Convert.ToInt32(ActiveButton.StockInventory.StockId));
                this.Text = ActiveButton.Stock.ShortDescription;
                ActiveButton.IsOther = true;
                //this.ToolTip = stock.Description;
                // stock = null;
                // if (btn.Image != null)
                //     this.BackgroundImage = McREAD.Utilities.CFunctions.ConvertToImage(btn.Image);
                //if (btn.HotKey != 0)
                //    this.HotKey = btn.HotKey;

            }
            dlg.Dispose();
            dlg = null;
        }

        private void byStockCategoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dialogs.xdlgStockCategory dlg = new Dialogs.xdlgStockCategory();
            dlg.LoadData();
            dlg.ShowDialog();
            if (dlg.DialogResult == DialogResult.OK)
            {
                if (ActiveButton != null)
                {
                    // ActiveButton.StockInventoryId = (int)dlg.StockInventoryId;
                    ActiveButton.IsPageGroup = true;
                    ActiveButton.Text = dlg.CategoryName;
                    ActiveButton.StockCategoryId = dlg.StockCategoryId;
                    ButtonAssignment btn = ButtonAssignment.GetByButtonByNameAndBranchIdAndPageIdAndInstanceName(ActiveButton.Name.ToString(), this.InstanceName,Enterprise.Controls.Globals.DefaultBranch.BranchId, this.pageId);
                    if (btn == null)
                    {
                        btn = new ButtonAssignment();
                        btn.CompoundKey1.ButtonName = ActiveButton.Name;
                        btn.CompoundKey1.InstanceName = this.InstanceName;
                        btn.CompoundKey1.BranchId = Enterprise.Controls.Globals.DefaultBranch.BranchId;
                        btn.CompoundKey1.PageId = this.pageId;
                    }

                    btn.CategoryName = dlg.CategoryName;
                    btn.StockCategoryId = dlg.StockCategoryId;
                    btn.StockInventoryId = null;
                    //btn.PageId = pageId;
                    btn.Save();

                   // ActiveButton.SaveButtonDefs(pageId, dlg.StockCategoryId, dlg.CategoryName);
                }
            }
        }


        //public void FontGrow()
        //{
        //    this.gridView1.GridFontGrowOrShrink();

        //}
        //public void FontShrink()
        //{
        //    this.gridView1.GridFontGrowOrShrink(false);
        //}



        //public void FontGrow(GridHitInfo hitInfo)
        //{
        //    this.gridView1.GridFontGrowOrShrink(hitInfo);
        //}
        //public void FontShrink(GridHitInfo hitInfo)
        //{
        //    this.gridView1.GridFontGrowOrShrink(hitInfo, false);
        //}
        //public void ChangeFont(GridHitInfo hitInfo)
        //{
        //    FontDialog fontDlg = new FontDialog();
        //    fontDlg.Font = this.gridView1.Appearance.Row.Font;
        //    fontDlg.ShowApply = true;
        //    fontDlg.ShowEffects = true;
        //    fontDlg.FontMustExist = true;
        //    fontDlg.AllowSimulations = true;
        //    fontDlg.ShowDialog();
        //    //McREAD.Utilities.CFunctions.SaveAppearanceLayoutToXML(this, this.gridView1);

        //}

        private void setFontToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void fontGrowOrShrinkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveButton != null)
                ActiveButton.FontGrowOrShrink(this.InstanceName,true);
        }

        private void bySelectedStockToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void fontShrinkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveButton != null)
                ActiveButton.FontGrowOrShrink(this.InstanceName, false);
        }

        private void stock00_MouseHover(object sender, EventArgs e)
        {
            ActiveButton = sender as SimpleButton;

        }

        private void changeCaptionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveButton != null)
            {

                string buttonCaption = ActiveButton.Text;
                FormHelper.InputBox("Button Caption", "Enter Button Caption", ref buttonCaption);
               
                ActiveButton.Text = buttonCaption;
                ActiveButton.ChangeCaption(buttonCaption, this.InstanceName);

            }


        }

        static xdlgStockInventory dlg;
        private void tscrnStockDialog_Load(object sender, EventArgs e)
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                dlg = new Enterprise.Controls.xdlgStockInventory();
                dlg.IsGetPermission = false;
                dlg.WarehouseId = Globals.DefaultBranch.WarehouseId;

                dlg.LoadData();
            }
        }

        private void thisButtonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ActiveButton != null)
                ActiveButton.ChangeFont(this.InstanceName);
        }

        private void allButtonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FontDialog fontDlg = new FontDialog();
            fontDlg.Font = ActiveButton.Appearance.Font;
            fontDlg.ShowApply = true;
            fontDlg.ShowEffects = true;
            fontDlg.FontMustExist = true;
            fontDlg.AllowSimulations = true;
            if (fontDlg.ShowDialog() == DialogResult.OK)
                foreach (Control child in this.layoutControl1.Controls)
                {
                    // Restore the child's value.
                    switch (child.GetType().Name)
                    {
                        case "TextBox":
                        case "SimpleButton":
                            Controls.SimpleButton btn = (Controls.SimpleButton)child;
                            btn.SetFont(fontDlg.Font, InstanceName, fontDlg.Color);
                            break;
                    }
                }
        }

        private void thisButtonToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            ColorDialog colordlg = new ColorDialog();
            if (colordlg.ShowDialog() == DialogResult.OK)
            {

                this.ActiveButton.ButtonColor = colordlg.Color;
                this.ActiveButton.SetButtonBackColor(colordlg.Color, this.InstanceName);
            }
        }

        private void allButtonsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            ColorDialog colordlg = new ColorDialog();
            if (colordlg.ShowDialog() == DialogResult.OK)
            {
                foreach (Control child in this.layoutControl1.Controls)
                {
                    // Restore the child's value.
                    switch (child.GetType().Name)
                    {
                        case "TextBox":
                        case "SimpleButton":
                            Controls.SimpleButton btn = (Controls.SimpleButton)child;
                            btn.ButtonColor = colordlg.Color;
                            btn.SetButtonBackColor(colordlg.Color, this.InstanceName);
                            break;
                    }
                }
            }
           
        }

        private void contextMenuStrip1_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void layoutControl1_MouseDown(object sender, MouseEventArgs e)
        {

        }

        private void tscrnStockDialog_MouseDown(object sender, MouseEventArgs e)
        {

        }
    }
}

