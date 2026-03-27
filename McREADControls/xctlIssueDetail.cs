using DevExpress.Data.Filtering;
using DevExpress.DocumentServices.ServiceModel.DataContracts;
using DevExpress.Utils.Menu;
using DevExpress.Xpo;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Enterprise.Controls.DerivedClasses;
using Enterprise.Controls.Helpers;
using Enterprise.Types.Generated.XPO.Coop;
//using xdb= Enterprise.DB;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Enterprise.Controls
{
    public partial class xctlIssueDetail : DevExpress.XtraEditors.XtraUserControl
    {
        private stockItem _StockItem;
        private int _LastInventoryId;
        private int _LastStockId;
        private StockConversionDetail _WholesaleToRetail;
        private int _CompanyId;
        private bool _IsSaleTransaction;
        private StockIssuanceDetail stockIssuanceDetail;
        private DeliveryDetail stockDeliveryDetail;
        private Package package;
        private StockIssuanceDetail issue;
        private DeliveryDetail DRStock;
        private PurchaseReturnDetail purchaseReturnDetail;
        private StockRequestDetail SRDetail;

        #region "event handlers"
        public delegate void OnStockItemSelectedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnStockItemSelectedEventHandler OnStockItemSelectedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnStockItemSelectedEvent()
        {
            // Raise the event by using the () operator.
            if (OnStockItemSelectedEvent != null)
                OnStockItemSelectedEvent(this, new EventArgs());
        }

        #endregion "event handlers"



        #region "destination entity"

        private Nullable<int> _ProviderId;
        private Nullable<int> _PersonnelId;
        private Nullable<int> _ContactId;
        private Nullable<int> _CustomerId;
        private bool _IsDRToPersonnel;
        private bool _IsDRToSupplier;
        private bool _IsDRToCustomer;
        private bool _IsDRToContact;
        private bool _IsDRToBranch;
        private bool _IsDRToMember;
        private bool _IsDRToClient;
        private bool _IsDRToSubsidiary;
        private int? _HostBranchId;
        private bool _IsDRToDepartment;
        private bool _IsDRToDivision;
        private bool _IsDRToSection;

        public Nullable<int> PersonnelId
        {
            get { return _PersonnelId; }
            set
            {
                _PersonnelId = value;
            }
        }

        public Nullable<int> ProviderId
        {
            get { return _ProviderId; }
            set
            {
                _ProviderId = value;
            }
        }

        public Nullable<int> ContactId
        {
            get { return _ContactId; }
            set
            {
                _ContactId = value;
            }
        }
       

        public int? ClientId
        { get; set; }

        public Nullable<int> CustomerId
        {
            get { return _CustomerId; }
            set
            {
                _CustomerId = value;
            }
        }

        public int? CostCenterId
        {
            get;
            set;
        }
        public int? BranchId { get; set; }
        public int? MemberId { get; set; }
        public int? DepartmentId { get; set; }
        public int? DivisionId { get; set; }
        public int? SectionId { get; set; }

        public int? SubsidiaryAccountId { get; set; }

        public bool IsDRToBranch
        {
            get { return _IsDRToBranch; }
            set
            {
                _IsDRToBranch = value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToSupplier = !value;
                _IsDRToClient = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = !value;
                _IsDRToSection = !value;
            }
        }
        public bool IsDRToMember
        {
            get { return _IsDRToMember; }
            set
            {
                _IsDRToBranch = !value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToSupplier = !value;
                _IsDRToClient = !value;
                _IsDRToMember = value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = !value;
                _IsDRToSection = !value;
            }
        }
        public bool IsDRToContact
        {
            get { return _IsDRToContact; }
            set
            {
                _IsDRToBranch = !value;
                _IsDRToContact = value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToSupplier = !value;
                _IsDRToClient = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = !value;
                _IsDRToSection = !value;
            }
        }
        public bool IsDRToCustomer
        {
            get { return _IsDRToCustomer; }
            set
            {
                _IsDRToBranch = !value;
                _IsDRToCustomer = value;
                _IsDRToContact = !value;
                _IsDRToPersonnel = !value;
                _IsDRToSupplier = !value;
                _IsDRToClient = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = !value;
                _IsDRToSection = !value;
            }
        }


        public bool IsDRToSupplier
        {
            get { return _IsDRToSupplier; }
            set
            {
                _IsDRToSupplier = value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToBranch = !value;
                _IsDRToClient = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = !value;
                _IsDRToSection = !value;
            }
        }

        public bool IsDRToSubsidiary
        {
            get { return _IsDRToSubsidiary; }
            set
            {
                _IsDRToSupplier = !value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToPersonnel = !value;
                _IsDRToBranch = !value;
                _IsDRToClient = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = !value;
                _IsDRToSection = !value;
            }
        }
        public bool IsDRToPersonnel
        {
            get { return _IsDRToPersonnel; }
            set
            {
                _IsDRToPersonnel = value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToSupplier = !value;
                _IsDRToBranch = !value;
                _IsDRToClient = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = !value;
                _IsDRToSection = !value;
            }
        }
        public bool IsDRToClient
        {
            get { return _IsDRToClient; }
            set
            {
                _IsDRToPersonnel = !value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToSupplier = !value;
                _IsDRToBranch = !value;
                _IsDRToClient = value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = !value;
                _IsDRToSection = !value;
            }
        }

        public bool IsDRToDepartment
        {
            get { return _IsDRToDepartment; }
            set
            {
                _IsDRToPersonnel = !value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToSupplier = !value;
                _IsDRToBranch = !value;
                _IsDRToClient = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = value;
                _IsDRToDivision = !value;
                _IsDRToSection = !value;
            }
        }

        public bool IsDRToDivision
        {
            get { return _IsDRToDivision; }
            set
            {
                _IsDRToPersonnel = !value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToSupplier = !value;
                _IsDRToBranch = !value;
                _IsDRToClient = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = value;
                _IsDRToSection = !value;
            }
        }

        public bool IsDRToSection
        {
            get { return _IsDRToSection; }
            set
            {
                _IsDRToPersonnel = !value;
                _IsDRToContact = !value;
                _IsDRToCustomer = !value;
                _IsDRToSupplier = !value;
                _IsDRToBranch = !value;
                _IsDRToClient = !value;
                _IsDRToMember = !value;
                _IsDRToSubsidiary = !value;
                _IsDRToDepartment = !value;
                _IsDRToDivision = !value;
                _IsDRToSection = value;
            }
        }

        #endregion "destination entity"



        StockInventory stockInventory;
        //StockIssuanceDetail stockIssuanceDetail;
        Stock stock;
        //VoucherDetail voucherDetail;
        private DataViewRecord stockInvDr;

        public bool IsBundleMode
        {
            get;
            set;
        }

        public bool IsEditMode
        {
            get;
            set;
        }

        public string formName
        {
            get;
            set;
        }
        //  
        #region "Buyer Info"

        Provider currentProvider;
        Personnel currentPersonnel;
        Contact currentContact;
        Branch currentBranch;
        Member currentMember;
        Customer currentCustomer;
        public Customer CurrentCustomer
        {
            get { return currentCustomer; }
            set
            {
                currentCustomer = value;
            }
        }


        public Member CurrentMember
        {
            get { return currentMember; }
            set
            {
                currentMember = value;
            }
        }


        public Branch CurrentBranch
        {
            get { return currentBranch; }
            set
            {
                currentBranch = value;
            }
        }


        public Contact CurrentContact
        {
            get { return currentContact; }
            set
            {
                currentContact = value;
            }
        }

        public Personnel CurrentPersonnel
        {
            get { return currentPersonnel; }
            set
            {
                currentPersonnel = value;
            }
        }

        public Provider CurrentProvider
        {
            get { return currentProvider; }
            set
            {
                currentProvider = value;
            }
        }

        bool isTaxInclude;

        public bool IsTaxInclude
        {
            get { return isTaxInclude; }
            set
            {
                isTaxInclude = value;
            }
        }

        #endregion



        public bool IsIgnoreCost
        {
            get;
            set;
        }
        public int WarehouseID
        {
            get;
            set;
        }
        public bool IsSaleTransaction
        {
            get { return _IsSaleTransaction; }
            set
            {
                _IsSaleTransaction = value;
            }
        }

        public bool IsStockDelivery
        {
            get;
            set;
        }

        public int CompanyId
        {
            get { return _CompanyId; }
            set
            {
                _CompanyId = value;
            }
        }


        private int _TransactionId;
        public int TransactionId
        {
            get { return _TransactionId; }
            set
            {
                _TransactionId = value;
            }
        }


        public bool IsByStockReceipt
        {
            get;
            set;
        }

        public DateTime TransactionDate
        {
            get;
            set;
        }

        // Declare the delegate (if using non-generic pattern).
        public delegate void OnIssueItemUpdatedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnIssueItemUpdatedEventHandler OnIssueItemUpdatedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnIssueItemUpdatedEvent()
        {
            // Raise the event by using the () operator.
            if (OnIssueItemUpdatedEvent != null)
                OnIssueItemUpdatedEvent(this, new EventArgs());
        }
        // Declare the delegate (if using non-generic pattern).
        public delegate void OnIssuanceDetailSavedEventHandler(object sender, EventArgs e);

        // Declare the event.
        public event OnIssuanceDetailSavedEventHandler OnIssuanceDetailSavedEvent;

        // Wrap the event in a protected virtual method
        // to enable derived classes to raise the event.
        protected virtual void RaiseOnIssuanceDetailSavedEvent()
        {
            // Raise the event by using the () operator.
            if (OnIssuanceDetailSavedEvent != null)
                OnIssuanceDetailSavedEvent(this, new EventArgs());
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

        private double _TotalPrice;
        public double TotalPrice
        {
            get { return _TotalPrice; }
            set
            {
                _TotalPrice = value;
            }
        }

        private int _TotalItems;
        public int TotalItems
        {
            get { return _TotalItems; }
            set
            {
                _TotalItems = value;
            }
        }
        private double _Discount;
        public double Discount
        {
            get { return _Discount; }
            set
            {
                _Discount = value;

            }
        }

        public double TotalFreightInCost
        {
            get; set;
        }

        public StockConversionDetail wholesaleToRetail
        {
            get { return _WholesaleToRetail; }
            set
            {
                _WholesaleToRetail = value;
            }
        }

        public int LastInventoryId
        {
            get { return _LastInventoryId; }
            set
            {
                _LastInventoryId = value;
            }
        }

        public int LastStockId
        {
            get { return _LastStockId; }
            set
            {
                _LastStockId = value;
            }
        }


        public stockItem StockItem
        {
            get { return _StockItem; }
            set
            {
                _StockItem = value;
            }
        }

        public bool IsStockRequest
        {
            get; set;
        }

        public List<VoucherAdjustDetail> AdjustItems
        { get; set; }

        public int IssuanceTypeId
        {
            get;
            set;
        }



        public xctlIssueDetail()
        {
            InitializeComponent();
            this.gridControl1.SetDefaultOptions(this, this.gridView1);

            // this.xpDataViewStockInventory1.PopulateProperties();
            this.gridView1.SourceViewName = this.ParentForm != null ? this.ParentForm.Name + "." : string.Empty + this.Name;
            //gridView1.CustomRowCellEdit += (s, e) =>
            //{
            //    if (e.Column.FieldName == "InventoryId")
            //    {
            //        GridView view = s as GridView;
            //        //bool actionsAvailable = Convert.ToBoolean(view.GetRowCellValue(e.RowHandle, "Mark"));
            //        e.RepositoryItem = CurrentBranch != null ? repositoryItemMcSearchLookUpEditInv2 : repositoryItemMcSearchLookUpEditInv;
            //    }
            //};
        }

        private string fname;
        public void LoadRef()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                // fname = this.Parent.Name + this.Name + this.repositoryItemSearchLookUpEdit1View.Name.ToString();

                // this.stockInventoryLookUpTableAdapter.Fill(this.enterpriseDataset.StockInventoryLookUp);
                this.StockItem = new stockItem();
                this.colUnitCost.OptionsColumn.AllowEdit = true;
                this.xpDataViewPackage1.LoadData();
                string strWhere = "";
                if (!Globals.IsAllowNegativeInventory)
                    strWhere = " AND OnHand > 0";

                this.xpDataViewStockInventory1.WhereClause = "WarehouseId=" + Enterprise.Controls.Globals.DefaultBranch.WarehouseId + strWhere;

                this.xpDataViewStockInventory1.LoadData();
                this.xpDataViewStockInventory2.WhereClause = "WarehouseId=" + Enterprise.Controls.Globals.DefaultBranch.WarehouseId + strWhere;
                this.xpDataViewStockInventory2.LoadData2();

                // this.packageTableAdapter.Fill(this.enterpriseDataset.Package);
                //  this.packageTypeTableAdapter.Fill(this.enterpriseDataset.PackageType);
            }
        }

        public void SetLookUpDataSource(bool IsByStockReceipts)
        {
            IsByStockReceipt = IsByStockReceipts;

            if (IsByStockReceipts)
            {
                gridView1.Columns["InventoryId"].ColumnEdit = repositoryItemMcSearchLookUpEditInv2;
                // this.colInventoryId.ColumnEdit = this.repositoryItemMcSearchLookUpEditInv2;

                //    this.repositoryItemLookUpEditInvLookUp.DataSource = this.xpDataViewStockInventory2;
                //    this.repositoryItemLookUpEditInvLookUp.Columns.Clear();
                //    this.repositoryItemSearchLookUpEdit1View.Columns.Clear();
                //    this.repositoryItemMcSearchLookUpEditInv.DataSource = this.xpDataViewStockInventory2;
                //    this.repositoryItemMcSearchLookUpEditInv.PopulateViewColumns();
                //    this.repositoryItemMcSearchLookUpEditInv.PopulateViewColumns();

                //    foreach (var info in McREAD.Utilities.MoreFunctions.GetLookUpColumnInfo(this.xpDataViewStockInventory2))
                //        if (info != null)
                //            this.repositoryItemLookUpEditInvLookUp.Columns.Add(info);

                //    foreach (GridColumn info in McREAD.Utilities.MoreFunctions.GetGridColumns(this.xpDataViewStockInventory2))
                //        if (info != null)
                //            this.repositoryItemSearchLookUpEdit1View.Columns.Add(info);



            }
            else
            {
                gridView1.Columns["InventoryId"].ColumnEdit = repositoryItemMcSearchLookUpEditInv;

                //    // this.colInventoryId.ColumnEdit = this.repositoryItemMcSearchLookUpEditInv;
                //    this.repositoryItemLookUpEditInvLookUp.DataSource = this.xpDataViewStockInventory1;
                //    this.repositoryItemMcSearchLookUpEditInv.DataSource = this.xpDataViewStockInventory1;
                //    this.repositoryItemMcSearchLookUpEditInv.PopulateViewColumns();


                //    repositoryItemLookUpEditInvLookUp.Columns.Clear();
                //    this.repositoryItemSearchLookUpEdit1View.Columns.Clear();

                //    foreach (var info in McREAD.Utilities.MoreFunctions.GetLookUpColumnInfo(this.xpDataViewStockInventory1))
                //        if (info != null)
                //            this.repositoryItemLookUpEditInvLookUp.Columns.Add(info);


                //    foreach (GridColumn info in McREAD.Utilities.MoreFunctions.GetGridColumns(this.xpDataViewStockInventory1))
                //        if (info != null)
                //            this.repositoryItemSearchLookUpEdit1View.Columns.Add(info);

            }

        }

        private void repositoryItemLookUpEditPackageType_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit lokup = sender as LookUpEdit;
            this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(lokup.EditValue));
            DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
            if (this.enterpriseDataset.Package.Rows.Count == 1)
            {
                DataRow dr = this.enterpriseDataset.Package.Rows[0];
                if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() == drTrans["UnitOfMeasure"].ToString().Trim())
                    drTrans["PackageId"] = dr["PackageId"];
            }
            else if (this.enterpriseDataset.Package.Rows.Count > 1)
            {
                //delete if UoM is different from Package UoM
                if (this.enterpriseDataset.Package.Rows[0]["UnitOfMeasure"].ToString().Trim() != drTrans["UnitOfMeasure"].ToString().Trim())
                {
                    // this.enterpriseDataset.Package.Rows[0].Delete();
                }


            }

        }

        public void RestoreLayout(string name, bool IsRestoreFromCommon = false)
        {
            formName = name;
            if (IsBundleMode)
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);
            else
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsRestoreFromCommon: IsRestoreFromCommon);

            // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.repositoryItemSearchLookUpEditInventoryView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.repositoryItemSearchLookUpEditStockView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }

        public void SaveLayout(string name, bool IsSaveToCommon = false)
        {
            formName = name;
            if (IsBundleMode)
                McREAD.Utilities.CFunctions.SaveLayoutToXML(name + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);
            else
                McREAD.Utilities.CFunctions.SaveLayoutToXML(name + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder, IsSaveToCommon: IsSaveToCommon);

            // McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.repositoryItemSearchLookUpEditInventoryView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            // McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.repositoryItemSearchLookUpEditStockView, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);


        }

        ////public void SaveLayout(string nameSpace)
        ////{
        ////    McREAD.Utilities.CFunctions.SaveLayoutToXML(nameSpace + this.Name + this.gridView1.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        ////}

        ////public void RestoreLayout(string nameSpace)
        ////{
        ////    McREAD.Utilities.CFunctions.RestoreLayoutFromXML(nameSpace + this.Name + this.gridView1.Name, this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
        ////}
        public void LoadInventory(int warehouseID = 0)
        {
            if (warehouseID == 0)
                warehouseID = this.WarehouseID;
            this.xpDataViewStockInventory1.WhereClause = " WarehouseID=" + warehouseID + " AND IsActive=1";
            this.xpDataViewStockInventory1.LoadData();
        }
        private void gridView1_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["OrderNumber"]) == null)
            {
                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["OrderNumber"], gridView1.GetFocusedDataSourceRowIndex());
            }

            switch (e.Column.Name)
            {
                case "colInventoryId":
                    {
                        // var tockInvDr = this.repositoryItemSearchLookUpEdit1View..GetFocusedRow();
                        // MessageBox.Show(Convert.ToString(e.Value));
                        if (stockInvDr != null)
                        {
                            var uc = Convert.ToDecimal(stockInvDr["UnitCost"]);
                            if (stockInvDr["UnitOfMeasure"] != null)
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitOfMeasure"], Convert.ToString(stockInvDr["UnitOfMeasure"]));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"], stockInvDr["UnitCost"]);
                            if (!Convert.IsDBNull(stockInvDr["RetailPrice"]))
                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"], stockInvDr["RetailPrice"]);
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockId"], stockInvDr["StockId"]);
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["PackageId"], stockInvDr["PackageId"]);

                            //if (!Convert.IsDBNull(stockInvDr["StockId"]))
                            //{
                            //    gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["Description"], Stock.GetByStockId(Convert.ToInt32(stockInvDr["StockId"])).Description);
                            //}

                            if (IsByStockReceipt)
                                if (stockInvDr["StockReceiptDetailId"] != null)
                                    if (!Convert.IsDBNull(stockInvDr["StockReceiptDetailId"]))
                                        if (stockInvDr["StockReceiptDetailId"] != null)
                                            if (!Convert.IsDBNull(stockInvDr["StockReceiptDetailId"]))
                                                gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["StockReceiptDetailId"], Convert.ToInt32(stockInvDr["StockReceiptDetailId"]));




                        }
                    }

                    break;
                case "colQuantity":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]));
                        if (!IsNull)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));

                            // var currentRow = gridView1.GetFocusedDataRow();
                            // Enterprise.Controls.Globals.ComputePrice(currentRow);

                            var qty = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]);
                            var unitPrice = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]);

                            if (!Convert.IsDBNull(qty))
                            {
                                if (this.currentBranch != null)
                                {
                                    int invId = Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["InventoryId"]));
                                    if (stockInventory != null)
                                    {
                                        if (stockInventory.StockInventoryId != invId)
                                        {
                                            stockInventory = StockInventory.GetByInventoryId(invId);
                                        }
                                    }
                                    else
                                        stockInventory = StockInventory.GetByInventoryId(invId);

                                    var curr_stock = Stock.GetByStockId(stockInventory.StockId);
                                    if (!curr_stock.IsItemTracked)
                                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(Convert.ToDecimal(qty) * (decimal)stockInventory.AddedCost, 2));
                                }
                            }
                        }
                    }
                    break;
                case "colUnitCost":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                        if (!IsNull)
                        {
                            //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));

                            // var currentRow = gridView1.GetFocusedDataRow();
                            // Enterprise.Controls.Globals.ComputePrice(currentRow);

                            var qty = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]);
                            var unitPrice = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]);

                            if (!Convert.IsDBNull(qty))
                            {
                                if (this.currentBranch != null)
                                {
                                    int invId = Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["InventoryId"]));
                                    if (stockInventory != null)
                                    {
                                        if (stockInventory.StockInventoryId != invId)
                                        {
                                            stockInventory = StockInventory.GetByInventoryId(invId);
                                        }
                                    }
                                    else
                                        stockInventory = StockInventory.GetByInventoryId(invId);

                                    var curr_stock = Stock.GetByStockId(stockInventory.StockId);
                                    if (!curr_stock.IsItemTracked)
                                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(Convert.ToDecimal(qty) * (decimal)stockInventory.AddedCost, 2));
                                }
                            }
                        }
                    }
                    break;
                case "colUnitPrice":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                        if (!IsNull)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            //gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));
                            //currentRow = gridView1.GetFocusedDataRow(); 
                            //currentRow = gridView1.GetFocusedDataRow();

                            // DataRow currentRow = gridView1.GetFocusedDataRow();
                            // Enterprise.Controls.Globals.ComputePrice(currentRow);
                        }
                    }
                    break;



                case "colRetailPrice":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));
                        if (!IsNull)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"], Convert.ToDecimal(Convert.ToDecimal(e.Value) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["TotalCost"], Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])) * Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]))));
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Discount"]))));
                            //currentRow = gridView1.GetFocusedDataRow(); 
                            //currentRow = gridView1.GetFocusedDataRow();

                            // DataRow currentRow = gridView1.GetFocusedDataRow();
                            // Enterprise.Controls.Globals.ComputePrice(currentRow);
                        }
                    }
                    break;

                case "colDiscount":
                    {
                        Boolean IsNull = Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"]));
                        if (!IsNull)
                        {
                            gridView1.SetRowCellValue(e.RowHandle, gridView1.Columns["NetPrice"], Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["TotalPrice"])) - Convert.ToDecimal(Convert.ToDecimal(e.Value)));
                        }
                    }
                    break;

            }

            var currentRow = gridView1.GetFocusedDataRow();
            Enterprise.Controls.Globals.ComputePrice(currentRow);

        }

        private void gridView1_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            DataRowView row = e.Row as DataRowView;
            StockInventory stockInv = null;
            this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
            this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);
            this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);

            //Flag row if modified, to be used when saving
            row["IsModified"] = true;

            if (!Convert.IsDBNull(row["Quantity"]))
                StockItem.Quantity = Convert.ToDecimal(row["Quantity"]);
            if (!Convert.IsDBNull(row["StockId"]))
                StockItem.StockId = Convert.ToInt32(row["StockId"]);
            if (!Convert.IsDBNull(row["InventoryId"]))
            {
                StockItem.InventoryId = Convert.ToInt32(row["InventoryId"]);
                if (StockItem.InventoryId != null)
                {
                    stockInv = StockInventory.GetByInventoryId(Convert.ToInt32(StockItem.InventoryId));
                    if (stockInv != null)
                    {
                        StockItem.PackageId = stockInv.PackageId;

                    }
                }
            }
            if (!Convert.IsDBNull(row["TotalCost"]))
            {
                StockItem.TotalCost = Convert.ToDecimal(row["TotalCost"]);
                StockItem.PackTotalCost = StockItem.TotalCost;
            }
            if (!Convert.IsDBNull(row["UnitCost"]))
            {
                StockItem.UnitCost = Convert.ToDecimal(row["UnitCost"]);
                StockItem.PackUnitCost = StockItem.UnitCost;
            }
            // if (!Convert.IsDBNull(row["PackedTotalCost"]))
            //     StockItem.PackTotalCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedTotalCost"]));
            //if (!Convert.IsDBNull(row["PackedUnitCost"]))
            //StockItem.PackUnitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackedUnitCost"]));

            RaiseOnIssueItemUpdatedEvent();

        }
        public void BuyStock1stIfConsigned(SalesHeader sales, Int32 transactionI)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Aqua;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {

                //Get stock definition details 
                stockInventory = new StockInventory();
                stockInventory = stockInventory.Load(Convert.ToInt32(drStock["InventoryId"]));
                if (Convert.ToBoolean(stockInventory.IsConsigned))
                {
                    int nStop = stockInventory.Tag.IndexOf("-");
                    string cRcptId = stockInventory.Tag.Substring(0, nStop);
                    StockReceiptDetail rcptDtl = new StockReceiptDetail();
                    rcptDtl = rcptDtl.Load(Convert.ToInt32(cRcptId));

                    if (rcptDtl != null)
                    {

                        StockReceipt rcptHdr = new StockReceipt();
                        Personnel seller = new Personnel();
                        rcptHdr = rcptHdr.Load(Convert.ToInt32(rcptDtl.StockReceiptId));
                        seller = seller.Load(Convert.ToInt32(sales.SaleTransactedBy));

                        DocumentLog docLog = new DocumentLog();
                        VoucherHeader voucherHeader = new VoucherHeader();
                        voucherHeader.DocumentId = docLog.GetNextDocNo("APV", Convert.ToInt32(Globals.LoggedPersonnel.PersonnelId), Convert.ToDateTime(sales.TransactionDate), Globals.DefaultBranch.BranchId);

                        voucherHeader.TransactionId = sales.TransactionId;
                        voucherHeader.TransactionDate = sales.TransactionDate;
                        voucherHeader.ProviderId = rcptHdr.ProviderId;
                        voucherHeader.DatePrepared = DateTime.Now;
                        voucherHeader.Particulars = "Stock Purchase On Account";
                        voucherHeader.IsValidated = true;
                        voucherHeader.IsCancelled = false;
                        voucherHeader.PreparedBy = seller.Fullname;
                        voucherHeader.Save();

                        CompanyAccountingSetup accSetup = Enterprise.Controls.Globals.CompanyAccountSetup;
                        //accSetup = accSetup.Load(Convert.ToInt32(CompanyId));

                        VoucherDetail voucherDetail = new VoucherDetail();
                        voucherDetail.VoucherId = voucherHeader.VoucherId;
                        voucherDetail.TransactionDate = voucherHeader.TransactionDate;
                        voucherDetail.ProviderId = voucherHeader.ProviderId;
                        voucherDetail.IsCancelled = false;
                        voucherDetail.Debit = Convert.ToDecimal(rcptDtl.UnitCost);
                        voucherDetail.Credit = 0;
                        voucherDetail.AccountId = accSetup.PurchasesTradeId;
                        voucherDetail.Save();
                        //voucherDetail.Commit();


                        voucherDetail.VoucherDetailId = 0;
                        voucherDetail.Debit = 0;
                        voucherDetail.Credit = Convert.ToDecimal(rcptDtl.UnitCost);
                        // if (xctlSupplierHeader1.PurchaseIsCash)
                        // {
                        //    voucherDetail.ProviderId = accSetup.CashOnHandId;
                        // }
                        // else if ((xctlSupplierHeader1.PurchaseIsCredit))
                        // {
                        voucherDetail.AccountId = accSetup.AccountsPayableId;
                        // }

                        voucherDetail.Save();


                        //JournalHeader journalHeader = new JournalHeader();
                        //journalHeader.DocumentId = voucherHeader.DocumentId;
                        //journalHeader.TransactionId = voucherHeader.TransactionId;
                        //journalHeader.TransactionDate = voucherHeader.TransactionDate;
                        //journalHeader.VoucherId = voucherHeader.VoucherId;
                        //journalHeader.Particulars = "Purchases";
                        //journalHeader.IsCancelled = false;
                        //journalHeader.Save();

                        //voucherHeader.JournalHeaderId = journalHeader.JournalHeaderId;
                        //voucherHeader.Save();

                        //JournalDetail journalDetail = new JournalDetail();
                        //journalDetail.JournalHeaderId = journalHeader.JournalHeaderId;
                        //journalDetail.ProviderId = voucherHeader.ProviderId;
                        //journalDetail.IsCancelled = false;
                        //journalDetail.Debit = Convert.ToDecimal(rcptDtl.UnitCost);
                        //journalDetail.Credit = 0;
                        //journalDetail.AccountId = Convert.ToInt32(accSetup.PurchasesTradeId);
                        //journalDetail.Save();

                        //journalDetail.JournalDetailId = 0;
                        //journalDetail.Debit = 0;
                        //journalDetail.Credit = Convert.ToDecimal(rcptDtl.UnitCost);
                        //if (xctlSupplierHeader1.PurchaseIsCash)
                        //{
                        //    journalDetail.ProviderId = Convert.ToInt32(accSetup.CashOnHandId);
                        //}
                        //else if ((xctlSupplierHeader1.PurchaseIsCredit))
                        //{
                        //journalDetail.AccountId = Convert.ToInt32(accSetup.AccountsPayableId);
                        //}
                        // journalDetail.Save();

                        //Save to Accounts payable Register

                        AccountsPayable ap = new AccountsPayable();
                        ap.DocumentId = Convert.ToInt32(voucherHeader.DocumentId);
                        ap.Amount = rcptDtl.UnitCost;
                        ap.ProviderId = rcptHdr.ProviderId;
                        ap.Reference = "Sales#" + sales.SalesHeaderId.ToString();
                        ap.DueDate = sales.TransactionDate;
                        ap.TransactionDate = sales.TransactionDate;
                        ap.AmountPaid = 0;
                        ap.Balance = rcptDtl.UnitCost;
                        ap.Save();


                        ProviderLedger apl = new ProviderLedger();
                        apl.DocumentId = Convert.ToInt32(voucherHeader.DocumentId);
                        apl.DocReference = ap.Reference;
                        apl.Credit = Convert.ToDecimal(rcptDtl.UnitCost);
                        apl.CurrentBalance = Convert.ToDecimal(rcptDtl.UnitCost);
                        apl.Debit = 0;
                        apl.ProviderId = Convert.ToInt32(ap.ProviderId);
                        apl.Posted = DateTime.Now;
                        apl.PostedBy = sales.SaleTransactedBy;
                        apl.TransactionDate = Convert.ToDateTime(sales.TransactionDate);
                        apl.Save();

                    }


                }
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }
            progressBarControl1.Visible = false;

        }

        //public void SaveToSales(SalesHeader sales, Int32 transactionId)
        //{
        //    progressBarControl1.Visible = true;
        //    progressBarControl1.Reset();
        //    progressBarControl1.BackColor = Color.Azure;
        //    progressBarControl1.Properties.Step = 1;
        //    progressBarControl1.Properties.PercentView = true;
        //    progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
        //    progressBarControl1.Properties.Minimum = 0;

        //    foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
        //    {

        //        //Get stock definition details 
        //        stock = new Stock();
        //        stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
        //        stockIssuanceDetail = new SalesDetail();
        //        stockInventory = new StockInventory();

        //        stockIssuanceDetail.SalesHeaderId = sales.SalesHeaderId;
        //        //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
        //        stockIssuanceDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
        //        stockIssuanceDetail.StockId = Convert.ToInt32(drStock["StockId"]);
        //        stockIssuanceDetail.PackageId = Convert.ToInt32(drStock["PackagedId"]);
        //        stockIssuanceDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
        //        stockIssuanceDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
        //        stockIssuanceDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
        //        stockIssuanceDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
        //        stockIssuanceDetail.TotalAmount = Convert.ToDecimal(drStock["NetPrice"]);
        //        stockIssuanceDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
        //        stockIssuanceDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
        //        stockIssuanceDetail.Margin = stockIssuanceDetail.TotalAmount - stockIssuanceDetail.TotalCost;
        //        stockIssuanceDetail.ItemIsCancelled = false;
        //        stockIssuanceDetail.StockDescription = stock.Description;
        //        stockIssuanceDetail.Save();
        //        if (Globals.IsEnableInventory)
        //        {
        //            //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
        //            if (stockInventory.IsOnline)
        //                stockInventory.Update(stockIssuanceDetail, stock, sales);
        //            stockInventory = null;
        //        }
        //        stock = null;

        //        progressBarControl1.PerformStep();
        //        progressBarControl1.Update();

        //    }
        //    progressBarControl1.Visible = false;
        //}

        public bool IsCostingPresent
        {
            get;
            set;
        }
        public void SaveToIssuance(StockIssuance issueHeader, bool IsEditOnly = false)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Beige;
            progressBarControl1.PerformLayout();
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;
            this.IsCostingPresent = true;

            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                //Get stock definition details 
                stock = new Stock();
                stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                StockIssuanceDetail issue = new StockIssuanceDetail();
                stockInventory = new StockInventory();

                if (IsPrimaryKeyInserted)
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        issue = StockIssuanceDetail.GetByStockIssuanceDetailId(Convert.ToInt32(drStock["Primary_Key"]));

                if (issue == null)
                    issue = new Types.GeneratedTypes.XPO.StockIssuanceDetail();

                issue.StockIssuanceId = issueHeader.StockIssuanceId;
                //issue..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                issue.BaseUnitOfMeasure = stock.UnitOfMeasure;
                issue.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                issue.StockId = Convert.ToInt32(drStock["StockId"]);
                if (!Convert.IsDBNull(drStock["PackageId"]))
                    if (Convert.ToInt32(drStock["PackageId"]) != 0)
                        issue.PackageId = Convert.ToInt32(drStock["PackageId"]);
                issue.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                issue.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                issue.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                issue.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                issue.TotalPrice = Convert.ToDecimal(drStock["TotalPrice"]);
                if (issue.TotalCost == 0)
                    this.IsCostingPresent = false;
                if (stock.IsItemTracked)
                    issue.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

                if (stock.IsItemTracked)
                    issue.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

                if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                {
                    if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                    {
                        issue.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                    }
                }

                issue.Save();
                issue.Reload();

                if (Globals.IsEnableInventory && !this.IsDoNotUpdateInventory)
                {
                    stockInventory = stockInventory.Load(Convert.ToInt32(issue.InventoryId));
                    if (stockInventory.IsOnline)
                    {
                        stockInventory.Update(issue, stock, issueHeader);

                        if (stock.IsItemTracked)
                        {
                            Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                            if (issueHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || issueHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                            if (issueHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                            if (issueHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.PurchaseReturn)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                            if (issueHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                            if (issueHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                            if (issueHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;
                            if (issueHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Adjustment)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;
                            if (issueHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.InterBranchSales)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;

                            Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), issueHeader, issue, itemStatus);
                        }
                    }
                    stockInventory = null;
                }
                stock = null;
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
            this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);
            this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);


            progressBarControl1.Visible = false;
            RaiseOnIssuanceDetailSavedEvent();

        }

        /*
         public void SaveToStockConversion(StockConversion deliveryHeader, bool IsEditOnly = false)
         {
             progressBarControl1.Visible = true;
             progressBarControl1.Reset();
             progressBarControl1.BackColor = Color.Beige;
             progressBarControl1.PerformLayout();
             progressBarControl1.Properties.Step = 1;
             progressBarControl1.Properties.PercentView = true;
             progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
             progressBarControl1.Properties.Minimum = 0;
             this.IsCostingPresent = true;

             foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
             {
                 //Get stock definition details 
                 stock = new Stock();
                 stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                 StockConversionDetail issue = new StockConversionDetail();
                 stockInventory = new StockInventory();

                 if (IsPrimaryKeyInserted)
                     if (!Convert.IsDBNull(drStock["Primary_Key"]))
                         issue = StockConversionDetail.GetByStockConversionDetailId(Convert.ToInt32(drStock["Primary_Key"]));

                 if (issue == null)
                     issue = new Types.GeneratedTypes.XPO.StockConversionDetail();

                 issue.StockIssuanceId = deliveryHeader.StockIssuanceId;
                 //issue..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                 issue.BaseUnitOfMeasure = stock.UnitOfMeasure;
                 issue.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                 issue.StockId = Convert.ToInt32(drStock["StockId"]);
                 if (!Convert.IsDBNull(drStock["PackageId"]))
                     if (Convert.ToInt32(drStock["PackageId"]) != 0)
                         issue.PackageId = Convert.ToInt32(drStock["PackageId"]);
                 issue.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                 issue.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                 issue.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                 issue.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                 issue.TotalPrice = Convert.ToDecimal(drStock["TotalPrice"]);
                 if (issue.TotalCost == 0)
                     this.IsCostingPresent = false;
                 if (stock.IsItemTracked)
                     issue.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

                 if (stock.IsItemTracked)
                     issue.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

                 if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                 {
                     if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                     {
                         issue.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                     }
                 }

                 issue.Save();
                 issue.Reload();

                 if (Globals.IsEnableInventory)
                 {
                     stockInventory = stockInventory.Load(Convert.ToInt32(issue.InventoryId));
                     if (stockInventory.IsOnline)
                     {
                         stockInventory.Update(issue, stock, deliveryHeader);

                         if (stock.IsItemTracked)
                         {
                             Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                             if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                 itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                             if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                 itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                             if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.StockReturn)
                                 itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                             if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                 itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                             if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                 itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                             if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                 itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;
                             if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Disposal)
                                 itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;


                             Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), deliveryHeader, issue, itemStatus);
                         }
                     }
                     stockInventory = null;
                 }
                 stock = null;
                 progressBarControl1.PerformStep();
                 progressBarControl1.Update();

             }

             this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
             this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
             this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);
             this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);


             progressBarControl1.Visible = false;
             RaiseOnIssuanceDetailSavedEvent();

         }
         */

        private bool IsPrimaryKeyInserted = false;
        private void AddKeyColumn()
        {
            if (!enterpriseDataset.StockTransactionDetail.Columns.Contains("Primary_Key"))
            {
                DataColumn column = new DataColumn();
                column.Caption = "Primary Key";
                column.ColumnName = "Primary_Key";
                column.DataType = typeof(int);

                this.enterpriseDataset.StockTransactionDetail.Columns.Add(column);
                column = null;
                IsPrimaryKeyInserted = true;
            }
        }

        private void AddIsModifiedColumn()
        {
            if (!enterpriseDataset.StockTransactionDetail.Columns.Contains("IsModified"))
            {
                DataColumn column = new DataColumn();
                column.Caption = "IsModified";
                column.ColumnName = "IsModified";
                column.DataType = typeof(Boolean);
                column.DefaultValue = true;

                this.enterpriseDataset.StockTransactionDetail.Columns.Add(column);
                column = null;

                //IsPrimaryKeyInserted = true;
            }
        }

        public void AddIntColumn(string columnName)
        {
            if (!enterpriseDataset.StockTransactionDetail.Columns.Contains(columnName))
            {
                DataColumn column = new DataColumn();
                column.Caption = columnName;
                column.ColumnName = columnName;
                column.DataType = typeof(int);
                column.DefaultValue = DBNull.Value;

                this.enterpriseDataset.StockTransactionDetail.Columns.Add(column);
                column = null;

                //IsPrimaryKeyInserted = true;
            }
        }

        public void SaveToFormulation(Formulation formulationHeader)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Beige;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {

                //Get stock definition details 
                FormulationDetail formulationDetail = new FormulationDetail();

                formulationDetail.FormulationId = formulationHeader.FormulationId;
                //issue..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                //formulationDetail.BaseUnitOfMeasure = stock.UnitOfMeasure;
                // formulationDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                formulationDetail.StockInventoryId = Convert.ToInt32(drStock["StockId"]);
                formulationDetail.Composition = Convert.ToDecimal(drStock["Quantity"]);
                formulationDetail.Save();

                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }
            progressBarControl1.Visible = false;
            RaiseOnIssuanceDetailSavedEvent();
        }


        public bool IsValid(DateTime TransactionDate)
        {
            bool IsValid = true;
            TimeSpan timeElapsed = DateTime.Now.Subtract(TransactionDate);
            if (this.enterpriseDataset.StockTransactionDetail.Rows.Count > 0)
                foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail)
                {
                    if (Convert.IsDBNull(dr["Quantity"]))
                    {
                        MessageBox.Show(" No Quantity Supplied for " + Convert.ToString(dr["Description"]));
                        IsValid = false;
                    }

                    if (!Convert.IsDBNull(dr["Quantity"]))
                    {
                        if (Convert.ToDecimal(dr["Quantity"]) == 0)
                        {
                            MessageBox.Show(" No Quantity Supplied for " + Convert.ToString(dr["Description"]));
                            IsValid = false;
                        }
                    }


                    if (!Convert.IsDBNull(dr["UnitPrice"]))
                    {
                        //if (Convert.ToDecimal(dr["UnitPrice"]) == 0)
                        //{
                        //    MessageBox.Show(" No value supplied in UnitPrice " + Convert.ToString(dr["Description"]));
                        //    IsValid = false;
                        //}
                    }
                    else
                    {
                        MessageBox.Show(" No value supplied in  UnitPrice " + Convert.ToString(dr["Description"]));
                        IsValid = false;
                    }


                    if (!Convert.IsDBNull(dr["UnitCost"]))
                    {
                        //if (Convert.ToDecimal(dr["UnitCost"]) == 0)
                        //{
                        //    MessageBox.Show(" No UnitCost Supplied for " + Convert.ToString(dr["Description"]));
                        //    IsValid = false;
                        //}
                    }
                    else
                    {
                        MessageBox.Show(" No value supplied in  UnitCost " + Convert.ToString(dr["Description"]));
                        IsValid = false;
                    }


                    if (Convert.ToBoolean(dr["IsSerialized"]))
                    {
                        if (Convert.IsDBNull(dr["SerialNumbers"]))
                        {
                            string str = Convert.ToDecimal(dr["Quantity"]) > 1 ? "/s" : string.Empty;
                            if (timeElapsed.TotalDays > Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal || Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal == 0)
                            {
                                DialogResult result = MessageBox.Show(" No Serial Number" + str + " Supplied for " + Convert.ToString(dr["Description"]) + ", Allow this entry even if no serial number/s specified?", "Serial Number Problem", MessageBoxButtons.YesNo);
                                if (result == DialogResult.Yes)
                                    IsValid = true;
                                else
                                    IsValid = false;
                            }
                            else
                            {

                                MessageBox.Show(" No Serial Number" + str + " Supplied for " + Convert.ToString(dr["Description"]));
                                IsValid = false;


                            }
                        }
                        else
                        {
                            string[] serialNumbers = Convert.ToString(dr["SerialNumbers"]).Split(',');
                            int qty = Convert.ToInt32(dr["Quantity"]);
                            if (serialNumbers.Length != qty)
                            {
                                if (timeElapsed.TotalDays > Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal || Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal == 0)
                                {
                                    IsValid = true;
                                }
                                else
                                {
                                    //string msg1 =  " Mismatch  between quantity and serial numbers supplied in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]) + " Serial Number Count: " + serialNumbers.Length.ToString();
                                    MessageBox.Show(" Mismatch  between quantity and serial numbers supplied in " + Convert.ToString(dr["Description"]) + " -> Quantity:" + Convert.ToInt32(dr["Quantity"]) + " Serial Number Count: " + serialNumbers.Length.ToString());
                                    IsValid = false;
                                }
                            }
                            else
                                IsValid = true;
                        }
                    }

                }
            else
            {
                MessageBox.Show(" No Items Encoded");
                IsValid = false;
            }

            return IsValid;
        }


        public void SaveToDelivery(Delivery deliveryHeader, bool IsDoNotUpdateInventory = false)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Bisque;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (!Convert.IsDBNull(drStock["Quantity"]))
                    if (Convert.ToDecimal(drStock["Quantity"]) > 0)
                    {
                        stockItem originalStockIssuanceDetailEntry = null;
                        DeliveryDetail differenceStockIssuanceDetailEntry = null;

                        //Get stock definition details 
                        stock = new Stock();
                        stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                        DRStock = new DeliveryDetail();
                        if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        {
                            DRStock = DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                            //originalStockIssuanceDetailEntry = new stockItem();

                            //originalStockIssuanceDetailEntry.UnitCost = DRStock.UnitCost;
                            //originalStockIssuanceDetailEntry.TotalCost =Convert.ToDecimal( DRStock.TotalCost);
                            //originalStockIssuanceDetailEntry.Quantity = DRStock.Quantity;                                       //  nOrigStockId = (int)originalStockIssuanceDetailEntry.StockId;

                            //originalStockIssuanceDetailEntry.PackageId = DRStock.PackageId;
                            //originalStockIssuanceDetailEntry.StockMovementId = DRStock.StockMovementId;
                            //originalStockIssuanceDetailEntry.InventoryId = DRStock.InventoryId;
                            //originalStockIssuanceDetailEntry.StockId = DRStock.StockId;
                        }




                        stockInventory = new StockInventory();
                        if (!Convert.IsDBNull(drStock["InventoryId"]))
                        {
                            stockInventory = stockInventory.Load(Convert.ToInt32(drStock["InventoryId"]));
                            DRStock.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                        }
                        DRStock.DeliveryId = deliveryHeader.DeliveryId;
                        //DRStock..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                        DRStock.UnitOfMeasure = stock.UnitOfMeasure;
                        DRStock.StockId = stock.StockId; // Convert.ToInt32(drStock["StockId"]);
                                                         //if (DRStock.PackageId != null)
                        if (!Convert.IsDBNull(drStock["PackageId"]))
                            DRStock.PackageId = Convert.ToInt32(drStock["PackageId"]);
                        DRStock.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                        DRStock.OnHand = stockInventory.OnHand;
                        if (!Convert.IsDBNull(drStock["UnitCost"]))
                            DRStock.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                        DRStock.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);

                        if (!Convert.IsDBNull(drStock["RetailPrice"]))
                            DRStock.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                        if (!Convert.IsDBNull(drStock["UnitPriceDiscount"]))
                            DRStock.UnitPriceDiscount = Convert.ToDecimal(drStock["UnitPriceDiscount"]);

                        if (!Convert.IsDBNull(drStock["UnitPrice"]))
                        {
                            DRStock.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                            if (!Convert.IsDBNull(drStock["TotalPrice"]))
                                DRStock.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);
                        }
                        if (!Convert.IsDBNull(drStock["TotalCostTaxIncluded"]))
                            DRStock.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                        //if (!Convert.IsDBNull(drStock["UnitCostTaxIncluded"]))
                        //    drStock.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["TotalCostTaxIncluded"]))
                            DRStock.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);


                        if (!Convert.IsDBNull(drStock["FreightIn"]))
                        {
                            DRStock.FreightTotalCost = Convert.ToDecimal(drStock["FreightIn"]);
                            if (stockInventory != null)
                                if (stockInventory.AddedCost == 0)
                                {
                                    if (DRStock.Quantity > 0)
                                    {
                                        DRStock.FreightUnitCost = Convert.ToDecimal(drStock["FreightIn"]) / DRStock.Quantity;
                                        DRStock.IsFreightCostEstimated = true;
                                    }
                                }
                                else
                                    DRStock.FreightUnitCost = stockInventory.AddedCost;

                        }

                        if (!Convert.IsDBNull(drStock["StockReceiptDetailId"]))
                            DRStock.StockReceiptDetailId = Convert.ToInt32(drStock["StockReceiptDetailId"]);

                        if (!Convert.IsDBNull(drStock["StockBeginningBalanceDetailId"]))
                            DRStock.StockBeginningBalanceDetailId = Convert.ToInt32(drStock["StockBeginningBalanceDetailId"]);


                        if (DRStock.TotalCost == 0)
                            this.IsCostingPresent = false;

                        if (stock.IsItemTracked)
                            DRStock.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                        DRStock.IsItemCancelled = false;

                        if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                        {
                            if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                            {
                                DRStock.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                            }
                        }

                        if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                            DRStock.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                            DRStock.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                            DRStock.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);

                        if (!Convert.IsDBNull(drStock["PurchaseRequestDetailId"]))
                        {
                            DRStock.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                            //PurchaseRequestDetail prDetail = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(drStock["[PurchaseRequestDetailId"]));
                            //if  (prDetail!=null)
                            //{
                            //    prDetail.QuantityServed += Convert.ToDecimal(drStock["Quantity"]);
                            //    prDetail.Save();
                            //    prDetail.Reload();
                            //}

                        }

                        //if (originalStockIssuanceDetailEntry != null)
                        //{
                        //    differenceStockIssuanceDetailEntry.StockId = DRStock.StockId;
                        //    differenceStockIssuanceDetailEntry.InventoryId = DRStock.InventoryId;
                        //    differenceStockIssuanceDetailEntry.Quantity = DRStock.Quantity - originalStockIssuanceDetailEntry.Quantity;
                        //    differenceStockIssuanceDetailEntry.UnitCost = DRStock.UnitCost - originalStockIssuanceDetailEntry.UnitCost;
                        //    differenceStockIssuanceDetailEntry.TotalCost = DRStock.TotalCost - originalStockIssuanceDetailEntry.TotalCost;
                        //    differenceStockIssuanceDetailEntry.UnitPrice = DRStock.UnitPrice - originalStockIssuanceDetailEntry.UnitPrice;
                        //    differenceStockIssuanceDetailEntry.TotalAmount = DRStock.TotalAmount - originalStockIssuanceDetailEntry.TotalPrice;
                        //    // differenceStockIssuanceDetailEntry.Discount = stockIssuanceDetail.Discount - originalStockIssuanceDetailEntry.Discount;
                        //    // differenceStockIssuanceDetailEntry.Margin = stockIssuanceDetail.Margin - originalStockIssuanceDetailEntry.Margin;
                        //}



                        DRStock.Save();
                        DRStock.Reload();

                        if (!IsDoNotUpdateInventory)
                        {
                            if (DRStock.InventoryId > 0)
                            {
                                stockInventory = stockInventory.Load(Convert.ToInt32(DRStock.InventoryId));

                                if (stockInventory.IsOnline)
                                {
                                    stockInventory.Update(DRStock, stock, deliveryHeader);

                                    if (stock.IsItemTracked)
                                    {
                                        Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                                        if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                            itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                                        if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                            itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                                        if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.PurchaseReturn)
                                            itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                        if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                            itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                                        if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                            itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                        if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                            itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;
                                        if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.StockReturn)
                                            itemStatus = Enterprise.Controls.Globals.ItemStatus.Returned;

                                        Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), deliveryHeader, DRStock, itemStatus: itemStatus);
                                    }


                                }
                                stockInventory = null;
                            }
                        }
                        stock = null;
                    }

                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
            this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);
            this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);
            this.TotalFreightInCost = Convert.ToDouble(colFreightIn.SummaryItem.SummaryValue);

            progressBarControl1.Visible = false;
            RaiseOnIssuanceDetailSavedEvent();
        }


        public void SaveToPurchaseReturn(PurchaseReturn purchaseReturnHeader, bool IsDoNotUpdateInventory = false)
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Bisque;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (!Convert.IsDBNull(drStock["Quantity"]))
                    if (Convert.ToDecimal(drStock["Quantity"]) > 0)
                    {
                        stockItem originalStockIssuanceDetailEntry = null;
                        PurchaseReturnDetail differenceStockIssuanceDetailEntry = null;

                        //Get stock definition details 
                        stock = new Stock();
                        stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                        purchaseReturnDetail = new PurchaseReturnDetail();
                        if (!Convert.IsDBNull(drStock["Primary_Key"]))
                        {
                            purchaseReturnDetail = PurchaseReturnDetail.GetByPurchaseReturnDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                            //originalStockIssuanceDetailEntry = new stockItem();

                            //originalStockIssuanceDetailEntry.UnitCost = PurchaseReturnStock.UnitCost;
                            //originalStockIssuanceDetailEntry.TotalCost =Convert.ToDecimal( PurchaseReturnStock.TotalCost);
                            //originalStockIssuanceDetailEntry.Quantity = PurchaseReturnStock.Quantity;                                       //  nOrigStockId = (int)originalStockIssuanceDetailEntry.StockId;

                            //originalStockIssuanceDetailEntry.PackageId = PurchaseReturnStock.PackageId;
                            //originalStockIssuanceDetailEntry.StockMovementId = PurchaseReturnStock.StockMovementId;
                            //originalStockIssuanceDetailEntry.InventoryId = PurchaseReturnStock.InventoryId;
                            //originalStockIssuanceDetailEntry.StockId = PurchaseReturnStock.StockId;
                        }




                        stockInventory = new StockInventory();
                        if (!Convert.IsDBNull(drStock["InventoryId"]))
                        {
                            stockInventory = stockInventory.Load(Convert.ToInt32(drStock["InventoryId"]));
                            purchaseReturnDetail.StockInventoryId = Convert.ToInt32(drStock["InventoryId"]);
                        }
                        purchaseReturnDetail.PurchaseReturnId = purchaseReturnHeader.PurchaseReturnId;
                        //PurchaseReturnStock..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                        purchaseReturnDetail.UnitOfMeasure = stock.UnitOfMeasure;
                        purchaseReturnDetail.StockId = stock.StockId; // Convert.ToInt32(drStock["StockId"]);
                                                                      //if (PurchaseReturnStock.PackageId != null)
                        if (!Convert.IsDBNull(drStock["PackageId"]))
                            purchaseReturnDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);
                        purchaseReturnDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                        // PurchaseReturnStock.OnHand = stockInventory.OnHand;
                        if (!Convert.IsDBNull(drStock["UnitCost"]))
                            purchaseReturnDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                        purchaseReturnDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);

                        //if (!Convert.IsDBNull(drStock["RetailPrice"]))
                        //    PurchaseReturnStock.RetailPrice = Convert.ToDecimal(drStock["RetailPrice"]);
                        //if (!Convert.IsDBNull(drStock["UnitPriceDiscount"]))
                        //    PurchaseReturnStock.UnitPriceDiscount = Convert.ToDecimal(drStock["UnitPriceDiscount"]);

                        //if (!Convert.IsDBNull(drStock["UnitPrice"]))
                        //{
                        //    PurchaseReturnStock.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                        //    if (!Convert.IsDBNull(drStock["TotalPrice"]))
                        //        PurchaseReturnStock.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);
                        //}
                        if (!Convert.IsDBNull(drStock["TotalCostTaxIncluded"]))
                            purchaseReturnDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                        //if (!Convert.IsDBNull(drStock["UnitCostTaxIncluded"]))
                        //    drStock.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["TotalCostTaxIncluded"]))
                            purchaseReturnDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);


                        //if (!Convert.IsDBNull(drStock["FreightIn"]))
                        //{
                        //    PurchaseReturnStock.FreightTotalCost = Convert.ToDecimal(drStock["FreightIn"]);
                        //    if (stockInventory != null)
                        //        if (stockInventory.AddedCost == 0)
                        //        {
                        //            if (PurchaseReturnStock.Quantity > 0)
                        //            {
                        //                PurchaseReturnStock.FreightUnitCost = Convert.ToDecimal(drStock["FreightIn"]) / PurchaseReturnStock.Quantity;
                        //                PurchaseReturnStock.IsFreightCostEstimated = true;
                        //            }
                        //        }
                        //        else
                        //            PurchaseReturnStock.FreightUnitCost = stockInventory.AddedCost;

                        //}

                        //if (!Convert.IsDBNull(drStock["StockReceiptDetailId"]))
                        //    PurchaseReturnStock.StockReceiptDetailId = Convert.ToInt32(drStock["StockReceiptDetailId"]);

                        if (purchaseReturnDetail.TotalCost == 0)
                            this.IsCostingPresent = false;

                        if (stock.IsItemTracked)
                            purchaseReturnDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);
                        purchaseReturnDetail.IsItemCancelled = false;

                        //if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                        //{
                        //    if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                        //    {
                        //        PurchaseReturnStock.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                        //    }
                        //}

                        if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                            purchaseReturnDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                        if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                            purchaseReturnDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                        //if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                        //    PurchaseReturnStock.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);

                        //if (!Convert.IsDBNull(drStock["PurchaseRequestDetailId"]))
                        //{
                        //    PurchaseReturnStock.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                        //    //PurchaseRequestDetail prDetail = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(drStock["[PurchaseRequestDetailId"]));
                        //    //if  (prDetail!=null)
                        //    //{
                        //    //    prDetail.QuantityServed += Convert.ToDecimal(drStock["Quantity"]);
                        //    //    prDetail.Save();
                        //    //    prDetail.Reload();
                        //    //}

                        //}

                        //if (originalStockIssuanceDetailEntry != null)
                        //{
                        //    differenceStockIssuanceDetailEntry.StockId = PurchaseReturnStock.StockId;
                        //    differenceStockIssuanceDetailEntry.InventoryId = PurchaseReturnStock.InventoryId;
                        //    differenceStockIssuanceDetailEntry.Quantity = PurchaseReturnStock.Quantity - originalStockIssuanceDetailEntry.Quantity;
                        //    differenceStockIssuanceDetailEntry.UnitCost = PurchaseReturnStock.UnitCost - originalStockIssuanceDetailEntry.UnitCost;
                        //    differenceStockIssuanceDetailEntry.TotalCost = PurchaseReturnStock.TotalCost - originalStockIssuanceDetailEntry.TotalCost;
                        //    differenceStockIssuanceDetailEntry.UnitPrice = PurchaseReturnStock.UnitPrice - originalStockIssuanceDetailEntry.UnitPrice;
                        //    differenceStockIssuanceDetailEntry.TotalAmount = PurchaseReturnStock.TotalAmount - originalStockIssuanceDetailEntry.TotalPrice;
                        //    // differenceStockIssuanceDetailEntry.Discount = stockIssuanceDetail.Discount - originalStockIssuanceDetailEntry.Discount;
                        //    // differenceStockIssuanceDetailEntry.Margin = stockIssuanceDetail.Margin - originalStockIssuanceDetailEntry.Margin;
                        //}



                        purchaseReturnDetail.Save();
                        purchaseReturnDetail.Reload();

                        
                        if (!IsDoNotUpdateInventory)
                        {
                            if (purchaseReturnDetail.StockInventoryId > 0)
                            {
                                stockInventory = stockInventory.Load(Convert.ToInt32(purchaseReturnDetail.StockInventoryId));

                                if (stockInventory.IsOnline)
                                {
                                    stockInventory.Update(purchaseReturnDetail, stock, purchaseReturnHeader);

                                    if (stock.IsItemTracked)
                                    {
                                        Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                                        //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                        //    itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                                        //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                        //    itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                                        //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.StockReturn)
                                        //    itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                        //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                        //    itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                                        //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                        //    itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                        //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                            itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;

                                        Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), purchaseReturnHeader, purchaseReturnDetail, itemStatus: itemStatus);
                                    }


                                }
                                stockInventory = null;
                            }
                        }
                       

                        stock = null;
                    }

                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
            this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);
            this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);
            this.TotalFreightInCost = Convert.ToDouble(colFreightIn.SummaryItem.SummaryValue);

            progressBarControl1.Visible = false;
            RaiseOnIssuanceDetailSavedEvent();
        }




        public void SaveToRequest(StockRequest issueHeader)
        {

            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.BurlyWood;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.stockTransactionDetailBindingSource.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataRow srRow in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (!Convert.IsDBNull(srRow["QtyRqstd"]))
                    if (Convert.ToDecimal(srRow["QtyRqstd"]) > 0)
                    {
                        //Get stock definition details 
                        stock = new Stock();
                        stock = stock.Load(Convert.ToInt32(srRow["StockId"]));
                        SRDetail = new StockRequestDetail();
                        stockInventory = new StockInventory();

                        SRDetail.StockRequestId = issueHeader;
                        //SRDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
                        SRDetail.UnitOfMeasure = stock.UnitOfMeasure;
                        SRDetail.InventoryId = Convert.ToInt32(srRow["InventoryId"]);
                        SRDetail.PackageId = Package.GetByPackageId(Convert.ToInt32(srRow["PackageId"]));
                        SRDetail.StockId = stock; // Convert.ToInt32(SRDetail["StockId"]);
                        //if (SRDetail.PackageId != null)
                        //    if (!Convert.IsDBNull(srRow["PackageId"]))
                        //        SRDetail.PackageId.PackageId = Convert.ToInt32(srRow["PackageId"]);
                        SRDetail.OnHand = Convert.ToDecimal(srRow["Onhand"]);

                        SRDetail.QtyRqstd = Convert.ToDecimal(srRow["QtyRqstd"]);
                        SRDetail.UnitCost = Convert.ToDecimal(srRow["UnitCost"]);
                        // SRDetail.TotalCost = Convert.ToDecimal(SRDetail["TotalCost"]);
                        SRDetail.Save();
                        // stockInventory = stockInventory.Load(Convert.ToInt32(SRDetail.InventoryId));
                        //  stockInventory.Update(SRDetail, stock, deliveryHeader);
                        //  stockInventory = null;
                        stock = null;
                    }
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }

            progressBarControl1.Visible = false;

            RaiseOnIssuanceDetailSavedEvent();
        }

        public void LoadStockRequestItems(int stockRequestId, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            this.AddKeyColumn();
            this.SourceXPOobjectName = "StockRequestDetail";

            XPCollection SRs = new XPCollection(session, typeof(StockRequestDetail), CriteriaOperator.Parse("StockRequestId=" + stockRequestId.ToString()));

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Coral;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = SRs.Count;
            progressBarControl1.Properties.Minimum = 0;

            if (SRs.Count > 0)
            {
                foreach (StockRequestDetail item in SRs)
                {

                    // Stock stock = (Stock)Stock.GetByStockId(item.StockId.StockId);
                    DataRow dr;
                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    if (item.PackageId != null)
                    {

                        dr["StockPackageType"] = item.PackageId.StockPackageType;

                        dr["PackageId"] = item.PackageId.PackageId;

                    }
                    if (item.InventoryId > 0)

                        dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId.StockId, (int)item.PackageId.PackageId);
                    else
                        dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId.StockId);

                    StockInventory stockInv = StockInventory.GetByInventoryId((int)dr["InventoryId"]);

                    dr["OnHand"] = stockInv.OnHand;

                    //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                    //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                    //else
                    //    dr["Description"] = drSource["Description"];
                    dr["StockId"] = item.StockId.StockId;
                    dr["StockGenericDescriptionId"] = item.StockId.StockGenericDescriptionId;
                    dr["Description"] = item.StockId.Description;
                    dr["QtyRqstd"] = item.QtyRqstd;
                    dr["Quantity"] = item.Quantity;
                    dr["UnitOfMeasure"] = item.UnitOfMeasure;
                    dr["UnitCost"] = item.UnitCost;
                    dr["TotalCost"] = item.UnitCost * item.Quantity;
                    dr["IsSerialized"] = item.StockId.IsItemTracked;

                    //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                    //{
                    //    this.colPackedQty.Visible = true;
                    //    this.colPackedUnitCost.Visible = true;
                    //    this.colPackedTotalCost.Visible = true;
                    //    this.colPackageId.Visible = true;
                    //}

                    //dr["PackedQty"] = drSource["PackedQty"];
                    //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                    //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                    //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                    stockInv = null;
                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                progressBarControl1.Visible = false;
            }
        }


        public void LoadByPurchaseRequestId(int purchaseRequestId, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            this.AddKeyColumn();
            this.SourceXPOobjectName = "StockRequestDetail";

            XPCollection SRs = new XPCollection(session, typeof(PurchaseRequestDetail), CriteriaOperator.Parse("PurchaseRequestId=" + purchaseRequestId.ToString()));

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Coral;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = SRs.Count;
            progressBarControl1.Properties.Minimum = 0;

            if (SRs.Count > 0)
            {
                foreach (StockRequestDetail item in SRs)
                {

                    // Stock stock = (Stock)Stock.GetByStockId(item.StockId.StockId);
                    DataRow dr;
                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    if (item.PackageId != null)
                    {

                        dr["StockPackageType"] = item.PackageId.StockPackageType;

                        dr["PackageId"] = item.PackageId.PackageId;

                    }
                    if (item.InventoryId > 0)

                        dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId.StockId, (int)item.PackageId.PackageId);
                    else
                        dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId.StockId);

                    StockInventory stockInv = StockInventory.GetByInventoryId((int)dr["InventoryId"]);

                    dr["OnHand"] = stockInv.OnHand;

                    //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                    //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                    //else
                    //    dr["Description"] = drSource["Description"];
                    dr["StockId"] = item.StockId.StockId;
                    dr["StockGenericDescriptionId"] = item.StockId.StockGenericDescriptionId;
                    dr["Description"] = item.StockId.Description;
                    dr["QtyRqstd"] = item.QtyRqstd;
                    dr["Quantity"] = item.Quantity;
                    dr["UnitOfMeasure"] = item.UnitOfMeasure;
                    dr["UnitCost"] = item.UnitCost;
                    dr["TotalCost"] = item.UnitCost * item.Quantity;
                    dr["IsSerialized"] = item.StockId.IsItemTracked;

                    //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                    //{
                    //    this.colPackedQty.Visible = true;
                    //    this.colPackedUnitCost.Visible = true;
                    //    this.colPackedTotalCost.Visible = true;
                    //    this.colPackageId.Visible = true;
                    //}

                    //dr["PackedQty"] = drSource["PackedQty"];
                    //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                    //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                    //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
                    stockInv = null;
                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                progressBarControl1.Visible = false;
            }
        }



        public void LoadStockIssuanceItems(int stockIssuanceId, Session session = null)
        {

            if (session == null)
                session = new Session();

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            XPCollection DRs = new XPCollection(session, typeof(StockIssuanceDetail), CriteriaOperator.Parse("StockIssuanceId=" + stockIssuanceId.ToString()));

            this.AddKeyColumn();
            this.SourceXPOobjectName = "StockIssuanceDetail";

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Coral;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = DRs.Count;
            progressBarControl1.Properties.Minimum = 0;

            if (DRs.Count > 0)
            {
                foreach (StockIssuanceDetail item in DRs)
                {

                    // Stock stock = (Stock)Stock.GetByStockId(item.StockId);
                    DataRow dr;
                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    dr["StockIssuanceDetailId"] = item.StockIssuanceDetailId;
                    dr["StockIssuanceId"] = item.StockIssuanceId;

                    dr["Primary_Key"] = item.StockIssuanceDetailId;

                    if (item.PackageId != null)
                    {
                        Package pack = new Package();
                        pack = pack.Load(Convert.ToInt32(item.PackageId));
                        if (pack != null)
                        {
                            dr["StockPackageType"] = pack.StockPackageType;

                            dr["PackageId"] = pack.PackageId;
                        }
                    }
                    // if (item.PackageId != null)

                    dr["InventoryId"] = (int)item.InventoryId;
                    // else
                    //   dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId.StockId);

                    StockInventory stockInv = StockInventory.GetByInventoryId((int)dr["InventoryId"]);

                    dr["OnHand"] = stockInv.OnHand;

                    //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                    //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                    //else
                    //    dr["Description"] = drSource["Description"];

                    var stock = Stock.GetByStockId(stockInv.StockId);
                    dr["StockId"] = item.StockId;
                    //dr["StockGenericDescriptionId"] = item.StockGenericDescriptionId;
                    dr["Description"] = stock.Description;
                    dr["Quantity"] = item.Quantity;
                    // dr["Quantity"] = item.Quantity;
                    dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                    dr["UnitCost"] = item.UnitCost;
                    dr["TotalCost"] = item.UnitCost * item.Quantity;
                    dr["UnitPrice"] = item.UnitPrice;
                    dr["TotalPrice"] = item.TotalPrice;

                    if (item.ExpiryDate != null)
                        if (Convert.ToDateTime(item.ExpiryDate) != DateTime.MinValue)
                            dr["ExpiryDate"] = Convert.ToDateTime(item.ExpiryDate);

                    dr["IsModified"] = false;

                    //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                    //{
                    //    this.colPackedQty.Visible = true;
                    //    this.colPackedUnitCost.Visible = true;
                    //    this.colPackedTotalCost.Visible = true;
                    //    this.colPackageId.Visible = true;
                    //}

                    //dr["PackedQty"] = drSource["PackedQty"];
                    //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                    //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                    //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                    Enterprise.Controls.Globals.ComputeCost(ref dr);
                    Enterprise.Controls.Globals.ComputePrice(dr);
                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);


                    stockInv = null;
                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                progressBarControl1.Visible = false;
            }
        }


        public string SourceXPOobjectName
        {
            get; set;
        }
        public int FocusedStockInventoryId { get; private set; }
        public DataRowView focusedRow { get; private set; }
        public Stock FocusedStock { get; private set; }

        public void LoadStockDeliveryItems(int purchaseReturnId, bool IsUpdateFreight = false, Session session = null)
        {

            if (session == null)
                session = new Session();

            this.AddKeyColumn();
            this.SourceXPOobjectName = "DeliveryDetail";

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            XPCollection DRs = DeliveryDetail.GetByDeliveryId(purchaseReturnId);

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Coral;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = DRs.Count;
            progressBarControl1.Properties.Minimum = 0;

            if (DRs.Count > 0)
            {
                foreach (DeliveryDetail item in DRs)
                {
                    // Stock stock = (Stock)Stock.GetByStockId(item.StockId.StockId);
                    DataRow dr;
                    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                    dr["Primary_Key"] = item.DeliveryDetailId;
                    dr["DeliveryId"] = item.DeliveryId;
                    dr["DeliveryDetailId"] = item.DeliveryDetailId;

                    if (item.PackageId != null)
                        if (item.PackageId > 0)
                        {

                            dr["StockPackageType"] = Package.GetByPackageId(Convert.ToInt32(item.PackageId)).StockPackageType;

                            dr["PackageId"] = item.PackageId;
                        }
                    //if (item.PackageId != 0)

                    //    dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId, (int)item.PackageId);
                    //else
                    //   dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId);
                    dr["InventoryId"] = (int)item.InventoryId;

                    StockInventory stockInv = StockInventory.GetByInventoryId((int)dr["InventoryId"]);
                    if (stockInv != null)
                        dr["OnHand"] = stockInv.OnHand;

                    //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                    //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                    //else
                    //    dr["Description"] = drSource["Description"];

                    dr["StockId"] = item.StockId;
                    stock = Stock.GetByStockId(item.StockId);
                    if (stock.StockGenericDescriptionId != null)
                        dr["StockGenericDescriptionId"] = stock.StockGenericDescriptionId;
                    dr["Description"] = stock.Description;
                    dr["QtyRqstd"] = item.QtyRqstd;
                    dr["Quantity"] = item.Quantity;
                    dr["SerialNumbers"] = item.SerialNumbers;
                    dr["UnitOfMeasure"] = item.UnitOfMeasure;
                    dr["UnitCost"] = item.UnitCost;
                    dr["TotalCost"] = item.UnitCost * item.Quantity;
                    if (item.RetailPrice != null)
                        dr["RetailPrice"] = item.RetailPrice;
                    if (item.UnitPriceDiscount != null)
                        dr["UnitPriceDiscount"] = item.UnitPriceDiscount;
                    if (item.Discount != null)
                        dr["Discount"] = item.Discount;

                    dr["UnitPrice"] = item.UnitPrice;
                    dr["TotalPrice"] = item.UnitPrice * item.Quantity;
                    if (item.UnitCostTaxExcluded != null)
                        dr["UnitCostTaxExcluded"] = item.UnitCostTaxExcluded;
                    if (item.TotalCostTaxExcluded != null)
                        dr["TotalCostTaxExcluded"] = item.TotalCostTaxExcluded;
                    if (item.UnitPriceTaxExcluded != null)
                        dr["UnitPriceTaxExcluded"] = item.UnitPriceTaxExcluded;
                    if (item.TotalPriceTaxExcluded != null)
                        dr["TotalPriceTaxExcluded"] = item.TotalPriceTaxExcluded;
                    if (item.UnitCostTaxIncluded != null)
                        dr["UnitCostTaxIncluded"] = item.UnitCostTaxIncluded;
                    if (item.TotalCostTaxIncluded != null)
                        dr["TotalCostTaxIncluded"] = item.TotalCostTaxIncluded;
                    if (item.UnitPriceTaxIncluded != null)
                        dr["UnitPriceTaxIncluded"] = item.UnitPriceTaxIncluded;
                    if (item.TotalPriceTaxIncluded != null)
                        dr["TotalPriceTaxIncluded"] = item.TotalPriceTaxIncluded;
                    dr["IsSerialized"] = stock.IsItemTracked;
                    if (item.FreightTotalCost != null)
                        dr["FreightIn"] = item.FreightTotalCost;
                    if (item.StockMovementId != null)
                        dr["StockMovementId"] = item.StockMovementId;
                    if (item.StockReceiptDetailId != null)
                        dr["StockReceiptDetailId"] = item.StockReceiptDetailId;

                    if (item.ExpiryDate != null)
                        if (Convert.ToDateTime(item.ExpiryDate) != DateTime.MinValue)
                            dr["ExpiryDate"] = Convert.ToDateTime(item.ExpiryDate);

                    dr["IsTaxIncluded"] = item.IsTaxIncluded;
                    dr["UnitPriceIsTaxIncluded"] = item.UnitPriceIsTaxIncluded;
                    dr["IsZeroRated"] = item.IsZeroRate;

                    if (item.PurchaseRequestDetailId != null)
                        dr["PurchaseRequestDetailId"] = item.PurchaseRequestDetailId;
                    if (item.CostCenterId != null)
                        dr["CostCenterId"] = item.CostCenterId;

                    //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                    //{
                    //    this.colPackedQty.Visible = true;
                    //    this.colPackedUnitCost.Visible = true;
                    //    this.colPackedTotalCost.Visible = true;
                    //    this.colPackageId.Visible = true;
                    //}

                    //dr["PackedQty"] = drSource["PackedQty"];
                    //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                    //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                    //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                    Enterprise.Controls.Globals.ComputeCost(ref dr);
                    Enterprise.Controls.Globals.ComputePrice(dr);
                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                    stockInv = null;
                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                progressBarControl1.Visible = false;
            }
        }

        public void LoadForDeliveryItems(int stockReceiptDetailId, Session session = null)
        {

            if (session == null)
                session = new Session();

            var item = StockReceiptDetail.GetByStockReceiptDetailId(stockReceiptDetailId, session);
            //this.AddKeyColumn();
            //this.SourceXPOobjectName = "DeliveryDetail";

            // this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            //  XPCollection DRs = DeliveryDetail.GetByDeliveryId(purchaseReturnId);

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            // progressBarControl1.Visible = true;
            // progressBarControl1.Reset();
            // progressBarControl1.BackColor = Color.Coral;
            // progressBarControl1.Properties.Step = 1;
            // progressBarControl1.Properties.PercentView = true;
            // progressBarControl1.Properties.Maximum = DRs.Count;
            // progressBarControl1.Properties.Minimum = 0;

            //   if (DRs.Count > 0)
            // {
            //   foreach (DeliveryDetail item in DRs)

            // Stock stock = (Stock)Stock.GetByStockId(item.StockId.StockId);
            DataRow dr;
            dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

            //  dr["Primary_Key"] = item.DeliveryDetailId;
            //   dr["DeliveryId"] = item.DeliveryId;
            // dr["DeliveryDetailId"] = item.DeliveryDetailId;

            if (item.PackageId != null)
                if (item.PackageId > 0)
                {

                    dr["StockPackageType"] = Package.GetByPackageId(Convert.ToInt32(item.PackageId)).StockPackageType;

                    dr["PackageId"] = item.PackageId;
                }
            //if (item.PackageId != 0)

            //    dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId, (int)item.PackageId);
            //else
            //   dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId);
            dr["InventoryId"] = (int)item.InventoryId;

            StockInventory stockInv = StockInventory.GetByInventoryId((int)dr["InventoryId"]);

            dr["OnHand"] = stockInv.OnHand;

            //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
            //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
            //else
            //    dr["Description"] = drSource["Description"];
            dr["StockId"] = item.StockId;
            stock = Stock.GetByStockId((int)item.StockId);

            dr["Description"] = stock.Description;

            if (stock.ShortDescription != null)
                dr["ShortDescription"] = stock.ShortDescription;

            if (stock.StockGenericDescriptionId != null)
                dr["StockGenericDescriptionId"] = stock.StockGenericDescriptionId;
            dr["Description"] = stock.Description;
            //  dr["QtyRqstd"] = item.QtyRqstd;
            dr["Quantity"] = item.QuantityIn;
            dr["SerialNumbers"] = item.SerialNumbers;
            dr["UnitOfMeasure"] = item.UnitOfMeasure;
            dr["UnitCost"] = item.UnitCost;
            dr["TotalCost"] = item.UnitCost * item.QuantityIn;

            //dr["RetailPrice"] = item.RetailPrice;
            //dr["UnitPriceDiscount"] = item.UnitPriceDiscount;
            //dr["Discount"] = item.Discount;


            dr["UnitPrice"] = item.UnitCost;
            dr["TotalPrice"] = item.UnitCost * item.QuantityIn;
            if (item.UnitCostTaxExcluded != null)
                dr["UnitCostTaxExcluded"] = item.UnitCostTaxExcluded;
            if (item.TotalCostTaxExcluded != null)
                dr["TotalCostTaxExcluded"] = item.TotalCostTaxExcluded;
            //if (item.UnitPriceTaxExcluded != null)
            //  dr["UnitPriceTaxExcluded"] = item.UnitPriceTaxExcluded;
            //if (item.TotalPriceTaxExcluded != null)
            //  dr["TotalPriceTaxExcluded"] = item.TotalPriceTaxExcluded;
            if (item.UnitCostTaxIncluded != null)
                dr["UnitCostTaxIncluded"] = item.UnitCostTaxIncluded;
            if (item.TotalCostTaxIncluded != null)
                dr["TotalCostTaxIncluded"] = item.TotalCostTaxIncluded;
            // if (item.UnitPriceTaxIncluded != null)
            //dr["UnitPriceTaxIncluded"] = item.UnitPriceTaxIncluded;
            // if (item.TotalPriceTaxIncluded != null)
            //    dr["TotalPriceTaxIncluded"] = item.TotalPriceTaxIncluded;
            dr["IsSerialized"] = stock.IsItemTracked;
            if (item.FreightCharge > 0)
                dr["FreightIn"] = item.FreightCharge;
            // if (item.StockMovementId != null)
            //  dr["StockMovementId"] = item.StockMovementId;
            if (item.StockReceiptDetailId > 0)
                dr["StockReceiptDetailId"] = item.StockReceiptDetailId;

            if (item.ExpiryDate != null)
                if (Convert.ToDateTime(item.ExpiryDate) != DateTime.MinValue)
                    dr["ExpiryDate"] = Convert.ToDateTime(item.ExpiryDate);

            if (item.CostCenterId != null)
                dr["CostCenterId"] = item.CostCenterId;


            //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
            //{
            //    this.colPackedQty.Visible = true;
            //    this.colPackedUnitCost.Visible = true;
            //    this.colPackedTotalCost.Visible = true;
            //    this.colPackageId.Visible = true;
            //}

            //dr["PackedQty"] = drSource["PackedQty"];
            //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
            //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
            //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
            Enterprise.Controls.Globals.ComputeCost(ref dr);
            Enterprise.Controls.Globals.ComputePrice(dr);
            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

            stockInv = null;
            //progressBarControl1.PerformStep();
            //progressBarControl1.Update();

            //}

            // progressBarControl1.Visible = false;
            //}
        }


        public void LoadStockFromSales(int salesHeaderId, int wareHouseId, Session session = null)
        {

            if (session == null)
                session = new Session();

            this.AddKeyColumn();
            this.SourceXPOobjectName = "SalesDetail";

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            XPCollection saleItems = SalesDetail.GetBySalesHeaderId(salesHeaderId);

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Coral;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = saleItems.Count;
            progressBarControl1.Properties.Minimum = 0;

            if (saleItems.Count > 0)
            {
                foreach (SalesDetail item in saleItems)
                {
                    StockInventory stockInv = StockInventory.GetByInventoryId(item.InventoryId);

                    if (stockInv != null)
                        if (wareHouseId == stockInv.WarehouseId)
                        {
                            // Stock stock = (Stock)Stock.GetByStockId(item.StockId.StockId);
                            DataRow dr;
                            dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                            //  dr["Primary_Key"] = item.SalesDetailId;
                            dr["SalesHeaderId"] = item.SalesHeaderId;
                            dr["SalesDetailId"] = item.SalesDetailId;

                            if (item.PackageId != null)
                                if (item.PackageId > 0)
                                {

                                    dr["StockPackageType"] = Package.GetByPackageId(Convert.ToInt32(item.PackageId)).StockPackageType;

                                    dr["PackageId"] = item.PackageId;
                                }

                            //if (item.PackageId != 0)

                            //    dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId, (int)item.PackageId);
                            //else
                            //   dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId);

                            dr["InventoryId"] = (int)item.InventoryId;

                            dr["OnHand"] = stockInv.OnHand;

                            //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                            //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                            //else
                            //    dr["Description"] = drSource["Description"];

                            dr["StockId"] = item.StockId;
                            stock = Stock.GetByStockId((int)item.StockId);
                            if (stock.StockGenericDescriptionId != null)
                                dr["StockGenericDescriptionId"] = stock.StockGenericDescriptionId;
                            dr["Description"] = stock.Description;
                            dr["QtyRqstd"] = item.Quantity;
                            dr["Quantity"] = item.Quantity;
                            dr["SerialNumbers"] = item.SerialNumbers;
                            dr["UnitOfMeasure"] = item.UnitOfMeasure;
                            dr["UnitCost"] = item.UnitCost;
                            dr["TotalCost"] = item.UnitCost * item.Quantity;
                            if (item.RetailPrice != null)
                                dr["RetailPrice"] = item.RetailPrice;
                            if (item.UnitPriceDiscount != null)
                                dr["UnitPriceDiscount"] = item.UnitPriceDiscount;
                            if (item.Discount > 0)
                                dr["Discount"] = item.Discount;

                            dr["UnitPrice"] = item.UnitPrice;
                            dr["TotalPrice"] = item.UnitPrice * item.Quantity;
                            // if (item.UnitPriceTaxExcluded != null)
                            dr["UnitPriceTaxExcluded"] = item.UnitPriceTaxExcluded;
                            if (item.TotalPriceTaxExcluded != null)
                                dr["TotalPriceTaxExcluded"] = item.TotalPriceTaxExcluded;
                            //if (item.UnitPriceTaxExcluded != null)
                            //    dr["UnitPriceTaxExcluded"] = item.UnitPriceTaxExcluded;
                            //if (item.TotalPriceTaxExcluded != null)
                            //    dr["TotalPriceTaxExcluded"] = item.TotalPriceTaxExcluded;
                            //if (item.UnitPriceTaxIncluded != null)
                            //dr["UnitPriceTaxIncluded"] = Convert.ToDecimal(item.UnitPriceTaxIncluded);
                            if (item.TotalPriceTaxIncluded != null)
                                dr["TotalPriceTaxIncluded"] = item.TotalPriceTaxIncluded;
                            //if (item.UnitPriceTaxIncluded != null)
                            //  dr["UnitPriceTaxIncluded"] = item.UnitPriceTaxIncluded;
                            //if (item.TotalPriceTaxIncluded != null)
                            //    dr["TotalPriceTaxIncluded"] = item.TotalPriceTaxIncluded;
                            dr["IsSerialized"] = stock.IsItemTracked;
                            //if (item.FreightTotalCost != null)
                            //    dr["FreightIn"] = item.FreightTotalCost;
                            if (item.StockMovementId != null)
                                dr["StockMovementId"] = item.StockMovementId;

                            dr["IsTaxIncluded"] = item.IsTaxIncluded;
                            dr["UnitPriceIsTaxIncluded"] = item.UnitPriceIsTaxIncluded;
                            dr["IsZeroRated"] = item.IsZeroRate;

                            if (item.CostCenterId != null)
                                dr["CostCenterId"] = item.CostCenterId;



                            //if (item.StockReceiptDetailId != null)
                            //   dr["StockReceiptDetailId"] = item.StockReceiptDetailId;


                            //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                            //{
                            //    this.colPackedQty.Visible = true;
                            //    this.colPackedUnitCost.Visible = true;
                            //    this.colPackedTotalCost.Visible = true;
                            //    this.colPackageId.Visible = true;
                            //}

                            //dr["PackedQty"] = drSource["PackedQty"];
                            //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                            //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                            //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                            Enterprise.Controls.Globals.ComputeCost(ref dr);

                            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                            stockInv = null;

                        }
                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                progressBarControl1.Visible = false;
            }
        }



        public void LoadStockFromSalesOrder(int salesHeaderId, int wareHouseId, Session session = null)
        {

            if (session == null)
                session = new Session();

            this.AddKeyColumn();
            this.SourceXPOobjectName = "SalesOrderDetail";

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            XPCollection saleItems = SalesOrderDetail.GetSalesOrderDetailsBySalesOrderId(salesHeaderId);

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Coral;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = saleItems.Count;
            progressBarControl1.Properties.Minimum = 0;

            if (saleItems.Count > 0)
            {
                foreach (SalesOrderDetail item in saleItems)
                {
                    StockInventory stockInv = StockInventory.GetByInventoryId(item.InventoryId.StockInventoryId);

                    if (stockInv != null)
                        if (wareHouseId == stockInv.WarehouseId)
                        {
                            // Stock stock = (Stock)Stock.GetByStockId(item.StockId.StockId);
                            DataRow dr;
                            dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                            //  dr["Primary_Key"] = item.SalesDetailId;
                            dr["SalesOrderId"] = item.SalesOrderId;
                            dr["SalesOrderDetailId"] = item.SalesOrderDetailId;

                            if (item.PackageId != null)
                                if (item.PackageId.PackageId > 0)
                                {

                                    dr["StockPackageType"] = Package.GetByPackageId(Convert.ToInt32(item.PackageId)).StockPackageType;

                                    dr["PackageId"] = item.PackageId;
                                }

                            //if (item.PackageId != 0)

                            //    dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId, (int)item.PackageId);
                            //else
                            //   dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId);

                            dr["InventoryId"] = (int)item.InventoryId.StockInventoryId;

                            dr["OnHand"] = stockInv.OnHand;

                            //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                            //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                            //else
                            //    dr["Description"] = drSource["Description"];

                            dr["StockId"] = item.StockId;
                            stock = Stock.GetByStockId((int)item.StockId.StockId);
                            if (stock.StockGenericDescriptionId != null)
                                dr["StockGenericDescriptionId"] = stock.StockGenericDescriptionId;
                            dr["Description"] = stock.Description;
                            dr["QtyRqstd"] = item.Quantity;
                            dr["Quantity"] = item.Quantity;
                            dr["SerialNumbers"] = item.SerialNumbers;
                            dr["UnitOfMeasure"] = item.UnitOfMeasure;
                            dr["UnitCost"] = item.UnitCost;
                            dr["TotalCost"] = item.UnitCost * item.Quantity;
                            if (item.RetailPrice != null)
                                dr["RetailPrice"] = item.RetailPrice;
                            if (item.UnitPriceDiscount != null)
                                dr["UnitPriceDiscount"] = item.UnitPriceDiscount;
                            if (item.Discount > 0)
                                dr["Discount"] = item.Discount;

                            dr["UnitPrice"] = item.UnitPrice;
                            dr["TotalPrice"] = item.UnitPrice * item.Quantity;
                            // if (item.UnitPriceTaxExcluded != null)
                            dr["UnitPriceTaxExcluded"] = item.UnitPriceTaxExcluded;
                            if (item.TotalPriceTaxExcluded != null)
                                dr["TotalPriceTaxExcluded"] = item.TotalPriceTaxExcluded;
                            //if (item.UnitPriceTaxExcluded != null)
                            //    dr["UnitPriceTaxExcluded"] = item.UnitPriceTaxExcluded;
                            //if (item.TotalPriceTaxExcluded != null)
                            //    dr["TotalPriceTaxExcluded"] = item.TotalPriceTaxExcluded;
                            //if (item.UnitPriceTaxIncluded != null)
                            //dr["UnitPriceTaxIncluded"] = Convert.ToDecimal(item.UnitPriceTaxIncluded);
                            if (item.TotalPriceTaxIncluded != null)
                                dr["TotalPriceTaxIncluded"] = item.TotalPriceTaxIncluded;
                            //if (item.UnitPriceTaxIncluded != null)
                            //  dr["UnitPriceTaxIncluded"] = item.UnitPriceTaxIncluded;
                            //if (item.TotalPriceTaxIncluded != null)
                            //    dr["TotalPriceTaxIncluded"] = item.TotalPriceTaxIncluded;
                            dr["IsSerialized"] = stock.IsItemTracked;
                            //if (item.FreightTotalCost != null)
                            //    dr["FreightIn"] = item.FreightTotalCost;
                            //  if (item.StockMovementId!= null)
                            //    dr["StockMovementId"] = item.StockMovementId;

                            dr["IsTaxIncluded"] = item.IsTaxIncluded;
                            dr["UnitPriceIsTaxIncluded"] = item.UnitPriceIsTaxIncluded;
                            dr["IsZeroRated"] = item.IsZeroRate;

                            if (item.CostCenterId != null)
                                dr["CostCenterId"] = item.CostCenterId;



                            //if (item.StockReceiptDetailId != null)
                            //   dr["StockReceiptDetailId"] = item.StockReceiptDetailId;


                            //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                            //{
                            //    this.colPackedQty.Visible = true;
                            //    this.colPackedUnitCost.Visible = true;
                            //    this.colPackedTotalCost.Visible = true;
                            //    this.colPackageId.Visible = true;
                            //}

                            //dr["PackedQty"] = drSource["PackedQty"];
                            //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                            //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                            //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                            Enterprise.Controls.Globals.ComputeCost(ref dr);

                            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                            stockInv = null;

                        }


                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                progressBarControl1.Visible = false;
            }
        }


        public void LoadStockFromSalesOrderByContents(int salesHeaderId, int wareHouseId, Session session = null)
        {

            if (session == null)
                session = new Session();

            this.AddKeyColumn();
            this.SourceXPOobjectName = "SalesOrderDetail";

            this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            XPCollection saleItems = SalesOrderDetail.GetSalesOrderDetailsBySalesOrderId(salesHeaderId);

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Coral;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = saleItems.Count;
            progressBarControl1.Properties.Minimum = 0;

            if (saleItems.Count > 0)
            {
                bool IsDeliverAsDiscrete = false;
                foreach (SalesOrderDetail itemA in saleItems)
                {
                    if (itemA.StockId.IsDerivedStock)
                    {
                        IsDeliverAsDiscrete = false; ;
                        Stock stockA = Stock.GetByStockId(itemA.StockId.StockId);

                        if (MessageBox.Show("Item: " + stockA.Description + " is an assembly with defined descrete compoments. Deliver as Discrete items?", "Deliver as Discrete Dialog", MessageBoxButtons.YesNo) == System.Windows.Forms.DialogResult.Yes)
                        {
                            IsDeliverAsDiscrete = true;
                        }
                        if (IsDeliverAsDiscrete)
                        {
                            Formulation formulation = Formulation.GetByStockId(itemA.StockId.StockId);
                            if (formulation != null)
                            {

                                XPCollection formulationDetails = FormulationDetail.GetByFormulationId(formulation.FormulationId);

                                foreach (FormulationDetail item in formulationDetails)
                                {
                                    Stock stock = Stock.GetByStockId(item.StockId);
                                    int invNo = (int)this.GetInventoryIdByStockIdAndPackageId((int)stock.StockId, (int)stock.PackageId);

                                    StockInventory stockInv = null;

                                    if (invNo > 0)
                                    {
                                        stockInv = StockInventory.GetByInventoryId((int)invNo);
                                    }

                                    if (stockInv != null)
                                        if (wareHouseId == stockInv.WarehouseId)
                                        {
                                            //Stock stock = (Stock)Stock.GetByStockId(item.StockId);

                                            DataRow dataRowDiscreteItem;
                                            dataRowDiscreteItem = this.enterpriseDataset.StockTransactionDetail.NewRow();
                                            // dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                                            dataRowDiscreteItem["FormulationId"] = formulation.FormulationId;
                                            dataRowDiscreteItem["FormulationDetailId"] = item.FormulationDetailId;
                                            //  dr["Primary_Key"] = item.SalesDetailId;
                                            dataRowDiscreteItem["SalesOrderId"] = itemA.SalesOrderId.SalesOrderId;
                                            dataRowDiscreteItem["SalesOrderDetailId"] = itemA.SalesOrderDetailId;

                                            if (stock.PackageId != null)
                                            {
                                                if (stock.PackageId > 0)
                                                {

                                                    package = Package.GetByPackageId(Convert.ToInt32(stock.PackageId));
                                                    if (package != null)
                                                    {
                                                        dataRowDiscreteItem["StockPackageType"] = package.StockPackageType;
                                                        dataRowDiscreteItem["PackageId"] = stock.PackageId;
                                                        dataRowDiscreteItem["UnitOfMeasure"] = package.UnitOfMeasure;
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                dataRowDiscreteItem["UnitOfMeasure"] = stock.UnitOfMeasure;
                                            }

                                            //if (item.PackageId != 0)

                                            //    dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId, (int)item.PackageId);
                                            //else
                                            //   dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId);
                                            //repositoryItemLookUpEditInvLookUp.Properties.EditValue= (int)item.StockInventoryId;
                                            dataRowDiscreteItem["InventoryId"] = (int)item.StockInventoryId;

                                            dataRowDiscreteItem["OnHand"] = stockInv.OnHand;

                                            //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                                            //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                                            //else
                                            //    dr["Description"] = drSource["Description"];

                                            dataRowDiscreteItem["StockId"] = item.StockId;
                                            // stock = Stock.GetByStockId((int)item.StockId);
                                            if (stock.StockGenericDescriptionId != null)
                                                dataRowDiscreteItem["StockGenericDescriptionId"] = stock.StockGenericDescriptionId;
                                            dataRowDiscreteItem["Description"] = stock.Description;
                                            // dr["QtyRqstd"] = item.Quantity;
                                            //dr["Quantity"] = item.Quantity;
                                            //  dr["SerialNumbers"] = item.SerialNumbers;
                                            //dr["UnitOfMeasure"] = stockInv.UnitOfMeasure;
                                            dataRowDiscreteItem["UnitCost"] = stockInv.AverageCost;
                                            //dr["TotalCost"] = item.UnitCost * item.Quantity;
                                            if (stockInv.RetailPrice != null)
                                                dataRowDiscreteItem["RetailPrice"] = stockInv.RetailPrice;
                                            // if (stockInv.UnitPriceDiscount != null)
                                            //     dr["UnitPriceDiscount"] = stockInv.UnitPriceDiscount;
                                            //  if (item.Discount > 0)
                                            //    dr["Discount"] = item.Discount;

                                            // dr["UnitPrice"] = stockInv.UnitPrice;
                                            //   dr["TotalPrice"] = item.UnitPrice * item.Quantity;
                                            // if (item.UnitPriceTaxExcluded != null)
                                            //      dr["UnitPriceTaxExcluded"] = item.UnitPriceTaxExcluded;
                                            //      if (item.TotalPriceTaxExcluded != null)
                                            //        dr["TotalPriceTaxExcluded"] = item.TotalPriceTaxExcluded;
                                            //if (item.UnitPriceTaxExcluded != null)
                                            //    dr["UnitPriceTaxExcluded"] = item.UnitPriceTaxExcluded;
                                            //if (item.TotalPriceTaxExcluded != null)
                                            //    dr["TotalPriceTaxExcluded"] = item.TotalPriceTaxExcluded;
                                            //if (item.UnitPriceTaxIncluded != null)
                                            //dr["UnitPriceTaxIncluded"] = Convert.ToDecimal(item.UnitPriceTaxIncluded);
                                            // if (item.TotalPriceTaxIncluded != null)
                                            //   dr["TotalPriceTaxIncluded"] = item.TotalPriceTaxIncluded;
                                            //if (item.UnitPriceTaxIncluded != null)
                                            //  dr["UnitPriceTaxIncluded"] = item.UnitPriceTaxIncluded;
                                            //if (item.TotalPriceTaxIncluded != null)
                                            //    dr["TotalPriceTaxIncluded"] = item.TotalPriceTaxIncluded;
                                            dataRowDiscreteItem["IsSerialized"] = stock.IsItemTracked;
                                            //if (item.FreightTotalCost != null)
                                            //    dr["FreightIn"] = item.FreightTotalCost;
                                            //  if (item.StockMovementId!= null)
                                            //    dr["StockMovementId"] = item.StockMovementId;

                                            dataRowDiscreteItem["IsTaxIncluded"] = itemA.IsTaxIncluded;
                                            dataRowDiscreteItem["UnitPriceIsTaxIncluded"] = itemA.UnitPriceIsTaxIncluded;
                                            dataRowDiscreteItem["IsZeroRated"] = itemA.IsZeroRate;

                                            if (itemA.CostCenterId != null)
                                                dataRowDiscreteItem["CostCenterId"] = itemA.CostCenterId;



                                            //if (item.StockReceiptDetailId != null)
                                            //   dr["StockReceiptDetailId"] = item.StockReceiptDetailId;


                                            //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                                            //{
                                            //    this.colPackedQty.Visible = true;
                                            //    this.colPackedUnitCost.Visible = true;
                                            //    this.colPackedTotalCost.Visible = true;
                                            //    this.colPackageId.Visible = true;
                                            //}

                                            //dr["PackedQty"] = drSource["PackedQty"];
                                            //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                                            //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                                            //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                                            Enterprise.Controls.Globals.ComputeCost(ref dataRowDiscreteItem);

                                            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dataRowDiscreteItem);

                                            stockInv = null;

                                        }

                                }
                            }
                        }
                    }

                    if (!IsDeliverAsDiscrete)
                    {
                        StockInventory stockInv = null;
                        if (itemA.InventoryId != null)
                            stockInv = itemA.InventoryId;// StockInventory.GetByInventoryId(itemA.InventoryId.StockInventoryId);

                        if (stockInv != null)
                            if (wareHouseId == stockInv.WarehouseId)
                            {
                                // Stock stock = (Stock)Stock.GetByStockId(item.StockId.StockId);
                                DataRow dr;
                                dr = this.enterpriseDataset.StockTransactionDetail.NewRow();

                                //  dr["Primary_Key"] = item.SalesDetailId;
                                dr["SalesOrderId"] = itemA.SalesOrderId;
                                dr["SalesOrderDetailId"] = itemA.SalesOrderDetailId;

                                if (itemA.PackageId != null)
                                    if (itemA.PackageId.PackageId > 0)
                                    {

                                        dr["StockPackageType"] = Package.GetByPackageId(Convert.ToInt32(itemA.PackageId)).StockPackageType;

                                        dr["PackageId"] = itemA.PackageId;
                                    }

                                //if (item.PackageId != 0)

                                //    dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId, (int)item.PackageId);
                                //else
                                //   dr["InventoryId"] = (int)this.GetInventoryIdByStockIdAndPackageId((int)item.StockId);

                                dr["InventoryId"] = (int)itemA.InventoryId.StockInventoryId;

                                dr["OnHand"] = stockInv.OnHand;

                                //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                                //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                                //else
                                //    dr["Description"] = drSource["Description"];

                                dr["StockId"] = itemA.StockId;
                                stock = Stock.GetByStockId((int)itemA.StockId.StockId);
                                if (stock.StockGenericDescriptionId != null)
                                    dr["StockGenericDescriptionId"] = stock.StockGenericDescriptionId;
                                dr["Description"] = stock.Description;
                                dr["QtyRqstd"] = itemA.Quantity;
                                dr["Quantity"] = itemA.Quantity;
                                dr["SerialNumbers"] = itemA.SerialNumbers;
                                dr["UnitOfMeasure"] = itemA.UnitOfMeasure;
                                dr["UnitCost"] = itemA.UnitCost;
                                dr["TotalCost"] = itemA.UnitCost * itemA.Quantity;
                                if (itemA.RetailPrice != null)
                                    dr["RetailPrice"] = itemA.RetailPrice;
                                if (itemA.UnitPriceDiscount != null)
                                    dr["UnitPriceDiscount"] = itemA.UnitPriceDiscount;
                                if (itemA.Discount > 0)
                                    dr["Discount"] = itemA.Discount;

                                dr["UnitPrice"] = itemA.UnitPrice;
                                dr["TotalPrice"] = itemA.UnitPrice * itemA.Quantity;
                                // if (itemA.UnitPriceTaxExcluded != null)
                                dr["UnitPriceTaxExcluded"] = itemA.UnitPriceTaxExcluded;
                                if (itemA.TotalPriceTaxExcluded != null)
                                    dr["TotalPriceTaxExcluded"] = itemA.TotalPriceTaxExcluded;
                                //if (itemA.UnitPriceTaxExcluded != null)
                                //    dr["UnitPriceTaxExcluded"] = itemA.UnitPriceTaxExcluded;
                                //if (itemA.TotalPriceTaxExcluded != null)
                                //    dr["TotalPriceTaxExcluded"] = itemA.TotalPriceTaxExcluded;
                                //if (itemA.UnitPriceTaxIncluded != null)
                                //dr["UnitPriceTaxIncluded"] = Convert.ToDecimal(itemA.UnitPriceTaxIncluded);
                                if (itemA.TotalPriceTaxIncluded != null)
                                    dr["TotalPriceTaxIncluded"] = itemA.TotalPriceTaxIncluded;
                                //if (itemA.UnitPriceTaxIncluded != null)
                                //  dr["UnitPriceTaxIncluded"] = itemA.UnitPriceTaxIncluded;
                                //if (itemA.TotalPriceTaxIncluded != null)
                                //    dr["TotalPriceTaxIncluded"] = itemA.TotalPriceTaxIncluded;
                                dr["IsSerialized"] = stock.IsItemTracked;
                                //if (itemA.FreightTotalCost != null)
                                //    dr["FreightIn"] = itemA.FreightTotalCost;
                                //  if (itemA.StockMovementId!= null)
                                //    dr["StockMovementId"] = itemA.StockMovementId;

                                dr["IsTaxIncluded"] = itemA.IsTaxIncluded;
                                dr["UnitPriceIsTaxIncluded"] = itemA.UnitPriceIsTaxIncluded;
                                dr["IsZeroRated"] = itemA.IsZeroRate;

                                if (itemA.CostCenterId != null)
                                    dr["CostCenterId"] = itemA.CostCenterId;



                                //if (itemA.StockReceiptDetailId != null)
                                //   dr["StockReceiptDetailId"] = itemA.StockReceiptDetailId;


                                //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                                //{
                                //    this.colPackedQty.Visible = true;
                                //    this.colPackedUnitCost.Visible = true;
                                //    this.colPackedTotalCost.Visible = true;
                                //    this.colPackageId.Visible = true;
                                //}

                                //dr["PackedQty"] = drSource["PackedQty"];
                                //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                                //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                                //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                                Enterprise.Controls.Globals.ComputeCost(ref dr);

                                this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                                stockInv = null;

                            }


                    }
                    progressBarControl1.PerformStep();
                    progressBarControl1.Update();

                }

                progressBarControl1.Visible = false;
            }
        }




        public void GetPRStockDetailsViaXPDataView(Int32 purchaseRequestId, string strWhere = null)
        {
            if (this.colDescription.ColumnEdit != null)
                this.colDescription.ColumnEdit.ReadOnly = true;

            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewPRDetailsView) + " FROM PRStockDetailsView ";

            strSQL += " WHERE PurchaseRequestId=" + purchaseRequestId;// + (ExcludeWithPO ? " AND PurchaseOrderId Is Null" : "");
            if (strWhere != null)
                strSQL += strWhere;

            this.xpDataViewPRDetailsView.LoadData(new Session().ExecuteQuery(strSQL));


            // this.pRStockDetailsByGenericDescriptionViewTableAdapter.FillByPurchaseRequestId(this.enterpriseDataset.PRStockDetailsByGenericDescriptionView, purchaseRequestId);
            //  this.enterpriseDataset.StockTransactionDetail.Rows.Clear();
            //  this.enterpriseDataset.StockTransactionDetail.AcceptChanges();
            int num = 0;
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                if (!Convert.IsDBNull(drStock["IsSelected"]))
                    if (Convert.ToBoolean(drStock["IsSelected"]) && Convert.ToDecimal(drStock["TotalCost"]) > 0)
                    {
                        num++;
                        drStock["OrderNumber"] = num;

                    }
                    else
                    {
                        drStock.Delete();
                    }
                else
                    drStock.Delete();

            }

            this.enterpriseDataset.StockTransactionDetail.AcceptChanges();

            foreach (DataViewRecord dr in this.xpDataViewPRDetailsView)
            {
                num++;
                Stock stock = null;
                if (!Convert.IsDBNull(dr["StockId"]))
                {
                    stock = Stock.GetByStockId(Convert.ToInt32(dr["StockId"]));
                    if (stock != null)
                    {
                        XPCollection invStock = StockInventory.GetByStockIdAndWarehouseIdAndPackageId(Convert.ToInt32(stock.StockId), this.WarehouseID, Convert.ToInt32(stock.PackageId));
                        if (invStock.Count > 0)
                        {
                            foreach (StockInventory inv in invStock)
                            {
                                if (inv.PackageId.Equals(stock.PackageId))
                                {
                                    DataRow drs = this.enterpriseDataset.StockTransactionDetail.NewStockTransactionDetailRow();
                                    drs["InventoryId"] = inv.StockInventoryId;
                                    drs["StockId"] = inv.StockId;
                                    drs["Description"] = Convert.ToString(stock.Description);
                                    drs["UnitOfMeasure"] = Convert.ToString(stock.UnitOfMeasure);
                                    drs["OnHand"] = inv.OnHand;
                                    drs["IsSerialized"] = stock.IsItemTracked;


                                    drs["Quantity"] = Convert.ToDecimal(dr["Quantity"]);
                                    drs["PurchaseRequestDetailId"] = dr["PurchaseRequestDetailId"];

                                    drs["UnitCost"] = Convert.ToDecimal(dr["UnitCost"]);
                                    if (!Convert.IsDBNull(dr["UnitCostTax"]))
                                        drs["UnitCostTax"] = Convert.ToDecimal(dr["UnitCostTax"]);

                                    drs["OrderNumber"] = num;

                                    if (!Convert.IsDBNull(dr["CostCenterId"]))
                                        drs["CostCenterId"] = Convert.ToInt32(dr["CostCenterId"]);

                                    this.enterpriseDataset.StockTransactionDetail.Rows.Add(drs);
                                }
                            }
                        }
                    }



                }



                //    if (!Convert.IsDBNull(dr["HostBranchId"]))
                //        drs["PurchaseRequestBranchId"] = Convert.ToInt32(dr["HostBranchId"]);


            }

            //  StockCount = this.stockTransactionDetailBindingSource.Count;

        }

        public void ComputeIngredientsUsed(int FormulationId, int warehouseId, int TargetQuantity)
        {
            if (warehouseId == 0)
                warehouseId = Globals.DefaultBranch.WarehouseId;
            XPCollection formulationDetails = FormulationDetail.GetInventoryIDsByFormulationIdAndWarehouseId(FormulationId, warehouseId);
            this.LoadFormulation(formulationDetails, TargetQuantity, true);


        }


        private bool IsPrimaryKeySet = false;
        public void LoadFormulation(XPCollection DRs, int multiplier = 0, bool IsAappend = true, Session session = null)
        {
            if (session == null)
                session = new Session();

            this.enterpriseDataset.StockTransactionDetail.Columns["QtyRqstd"].DataType = typeof(decimal);

            if (IsAappend && !IsPrimaryKeySet)

                if (this.enterpriseDataset.StockTransactionDetail.PrimaryKey.ToString() != "InventoryId")
                {
                    this.enterpriseDataset.StockTransactionDetail.Columns["InventoryId"].Unique = true;
                    this.enterpriseDataset.StockTransactionDetail.PrimaryKey = new DataColumn[] { this.enterpriseDataset.StockTransactionDetail.Columns["InventoryId"] };
                    IsPrimaryKeySet = true;
                }
                else
                    this.enterpriseDataset.StockTransactionDetail.Rows.Clear();

            this.AddKeyColumn();

            //DevExpress.XtraGrid.Columns.GridColumn colIsActive = new DevExpress.XtraGrid.Columns.GridColumn();

            //colIsActive.Caption = "Is Giveaway";
            //colIsActive.ColumnEdit = this.repositoryItemCheckEdit1;
            //colIsActive.FieldName = "IsActive";
            //colIsActive.Name = "colIsActive";
            //colIsActive.Width = 115;
            //this.gridView1.Columns.Add(colIsActive);



            // XPCollection DRs = new XPCollection(session, typeof(FormulationDetail), CriteriaOperator.Parse("FormulationId=" + formulationId.ToString()));

            // this.purchaseOrderDetailforStockViewTableAdapter.FillByPOId(this.enterpriseDataset.PurchaseOrderDetailforStockView, purchaseOrderId);

            if (DRs.Count > 0)
            {
                bool IsInAlready = false;
                foreach (FormulationDetail item in DRs)
                {
                    IsInAlready = false;
                    Stock stock = (Stock)Stock.GetByStockId(item.StockId);
                    DataRow dr = null;
                    StockInventory stockInventory = StockInventory.GetByInventoryId(item.StockInventoryId);
                    if (IsAappend)
                        dr = this.enterpriseDataset.StockTransactionDetail.Rows.Find(item.StockInventoryId);
                    if (dr == null)
                        dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
                    else
                        IsInAlready = true;
                    //if (item.PackageId != null)
                    //{
                    //    Package pack = new Package()
                    //    pack = pack.Load(Convert.ToInt32(item.PackageId));
                    //    if (pack != null)
                    //    {
                    //        dr["StockPackageType"] = pack.StockPackageType;

                    //        dr["PackageId"] = pack.PackageId;
                    //    }
                    //}
                    // dr["InventoryId"] = item.StockId;
                    //if (item.StockId!=null ) // !Convert.IsDBNull(drSource["StockGenericDescriptionId"]))
                    //    dr["Description"] = item.StockId.drSource["StockGenericDescription"];
                    //else
                    //    dr["Description"] = drSource["Description"];

                    dr["Primary_Key"] = item.FormulationDetailId;
                    dr["StockId"] = item.StockId;
                    dr["InventoryId"] = item.StockInventoryId;
                    //   dr["StockGenericDescriptionId"] = item.StockId.StockGenericDescriptionId;
                    //   dr["Description"] = drSource["Description"];
                    dr["Composition"] = item.Composition;
                    dr["UnitOfMeasure"] = stock.UnitOfMeasure;
                    if (multiplier != 0)
                    {
                        decimal qty = item.Composition * multiplier;
                        if (!Convert.IsDBNull(dr["Quantity"]))
                        {
                            dr["Quantity"] = Convert.ToDecimal(dr["Quantity"]) + qty;
                        }
                        else
                            dr["Quantity"] = qty;
                        dr["TotalCost"] = stockInventory.UnitCost * Convert.ToDecimal(dr["quantity"]);

                        dr["UnitCost"] = stockInventory.UnitCost;
                        dr["OnHand"] = stockInventory.OnHand;
                        dr["QtyRqstd"] = stockInventory.OnHand / item.Composition;

                        // dr["UnitCost"] = item.UnitCost;
                        //  dr["TotalCost"] = item.UnitCost * item.Quantity;

                        //if (Convert.ToDecimal(drSource["PackedQty"]) > 0)
                        //{
                        //    this.colPackedQty.Visible = true;
                        //    this.colPackedUnitCost.Visible = true;
                        //    this.colPackedTotalCost.Visible = true;
                        //    this.colPackageId.Visible = true;
                        //}

                        //dr["PackedQty"] = drSource["PackedQty"];
                        //dr["PackedUnitCost"] = drSource["PackedUnitCost"];
                        //dr["PackedTotalCost"] = drSource["PackedTotalCost"];
                        //dr["PurchaseOrderStockId"] = drSource["PurchaseOrderStockId"];
                        if (!IsInAlready)
                            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

                    }
                }
            }

        }
        private int GetInventoryIdByStockIdAndPackageId(int stockId, int packageId = 0)
        {
            int retValue = 0;
            foreach (DataViewRecord rec in this.xpDataViewStockInventory1)
            {
                if ((int)rec["StockId"] == stockId)
                {
                    if (packageId > 0)
                    {
                        if (!Convert.IsDBNull(rec["PackageId"]))
                            if ((int)rec["PackageId"] == packageId)
                            {
                                retValue = (int)rec["StockInventoryId"];
                            }
                            else
                                retValue = (int)rec["StockInventoryId"];

                    }
                    else
                        retValue = (int)rec["StockInventoryId"];
                }
            }
            return retValue;
        }

        private void gridView1_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {

            if (Enterprise.Controls.Globals.IsEnableInventory)
            {
                if (!IsIgnoreCost)
                {
                    if (IsSaleTransaction)
                        if (stockInvDr != null)
                        {
                            Decimal unitcost = Convert.ToDecimal(stockInvDr["UnitCost"]);

                            Decimal unitPrice = 0;
                            if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"])))
                                unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]));
                            bool IsIgnoreCost = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsGiveAway"]));
                            if (unitPrice <= unitcost && !IsIgnoreCost && CurrentCustomer != null)
                            {
                                MessageBox.Show("Unit Price Cannot be less than or equal to Unit Cost");
                                e.Valid = false;
                                return;
                            }
                        }

                    if (!Enterprise.Controls.Globals.IsIgnoreCosting)
                    {
                        Decimal unitCost = 0;
                        Decimal packUnitCost = 0;
                        Decimal retailPrice = 0;
                        //Decimal packRetailPrice = 0;

                        if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"])))
                            unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitCost"]));
                        if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackUnitCost"])))
                            packUnitCost = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackUnitCost"]));
                        if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"])))
                            retailPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["UnitPrice"]));

                        //if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackUnitPrice"])))
                        //    packRetailPrice = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["PackUnitPrice"]));

                        bool IsGiveAway = Convert.ToBoolean(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["IsGiveAway"]));

                        if (!IsGiveAway)
                        {
                            if (!IsStockDelivery)
                            {
                                if ((unitCost <= 0 && packUnitCost <= 0))
                                {
                                    MessageBox.Show("Unit Cost Cannot be less or equal to 0");
                                    e.Valid = false;
                                    return;
                                }

                                if (retailPrice < unitCost)
                                {
                                    MessageBox.Show("Unit Price Cannot be less than the Unit Cost");
                                    e.Valid = false;
                                    return;
                                }
                            }
                            else
                            {
                                if (retailPrice < unitCost)
                                {
                                    if (MessageBox.Show("Unit Price Cannot be less than the Unit Cost, Allow?", "Validate Unit Price", MessageBoxButtons.OKCancel) == DialogResult.OK)
                                        e.Valid = true;
                                    else
                                        e.Valid = false;
                                    return;
                                }
                            }
                        }
                    }

                }

                if (!Enterprise.Controls.Globals.IsAllowNegativeInventory)
                {
                    decimal qty = 0;
                    int orderNumber = Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["OrderNumber"]));
                    Decimal onHand = Convert.ToDecimal(Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["OnHand"])));
                    if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"])))
                        qty = Convert.ToDecimal(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["Quantity"]));

                    var testValue = gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["InventoryId"]);
                    int invId = 0;
                    if (!Convert.IsDBNull(testValue))
                        invId = Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["InventoryId"]));

                    int keyId = 0;
                    Decimal tobeIssued = 0;
                    object key = null;
                    if (focusedRow != null)
                        key = focusedRow["Primary_Key"];
                    if (key != null)
                        if (!Convert.IsDBNull(focusedRow["Primary_Key"]))
                            keyId = Convert.ToInt32(focusedRow["Primary_Key"]);

                    if (keyId > 0)
                    {
                        if (this.SourceXPOobjectName == "DeliveryDetail")
                        {
                            var drItem = DeliveryDetail.GetByDeliveryDetailId(keyId);
                            if (drItem != null)
                                tobeIssued = qty - (drItem.StockMovementId != null ? drItem.Quantity : 0);
                        }
                        if (this.SourceXPOobjectName == "StockIssuanceDetail")
                        {
                            var drItem = StockIssuanceDetail.GetByStockIssuanceDetailId(keyId);
                            if (drItem != null)
                                tobeIssued = qty - (drItem.StockMovementId != null ? drItem.Quantity : 0);
                        }
                    }
                    else
                        tobeIssued = qty;

                    //Get quantity from previous entry is same items 
                    //tobeIssued += GetQuantityFromSameItems(invId);
                    bool IsPresent = false;
                    if (currentBranch != null)
                    {
                        if (!Convert.IsDBNull(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["StockReceiptDetailId"])))
                        {
                            var rcptDetailId = Convert.ToInt32(gridView1.GetRowCellValue(e.RowHandle, gridView1.Columns["StockReceiptDetailId"]));
                            if (invId > 0)
                                IsPresent = CheckIfAlreadyInList(invId, rcptDetailId, "StockReceiptDetailId");
                        }
                    }
                    else
                    {
                        if (invId > 0)
                            IsPresent = CheckIfAlreadyInList(invId, orderNumber, "OrderNumber");
                    }
                    if (IsPresent)
                    {
                        if (MessageBox.Show("Stock Item Already Exists in the List, Allow this?", "Multiple Same Stock Exists", MessageBoxButtons.YesNo) == DialogResult.Yes)
                            e.Valid = true;
                        else
                            e.Valid = false;
                    }
                    else
                    {
                        if (onHand >= 0)
                            if (tobeIssued > onHand && invId > 0)
                            {
                                MessageBox.Show("Quantity cannot be  more than what is available. To be issued Qty: " + tobeIssued.ToString("N1"));
                                e.Valid = false;
                            }
                    }
                }
                else
                    e.Valid = true;
            }
            else
                e.Valid = true;

            return;
        }


        private decimal GetQuantityFromSameItems(int inventoryId)
        {
            decimal qty = 0;
            foreach (DataRow row in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (row["InventoryId"].Equals(inventoryId))
                    qty += Convert.ToDecimal(row["Quantity"]);
            }
            return qty;
        }

        public string GetRemarksFromAllItems()
        {
            string remarks = string.Empty;
            foreach (EnterpriseDataset.StockTransactionDetailRow row in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (!Convert.IsDBNull(row["Remarks]"]))
                    remarks += $"{Convert.ToString(row["Remarks"])} ";
            }
            return remarks;
        }

        private bool CheckIfAlreadyInList(int inventoryId, int orderNumber, string columnName)
        {
            int count = 0;
            bool IsItemPresent = false;
            foreach (DataRow row in this.enterpriseDataset.StockTransactionDetail.Rows)
            {

                if (row["InventoryId"].Equals(inventoryId) && !row[columnName].Equals(orderNumber))
                {
                    IsItemPresent = true;
                    count++;
                    break;
                }
            }

            return IsItemPresent;

        }

        private void xctlIssueDetail_Load(object sender, EventArgs e)
        {
            if (!this.IsInDesignMode())
            {
                LoadStocks();
                this.colStockPackageType.OptionsColumn.AllowEdit = false;
                this.AddKeyColumn();
                AddIsModifiedColumn();
                AddIntColumn("FormulationDetailId");
                LoadCostCenter();
            }
        }

        private void gridControl1_Click(object sender, EventArgs e)
        {


        }

        //public List<StockConversionDetail> SaveToStoreWithdrawal(StockConversion deliveryHeader)
        //{
        //    List<StockConversionDetail> std = new List<StockConversionDetail>();
        //    foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
        //    {
        //        //Get stock definition details 
        //        stock = new Stock();
        //        stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
        //        StockConversionDetail storeWithdrawal = new StockConversionDetail();
        //        stockInventory = new StockInventory();

        //        storeWithdrawal.StockConversionHeaderId = deliveryHeader.StockConversionId;
        //        storeWithdrawal.TransactionDate = deliveryHeader.TransactionDate;
        //        storeWithdrawal.TransactionId = deliveryHeader.TransactionId;
        //        storeWithdrawal.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
        //        storeWithdrawal.StockId = Convert.ToInt32(drStock["StockId"]);
        //        if (!Convert.IsDBNull(drStock["PackageId"]))
        //            storeWithdrawal.PackageId = Convert.ToInt32(drStock["PackageId"]);
        //        storeWithdrawal.UnitOfMeasure = Package.GetByPackageId(Convert.ToInt32(drStock["PackageId"])).StockPackageType;
        //        storeWithdrawal.QuantityOut = Convert.ToDecimal(drStock["Quantity"]);
        //        storeWithdrawal.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
        //        storeWithdrawal.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
        //        if (stock.IsItemTracked)
        //            storeWithdrawal.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

        //        if (!Convert.IsDBNull(drStock["ExpiryDate"]))
        //        {
        //            if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
        //            {
        //                storeWithdrawal.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
        //            }
        //        }


        //        storeWithdrawal.Save();
        //        storeWithdrawal.Reload();

        //        if (!deliveryHeader.IsDoNotUpdateInventory && Globals.IsEnableInventory)
        //        {
        //            stockInventory = stockInventory.Load(Convert.ToInt32(storeWithdrawal.InventoryId));
        //            if (stockInventory.IsOnline)
        //                stockInventory.Update(storeWithdrawal, stock, deliveryHeader);
        //            if (stock.IsItemTracked)
        //            {
        //                Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
        //                if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
        //                    itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
        //                if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
        //                    itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
        //                if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.StockReturn)
        //                    itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
        //                if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
        //                    itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
        //                if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
        //                    itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
        //                if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
        //                    itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;
        //                if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Disposal)
        //                    itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;


        //                Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), deliveryHeader, storeWithdrawal, itemStatus);
        //            }

        //            stockInventory = null;
        //        }


        //        stock = null;
        //        std.Add(storeWithdrawal);
        //    }
        //    RaiseOnIssuanceDetailSavedEvent();
        //    return std;
        //}

        //  StockIssuanceDetail salesDetail;
        private List<int> deletedRows = null;
        public decimal SaveEditedToStockIssuance(StockIssuance issuanceHeader, Int32 transactionId, bool isDoNotUpdateInventory)
        {
            decimal nconsignedAmount = 0;
            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.ToBoolean(drStock["IsModified"]))
                {
                    stockItem originalStockIssuanceDetailEntry = null;
                    StockIssuanceDetail differenceStockIssuanceDetailEntry = null;
                    stock = new Stock();
                    stockInventory = new StockInventory();
                    stock = stock.Load(Convert.ToInt32(drStock["StockId"]));
                    stockInventory = stockInventory.Load(Convert.ToInt32(drStock["InventoryId"]));

                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        stockIssuanceDetail = StockIssuanceDetail.GetByStockIssuanceDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                        originalStockIssuanceDetailEntry = new stockItem();

                        originalStockIssuanceDetailEntry.UnitCost = stockIssuanceDetail.UnitCost;
                        originalStockIssuanceDetailEntry.TotalCost = stockIssuanceDetail.TotalCost;
                        originalStockIssuanceDetailEntry.Quantity = stockIssuanceDetail.Quantity;                                       //  nOrigStockId = (int)originalStockIssuanceDetailEntry.StockId;

                        originalStockIssuanceDetailEntry.PackageId = stockIssuanceDetail.PackageId;
                        originalStockIssuanceDetailEntry.StockMovementId = stockIssuanceDetail.StockMovementId;
                        originalStockIssuanceDetailEntry.InventoryId = stockIssuanceDetail.InventoryId;
                        originalStockIssuanceDetailEntry.StockId = stockIssuanceDetail.StockId;
                    }
                    else
                    {
                        stockIssuanceDetail = new StockIssuanceDetail();
                        stockIssuanceDetail.StockIssuanceId = issuanceHeader.StockIssuanceId;
                    }
                    if (stockIssuanceDetail == null)
                        stockIssuanceDetail = new StockIssuanceDetail();

                    //   originalStockIssuanceDetailEntry = new StockIssuanceDetail();
                    //   if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    //       originalStockIssuanceDetailEntry = StockIssuanceDetail.GetByStockIssuanceDetailId(Convert.ToInt32(drStock["Primary_Key"]));

                    differenceStockIssuanceDetailEntry = new StockIssuanceDetail();

                    //differenceStockIssuanceDetailEntry = differenceStockIssuanceDetailEntry.Load(Convert.ToInt32(drStock["RecordId"]));

                    //salesDetail..StockIssuanceDate = Convert.ToDateTime(sales.TransactionDate);
                    stockIssuanceDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                    stockIssuanceDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                    stockIssuanceDetail.PackageId = null;
                    stockIssuanceDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                    stockIssuanceDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                    stockIssuanceDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                    stockIssuanceDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                    stockIssuanceDetail.TotalPrice = Convert.ToDecimal(drStock["TotalPrice"]);
                    //stockIssuanceDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                    stockIssuanceDetail.BaseUnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                    // stockIssuanceDetail.Margin = stockIssuanceDetail.TotalAmount - stockIssuanceDetail.TotalCost;
                    // stockIssuanceDetail.ItemIsCancelled = false;
                    //stockIssuanceDetail.StockDescription = stock.Description;
                    // stockIssuanceDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                    // stockIssuanceDetail.MachineName = Convert.ToString(drStock["MachineName"]);
                    // if (!Convert.IsDBNull(drStock["IsSelected"]))
                    //   stockIssuanceDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                    // else
                    //   stockIssuanceDetail.IsTakeOut = false;

                    if (stock.IsItemTracked)
                        issue.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

                    if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                    {
                        if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                        {
                            stockIssuanceDetail.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                        }
                    }

                    stockIssuanceDetail.Save();
                    stockIssuanceDetail.Reload();

                    //stockIssuanceDetail.Save();

                    if (originalStockIssuanceDetailEntry != null)
                    {
                        differenceStockIssuanceDetailEntry.StockId = stockIssuanceDetail.StockId;
                        differenceStockIssuanceDetailEntry.InventoryId = stockIssuanceDetail.InventoryId;
                        differenceStockIssuanceDetailEntry.Quantity = stockIssuanceDetail.Quantity - originalStockIssuanceDetailEntry.Quantity;
                        differenceStockIssuanceDetailEntry.UnitCost = stockIssuanceDetail.UnitCost - originalStockIssuanceDetailEntry.UnitCost;
                        differenceStockIssuanceDetailEntry.TotalCost = stockIssuanceDetail.TotalCost - originalStockIssuanceDetailEntry.TotalCost;
                        differenceStockIssuanceDetailEntry.UnitPrice = stockIssuanceDetail.UnitPrice - originalStockIssuanceDetailEntry.UnitPrice;
                        differenceStockIssuanceDetailEntry.TotalPrice = stockIssuanceDetail.TotalPrice - originalStockIssuanceDetailEntry.TotalPrice;
                        // differenceStockIssuanceDetailEntry.Discount = stockIssuanceDetail.Discount - originalStockIssuanceDetailEntry.Discount;
                        // differenceStockIssuanceDetailEntry.Margin = stockIssuanceDetail.Margin - originalStockIssuanceDetailEntry.Margin;
                    }
                    //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
                    if (!isDoNotUpdateInventory && Globals.IsEnableInventory)
                    {
                        if (stockInventory.IsOnline)
                        {
                            if (originalStockIssuanceDetailEntry != null)
                            {
                                if (stockInventory.StockInventoryId == originalStockIssuanceDetailEntry.InventoryId)
                                {
                                    if (stockInventory.IsOnline)
                                    {
                                        differenceStockIssuanceDetailEntry.StockMovementId = originalStockIssuanceDetailEntry.StockMovementId;
                                        var ret = stockInventory.Change(differenceStockIssuanceDetailEntry, stock, issuanceHeader, stockIssuanceDetail);
                                        //if (ret == null)
                                        //    stockInventory.Update(stockIssuanceDetail, stock, issuanceHeader);
                                    }
                                }
                                else
                                {
                                    // originalStockIssuanceDetailEntry.StockMovementId = null;
                                    stockInventory = StockInventory.GetByInventoryId((int)originalStockIssuanceDetailEntry.InventoryId);


                                    var origIssDtl = new StockIssuanceDetail(); //.GetByStockIssuanceDetailId(stockIssuanceDetail.StockIssuanceDetailId);
                                    origIssDtl.UnitCost = originalStockIssuanceDetailEntry.UnitCost;
                                    origIssDtl.TotalCost = originalStockIssuanceDetailEntry.TotalCost;
                                    origIssDtl.Quantity = originalStockIssuanceDetailEntry.Quantity;                                       //  nOrigStockId = (int)origIssDtl.StockId;

                                    origIssDtl.PackageId = originalStockIssuanceDetailEntry.PackageId;
                                    origIssDtl.StockMovementId = originalStockIssuanceDetailEntry.StockMovementId;
                                    origIssDtl.InventoryId = (int)originalStockIssuanceDetailEntry.InventoryId;
                                    origIssDtl.StockId = (int)originalStockIssuanceDetailEntry.StockId;

                                    stockInventory.ReverseEntry(origIssDtl, Stock.GetByStockId((int)origIssDtl.StockId), issuanceHeader, false);
                                    stockInventory = null;
                                    stockInventory = StockInventory.GetByInventoryId((int)stockIssuanceDetail.InventoryId);
                                    // stockReceiptDetail.InventoryId = stockInventory.ReverseEntry(stockReceiptDetail, stock, stockReceipt, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["UnitPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider);
                                    stockIssuanceDetail.StockMovementId = null;

                                    StockMovementLedger stockMovementLedger = new StockMovementLedger();
                                    if (stockMovementLedger.LastStockMovementId != null)
                                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                                    if (stockMovementLedger != null)
                                    {
                                        //movement ledger date less than issue date
                                        if (stockMovementLedger.TransactionDate.Date <= issuanceHeader.TransactionDate.Date)
                                            stockInventory.Update(stockIssuanceDetail, stock, issuanceHeader);
                                    }
                                    else
                                    {
                                        if (stockIssuanceDetail != null && stock != null && issuanceHeader != null)
                                            stockInventory.Update(stockIssuanceDetail, stock, issuanceHeader);
                                    }
                                    if (Convert.ToBoolean(drStock["IsConsigned"]))
                                        nconsignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                                }
                            }
                            else
                            {
                                if (stockIssuanceDetail != null && stock != null && issuanceHeader != null)
                                    stockInventory.Update(stockIssuanceDetail, stock, issuanceHeader);
                            }


                            if (stock.IsItemTracked)
                            {

                                Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                                if (issuanceHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || issuanceHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                    itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                                if (issuanceHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                    itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                                if (issuanceHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.PurchaseReturn)
                                    itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                if (issuanceHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                    itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                                if (issuanceHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                    itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                if (issuanceHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                    itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;

                                Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, serialNumbers: Convert.ToString(drStock["SerialNumbers"]), stockHeader: issuanceHeader, stockDetail: stockIssuanceDetail, itemStatus: itemStatus, IsEdit: true);

                            }

                            stockInventory = null;
                            stock = null;
                        }



                    }
                }
            }

            if (deletedRows != null)
                if (deletedRows.Count > 0)
                {
                    foreach (int item in deletedRows)
                    {
                        StockIssuanceDetail fd = null;
                        if (!Convert.IsDBNull(item))
                        {
                            fd = StockIssuanceDetail.GetByStockIssuanceDetailId(Convert.ToInt32(item));
                            if (fd != null)
                            {
                                fd.IsCancelled = true;
                                stockInventory = StockInventory.GetByInventoryId(fd.InventoryId);
                                stockInventory.ReverseEntry(fd, Stock.GetByStockId((int)fd.StockId), StockIssuance.GetByStockIssuanceId((int)fd.StockIssuanceId));
                                fd.Delete();
                            }
                        }
                    }

                    new Session().PurgeDeletedObjects();
                }

            return nconsignedAmount;

        }

        public decimal SaveEditedToStockDeliveries(Delivery deliveryHeader, Int32 transactionId, bool isDoNotUpdateInventory, Session session)
        {
            decimal nconsignedAmount = 0;
            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.ToBoolean(drStock["IsModified"]))
                {
                    stockItem originalStockDeliveryDetailEntry = null;
                    DeliveryDetail differenceStockDeliveryDetailEntry = null;
                    stock = new Stock(session);
                    stockInventory = new StockInventory(session);
                    if (!Convert.IsDBNull(drStock["StockId"]))
                        stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]), session: session);
                    if (!Convert.IsDBNull(drStock["InventoryId"]))
                    {
                        stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]), session: session);
                        stock = Stock.GetByStockId(stockInventory.StockId, session: session);
                    }

                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        stockDeliveryDetail = DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(drStock["Primary_Key"]), session);
                        originalStockDeliveryDetailEntry = new stockItem();

                        originalStockDeliveryDetailEntry.UnitCost = stockDeliveryDetail.UnitCost;
                        originalStockDeliveryDetailEntry.TotalCost = Convert.ToDecimal(stockDeliveryDetail.TotalCost);
                        originalStockDeliveryDetailEntry.Quantity = stockDeliveryDetail.Quantity;                                       //  nOrigStockId = (int)originalStockDeliveryDetailEntry.StockId;

                        originalStockDeliveryDetailEntry.PackageId = stockDeliveryDetail.PackageId;
                        originalStockDeliveryDetailEntry.StockMovementId = stockDeliveryDetail.StockMovementId;
                        if (stockDeliveryDetail.InventoryId > 0)
                            originalStockDeliveryDetailEntry.InventoryId = stockDeliveryDetail.InventoryId;
                        originalStockDeliveryDetailEntry.StockId = stockDeliveryDetail.StockId;

                    }
                    else
                    {
                        stockDeliveryDetail = new DeliveryDetail(session);
                        stockDeliveryDetail.DeliveryId = deliveryHeader.DeliveryId;
                    }
                    if (stockDeliveryDetail == null)
                        stockDeliveryDetail = new DeliveryDetail(session);

                    //   originalStockDeliveryDetailEntry = new StockDeliveryDetail();
                    //   if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    //       originalStockDeliveryDetailEntry = StockDeliveryDetail.GetByStockDeliveryDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                    differenceStockDeliveryDetailEntry = new DeliveryDetail(session);
                    //differenceStockDeliveryDetailEntry = differenceStockDeliveryDetailEntry.Load(Convert.ToInt32(drStock["RecordId"]));

                    //salesDetail..StockIssuanceDate = Convert.ToDateTime(sales.TransactionDate);
                    if (!Convert.IsDBNull(drStock["InventoryId"]))
                        stockDeliveryDetail.InventoryId = Convert.ToInt32(drStock["InventoryId"]);
                    stockDeliveryDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                    if (!Convert.IsDBNull(drStock["PackageId"]))
                        stockDeliveryDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);

                    stockDeliveryDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                    stockDeliveryDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                    stockDeliveryDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                    if (!Convert.IsDBNull(drStock["UnitPrice"]))
                    {
                        stockDeliveryDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                        stockDeliveryDetail.TotalAmount = Convert.ToDecimal(drStock["TotalPrice"]);
                    }
                    stockDeliveryDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                    stockDeliveryDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                    stockDeliveryDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPricetaxExcluded"]);
                    stockDeliveryDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);
                    stockDeliveryDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                    stockDeliveryDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                    stockDeliveryDetail.UnitPriceTaxIncluded = Convert.ToDecimal(drStock["UnitPriceTaxIncluded"]);
                    stockDeliveryDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                    //stockDeliveryDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                    stockDeliveryDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                    //stockDeliveryDetail.Margin =stockDeliveryDetail.TotalAmount -stockDeliveryDetail.TotalCost;
                    //stockDeliveryDetail.ItemIsCancelled = false;
                    //stockDeliveryDetail.StockDescription = stock.Description;
                    //stockDeliveryDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                    //stockDeliveryDetail.MachineName = Convert.ToString(drStock["MachineName"]);
                    // if (!Convert.IsDBNull(drStock["IsSelected"]))
                    //  stockDeliveryDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                    // else
                    //  stockDeliveryDetail.IsTakeOut = false;

                    if (!Convert.IsDBNull(drStock["FreightIn"]))
                    {
                        stockDeliveryDetail.FreightTotalCost = Convert.ToDecimal(drStock["FreightIn"]);
                        if (stockInventory != null)
                            if (stockInventory.AddedCost == 0)
                            {
                                if (stockDeliveryDetail.Quantity > 0)
                                {
                                    stockDeliveryDetail.FreightUnitCost = Convert.ToDecimal(drStock["FreightIn"]) / stockDeliveryDetail.Quantity;
                                    stockDeliveryDetail.IsFreightCostEstimated = true;
                                }
                            }
                            else
                                stockDeliveryDetail.FreightUnitCost = stockInventory.AddedCost;
                    }

                    if (!Convert.IsDBNull(drStock["StockReceiptDetailId"]))
                        stockDeliveryDetail.StockReceiptDetailId = Convert.ToInt32(drStock["StockReceiptDetailId"]);

                    if (stock.IsItemTracked)
                        stockDeliveryDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

                    if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                    {
                        if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                        {
                            stockDeliveryDetail.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                        }
                    }

                    if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                        stockDeliveryDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                    if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                        stockDeliveryDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                    if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                        stockDeliveryDetail.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);

                    if (!Convert.IsDBNull(drStock["PurchaseRequestDetailId"]))
                    {
                        stockDeliveryDetail.PurchaseRequestDetailId = Convert.ToInt32(drStock["PurchaseRequestDetailId"]);
                        //PurchaseRequestDetail prDetail = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(drStock["[PurchaseRequestDetailId"]));
                        //if (prDetail != null)
                        //{
                        //    prDetail.QuantityServed += (Convert.ToDecimal(drStock["Quantity"]) - prDetail.QuantityServed);
                        //    prDetail.Save();
                        //    prDetail.Reload();
                        //}

                    }

                    stockDeliveryDetail.Save();
                    stockDeliveryDetail.Reload();

                    if (originalStockDeliveryDetailEntry != null)
                    {
                        differenceStockDeliveryDetailEntry.StockId = stockDeliveryDetail.StockId;
                        if (stockDeliveryDetail.InventoryId > 0)
                            differenceStockDeliveryDetailEntry.InventoryId = stockDeliveryDetail.InventoryId;
                        differenceStockDeliveryDetailEntry.Quantity = stockDeliveryDetail.Quantity - originalStockDeliveryDetailEntry.Quantity;
                        differenceStockDeliveryDetailEntry.UnitCost = stockDeliveryDetail.UnitCost - originalStockDeliveryDetailEntry.UnitCost;
                        differenceStockDeliveryDetailEntry.TotalCost = stockDeliveryDetail.TotalCost - originalStockDeliveryDetailEntry.TotalCost;
                        differenceStockDeliveryDetailEntry.UnitPrice = stockDeliveryDetail.UnitPrice - originalStockDeliveryDetailEntry.UnitPrice;
                        differenceStockDeliveryDetailEntry.TotalAmount = stockDeliveryDetail.TotalAmount - originalStockDeliveryDetailEntry.TotalPrice;
                        // differenceStockDeliveryDetailEntry.Discount =stockDeliveryDetail.Discount - originalStockDeliveryDetailEntry.Discount;
                        // differenceStockDeliveryDetailEntry.Margin =stockDeliveryDetail.Margin - originalStockDeliveryDetailEntry.Margin;
                    }
                    //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));

                    if (!isDoNotUpdateInventory && Globals.IsEnableInventory)
                    {
                        if (stockInventory != null)
                            if (stockInventory.IsOnline)
                            {
                                if (originalStockDeliveryDetailEntry != null)
                                {
                                    if (stockInventory.StockInventoryId.Equals(originalStockDeliveryDetailEntry.InventoryId) && originalStockDeliveryDetailEntry.StockMovementId != null)
                                    {
                                        if (stockInventory.IsOnline)
                                        {
                                            differenceStockDeliveryDetailEntry.StockMovementId = Convert.ToInt32(originalStockDeliveryDetailEntry.StockMovementId);
                                            var ret = stockInventory.Change(differenceStockDeliveryDetailEntry, stock, deliveryHeader, stockDeliveryDetail);
                                            //if (ret == null)
                                            //    stockInventory.Update(stockDeliveryDetail, stock, issuanceHeader);
                                        }
                                    }
                                    else
                                    {
                                        // originalStockDeliveryDetailEntry.StockMovementId = null;
                                        stockInventory = StockInventory.GetByInventoryId((int)originalStockDeliveryDetailEntry.InventoryId);

                                        var origIssDtl = new DeliveryDetail(); //.GetByStockDeliveryDetailId(stockDeliveryDetail.StockDeliveryDetailId);
                                        origIssDtl.UnitCost = originalStockDeliveryDetailEntry.UnitCost;
                                        origIssDtl.TotalCost = originalStockDeliveryDetailEntry.TotalCost;
                                        origIssDtl.Quantity = originalStockDeliveryDetailEntry.Quantity;                                       //  nOrigStockId = (int)origIssDtl.StockId;

                                        origIssDtl.PackageId = originalStockDeliveryDetailEntry.PackageId;
                                        origIssDtl.StockMovementId = Convert.ToInt32(originalStockDeliveryDetailEntry.StockMovementId);
                                        origIssDtl.InventoryId = (int)originalStockDeliveryDetailEntry.InventoryId;
                                        origIssDtl.StockId = (int)originalStockDeliveryDetailEntry.StockId;

                                        if (originalStockDeliveryDetailEntry.StockMovementId != null)
                                            stockInventory.ReverseEntry(origIssDtl, Stock.GetByStockId((int)origIssDtl.StockId), deliveryHeader, false);
                                        stockInventory = null;
                                        stockInventory = StockInventory.GetByInventoryId((int)stockDeliveryDetail.InventoryId);
                                        // stockReceiptDetail.InventoryId = stockInventory.ReverseEntry(stockReceiptDetail, stock, stockReceipt, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["UnitPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider);
                                        stockDeliveryDetail.StockMovementId = null;

                                        StockMovementLedger stockMovementLedger = new StockMovementLedger();
                                        if (stockMovementLedger.LastStockMovementId != null)
                                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                                        if (stockMovementLedger != null)
                                        {
                                            //movement ledger date less than issue date
                                            if (stockMovementLedger.TransactionDate.Date <= deliveryHeader.DeliveryDate)
                                                stockInventory.Update(stockDeliveryDetail, stock, deliveryHeader);
                                        }
                                        else
                                        {
                                            if (stockDeliveryDetail != null && stock != null && deliveryHeader != null)
                                                stockInventory.Update(stockDeliveryDetail, stock, deliveryHeader);
                                        }
                                        if (Convert.ToBoolean(drStock["IsConsigned"]))
                                            nconsignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                                    }



                                }
                                else
                                {
                                    if (stockDeliveryDetail != null && stock != null && deliveryHeader != null)
                                        stockInventory.Update(stockDeliveryDetail, stock, deliveryHeader);

                                }

                                if (stock.IsItemTracked)
                                {
                                    Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.PurchaseReturn)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Adjustment)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.InterBranchSales)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;

                                    Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), deliveryHeader, stockDeliveryDetail, itemStatus: itemStatus, session: session, IsEdit: true);

                                }

                                stockInventory = null;
                                stock = null;
                            }
                    }

                }
            }

            this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
            this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);
            this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);
            this.TotalFreightInCost = Convert.ToDouble(colFreightIn.SummaryItem.SummaryValue);

            if (deletedRows != null)
                if (deletedRows.Count > 0)
                {
                    foreach (int item in deletedRows)
                    {
                        if (!Convert.IsDBNull(item))
                        {
                            DeliveryDetail fd = DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(item));
                            if (fd != null)
                            {

                                fd.IsItemCancelled = true;
                                stockInventory = StockInventory.GetByInventoryId(fd.InventoryId);
                                stock = Stock.GetByStockId(stockInventory.StockId);
                                if (stock.IsItemTracked)
                                {
                                    Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.PurchaseReturn)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Adjustment)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.InterBranchSales)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                                    if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.StockReturn)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.Returned;

                                    // Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), deliveryHeader, stockDeliveryDetail, itemStatus: itemStatus, session: session);

                                    Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, serialNumbers: string.Empty, stockHeader: deliveryHeader, stockDetail: fd, itemStatus: itemStatus, session: session);
                                }

                                stockInventory.ReverseEntry(fd, Stock.GetByStockId((int)fd.StockId), Delivery.GetByDeliveryId((int)fd.DeliveryId));

                                fd.Delete();
                            }
                        }
                    }

                    new Session().PurgeDeletedObjects();
                }

            return nconsignedAmount;

        }



        public decimal SaveEditedToPurchaseReturn(PurchaseReturn purchaseReturnHeader, Int32 transactionId, bool isDoNotUpdateInventory, Session session)
        {
            decimal nconsignedAmount = 0;
            foreach (DataRow drStock in this.enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (Convert.ToBoolean(drStock["IsModified"]))
                {
                    stockItem originalStockPurchaseReturnDetailEntry = null;
                    PurchaseReturnDetail differenceStockPurchaseReturnDetailEntry = null;
                    stock = new Stock(session);
                    stockInventory = new StockInventory(session);
                    if (!Convert.IsDBNull(drStock["StockId"]))
                        stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]), session: session);
                    if (!Convert.IsDBNull(drStock["InventoryId"]))
                    {
                        stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(drStock["InventoryId"]), session: session);
                        stock = Stock.GetByStockId(stockInventory.StockId, session: session);
                    }

                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        purchaseReturnDetail = PurchaseReturnDetail.GetByPurchaseReturnDetailId(Convert.ToInt32(drStock["Primary_Key"]), session);
                        originalStockPurchaseReturnDetailEntry = new stockItem();

                        originalStockPurchaseReturnDetailEntry.UnitCost = purchaseReturnDetail.UnitCost;
                        originalStockPurchaseReturnDetailEntry.TotalCost = Convert.ToDecimal(purchaseReturnDetail.TotalCost);
                        originalStockPurchaseReturnDetailEntry.Quantity = purchaseReturnDetail.Quantity;                                       //  nOrigStockId = (int)originalStockPurchaseReturnDetailEntry.StockId;

                        originalStockPurchaseReturnDetailEntry.PackageId = purchaseReturnDetail.PackageId;
                        originalStockPurchaseReturnDetailEntry.StockMovementId = purchaseReturnDetail.StockMovementId;
                        if (purchaseReturnDetail.StockInventoryId > 0)
                            originalStockPurchaseReturnDetailEntry.InventoryId = purchaseReturnDetail.StockInventoryId;
                        originalStockPurchaseReturnDetailEntry.StockId = purchaseReturnDetail.StockId;

                    }
                    else
                    {
                        purchaseReturnDetail = new PurchaseReturnDetail(session);
                        purchaseReturnDetail.PurchaseReturnId = purchaseReturnHeader.PurchaseReturnId;
                    }
                    if (purchaseReturnDetail == null)
                        purchaseReturnDetail = new PurchaseReturnDetail(session);

                    //   originalStockPurchaseReturnDetailEntry = new StockPurchaseReturnDetail();
                    //   if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    //       originalStockPurchaseReturnDetailEntry = StockPurchaseReturnDetail.GetByStockPurchaseReturnDetailId(Convert.ToInt32(drStock["Primary_Key"]));
                    differenceStockPurchaseReturnDetailEntry = new PurchaseReturnDetail(session);
                    //differenceStockPurchaseReturnDetailEntry = differenceStockPurchaseReturnDetailEntry.Load(Convert.ToInt32(drStock["RecordId"]));

                    //salesDetail..StockIssuanceDate = Convert.ToDateTime(sales.TransactionDate);
                    if (!Convert.IsDBNull(drStock["InventoryId"]))
                        purchaseReturnDetail.StockInventoryId = Convert.ToInt32(drStock["InventoryId"]);
                    purchaseReturnDetail.StockId = Convert.ToInt32(drStock["StockId"]);
                    if (!Convert.IsDBNull(drStock["PackageId"]))
                        purchaseReturnDetail.PackageId = Convert.ToInt32(drStock["PackageId"]);

                    purchaseReturnDetail.Quantity = Convert.ToDecimal(drStock["Quantity"]);
                    purchaseReturnDetail.UnitCost = Convert.ToDecimal(drStock["UnitCost"]);
                    purchaseReturnDetail.TotalCost = Convert.ToDecimal(drStock["TotalCost"]);
                    if (!Convert.IsDBNull(drStock["UnitPrice"]))
                    {
                        purchaseReturnDetail.UnitPrice = Convert.ToDecimal(drStock["UnitPrice"]);
                        purchaseReturnDetail.TotalPrice = Convert.ToDecimal(drStock["TotalPrice"]);
                    }
                    purchaseReturnDetail.UnitCostTaxExcluded = Convert.ToDecimal(drStock["UnitCostTaxExcluded"]);
                    purchaseReturnDetail.TotalCostTaxExcluded = Convert.ToDecimal(drStock["TotalCostTaxExcluded"]);
                    //purchaseReturnDetail.UnitPriceTaxExcluded = Convert.ToDecimal(drStock["UnitPricetaxExcluded"]);
                    //purchaseReturnDetail.TotalPriceTaxExcluded = Convert.ToDecimal(drStock["TotalPriceTaxExcluded"]);
                    purchaseReturnDetail.UnitCostTaxIncluded = Convert.ToDecimal(drStock["UnitCostTaxIncluded"]);
                    purchaseReturnDetail.TotalCostTaxIncluded = Convert.ToDecimal(drStock["TotalCostTaxIncluded"]);
                    //purchaseReturnDetail.UnitPriceTaxIncluded = Convert.ToDecimal(drStock["UnitPriceTaxIncluded"]);
                    //purchaseReturnDetail.TotalPriceTaxIncluded = Convert.ToDecimal(drStock["TotalPriceTaxIncluded"]);
                    //purchaseReturnDetail.Discount = Convert.ToDecimal(drStock["Discount"]);
                    purchaseReturnDetail.UnitOfMeasure = Convert.ToString(drStock["UnitOfMeasure"]);
                    //purchaseReturnDetail.Margin =purchaseReturnDetail.TotalAmount -purchaseReturnDetail.TotalCost;
                    //purchaseReturnDetail.ItemIsCancelled = false;
                    //purchaseReturnDetail.StockDescription = stock.Description;
                    //purchaseReturnDetail.IP_Address = Convert.ToString(drStock["IP_Address"]);
                    //purchaseReturnDetail.MachineName = Convert.ToString(drStock["MachineName"]);
                    // if (!Convert.IsDBNull(drStock["IsSelected"]))
                    //  purchaseReturnDetail.IsTakeOut = Convert.ToBoolean(drStock["IsSelected"]);
                    // else
                    //  purchaseReturnDetail.IsTakeOut = false;

                    //if (!Convert.IsDBNull(drStock["FreightIn"]))
                    //{
                    //    purchaseReturnDetail.FreightTotalCost = Convert.ToDecimal(drStock["FreightIn"]);
                    //    if (stockInventory != null)
                    //        if (stockInventory.AddedCost == 0)
                    //        {
                    //            if (purchaseReturnDetail.Quantity > 0)
                    //            {
                    //                purchaseReturnDetail.FreightUnitCost = Convert.ToDecimal(drStock["FreightIn"]) / purchaseReturnDetail.Quantity;
                    //                purchaseReturnDetail.IsFreightCostEstimated = true;
                    //            }
                    //        }
                    //        else
                    //            purchaseReturnDetail.FreightUnitCost = stockInventory.AddedCost;
                    //}

                    //if (!Convert.IsDBNull(drStock["StockReceiptDetailId"]))
                    //    purchaseReturnDetail.StockReceiptDetailId = Convert.ToInt32(drStock["StockReceiptDetailId"]);

                    if (stock.IsItemTracked)
                        purchaseReturnDetail.SerialNumbers = Convert.ToString(drStock["SerialNumbers"]);

                    //if (!Convert.IsDBNull(drStock["ExpiryDate"]))
                    //{
                    //    if (Convert.ToDateTime(drStock["ExpiryDate"]) != DateTime.MinValue)
                    //    {
                    //        purchaseReturnDetail.ExpiryDate = Convert.ToDateTime(drStock["ExpiryDate"]);
                    //    }
                    //}

                    if (!Convert.IsDBNull(drStock["IsTaxIncluded"]))
                        purchaseReturnDetail.IsTaxIncluded = Convert.ToBoolean(drStock["IsTaxIncluded"]);
                    if (!Convert.IsDBNull(drStock["UnitPriceIsTaxIncluded"]))
                        purchaseReturnDetail.UnitPriceIsTaxIncluded = Convert.ToBoolean(drStock["UnitPriceIsTaxIncluded"]);
                    //if (!Convert.IsDBNull(drStock["IsZeroRated"]))
                    //    purchaseReturnDetail.IsZeroRate = Convert.ToBoolean(drStock["IsZeroRated"]);

                    if (!Convert.IsDBNull(drStock["PurchaseOrderStockId"]))
                    {
                        purchaseReturnDetail.PurchaseOrderStockId = Convert.ToInt32(drStock["PurchaseOrderStockd"]);
                        //PurchaseRequestDetail prDetail = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(drStock["[PurchaseRequestDetailId"]));
                        //if (prDetail != null)
                        //{
                        //    prDetail.QuantityServed += (Convert.ToDecimal(drStock["Quantity"]) - prDetail.QuantityServed);
                        //    prDetail.Save();
                        //    prDetail.Reload();
                        //}

                    }

                    purchaseReturnDetail.Save();
                    purchaseReturnDetail.Reload();

                    if (originalStockPurchaseReturnDetailEntry != null)
                    {
                        differenceStockPurchaseReturnDetailEntry.StockId = purchaseReturnDetail.StockId;
                        if (purchaseReturnDetail.StockInventoryId > 0)
                            differenceStockPurchaseReturnDetailEntry.StockInventoryId = purchaseReturnDetail.StockInventoryId;
                        differenceStockPurchaseReturnDetailEntry.Quantity = purchaseReturnDetail.Quantity - originalStockPurchaseReturnDetailEntry.Quantity;
                        differenceStockPurchaseReturnDetailEntry.UnitCost = purchaseReturnDetail.UnitCost - originalStockPurchaseReturnDetailEntry.UnitCost;
                        differenceStockPurchaseReturnDetailEntry.TotalCost = purchaseReturnDetail.TotalCost - originalStockPurchaseReturnDetailEntry.TotalCost;
                        //differenceStockPurchaseReturnDetailEntry.UnitPrice = purchaseReturnDetail.UnitPrice - originalStockPurchaseReturnDetailEntry.UnitPrice;
                        //differenceStockPurchaseReturnDetailEntry.TotalPrice = purchaseReturnDetail.TotalPrice - originalStockPurchaseReturnDetailEntry.TotalPrice;
                        // differenceStockPurchaseReturnDetailEntry.Discount =purchaseReturnDetail.Discount - originalStockPurchaseReturnDetailEntry.Discount;
                        // differenceStockPurchaseReturnDetailEntry.Margin =purchaseReturnDetail.Margin - originalStockPurchaseReturnDetailEntry.Margin;
                    }
                    //stockInventory.Load(Convert.ToInt32(salesDetail.InventoryId));
                    /*
                    if (!isDoNotUpdateInventory && Globals.IsEnableInventory)
                    {
                        if (stockInventory != null)
                            if (stockInventory.IsOnline)
                            {
                                if (originalStockPurchaseReturnDetailEntry != null)
                                {
                                    if (stockInventory.StockInventoryId.Equals(originalStockPurchaseReturnDetailEntry.InventoryId) && originalStockPurchaseReturnDetailEntry.StockMovementId != null)
                                    {
                                        if (stockInventory.IsOnline)
                                        {
                                            differenceStockPurchaseReturnDetailEntry.StockMovementId = Convert.ToInt32(originalStockPurchaseReturnDetailEntry.StockMovementId);
                                            var ret = stockInventory.Change(differenceStockPurchaseReturnDetailEntry, stock, purchaseReturnHeader, purchaseReturnDetail);
                                            //if (ret == null)
                                            //    stockInventory.Update(purchaseReturnDetail, stock, issuanceHeader);
                                        }
                                    }
                                    else
                                    {
                                        // originalStockPurchaseReturnDetailEntry.StockMovementId = null;
                                        stockInventory = StockInventory.GetByInventoryId((int)originalStockPurchaseReturnDetailEntry.InventoryId);

                                        var origIssDtl = new PurchaseReturnDetail(); //.GetByStockPurchaseReturnDetailId(purchaseReturnDetail.StockPurchaseReturnDetailId);
                                        origIssDtl.UnitCost = originalStockPurchaseReturnDetailEntry.UnitCost;
                                        origIssDtl.TotalCost = originalStockPurchaseReturnDetailEntry.TotalCost;
                                        origIssDtl.Quantity = originalStockPurchaseReturnDetailEntry.Quantity;                                       //  nOrigStockId = (int)origIssDtl.StockId;

                                        origIssDtl.PackageId = (int)originalStockPurchaseReturnDetailEntry.PackageId;
                                        origIssDtl.StockMovementId = Convert.ToInt32(originalStockPurchaseReturnDetailEntry.StockMovementId);
                                        origIssDtl.StockInventoryId = (int)originalStockPurchaseReturnDetailEntry.InventoryId;
                                        origIssDtl.StockId = (int)originalStockPurchaseReturnDetailEntry.StockId;

                                        if (originalStockPurchaseReturnDetailEntry.StockMovementId != null)
                                            stockInventory.ReverseEntry(origIssDtl, Stock.GetByStockId((int)origIssDtl.StockId), purchaseReturnHeader, false);
                                        stockInventory = null;
                                        stockInventory = StockInventory.GetByInventoryId((int)purchaseReturnDetail.StockInventoryId);
                                        // stockReceiptDetail.InventoryId = stockInventory.ReverseEntry(stockReceiptDetail, stock, stockReceipt, Convert.ToInt32(this.TransactionId), stockInventoryList, drStock["UnitPrice"], drStock["WholesalePrice"], drStock["PackageId"], drStock["TagName"], Convert.ToInt32(WarehouseID), Convert.ToBoolean(drStock["IsGiveAway"]), Convert.ToBoolean(drStock["StoreAsPacked"]), MergeConsignmentsOfTheSameProvider: Globals.IsMergeConsignmentsOfTheSameProvider);
                                        purchaseReturnDetail.StockMovementId = null;

                                        StockMovementLedger stockMovementLedger = new StockMovementLedger();
                                        if (stockMovementLedger.LastStockMovementId != null)
                                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                                        if (stockMovementLedger != null)
                                        {
                                            //movement ledger date less than issue date
                                            if (stockMovementLedger.TransactionDate.Date <= purchaseReturnHeader.TransactionDate)
                                                stockInventory.Update(purchaseReturnDetail, stock, purchaseReturnHeader);
                                        }
                                        else
                                        {
                                            if (purchaseReturnDetail != null && stock != null && purchaseReturnHeader != null)
                                                stockInventory.Update(purchaseReturnDetail, stock, purchaseReturnHeader);
                                        }
                                        if (Convert.ToBoolean(drStock["IsConsigned"]))
                                            nconsignedAmount += Convert.ToDecimal(drStock["UnitCost"]);
                                    }



                                }
                                else
                                {
                                    if (purchaseReturnDetail != null && stock != null && purchaseReturnHeader != null)
                                        stockInventory.Update(purchaseReturnDetail, stock, purchaseReturnHeader);

                                }

                                if (stock.IsItemTracked)
                                {
                                    Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.StockReturn)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                        itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;

                                    Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), purchaseReturnHeader, purchaseReturnDetail, itemStatus: itemStatus, session: session, IsEdit: true);

                                }

                                stockInventory = null;
                                stock = null;
                            }
                    }
                    */
                }
            }

            this.TotalItems = Convert.ToInt16(colQuantity.SummaryItem.SummaryValue);
            this.TotalCost = Convert.ToDouble(colTotalCost.SummaryItem.SummaryValue);
            this.TotalPrice = Convert.ToDouble(colTotalPrice.SummaryItem.SummaryValue);
            this.Discount = Convert.ToDouble(colDiscount.SummaryItem.SummaryValue);
            this.TotalFreightInCost = Convert.ToDouble(colFreightIn.SummaryItem.SummaryValue);

            if (deletedRows != null)
                if (deletedRows.Count > 0)
                {
                    foreach (int item in deletedRows)
                    {
                        if (!Convert.IsDBNull(item))
                        {
                            PurchaseReturnDetail fd = PurchaseReturnDetail.GetByPurchaseReturnDetailId(Convert.ToInt32(item));
                            if (fd != null)
                            {

                                fd.IsItemCancelled = true;
                                stockInventory = StockInventory.GetByInventoryId(fd.StockInventoryId);
                                stock = Stock.GetByStockId(stockInventory.StockId);
                                if (stock.IsItemTracked)
                                {
                                    Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.StockReturn)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                    //    itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                                    //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                    itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;

                                    // Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, Convert.ToString(drStock["SerialNumbers"]), purchaseReturnHeader, purchaseReturnDetail, itemStatus: itemStatus, session: session);

                                    Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, serialNumbers: string.Empty, stockHeader: purchaseReturnHeader, stockDetail: fd, itemStatus: itemStatus, session: session);
                                }

                                stockInventory.ReverseEntry(fd, Stock.GetByStockId((int)fd.StockId), PurchaseReturn.GetByPurchaseReturnId((int)fd.PurchaseReturnId));

                                fd.Delete();
                            }
                        }
                    }

                    new Session().PurgeDeletedObjects();
                }

            return nconsignedAmount;

        }





        private void repositoryItemLookUpEditInvLookUp_EditValueChanged(object sender, EventArgs e)
        {
            LookUpEdit sndr = sender as LookUpEdit;
            this.LastInventoryId = Convert.ToInt32(sndr.EditValue);
        }

        //private void repositoryItemLookUpEditPackageType_EditValueChanged(object sender, EventArgs e)
        //{
        //    LookUpEdit lokup = sender as LookUpEdit;
        //    this.packageTableAdapter.FillByPackageType(this.enterpriseDataset.Package, Convert.ToString(lokup.EditValue));
        //    if (this.enterpriseDataset.Package.Rows.Count == 1)
        //    {
        //        DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
        //        DataRow dr = this.enterpriseDataset.Package.Rows[0];
        //        drTrans["PackageId"] = dr["PackageId"];
        //    }

        //}

        private void repositoryItemLookUpEditPackage_EditValueChanged(object sender, EventArgs e)
        {

            LookUpEdit lokup = sender as LookUpEdit;
            if (lokup.EditValue != null)
            {
                DataRowView drTrans = this.stockTransactionDetailBindingSource.Current as DataRowView;
                package = new Package();
                package = package.Load(Convert.ToInt32(lokup.EditValue));
                if (!Convert.IsDBNull(drTrans["PackedQty"]))
                {
                    drTrans["Quantity"] = Convert.ToDecimal(package.NumberOfContents) * Convert.ToDecimal(drTrans["PackedQty"]);

                    if (!Convert.IsDBNull(drTrans["PackedUnitCost"]))
                    {
                        drTrans["UnitCost"] = Convert.ToDecimal(drTrans["PackedUnitCost"]) / package.NumberOfContents;
                        drTrans["PackedTotalCost"] = Convert.ToDecimal(drTrans["PackedUnitCost"]) * Convert.ToDecimal(drTrans["PackedQty"]);
                    }

                    if (!Convert.IsDBNull(drTrans["UnitCost"]))
                    {
                        drTrans["TotalCost"] = Convert.ToDecimal(drTrans["UnitCost"]) * Convert.ToDecimal(drTrans["Quantity"]);
                    }
                }
            }
        }

        private void repositoryItemSearchLookUpEditInv_EditValueChanged(object sender, EventArgs e)
        {
            Session session = new Session();

            SearchLookUpEdit lokup = sender as SearchLookUpEdit;
            GridView view = lokup.Properties.View;
            DataViewRecord selectedItem = view.GetFocusedRow() as DataViewRecord;
            decimal qty = 0;
            bool isAllow = false;

            string stockDescription = "";
            if (selectedItem != null)
                stockDescription = selectedItem["Description"].ToString();

            var stockInvId = selectedItem["StockInventoryId"];

            DataRow drTrans = this.gridView1.GetFocusedDataRow(); //.stockTransactionDetailBindingSource.Current as DataRowView;
            //stockInvDr = this.repositoryItemSearchLookUpEdit1View.GetFocusedRow() as DataViewRecord;

            stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(stockInvId), session: session);

            Stock stock = new Stock();
            stock = stock.Load(stockInventory.StockId);


            // if (stockInventory.OnHand!= null)

            // drTrans["StockId"] = stockInventory.StockId;
            // drTrans["OnHand"] = (decimal)stockInventory.OnHand;
            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsSerialized"], stock.IsItemTracked);

            if (drTrans != null)
            {
                if (stockInventory.ExpiryDate != null)
                {
                    if (stockInventory.ExpiryDate != DateTime.MinValue)
                    {
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["ExpiryDate"], stockInventory.ExpiryDate);
                    }
                }
                //  var testVakue = selectedItem["PurchaseRequestDetailId"];
                if (selectedItem != null && currentBranch != null)
                {
                    var testValue = selectedItem["PurchaseRequestDetailId"];

                    if (testValue != null)
                    {
                        var purchaseRequestDetail = PurchaseRequestDetail.GetByPurchaseRequestDetailId(Convert.ToInt32(testValue), session: session);
                        if (purchaseRequestDetail != null)
                        {
                            var purchaseRequest = PurchaseRequest.GetByPurchaseRequestId(purchaseRequestDetail.PurchaseRequestId, session: session);
                            if (purchaseRequest != null)
                            {
                                if (purchaseRequest.HostBranchId != CurrentBranch.BranchId)
                                {
                                    DialogResult result = MessageBox.Show($"This stock was requested by {Branch.GetByBranchId((int)purchaseRequest.HostBranchId, session: session).BranchCode} with {DocumentInfoView.GetByDocumentId(purchaseRequest.DocumentId).DocNo}. Allow?", "Possible Wrong Destination Branch", MessageBoxButtons.OK);
                                    if (result == DialogResult.Yes)
                                        isAllow = true;
                                }
                            }
                        }

                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PurchaseRequestDetailId"], selectedItem["PurchaseRequestDetailId"]);


                    }
                }

                stockDescription = stockDescription + (stockInventory.Tag != null ? ", Tag: " + stockInventory.Tag.Trim() : "");
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], stockDescription);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["TagName"], stockInventory.Tag);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["InventoryId"], stockInvId);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockId"], stockInventory.StockId);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["OnHand"], (decimal)stockInventory.OnHand);

                if (this.currentBranch != null)
                {
                    if (stockInvDr != null)
                    {
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["OnHand"], (decimal)stockInvDr["OnHand"]);

                        // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], (decimal)stockInventory.UnitCost - (decimal)stockInventory.AddedCost);
                   
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockReceiptDetailId"], (int)stockInvDr["StockReceiptDetailId"]);

                        if (!Convert.IsDBNull(stockInvDr["StockReceiptDetailId"]))
                        {
                            var stockReceiptDetail = StockReceiptDetail.GetByStockReceiptDetailId((int)stockInvDr["StockReceiptDetailId"]);
                            if (stockReceiptDetail != null)
                            {
                                int voucherId = 0;
                                decimal unitPrice = 0;
                                decimal unitCost = 0;
                                decimal unitTaxAmount = 0;
                                bool isSold = false;
                                int referenceDocumentId = 0;
                                int sourceDocumentId = 0;
                                string localRemarks = string.Empty;

                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], (decimal)stockReceiptDetail.UnitCost);
                                //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], (decimal)stockReceiptDetail.UnitPrice);

                                // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["TotalCost"], qty * (decimal)stockInvDr["UnitCost"]);
                                // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["TotalPrice"], qty * (decimal)stockInvDr["UnitPrice"]);

                                if (!stock.IsItemTracked)
                                    if (this.IssuanceTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.StockReturn))
                                    {
                                        StockReceipt stockReceipt = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId);

                                        if (stockReceipt != null)
                                        {
                                            referenceDocumentId = stockReceipt.DocumentId;

                                            if (stockReceipt.DeliveryId != null)
                                            {
                                                sourceDocumentId = (int)stockReceipt.DeliveryId;
                                                var sourceDocInfo = DocumentInfoView.GetByDocumentId((int)sourceDocumentId);
                                                if (sourceDocInfo != null)
                                                {
                                                    if (this.IsDRToBranch)
                                                    {
                                                        if (sourceDocInfo.HostBranchId != this.BranchId)
                                                        {
                                                            MessageBox.Show("This item did came from the branch you specified");
                                                        }
                                                    }
                                                    if (this.IsDRToClient)
                                                    {
                                                    }
                                                    if (this.IsDRToContact)
                                                    {
                                                    }
                                                    if (this.IsDRToCustomer)
                                                    {
                                                    }
                                                    if (this.IsDRToPersonnel)
                                                    {
                                                    }
                                                    if (this.IsDRToSubsidiary)
                                                    {
                                                    }
                                                    if (this.IsDRToDepartment)
                                                    {
                                                    }
                                                    if (this.IsDRToDivision)
                                                    {
                                                    }
                                                    if (this.IsDRToSection)
                                                    {
                                                    }
                                                    if (this.IsDRToMember)
                                                    {
                                                    }
                                                    if (this.IsDRToSupplier)
                                                    {
                                                    }
                                                }
                                            }
                                        }

                                        if (stockReceiptDetail.AP_VoucherId != null)
                                        {
                                            voucherId = (int)stockReceiptDetail.AP_VoucherId;
                                            unitCost = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxExcluded);
                                            unitPrice = stockReceiptDetail.UnitCost;
                                            decimal unitCostTax = Convert.ToDecimal(stockReceiptDetail.UnitCostTax);

                                            isSold = false;
                                            qty = 0;
                                            bool isNull = Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]));

                                            if (!isNull)
                                                qty = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]));

                                            this.AdjustItems = Globals.GetAdjustmentByVoucherId(stock: stock, qty: qty, serialNumbers: "", AdjustItems: this.AdjustItems, voucherId: voucherId, unitPrice: unitPrice, unitCost: unitCost, unitTaxAmount: unitTaxAmount, isSold: isSold, referenceDocumentId: referenceDocumentId, sourceDocumentId: sourceDocumentId);
                                        }


                                    }
                            }
                        }
       
                    }
                }
            }
            else
            {
                if (!Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"])))
                    qty = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]));

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], (decimal)stockInventory.UnitCost);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], (decimal)stockInventory.RetailPrice);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["TotalPrice"], qty * (decimal)stockInventory.RetailPrice);

            }
            // inv = inv.Load();
            if (stockInventory.PackageId != null)
            {
                package = new Package();
                package = package.Load(Convert.ToInt32(stockInventory.PackageId));
                if (package != null)
                {
                    string criteria = "[PackageId]=" + package.PackageId.ToString();
                    xpDataViewPackage1.FilterString = criteria;
                    // this.packageTableAdapter.FillByPackageId(this.enterpriseDataset.Package, package.PackageId);
                    // drTrans["PackageId"] = package.PackageId;
                    // drTrans["StockPackageType"] = package.StockPackageType;
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], package.PackageId);
                    if (package.StockPackageType != null)
                    {
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockPackageType"], package.StockPackageType);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], (string)package.StockPackageType);
                    }
                    else
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], (string)package.UnitOfMeasure);

                }

                if (stock.StockBrandId != null)
                {
                    // drTrans["BrandId"] = stock.StockBrandId;
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["BrandId"], stock.StockBrandId);

                }
                //drTrans["PackageId"] = package.PackageId;
                //drTrans["Contents"] = package.NumberOfContents;
            }
            else
            {
                // drTrans["UnitOfMeasure"] = (string)stock.UnitOfMeasure;
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], (string)stock.UnitOfMeasure);
            }
            if (stock != null)
            {
                stockDescription = stock.Description.Trim() + (stockInventory.Tag != null ? ", Tag: " + stockInventory.Tag.Trim() : "");

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], stockDescription);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["ShortDescription"], (string)stock.ShortDescription + (stockInventory.Tag != null ? " Tag: " + stockInventory.Tag.Trim() : ""));
        
                if (stock.PartNumber != null)
                {
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PartNumber"], (string)stock.PartNumber);

                    //  if (!Convert.IsDBNull(drs["PartNumber"]))
                    //  {
                    XPCollection invList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId((int)stock.StockId, (int)Globals.DefaultBranch.WarehouseId, (int)stock.PackageId, session: session);
                    // if (invList.Count == 1)
                    // {
                }
                var retailPrice = stockInventory.RetailPrice;
                if (retailPrice == 0 && this.CurrentBranch != null)
                    retailPrice = stockInventory.UnitCost;

                if (Convert.ToDecimal(retailPrice) > 0)
                {
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["RetailPrice"], retailPrice);

                    // drs["RetailPrice"] = Convert.ToDecimal(retailPrice);
                    // if (stock.PrimaryBuyerId != null)
                    //     if (stock.PrimaryBuyerId == this.CurrentProvider.ProviderId)
                    if (this.CurrentCustomer != null)
                    {
                        var BuyerDiscountList = BuyerDiscount.GetByCustomerIdAndBranchId(this.CurrentCustomer.CustomerId, Enterprise.Controls.Globals.DefaultBranch.BranchId, session: session);
                        if (BuyerDiscountList != null)
                        {
                            bool IsMatchStock = true;
                            bool IsMatchStockClass = true;
                            bool IsMatchStockCategory = true;
                            bool IsMatchStockPartNumber = true;
                            bool IsMatchStockFamily = true;
                            foreach (BuyerDiscount buyerDiscount in BuyerDiscountList)
                            {
                                if (buyerDiscount.StockId != null)
                                    if (stock.StockId != buyerDiscount.StockId)
                                    {
                                        IsMatchStock = false;
                                        break;
                                    }
                                if (buyerDiscount.StockClassId != null)
                                    if (buyerDiscount.StockClassId != stock.StockClassId)
                                    {
                                        IsMatchStockClass = false;
                                        break;
                                    }
                                if (buyerDiscount.StockCategoryId != null)
                                    if (buyerDiscount.StockCategoryId != stock.StockCategoryId)
                                    {
                                        IsMatchStockCategory = false;
                                        break;
                                    }
                                if (buyerDiscount.StockFamilyId != null)
                                    if (buyerDiscount.StockFamilyId != stock.StockFamilyId)
                                    {
                                        IsMatchStockFamily = false;
                                        break;
                                    }
                                if (buyerDiscount.PartNumber != null)
                                    if (buyerDiscount.PartNumber.Trim() != stock.PartNumber.Trim())
                                    {
                                        IsMatchStockPartNumber = false;
                                        break;
                                    }
                                if (IsMatchStock && IsMatchStockFamily && IsMatchStockClass && IsMatchStockCategory && IsMatchStockPartNumber)
                                {
                                    var unitPriceDiscount = (Convert.ToDecimal(retailPrice) * buyerDiscount.DiscountRate);
                                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], Convert.ToDecimal(retailPrice) - unitPriceDiscount);
                                    // drs["Discount"] = BuyerDiscount.PercentDiscount * 100;
                                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPriceDiscount"], unitPriceDiscount);
                                }
                            }
                        }

                        else
                        {

                            var buyerDiscount = BuyerDiscount.GetByBuyerIsDealerAndBranchId(this.CurrentCustomer.IsDealer, Enterprise.Controls.Globals.DefaultBranch.BranchId, session: session);
                            if (buyerDiscount != null)
                            {
                                var unitPriceDiscount = (Convert.ToDecimal(retailPrice) * buyerDiscount.DiscountRate);
                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], Convert.ToDecimal(retailPrice) - unitPriceDiscount);
                                // drs["Discount"] = BuyerDiscount.PercentDiscount * 100;
                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPriceDiscount"], unitPriceDiscount);

                            }
                        }

                    }


                    // }
                    //  }



                }

                if (stock.IsItemTracked && !IsStockRequest)
                {
                    string remarks = string.Empty;

                    decimal unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));

                    decimal unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]));

                    decimal unitTaxAmount = 0;

                    int itemCount = 0;
                    var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                    decimal freightCost = 0;
                    int? purchaseReturnDetailId = null;
                    bool isBegBal = false;

                    if (!Convert.IsDBNull(drTrans["DeliveryDetailId"]))
                        purchaseReturnDetailId = Convert.ToInt32(drTrans["DeliveryDetailId"]);

                    int? StockReceiptDetailId = null;
                    int? StockBeginningBalanceDetailId = null;

                    if (!Convert.IsDBNull(drTrans["StockReceiptDetailId"]))
                        StockReceiptDetailId = Convert.ToInt32(drTrans["StockReceiptDetailId"]);

                    if (!Convert.IsDBNull(drTrans["StockBeginningBalanceDetailId"]))
                        StockBeginningBalanceDetailId = Convert.ToInt32(drTrans["StockBeginningBalanceDetailId"]);
                    else
                    {
                        if (stockInvDr != null)
                        {
                            var test = stockInvDr.View.Properties["IsBegBal"];
                            if (test != null)
                            {
                                if (!Convert.IsDBNull(stockInvDr["IsBegBal"]))
                                    isBegBal = Convert.ToBoolean(stockInvDr["IsBegBal"]);
                                if (!Convert.IsDBNull(stockInvDr["StockBeginningBalanceDetailId"]))
                                    StockBeginningBalanceDetailId = Convert.ToInt32(stockInvDr["StockBeginningBalanceDetailId"]);
                            }
                        }
                    }

                    int? StockIssuanceDetailId = null;

                    // if (!Convert.IsDBNull(row["StockIssuanceDetailId"]))
                    //     StockIssuanceDetailId = Convert.ToInt32(row["StockIssuanceDetailId"]);

                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], stock.Description);

                    serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock: stock, StockInventoryId: stockInventory.StockInventoryId, serialNumbers: serialNumbers, itemCount: out itemCount, unitPrice: out unitPrice, unitCost: out unitCost, freightCost: out freightCost, purchaseReturnDetailId: purchaseReturnDetailId, stockIssuanceDetailId: StockIssuanceDetailId, stockReceiptDetailId: StockReceiptDetailId, IsBegBal: isBegBal, stockBeginningBalanceDetailId: StockBeginningBalanceDetailId, IsEdit: this.IsEditMode);

                    string insideComponentsDescription = "";
                    int arVoucherId = 0;
                    bool isSold = false;
                    int referenceDocumentId = 0;
                    int sourceDocumentId = 0;
                    if (serialNumbers != null)
                    {
                        if (!string.IsNullOrEmpty(serialNumbers.Trim()))
                        {
                            string[] serials = serialNumbers.Split(',');
                            string referenceDocRemarks = "";
                            string sourceDocRemarks = "";

                            foreach (string sn in serials)
                            {
                  
                                insideComponentsDescription += Enterprise.Controls.Globals.GetInsideComponents(stockId: stock.StockId, serialNumber: sn, session: session);

                                if (this.IssuanceTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.StockReturn) ||
                                    this.IssuanceTypeId == Convert.ToInt32(Enterprise.Controls.StockInventoryMovementMode.PurchaseReturn))
                                {
                                    arVoucherId = 0;
                                    unitPrice = 0;
                                    unitCost = 0;
                                    unitTaxAmount = 0;
                                    isSold = false;
                                    referenceDocumentId = 0;
                                    sourceDocumentId = 0;

                                    string localRemarks = string.Empty;

                                    Enterprise.Controls.Globals.GetAccountsByStockAndSerialNumber(stockId: stock.StockId, serialNumber: sn, voucherId: out arVoucherId, unitCost: out unitCost, unitPrice: out unitPrice, isSold: out isSold, unitCostTax: out unitTaxAmount, referenceDocumentId: out referenceDocumentId, sourceDocumentId: out sourceDocumentId);

                                    if (arVoucherId != null)
                                    {

                                        this.AdjustItems = Globals.GetAdjustmentByVoucherId(stock: stock, qty: 0, serialNumbers: serialNumbers, AdjustItems: this.AdjustItems, voucherId: arVoucherId, unitPrice: unitPrice, unitCost: unitCost, unitTaxAmount, isSold: isSold, referenceDocumentId: referenceDocumentId, sourceDocumentId: sourceDocumentId);


                                    }

                                }
                            }

                            if (!string.IsNullOrEmpty(insideComponentsDescription))
                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Specs"], insideComponentsDescription);
                        }

                        // serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);
                        //serialNumbers = Enterprise.Controls.Globals.GetSerialNumbers(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);

                        if (remarks != string.Empty)
                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Remarks"], remarks);



                        if (this.CurrentBranch != null)
                        {
                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitCost);

                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(freightCost, 2));
                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                        }

                        if (this.CurrentCustomer != null)
                        {
                            // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitCost);

                            //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(freightCost * itemCount,2 ));
                            // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost + Math.Round(freightCost, 2));
                        }
                    }

                }

                if (!Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"])))
                    qty = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]));

                if (!Convert.IsDBNull(qty))
                {
                    if (!stock.IsItemTracked)
                        if (this.currentBranch != null)
                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Convert.ToDecimal(qty) * (decimal)stockInventory.AddedCost);
                }
            }
        }
    

        private void packageTypeBindingSource_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEdit1View_RowCellClick(object sender, DevExpress.XtraGrid.Views.Grid.RowCellClickEventArgs e)
        {

            GridView sndr = (GridView)sender;
            stockInvDr = sndr.GetFocusedRow() as DataViewRecord;
        }

        private void repositoryItemSearchLookUpEdit1View_RowClick(object sender, RowClickEventArgs e)
        {
            GridView sndr = (GridView)sender;
            stockInvDr = sndr.GetFocusedRow() as DataViewRecord;
        }

        public void AddItemRqstd(int stockInvId, decimal Qty = 0)
        {

            DataRow row = enterpriseDataset.StockTransactionDetail.NewRow();
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(stockInvId));

            if (stockInventory.IsActive)
            {
                Stock stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId));
                Package pack = new Package();
                row["StockId"] = stock.StockId;
                row["InventoryId"] = stockInventory.StockInventoryId;
                row["OnHand"] = stockInventory.OnHand;
                row["IsSerialized"] = stock.IsItemTracked;

                row["UnitOfMeasure"] = stock.UnitOfMeasure;
                row["Description"] = stock.Description;
                if (stock.StockBrandId != null)
                    row["BrandId"] = stock.StockBrandId;
                pack = pack.Load(Convert.ToInt32(stock.PackageId));
                if (pack != null)
                {
                    row["PackageId"] = pack.PackageId;
                    row["StockPackageType"] = pack.StockPackageType;
                }
                row["QtyRqstd"] = Qty;
                enterpriseDataset.StockTransactionDetail.Rows.Add(row);
                stockInventory = null;
                stock = null;
                pack = null;
                row = null;
            }

        }

        public void LoadInventoryList()
        {
            progressBarControl1.Visible = true;
            progressBarControl1.Reset();
            progressBarControl1.BackColor = Color.Cyan;
            progressBarControl1.Properties.Step = 1;
            progressBarControl1.Properties.PercentView = true;
            progressBarControl1.Properties.Maximum = this.xpDataViewStockInventory1.Count;
            progressBarControl1.Properties.Minimum = 0;

            foreach (DataViewRecord dr in this.xpDataViewStockInventory1)
            {
                if (!Convert.IsDBNull(dr["StockInventoryId"]))
                    if (!CheckIfExist("InventoryId", dr["StockInventoryId"].ToString()))
                    {
                        DataRow row = enterpriseDataset.StockTransactionDetail.NewRow();
                        StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(dr["StockInventoryId"]));

                        if (stockInventory.IsActive)
                        {
                            Stock stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId));

                            Package pack = new Package();

                            row["StockId"] = stock.StockId;
                            row["InventoryId"] = stockInventory.StockInventoryId;
                            row["OnHand"] = stockInventory.OnHand;
                            row["UnitOfMeasure"] = stock.UnitOfMeasure;
                            row["Description"] = stock.Description;
                            if (stock.StockBrandId != null)
                                row["BrandId"] = stock.StockBrandId;
                            pack = pack.Load(Convert.ToInt32(stock.PackageId));

                            if (pack != null)
                            {
                                row["PackageId"] = pack.PackageId;
                                row["StockPackageType"] = pack.StockPackageType;
                            }

                            enterpriseDataset.StockTransactionDetail.Rows.Add(row);
                            stockInventory = null;
                            stock = null;
                            pack = null;
                            row = null;
                        }
                    }
                progressBarControl1.PerformStep();
                progressBarControl1.Update();

            }
            progressBarControl1.Visible = false;
            enterpriseDataset.StockTransactionDetail.AcceptChanges();

        }


        private bool CheckIfExist(string ColumnName, string searchKey)
        {
            if (this.enterpriseDataset.StockTransactionDetail.Rows.Count > 0)
                foreach (DataRow row in this.enterpriseDataset.StockTransactionDetail.Rows)
                {
                    if (row[ColumnName].ToString() == searchKey)
                        return true;

                }
            return false;

        }

        public void RemoveEmptyStocks()
        {
            foreach (DataRow dr in this.enterpriseDataset.StockTransactionDetail.Rows)
            {

                if (Convert.IsDBNull(dr["PackedQty"]))
                    dr["PackedQty"] = 0;
                if (Convert.IsDBNull(dr["Quantity"]))
                    dr["Quantity"] = 0;

                if ((decimal)dr["Quantity"] == 0 && (decimal)dr["PackedQty"] == 0)
                    dr.Delete();
            }
            enterpriseDataset.StockTransactionDetail.AcceptChanges();

        }
        private void clearThisItemToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (gridView1.SelectedRowsCount > 0)
            {
                var selectedRows = gridView1.GetSelectedRows();

                var drs = new ArrayList();

                for (var i = 0; i < selectedRows.Length; i++)
                {
                    var drv = gridView1.GetDataRow(selectedRows[i]);
                    drs.Add(drv);
                }

                for (var i = 0; i < selectedRows.Length; i++)
                {
                    DataRow dr = drs[i] as DataRow;
                    if (deletedRows == null)
                        deletedRows = new List<int>();
                    if (!Convert.IsDBNull(dr["Primary_Key"]))
                        deletedRows.Add(Convert.ToInt32(dr["Primary_Key"]));
                    dr.Delete();
                }
                enterpriseDataset.StockTransactionDetail.AcceptChanges();
                drs = null;
                selectedRows = null;
            }
        }


        private void clearItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool IsPerformDeleteFromSource = false;
            foreach (DataRow dr in enterpriseDataset.StockTransactionDetail.Rows)
            {
                if (!Convert.IsDBNull(dr["Primary_Key"]))
                {
                    IsPerformDeleteFromSource = true;
                    break;
                }
            }
            ClearItems(IsPerformDeleteFromSource);
        }


        public void ClearItems(bool IsPerformDelete = false)
        {

            if (IsPerformDelete)
                if (MessageBox.Show("Perform delete on source?", "Clear Items", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    foreach (DataRow dr in enterpriseDataset.StockTransactionDetail.Rows)
                    {
                        if (deletedRows == null)
                            deletedRows = new List<int>();
                        if (!Convert.IsDBNull(dr["Primary_Key"]))
                            deletedRows.Add(Convert.ToInt32(dr["Primary_Key"]));
                        //dr.Delete();
                    }
                else
                {
                    if (deletedRows != null)
                    {
                        deletedRows.Clear();
                    }
                }
            enterpriseDataset.StockTransactionDetail.Rows.Clear();
            enterpriseDataset.StockTransactionDetail.AcceptChanges();
        }


        private void reloadStockItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadInventoryList();
        }

        private void removeEmptyItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RemoveEmptyStocks();
        }

        //public void RestoreLayout(string name)
        //{
        //    McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, gridView1);
        //    McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.repositoryItemSearchLookUpEdit1View);
        //    //McREAD.Utilities.CFunctions.RestoreLayoutFromXML(name, this.repositoryItemSearchLookUpEdit2View);


        //}

        //public void SaveLayout(string name)
        //{

        //    McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.gridView1);
        //    McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.repositoryItemSearchLookUpEdit1View);
        //    //McREAD.Utilities.CFunctions.SaveLayoutToXML(name, this.repositoryItemSearchLookUpEdit2View);


        //}


        public void ChangeCaptionOfUoMQty(string caption)
        {
            this.colQuantity.Caption = caption;
        }

        public void ChangeCaptionOfPackedQty(string caption)
        {
            this.colPackedQty.Caption = caption;
        }

        public void ChangeCaptionRqstdQty(string caption)
        {
            this.colQtyRqstd.Caption = caption;
        }
        public void ChangeCaptionQtyPerItem(string caption)
        {
            this.colQtyPerItem.Caption = caption;
        }

        private void repositoryItemSearchLookUpEdit1View_Layout(object sender, EventArgs e)
        {

            // McREAD.Utilities.CFunctions.RestoreLayoutFromXML(fname, this.repositoryItemSearchLookUpEdit1View);

        }

        private void repositoryItemSearchLookUpEdit1View_BeforeLoadLayout(object sender, DevExpress.Utils.LayoutAllowEventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEdit1View_DataSourceChanged(object sender, EventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEditInv_Popup(object sender, EventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.RestoreGridLayout(this.Name);
        }

        private void gridView1_ColumnWidthChanged(object sender, DevExpress.XtraGrid.Views.Base.ColumnEventArgs e)
        {
            //if (e.Column.FieldName == "InventoryId")
            //    this.repositoryItemSearchLookUpEditInv.PopupFormSize = new Size(e.Column.VisibleWidth, 250);

        }

        private void repositoryItemSearchLookUpEditInv_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            SearchLookUpEdit searchLookUp = (sender as SearchLookUpEdit);
            searchLookUp.SaveGridLayout(this.Name);

        }


        public void AddItemIssued(int stockInvId, decimal Qty = 0, DataViewRecord xpdvRow = null, string serialNumber = null)
        {
            DataRow row = this.enterpriseDataset.StockTransactionDetail.NewRow();
            StockInventory stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(stockInvId));

            if (stockInventory.IsActive)
            {
                Stock stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId));
                Package pack = new Package();
                row["StockId"] = stock.StockId;
                row["InventoryId"] = stockInventory.StockInventoryId;
                row["IsSerialized"] = stock.IsItemTracked;

                row["OnHand"] = stockInventory.OnHand;
                row["UnitOfMeasure"] = stock.UnitOfMeasure;
                row["Description"] = stock.Description;
                if (stock.StockBrandId != null)
                    row["BrandId"] = stock.StockBrandId;
                pack = pack.Load(Convert.ToInt32(stock.PackageId));
                if (pack != null)
                {
                    row["PackageId"] = pack.PackageId;
                    row["StockPackageType"] = pack.StockPackageType;
                }
                if (serialNumber != null)
                {
                    string[] sn = null;

                    sn = serialNumber.Split(',');
                    row["Quantity"] = sn.Length;

                    row["SerialNumbers"] = serialNumber;
                }
                else
                    row["Quantity"] = Qty;

                if (xpdvRow != null)
                {
                    if (!Convert.IsDBNull(xpdvRow["UnitCost"]))
                        row["UnitCost"] = Convert.ToDecimal(xpdvRow["UnitCost"]);
                    if (!Convert.IsDBNull(xpdvRow["StockReceiptDetailId"]))
                        row["StockReceiptDetailId"] = Convert.ToInt32(xpdvRow["StockReceiptDetailId"]);
                }

                enterpriseDataset.StockTransactionDetail.Rows.Add(row);
                stockInventory = null;
                stock = null;
                pack = null;
                row = null;
            }
        }


        public void AddItemIssued(Enterprise.Types.GeneratedTypes.XPO.StockOutItem stockOutItem)
        {
            DataRow row = this.enterpriseDataset.StockTransactionDetail.NewRow();

            if (stockOutItem.stockInventory.IsActive)
            {
                //Stock stock = Stock.GetByStockId(Convert.ToInt32(stockInventory.StockId));
                Package pack = new Package();
                row["StockId"] = stockOutItem.stock.StockId;
                row["InventoryId"] = stockOutItem.stockInventory.StockInventoryId;
                row["IsSerialized"] = stockOutItem.stock.IsItemTracked;

                row["OnHand"] = stockOutItem.stockInventory.OnHand;
                row["UnitOfMeasure"] = stockOutItem.stockInventory.GetUoM();
                row["Description"] = stockOutItem.stock.Description;
                //if (stockOutItem.stock.ShortDescription!=null)
                //  row["Shortescription"] = stockOutItem.stock.ShortDescription;
                if (stockOutItem.stock.StockBrandId != null)
                    row["BrandId"] = stockOutItem.stock.StockBrandId;
                pack = pack.Load(Convert.ToInt32(stockOutItem.stock.PackageId));
                if (pack != null)
                {
                    row["PackageId"] = pack.PackageId;
                    row["StockPackageType"] = pack.StockPackageType;
                }

                if (stockOutItem.SerialNumbers != null)
                {
                    string[] sn = null;

                    sn = stockOutItem.SerialNumbers.Split(',');
                    row["Quantity"] = sn.Length;
                    row["SerialNumbers"] = stockOutItem.SerialNumbers;
                }
                else
                    row["Quantity"] = stockOutItem.Quantity;

                row["UnitCost"] = Convert.ToDecimal(stockOutItem.UnitCost + stockOutItem.stockInventory.AddedCost);
                row["UnitPrice"] = Convert.ToDecimal(stockOutItem.UnitPrice);

                if (stockOutItem.StockReceiptDetailId != null)
                    row["StockReceiptDetailId"] = Convert.ToInt32(stockOutItem.StockReceiptDetailId);


                   if (stockOutItem.stock.PartNumber != null)
                    row["PartNumber"] = stockOutItem.stock.PartNumber;
              
                if (stockOutItem.stockInventory.PackageId != null)
                   row["PackageId"] = stockOutItem.stockInventory.PackageId;

              
                row["RetailPrice"] = stockOutItem.stockInventory.RetailPrice;

                row["IsGiveAway"] = stockOutItem.IsIgnoreCost;

              
                //if (unitCost > 0)
                //    dr["UnitCost"] = unitCost;
                //else
                //    dr["UnitCost"] = stockInv.UnitCost;

             
                row["TotalCost"] = stockOutItem.Quantity * Convert.ToDecimal(row["UnitCost"]);

                row["FreightIn"] = Math.Round(stockOutItem.stockInventory.AddedCost * stockOutItem.Quantity, 2);

                if (Enterprise.Controls.Globals.IsUseVAT)
                    row["UnitPriceIsTaxIncluded"] = Enterprise.Controls.Globals.IsUseVAT;
                else
                    row["UnitPriceIsTaxIncluded"] = !stockOutItem.stockInventory.IsRetailPriceVATExclusive;

                decimal vatAmount = 0;
                if (stockOutItem.IsNotVATable)
                {

                    vatAmount = 0; // Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                    row["UnitPrice"] = stockOutItem.UnitPrice; // Math.Round(unitPrice - vatAmount, 2);
                    row["VAT_OutputAmount"] = vatAmount;
                }
                else
                {
                    row["UnitPrice"] = Math.Round(stockOutItem.UnitPrice - vatAmount, 2);                                                     
                    row["VAT_OutputAmount"] = vatAmount;
                }

                row["TotalPrice"] = stockOutItem.Quantity * stockOutItem.UnitPrice;
                row["Discount"] = stockOutItem.DiscountAmount;
                
                row["UnitPriceDiscount"] = stockOutItem.UnitPriceDiscount;
                if (stockOutItem.UnitPriceDiscount > 0)
                    colUnitPrice.Caption = "Discounted Unit Price";

                 if (stockOutItem.IP_Address != "")
                    row["IP_Address"] = stockOutItem.IP_Address;
                if (stockOutItem.MachineName != "")
                    row["MachineName"] = stockOutItem.MachineName;
                if (stockOutItem.IsTakeOUT)
                row["IsSelected"] = stockOutItem.IsTakeOUT; //Is selected field use as take out or dine it
                if (!string.IsNullOrEmpty(stockOutItem.TransDate))
                {                                                                   
                    var strYear = Convert.ToInt32(stockOutItem.TransDate.ToString().Substring(0, 4));
                    var strMonth = Convert.ToInt32(stockOutItem.TransDate.ToString().Substring(4, 2));
                    var strDay = Convert.ToInt32(stockOutItem.TransDate.ToString().Substring(6, 2));
                    row["TransactionDate"] = new DateTime(strYear, strMonth, strDay);

                    if (!string.IsNullOrEmpty(stockOutItem.TransTime))
                    {
                        row["Time"] = Convert.ToInt32(stockOutItem.TransTime);
                        //int strHour = 0;
                        //int strMinutes = 0;
                        //if (TransTime.Length == 4)
                        //{
                        //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 2));
                        //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(2, 2));
                        //}
                        //else
                        //{
                        //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 1));
                        //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(1, 2));
                        //}
                        //dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay, strHour, strMinutes, 0);
                        //  dr["TransactionTime"] = Convert.ToInt32(TransTime);
                    }

                }


                Enterprise.Controls.Globals.ComputeCost(ref row);
                Enterprise.Controls.Globals.ComputePrice(row);



                enterpriseDataset.StockTransactionDetail.Rows.Add(row);
                stockInventory = null;
                stock = null;
                pack = null;
                row = null;
            }
        }

        public void AddSaleItem(StockInventory stockInv, decimal unitPrice, decimal qty, string uom, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = true, decimal discount = 0, decimal unitPriceDiscount = 0, decimal unitCost = 0, bool IsIgnoreCost = false, string serialNumbers=null)
        {
            // string strDate=TransDate.ToString();
            // string strTime=TransTime.ToString();

            stock = Stock.GetByStockId(stockInv.StockId);

            DataRow dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
            //dr["RecordId"] =             //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
            dr["InventoryId"] = stockInv.StockInventoryId;
            if (stock.PartNumber != null)
                dr["PartNumber"] = stock.PartNumber;
            dr["StockId"] = stockInv.StockId;
            dr["OnHand"] = stockInv.OnHand;
            if (stockInv.PackageId != null)
                dr["PackageId"] = stockInv.PackageId;
            dr["Quantity"] = qty;
            dr["RetailPrice"] = stockInv.RetailPrice;

            dr["IsGiveAway"] = IsIgnoreCost;

            if (serialNumbers != null)
                dr["SerialNumbers"] = serialNumbers;

            if (unitCost > 0)
                dr["UnitCost"] = unitCost;
            else
                dr["UnitCost"] = stockInv.UnitCost;
         
            dr["Description"] = stock.Description;

            dr["TotalCost"] = qty * Convert.ToDecimal(dr["UnitCost"]);

            dr["FreightIn"] = Math.Round(stockInv.AddedCost * qty, 2);

            if (Enterprise.Controls.Globals.IsUseVAT)
                dr["UnitPriceIsTaxIncluded"] = Enterprise.Controls.Globals.IsUseVAT;
            else
                dr["UnitPriceIsTaxIncluded"] = !stockInv.IsRetailPriceVATExclusive;

            decimal vatAmount = 0;
            if (IsNotVATable)
            {

                vatAmount = 0; // Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                dr["UnitPrice"] = unitPrice; // Math.Round(unitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }
            else
            {
                dr["UnitPrice"] = Math.Round(unitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }

            dr["TotalPrice"] = qty * unitPrice;
            dr["Discount"] = discount;
            dr["UnitPriceDiscount"] = unitPriceDiscount;
            if (unitPriceDiscount > 0)
                colUnitPrice.Caption = "Discounted Unit Price";

            dr["UnitOfMeasure"] = uom;
            if (ip_address != "")
                dr["IP_Address"] = ip_address;
            if (machineName != "")
                dr["MachineName"] = machineName;
            dr["IsSelected"] = IsTakeOUT; //Is selected field use as take out or dine it
            if (TransDate != "")
            {
                var strYear = Convert.ToInt32(TransDate.ToString().Substring(0, 4));
                var strMonth = Convert.ToInt32(TransDate.ToString().Substring(4, 2));
                var strDay = Convert.ToInt32(TransDate.ToString().Substring(6, 2));
                dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay);

                if (TransTime != "")
                {
                    dr["Time"] = Convert.ToInt32(TransTime);
                    //int strHour = 0;
                    //int strMinutes = 0;
                    //if (TransTime.Length == 4)
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 2));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(2, 2));
                    //}
                    //else
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 1));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(1, 2));
                    //}
                    //dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay, strHour, strMinutes, 0);
                    //  dr["TransactionTime"] = Convert.ToInt32(TransTime);
                }

            }

            Enterprise.Controls.Globals.ComputeCost(ref dr);
            Enterprise.Controls.Globals.ComputePrice(dr);

            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

            // UpdateTotals();

            RaiseOnIssueItemUpdatedEvent();


        }

        public void AddSaleItem(Enterprise.Types.GeneratedTypes.XPO.StockOutItem stockOutItem, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = true, decimal discount = 0, decimal unitPriceDiscount = 0)
        {
            // string strDate=TransDate.ToString();
            // string strTime=TransTime.ToString();

            // stock = Stock.GetByStockId(stockInv.StockId);

            DataRow dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
            //dr["RecordId"] =             //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
            dr["InventoryId"] = stockOutItem.stockInventory.StockInventoryId;
            if (stock.PartNumber != null)
                dr["PartNumber"] = stockOutItem.stock.PartNumber;
            dr["StockId"] = stockOutItem.stockInventory.StockId;
            dr["OnHand"] = stockOutItem.stockInventory.OnHand;
            if (stockOutItem.stockInventory.PackageId != null)
                dr["PackageId"] = stockOutItem.stockInventory.PackageId;
            dr["Quantity"] = stockOutItem.Quantity;
            dr["UnitPrice"] = stockOutItem.UnitPrice;
            dr["UnitCost"] = stockOutItem.UnitCost;

            dr["Description"] = stockOutItem.stock.Description;

            dr["TotalCost"] = stockOutItem.Quantity * stockOutItem.UnitCost;
            dr["FreightIn"] = Math.Round(stockOutItem.stockInventory.AddedCost * stockOutItem.Quantity, 2);
            if (Enterprise.Controls.Globals.IsUseVAT)
                dr["UnitPriceIsTaxIncluded"] = Enterprise.Controls.Globals.IsUseVAT;
            else
                dr["UnitPriceIsTaxIncluded"] = !stockOutItem.stockInventory.IsRetailPriceVATExclusive;

            decimal vatAmount = 0;
            if (IsNotVATable)
            {

                vatAmount = 0; // Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                dr["UnitPrice"] = stockOutItem.UnitPrice; // Math.Round(unitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }
            else
            {
                dr["UnitPrice"] = Math.Round(stockOutItem.UnitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }

            dr["TotalPrice"] = stockOutItem.Quantity * stockOutItem.UnitPrice;
            dr["Discount"] = discount;
            dr["UnitPriceDiscount"] = unitPriceDiscount;
            if (unitPriceDiscount > 0)
                colUnitPrice.Caption = "Discounted Unit Price";

            dr["UnitOfMeasure"] = stockOutItem.stockInventory.GetUoM();
            if (ip_address != "")
                dr["IP_Address"] = ip_address;
            if (machineName != "")
                dr["MachineName"] = machineName;
            dr["IsSelected"] = stockOutItem.IsTakeOut; //Is selected field use as take out or dine it
            if (TransDate != "")
            {
                var strYear = Convert.ToInt32(TransDate.ToString().Substring(0, 4));
                var strMonth = Convert.ToInt32(TransDate.ToString().Substring(4, 2));
                var strDay = Convert.ToInt32(TransDate.ToString().Substring(6, 2));
                dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay);

                if (TransTime != "")
                {
                    dr["Time"] = Convert.ToInt32(TransTime);
                    //int strHour = 0;
                    //int strMinutes = 0;
                    //if (TransTime.Length == 4)
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 2));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(2, 2));
                    //}
                    //else
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 1));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(1, 2));
                    //}
                    //dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay, strHour, strMinutes, 0);
                    //  dr["TransactionTime"] = Convert.ToInt32(TransTime);
                }

            }

            Enterprise.Controls.Globals.ComputeCost(ref dr);
            Enterprise.Controls.Globals.ComputePrice(dr);

            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

            // UpdateTotals();

            RaiseOnIssueItemUpdatedEvent();


        }

        public void AddSaleItem2(int orderNumber, StockInventory stockInv, decimal unitPrice, decimal qty, string uom, string TransDate = "", string TransTime = "", string ip_address = "", string machineName = "", bool IsTakeOUT = false, bool IsNotVATable = false)
        {
            // string strDate=TransDate.ToString();
            // string strTime=TransTime.ToString();

            //   stock = Stock.GetByStockId(stockInv.StockId);


            DataRow dr = this.enterpriseDataset.StockTransactionDetail1.NewRow();
            //dr["RecordId"] =             //salesDetail..SalesDate = Convert.ToDateTime(sales.TransactionDate);
            dr["OrderNumber"] = orderNumber;
            dr["InventoryId"] = stockInv.StockInventoryId;
            dr["StockId"] = stockInv.StockId;
            var stock = Stock.GetByStockId(stockInv.StockId);
            dr["Description"] = stock.ShortDescription;
            stock = null;
            // dr["PackageId"] = stockInv.PackageId;
            dr["Quantity"] = qty;
            dr["UnitCost"] = stockInv.UnitCost;

            dr["TotalCost"] = qty * stockInv.UnitCost;

            dr["FreightIn"] = Math.Round(stockInv.AddedCost * qty, 2);

            decimal vatAmount = 0;
            if (!IsNotVATable)
            {
                vatAmount = Math.Round(unitPrice * Enterprise.Controls.Globals.VAT_OutputRate, 2);
                dr["UnitPrice"] = Math.Round(unitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }
            else
            {
                dr["UnitPrice"] = Math.Round(unitPrice - vatAmount, 2);
                dr["VAT_OutputAmount"] = vatAmount;
            }

            dr["TotalPrice"] = qty * unitPrice;
            dr["Discount"] = 0;
            dr["UnitOfMeasure"] = uom;
            if (ip_address != "")
                dr["IP_Address"] = ip_address;
            if (machineName != "")
                dr["MachineName"] = machineName;
            dr["IsSelected"] = IsTakeOUT; //Is selected field use as take out or dine it
            if (TransDate != "")
            {
                var strYear = Convert.ToInt32(TransDate.ToString().Substring(0, 4));
                var strMonth = Convert.ToInt32(TransDate.ToString().Substring(4, 2));
                var strDay = Convert.ToInt32(TransDate.ToString().Substring(6, 2));
                dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay);
                if (TransTime != "")
                {
                    dr["Time"] = Convert.ToInt32(TransTime);
                    //int strHour = 0;
                    //int strMinutes = 0;
                    //if (TransTime.Length == 4)
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 2));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(2, 2));
                    //}
                    //else
                    //{
                    //    strHour = Convert.ToInt32(TransTime.ToString().Substring(0, 1));
                    //    strMinutes = Convert.ToInt32(TransTime.ToString().Substring(1, 2));
                    //}
                    //dr["TransactionDate"] = new DateTime(strYear, strMonth, strDay, strHour, strMinutes, 0);
                    //  dr["TransactionTime"] = Convert.ToInt32(TransTime);
                }

            }

            Enterprise.Controls.Globals.ComputeCost(ref dr);
            Enterprise.Controls.Globals.ComputePrice(dr);

            this.enterpriseDataset.StockTransactionDetail1.Rows.Add(dr);

        }

        public bool CancelWithdrawalEntries(int transactionId)
        {
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                stockInventory = null;

                var invId = drStock["InventoryId"];
                stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]));
                if (IsPrimaryKeyInserted)
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        var fd = StockIssuanceDetail.GetByStockIssuanceDetailId(Convert.ToInt32(drStock["Primary_Key"]));

                        stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId);
                        fd.IsCancelled = true;
                        fd.Save();
                        if (stockInventory != null)
                        {
                            var origIssuetDtl = StockIssuanceDetail.GetByStockIssuanceDetailId(fd.StockIssuanceDetailId);
                            stockInventory.ReverseEntry(origIssuetDtl, Stock.GetByStockId((int)fd.StockId), StockIssuance.GetByStockIssuanceId((int)fd.StockIssuanceId));
                        }
                    }
            }
            return true;
        }

        public bool CancelDeliveryEntries(int transactionId, Delivery deliveryHeader)
        {
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                stockInventory = null;

                var invId = drStock["InventoryId"];
                stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]));
                if (IsPrimaryKeyInserted)
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        DeliveryDetail fd = DeliveryDetail.GetByDeliveryDetailId(Convert.ToInt32(drStock["Primary_Key"]));

                        stockInventory = StockInventory.GetByInventoryId((int)fd.InventoryId);
                        fd.IsItemCancelled = true;
                        fd.Save();
                        if (stockInventory != null)
                        {
                            var origDeliveryDetail = DeliveryDetail.GetByDeliveryDetailId(fd.DeliveryDetailId);
                            stockInventory.ReverseEntry(origDeliveryDetail, Stock.GetByStockId((int)fd.StockId), deliveryHeader);

                            Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                            if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                            if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                            if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.PurchaseReturn)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                            if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                            if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                            if (deliveryHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.Liquidated;

                            Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, serialNumbers: string.Empty, stockHeader: deliveryHeader, stockDetail: fd, itemStatus: itemStatus, session: stock.Session);

                        }
                    }
            }
            return true;
        }


        public bool CancelPurchaseReturnEntries(int transactionId, PurchaseReturn purchaseReturnHeader)
        {
            foreach (DataRowView drStock in this.stockTransactionDetailBindingSource)
            {
                stockInventory = null;

                var invId = drStock["InventoryId"];
                stock = Stock.GetByStockId(Convert.ToInt32(drStock["StockId"]));
                if (IsPrimaryKeyInserted)
                    if (!Convert.IsDBNull(drStock["Primary_Key"]))
                    {
                        PurchaseReturnDetail fd = PurchaseReturnDetail.GetByPurchaseReturnDetailId(Convert.ToInt32(drStock["Primary_Key"]));

                        stockInventory = StockInventory.GetByInventoryId((int)fd.StockInventoryId);
                        fd.IsItemCancelled = true;
                        fd.Save();
                        if (stockInventory != null)
                        {
                            var origPurchaseReturnDetail = PurchaseReturnDetail.GetByPurchaseReturnDetailId(fd.PurchaseReturnDetailId);
                            stockInventory.ReverseEntry(origPurchaseReturnDetail, Stock.GetByStockId((int)fd.StockId), purchaseReturnHeader);

                            Enterprise.Controls.Globals.ItemStatus itemStatus = new Globals.ItemStatus();
                            //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CashSale || purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.CreditSale)
                            //    itemStatus = Enterprise.Controls.Globals.ItemStatus.Sold;
                            //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.WarehouseTransfer)
                            //    itemStatus = Enterprise.Controls.Globals.ItemStatus.ForSale;
                            //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.StockReturn)
                            //    itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;
                            //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Donate)
                            //    itemStatus = Enterprise.Controls.Globals.ItemStatus.Donated;
                            //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.Accountability)
                            //    itemStatus = Enterprise.Controls.Globals.ItemStatus.IssuedToPersonnel;
                            //if (purchaseReturnHeader.IssuanceTypeId == (int)Enterprise.Controls.Globals.StockIssuanceType.BadOrder)
                                itemStatus = Enterprise.Controls.Globals.ItemStatus.ReturnedToSupplier;

                            Enterprise.Controls.Globals.UpdateItemTracking(stock, stockInventory, serialNumbers: string.Empty, stockHeader: purchaseReturnHeader, stockDetail: fd, itemStatus: itemStatus, session: stock.Session);

                        }
                    }
            }
            return true;
        }





        public void SetGridEditMode(bool status)
        {
            this.gridView1.OptionsBehavior.Editable = status;
        }

        private void gridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            McGridView view = sender as McGridView;
            if (e.Menu == null) return;
            if (!IsBundleMode)
                e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode ON", toolStripToggleBundleModeItem_Click));
            else
                e.Menu.Items.Add(new DXMenuItem("Turn Bundle Mode OFF", toolStripToggleBundleModeItem_Click));

            if (e.HitInfo.InDataRow)
            {
                e.Menu.Items.Add(new DXMenuItem("Delete Selected Item/s", clearThisItemToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Clear Items", clearItemsToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Reload Stock Items", reloadStockItemsToolStripMenuItem_Click));
                e.Menu.Items.Add(new DXMenuItem("Remove Empty Item/s", removeEmptyItemsToolStripMenuItem_Click));
                // e.Menu.Items.Add(new DXMenuItem("Init Inventory Items", initInventoryItemsToolStripMenuItem_Click));
            }

            // view.GridView_PopupMenuShowing(sender, e);
        }

        private void toolStripToggleBundleModeItem_Click(object sender, EventArgs e)
        {
            IsBundleMode = !IsBundleMode;
            if (IsBundleMode)
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName + "_ws", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);
            else
                McREAD.Utilities.CFunctions.RestoreLayoutFromXML(formName + "_rt", this.gridView1, HomeFolder: Enterprise.Controls.Globals.SettingsFolder);

        }

        private void repositoryItemLookUpEditInvLookUp_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {

        }

        private void repositoryItemSearchLookUpEdit1View_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            GridView view = sender as GridView;
            view.GridView_PopupMenuShowing(sender, e);
        }


        public void SetBuyer(Customer customer = null, Member member = null, Branch branch = null, Contact contact = null, Personnel personnel = null, Provider provider = null)
        {
            this.CurrentCustomer = customer;
            this.CurrentPersonnel = personnel;
            this.CurrentProvider = provider;
            this.CurrentMember = member;
            this.CurrentBranch = branch;
            this.CurrentContact = contact;
        }

        private void gridView1_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            DataRow row = this.gridView1.GetFocusedDataRow();

            if (e.Column.FieldName == "SerialNumbers" || e.Column.FieldName == "QuantityIn")
            {
                if (row != null)
                {
                    if (!Convert.IsDBNull(row["StockId"]))
                    {
                        FocusedStock = Stock.GetByStockId(Convert.ToInt32(row["StockId"]));
                        if (FocusedStock != null)
                            if (FocusedStock.IsItemTracked)
                            {
                                TimeSpan timeElapsed = DateTime.Now.Subtract(this.TransactionDate);
                                if (timeElapsed.TotalDays < Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal)
                                {
                                    decimal unitPrice = 0;
                                    decimal unitCost = 0;
                                    if (!Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"])))
                                        unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));

                                    if (!Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"])))
                                        unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]));

                                    int itemCount = 0;
                                    string serialNumbers = "";
                                    if (!Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"])))
                                        serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

                                    var stockInvId = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["InventoryId"]);
                                    if (stockInvId != null)
                                    {
                                        if (!Convert.IsDBNull(stockInvId))
                                            stockInventory = StockInventory.GetByInventoryId((int)stockInvId);
                                        else
                                            stockInventory = null;
                                    }
                                    if (stockInventory != null)
                                    {
                                        decimal freightCost = 0;
                                        int? purchaseReturnDetailId = null;
                                        int? purchaseOrderStockId = null;

                                        if (!Convert.IsDBNull(row["DeliveryDetailId"]))
                                            purchaseReturnDetailId = Convert.ToInt32(row["DeliveryDetailId"]);
                                        int? StockReceiptDetailId = null;

                                        if (!Convert.IsDBNull(row["StockReceiptDetailId"]))
                                            StockReceiptDetailId = Convert.ToInt32(row["StockReceiptDetailId"]);

                                        int? StockIssuanceDetailId = null;

                                        if (!Convert.IsDBNull(row["PurchaseOrderStockId"]))
                                            purchaseOrderStockId = Convert.ToInt32(row["PurchaseOrderStockId"]);


                                        // if (!Convert.IsDBNull(row["StockIssuanceDetailId"]))
                                        //     StockIssuanceDetailId = Convert.ToInt32(row["StockIssuanceDetailId"]);
                                        if (IsEditMode)
                                        {
                                            if (!string.IsNullOrEmpty(serialNumbers.Trim()))
                                            {
                                                string[] toBeSeparateSerialNumbers = null;
                                                serialNumbers = Enterprise.Controls.Globals.GetSerialNumbers(FocusedStock, serialNumbers, itemQty: 1, out itemCount, toBeSeparateSerialNumbers: out toBeSeparateSerialNumbers, IsEdit: this.IsEditMode); //GetSerialNumbers(stock, serialNumbers, out itemCount, IsEdit: Convert.IsDBNull(purchaseReturnDetailId) ? true : !(Convert.ToInt32(quantity) == itemCount));
                                            }
                                            else
                                                serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock: FocusedStock, StockInventoryId: stockInventory.StockInventoryId, serialNumbers: serialNumbers, itemCount: out itemCount, unitPrice: out unitPrice, unitCost: out unitCost, freightCost: out freightCost, purchaseReturnDetailId: string.IsNullOrEmpty(serialNumbers.Trim()) ? null : purchaseReturnDetailId, stockIssuanceDetailId: StockIssuanceDetailId, stockReceiptDetailId: StockReceiptDetailId, IsEdit: this.IsEditMode);

                                        }
                                        else
                                        {
                                            if (this.CurrentProvider != null)
                                            {
                                               // serialNumbers = Enterprise.Controls.Globals.GetSerialNumbers(FocusedStock, serialNumbers, out itemCount, IsEdit: this.IsEditMode); //GetSerialNumbers(stock, serialNumbers, out itemCount, IsEdit: Convert.IsDBNull(purchaseReturnDetailId) ? true : !(Convert.ToInt32(quantity) == itemCount));
                                                serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(FocusedStock,stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost, IsEdit: true, purchaseOrderDetailId: purchaseOrderStockId);

                                            }
                                            else
                                                serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(FocusedStock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost, purchaseReturnDetailId: purchaseReturnDetailId, stockIssuanceDetailId: StockIssuanceDetailId, stockReceiptDetailId: StockReceiptDetailId, IsEdit: this.IsEditMode);
                                        }
                                        // serialNumbers = GetSerialNumbers(stock, serialNumbers, out itemCount);
                                        // serialNumbers =  Enterprise.Controls.Globals.GetSerialNumbers(stock, serialNumbers, itemQty, out itemCount, IsEdit);

                                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);

                                        if (this.currentBranch != null)
                                        {
                                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(freightCost, 2));
                                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitPrice);
                                        }

                                        row["IsModified"] = true;
                                    }
                                }
                            }
                    }
                }
            }

        }
    

        private void repositoryItemCalcEditQty_Click(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            DataRow row = this.gridView1.GetFocusedDataRow();

            if (FocusedStock != null)

                if (FocusedStock.IsItemTracked && row!=null)
                {
                    TimeSpan timeElapsed = DateTime.Now.Subtract(this.TransactionDate);
                    if (timeElapsed.TotalDays < Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal && Globals.BackTrackDaysAllowedForNonRecordedSerializedItemWithdrawal!=0)
                    {
                        decimal freightCost = 0;
                        if (!Convert.IsDBNull(calc.EditValue))
                            if (Convert.ToDecimal(calc.EditValue) == 0)
                            {
                                decimal unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));
                                decimal unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]));

                                int itemCount = 0;
                                var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

                                int? purchaseReturnDetailId = null;
                                int? issuanceDetailId = null;
                                if (!Convert.IsDBNull(row["DeliveryDetailId"]))
                                    purchaseReturnDetailId = Convert.ToInt32(row["DeliveryDetailId"]);

                                // if (!Convert.IsDBNull(row["StockIssuanceDetailId"]))
                                //     issuanceDetailId = Convert.ToInt32(row["StockIssuanceDetailId"]);

                                serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(FocusedStock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost, purchaseReturnDetailId: purchaseReturnDetailId, stockIssuanceDetailId: issuanceDetailId, IsEdit: this.IsEditMode);

                                //serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                                if (this.currentBranch != null)
                                {
                                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(freightCost, 2));
                                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                                }
                                row["IsModified"] = true;
                            }
                            else
                            {
                                decimal unitPrice = 0;
                                decimal unitCost = 0;
                                if (!Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"])))
                                    unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));
                                if (!Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"])))
                                    unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]));

                                int itemCount = 0;

                                var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

                                var stockInvId = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["InventoryId"]);

                                if (stockInvId != null)
                                    stockInventory = StockInventory.GetByInventoryId((int)stockInvId);

                                if (stockInventory != null)
                                {
                                    int? purchaseReturnDetailId = null;
                                    int? issuanceDetailId = null;
                                    if (!Convert.IsDBNull(row["DeliveryDetailId"]))
                                        purchaseReturnDetailId = Convert.ToInt32(row["DeliveryDetailId"]);

                                    //     if (!Convert.IsDBNull(row["StockIssuanceDetailId"]))
                                    //         issuanceDetailId = Convert.ToInt32(row["StockIssuanceDetailId"]);

                                    serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(FocusedStock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost, purchaseReturnDetailId: purchaseReturnDetailId, stockIssuanceDetailId: issuanceDetailId, IsEdit: this.IsEditMode);

                                    //serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                                    if (this.currentBranch != null)
                                    {

                                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(freightCost, 2));

                                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                                    }
                                }
                            }
                    }
                }
        }

        private void repositoryItemCalcEditQty_EditValueChanged(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;

            if (Convert.ToDecimal(calc.EditValue) == 0)
            {
                DataRow currentRow = gridView1.GetFocusedDataRow() as DataRow;
                Enterprise.Controls.Globals.ComputePrice(currentRow);


            }

            else
            {
                //var qty = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"]);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], calc.EditValue);

                if (stockInventory != null)
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(stockInventory.AddedCost * Convert.ToDecimal(calc.EditValue), 2));


            }
        }

        private void repositoryItemCalcEditQty_DoubleClick(object sender, EventArgs e)
        {
            CalcEdit calc = sender as CalcEdit;
            if (stock != null)
                if (stock.IsItemTracked)
                {
                    if (Convert.ToDecimal(calc.EditValue) == 0)
                    {
                        decimal unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));
                        decimal unitCost = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]));

                        int itemCount = 0;
                        var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                        decimal freightCost = 0;
                        serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost, IsEdit: this.IsEditMode);

                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);
                        if (this.currentBranch != null)
                        {
                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(freightCost, 2));
                            gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                        }
                    }

                }
                else
                {

                }
        }

        private void gridView1_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            GridView view = sender as GridView;
            focusedRow = view.GetFocusedRow() as DataRowView;
          
            if (focusedRow != null)
            {

                if (!Convert.IsDBNull(focusedRow["InventoryId"]))
                {
                    FocusedStockInventoryId = Convert.ToInt32(focusedRow["InventoryId"]);
                    stockInventory = StockInventory.GetByInventoryId(FocusedStockInventoryId);
                }
                if (!Convert.IsDBNull(focusedRow["StockId"]))
                {
                    FocusedStock = Stock.GetByStockId(Convert.ToInt32(focusedRow["StockId"]));
                }
            }

        }

        private void gridView1_CustomRowCellEdit(object sender, CustomRowCellEditEventArgs e)
        {
            //if (e.Column != null)
            //    if (e.Column.FieldName != string.Empty)
            //        if (e.Column.FieldName.Trim().ToLower() == "inventoryid")
            //        {
            //            //GridView view = sender as GridView;
            //            //bool actionsAvailable = Convert.ToBoolean(view.GetRowCellValue(e.RowHandle, "Mark"));
            //            e.RepositoryItem = CurrentBranch != null ? repositoryItemMcSearchLookUpEditInv2 : repositoryItemMcSearchLookUpEditInv;
            //        }
        }

        private void gridView1_ShowingEditor(object sender, CancelEventArgs e)
        {
            McGridView View = sender as McGridView;
            if (View.FocusedColumn == colInventoryId)
            {
                // obtaining the active editor 
                var editor = View.ActiveEditor;// as McSearchLookUpEdit;
                // invoking the editor's popup window 
              //  editor.Size = new Size(View.FocusedColumn.Width, 250);
              //  editor.ShowPopup();
            }
        }

        private void gridView1_HiddenEditor(object sender, EventArgs e)
        {

        }

        private void mcGridView1_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {

        }



        public void LoadStocks()
        {
            string strSQL = "SELECT " + McREAD.Utilities.MoreFunctions.GetFields(this.xpDataViewStock) + " FROM StockViewByDescription WHERE StockId NOT in (SELECT Distinct StockId FROM StockInventory INNER JOIN Branch ON Branch.WarehouseId=StockInventory.WarehouseId)";
            var viewData = new Session().ExecuteQuery(strSQL);
            this.xpDataViewStock.LoadData(viewData);
        }

        private void repositoryItemMcSearchLookUpEditStock_EditValueChanged(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            GridView view = lok.Properties.View;
            DataViewRecord selectedItem = view.GetFocusedRow() as DataViewRecord;


            if (lok.EditValue != null)
            {
                stockInventory = null;// StockInventory.GetByInventoryId(Convert.ToInt32(lok.EditValue));
                stock = Stock.GetByStockId(Convert.ToInt32(lok.EditValue));


                //                if (!Convert.IsDBNull(selectedItem["UnitCost"]))
                //                  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], selectedItem["UnitCost"]);
                //gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["InventoryId"], stockInventory.StockInventoryId);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsSerialized"], stock.IsItemTracked);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Description"], stock.Description);

                if (stockInventory != null)
                {
                    if (stockInventory.PackageId != null)
                    {
                        package = new Package();
                        package = package.Load(Convert.ToInt32(stockInventory.PackageId));
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], stockInventory.PackageId);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], package.UnitOfMeasure);
                        package = null;
                    }
                }
                else
                {
                    if (stock != null)
                    {
                        package = new Package();
                        package = package.Load(Convert.ToInt32(stock.PackageId));

                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PackageId"], stock.PackageId);
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitOfMeasure"], package.UnitOfMeasure);
                        package = null;
                    }
                }

                if (stock == null && stockInventory != null)
                    stock = Stock.GetByStockId(stockInventory.StockId);

                if (stock.PartNumber != null)
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["PartNumber"], stock.PartNumber);


                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["StockId"], stock.StockId);

                //  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["OnHand"], (decimal)stockInventory.OnHand);
                //  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], (decimal)stockInventory.UnitCost);
                // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], (decimal)stockInventory.RetailPrice);

                if (stock.IsItemTracked && stockInventory != null)
                {
                    decimal unitPrice = Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"]));
                    decimal unitCost = 0;// Convert.ToDecimal(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"]));

                    int itemCount = 0;
                    var serialNumbers = gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;
                    decimal freightCost = 0;

                    serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stock, stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitPrice, out unitCost, out freightCost);

                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                    gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPrice"], unitPrice);

                    //  if (this.currentBranch != null)
                    //  {
                    //  gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["FreightIn"], Math.Round(stockInventory.AddedCost * itemCount, 2));
                    // gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitCost"], unitCost);
                    //  }

                }

                if (IsTaxInclude)
                {
                    Boolean IsNullIsTax = Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsTaxIncluded"]));
                    Boolean IsNullUnitPriceTax = Convert.IsDBNull(gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["UnitPriceIsTaxIncluded"]));

                    if (IsNullIsTax)
                    {
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsTaxIncluded"], true);
                        //if (IsNullUnitPriceTax)
                        gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["IsUnitPriceTaxIncluded"], true);
                    }
                }
            }
  
        }

        private void repositoryItemMcSearchLookUpEditStock_CloseUp(object sender, DevExpress.XtraEditors.Controls.CloseUpEventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            lok.SaveGridLayout(this.Name);
        }

        private void repositoryItemMcSearchLookUpEditStock_Popup(object sender, EventArgs e)
        {
            McSearchLookUpEdit lok = sender as McSearchLookUpEdit;
            lok.RestoreGridLayout(this.Name);

        }

        //used by CostCenter
        public string SelectedHostBranchIds
        {
            get;
            set;
        }
        public bool IsDoNotUpdateInventory { get; set; }

        public void LoadCostCenter()
        {
            if (string.IsNullOrEmpty(SelectedHostBranchIds))
            {
             //   this.xpDataViewCostCenter.WhereClause = "IsActive=1 AND HostBranchId=" + Globals.DefaultBranch.BranchId;
            }
            else
            {
              //  this.xpDataViewCostCenter.WhereClause = "IsActive = 1 AND HostBranchId IN (" + SelectedHostBranchIds + ")";
            }
    

            this.xpDataViewCostCenter.LoadData();   
           // this.repositoryItemMcSearchLookUpEditCostCenter.DataSource = this.xpDataViewCostCenter;


        }

        private void repositoryItemMcSearchLookUpEditCostCenter_BeforePopup(object sender, EventArgs e)
        {
            focusedRow = this.gridView1.GetFocusedRow() as DataRowView;
            if (focusedRow != null)
            {
                if (!Convert.IsDBNull(focusedRow["PurchaseRequestBranchId"]))
                {
                    var filterCriteria1 = new BinaryOperator("HostBranchId", Convert.ToInt32(focusedRow["PurchaseRequestBranchId"]), BinaryOperatorType.Equal);
                    var filterCriteria2 = new BinaryOperator("IsActive", true, BinaryOperatorType.Equal);
                    xpDataViewCostCenter.Filter = GroupOperator.And(filterCriteria1, filterCriteria2);
                }
                else
                {
                    var filterCriteria1 = new BinaryOperator("HostBranchId", Convert.ToInt32(Globals.DefaultBranch.BranchId), BinaryOperatorType.Equal);
                    var filterCriteria2 = new BinaryOperator("IsActive", true, BinaryOperatorType.Equal);

                    xpDataViewCostCenter.Filter = GroupOperator.And(filterCriteria1, filterCriteria2);
                }
            }
        }

        private void repositoryItemMcSearchLookUpEditCostCenter_Closed(object sender, DevExpress.XtraEditors.Controls.ClosedEventArgs e)
        {

            if (focusedRow != null)
            {
                if (!Convert.IsDBNull(focusedRow["PurchaseRequestBranchId"]))
                {
                    xpDataViewCostCenter.Filter = null;// "[HostBranchId]=" + Convert.ToInt32(focusedRow["PurchaseRequestBranchId"]);
                }
                else
                    xpDataViewCostCenter.Filter = null;// "[HostBranchId]=" + Convert.ToInt32(Globals.DefaultBranch.BranchId);
            }

        }


        public void AppendStock(StockOutItem stockOutItem, int? stockIssuanceTypeId)
        {
            DataRow dr;
            // stock = Stock.GetByStockId(stockInItem.stockInventory.StockId);
            //if (stockInItem.stockInventory.StockInventoryId > 0)
            //{
            //    dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
            //    this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);

            //    this.gridView1.MoveLast();

            //    SetStockInventoryId((int)stockInItem.stockInventory.StockInventoryId);
            //}
            //else
            //{
            dr = this.enterpriseDataset.StockTransactionDetail.NewRow();
            dr["StockId"] = stockOutItem.stock.StockId;
            dr["InventoryId"] = stockOutItem.stockInventory.StockInventoryId;
            StockInventory Inv = StockInventory.GetByInventoryId(stockOutItem.stockInventory.StockInventoryId);
                if (Inv != null)
                dr["onHand"] = Inv.OnHand;
            Inv = null;

            dr["Description"] = stockOutItem.stock.Description;

            if (stockOutItem.stockInventory.PackageId != null)
            {
                dr["UnitOfMeasure"] = stockOutItem.stockInventory.GetUoM();
                if (stockOutItem.stockInventory.PackageId != null)
                    dr["PackageId"] = stockOutItem.stockInventory.PackageId;
            }
            else
            {
                dr["UnitOfMeasure"] = stockOutItem.stock.UnitOfMeasure;
            }
            dr["VoucherId"] = stockOutItem.VoucherId;
            dr["SerialNumbers"] = stockOutItem.SerialNumbers;
            dr["Quantity"] = stockOutItem.Quantity;
            dr["UnitCost"] = stockOutItem.UnitCost;
            dr["UnitPrice"] = stockOutItem.UnitPrice;
            dr["TotalPrice"] =Math.Round(stockOutItem.UnitPrice * stockOutItem.Quantity,2);

            //stockInItem.TransDate = salesDetail.TransactionDate.ToShortDateString();
            dr["TotalCostTaxExcluded"] = stockOutItem.TotalCostTaxExcluded;
            dr["VAT_InputAmount"] = stockOutItem.TotalVATAmount;
            dr["TotalCostTaxIncluded"] = stockOutItem.TotalCostTaxIncluded;
            dr["TotalCost"] = stockOutItem.TotalCost;
            dr["PurchaseOrderStockId"] = stockOutItem.PurchaseOrderStockId;
            dr["PurchaseOrderId"] = stockOutItem.PurchaseOrderId;
            dr["IsTaxIncluded"] = stockOutItem.IsTaxIncluded;
            dr["UnitCostIsTaxIncluded"] = stockOutItem.IsUnitCostTaxIncluded;
            //dr["IsZeroRated"] = stockOutItem.IsZeroRate;


            this.enterpriseDataset.StockTransactionDetail.Rows.Add(dr);
            this.gridView1.MoveLast();
            this.colQuantity.OptionsColumn.AllowEdit = true;

            if (stockOutItem.stock.IsItemTracked)
            {
                decimal unitCost = 0;
                decimal freightCost = 0;
                int itemCount = 0;
                string serialNumbers = "";
                serialNumbers = stockOutItem.SerialNumbers;// gridView1.GetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"]) as string;

                serialNumbers = Enterprise.Controls.Globals.GetSerialNumbersFromItemTracking(stockOutItem.stock, stockOutItem.stockInventory.StockInventoryId, serialNumbers, out itemCount, out unitCost, out unitCost, out freightCost, IsEdit: true, purchaseOrderDetailId: stockOutItem.PurchaseOrderStockId, salesReturnDetailId: stockOutItem.SalesReturnDetailId);

                //var serialnumbers = GetSerialNumbers(stockInItem.stock, serialNumbers, out itemCount, IsEdit: true);

                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["SerialNumbers"], serialNumbers);
                gridView1.SetRowCellValue(gridView1.FocusedRowHandle, gridView1.Columns["Quantity"], itemCount);
                this.colQuantity.OptionsColumn.AllowEdit = false;

            }

            //}
        }



    }

    public class stockItem
    {
        // Fields...
        int? salesOrderDetailId;
        int? stockIssuanceDetailId;
        int? purchaseReturnDetailId;
        int? salesDetailId;
        int? purchaseOrderDetailStockId;
        private decimal _PackTotalCost;
        private decimal _PackUnitCost;
        private int? _PackageId;
        private decimal _Quantity;
        private decimal _TotalCost;
        private decimal _UnitCost;
        private decimal _TotalPrice;
        private decimal _UnitPrice;
        private int _StockId;
        private int? _StockMovementId;
        private int? _InventoryId;




        public decimal PackTotalCost
        {
            get { return _PackTotalCost; }
            set
            {
                _PackTotalCost = value;
            }
        }

        public decimal PackUnitCost
        {
            get { return _PackUnitCost; }
            set
            {
                _PackUnitCost = value;
            }
        }

        public int? PackageId
        {
            get { return _PackageId; }
            set
            {
                _PackageId = value;
            }
        }

        public decimal Quantity
        {
            get { return _Quantity; }
            set
            {
                _Quantity = value;
            }
        }

        public decimal UnitCostTax
        {
            get; set;
        }
        public decimal UnitCostTaxExcluded
        {
            get; set;
        }
        public decimal UnitCostTaxIncluded
        {
            get; set;
        }

        public decimal TotalCostTaxExcluded
        {
            get; set;
        }
        public decimal TotalCostTaxIncluded
        {
            get; set;
        }

        public decimal PackedUnitCostTaxExcluded
        {
            get; set;
        }
        public decimal PackedUnitCostTaxIncluded
        {
            get; set;
        }

        public decimal PackedTotalCostTaxExcluded
        {
            get; set;
        }
        public decimal PackedTotalCostTaxIncluded
        {
            get; set;
        }

        public decimal VATAmount
        {
            get; set;
        }

        public decimal TotalCost
        {
            get { return _TotalCost; }
            set
            {
                _TotalCost = value;
            }
        }
        public decimal UnitCost
        {
            get { return _UnitCost; }
            set
            {
                _UnitCost = value;
            }
        }

        public decimal TotalPrice
        {
            get { return _TotalPrice; }
            set
            {
                _TotalPrice = value;
            }
        }

        public decimal UnitPrice
        {
            get { return _UnitPrice; }
            set
            {
                _UnitPrice = value;
            }
        }

        public decimal RetailPrice
        {
            get;
            set;
        }


        public int StockId
        {
            get { return _StockId; }
            set
            {
                _StockId = value;
            }
        }

        public int? InventoryId
        {
            get { return _InventoryId; }
            set
            {
                _InventoryId = value;
            }
        }

        public int? StockMovementId
        {
            get { return _StockMovementId; }
            set
            {
                _StockMovementId = value;
            }
        }

        public int? PurchaseOrderStockId
        {
            get { return purchaseOrderDetailStockId; }
            set
            {
                purchaseOrderDetailStockId = value;
            }
        }


        public int? SalesDetailId
        {
            get { return salesDetailId; }
            set
            {
                salesDetailId = value;
            }
        }


        public int? DeliveryDetailId
        {
            get { return purchaseReturnDetailId; }
            set
            {
                purchaseReturnDetailId = value;
            }
        }


        public int? StockIssuanceDetailId
        {
            get { return stockIssuanceDetailId; }
            set
            {
                stockIssuanceDetailId = value;
            }
        }


        public int? SalesOrderDetailId
        {
            get { return salesOrderDetailId; }
            set
            {
                salesOrderDetailId = value;
            }
        }

        public decimal FreightCharge
        {
            get;
            set;
        }

        public decimal FreightOutCharge
        {
            get;
            set;
        }
        public DateTime ExpiryDate
        {
            get; set;
        }

        public int? CostCenterId
        { get; set; }


        private void repositoryItemSearchLookUpEditStock_EditValueChanged(object sender, EventArgs e)
        {



        }



    }

}
