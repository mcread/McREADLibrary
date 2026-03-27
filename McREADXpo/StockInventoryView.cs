/*

*/

/*
*/

using System;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.GeneratedTypes.XPO

{
//    public static class ConnectionHelper
//    {
//        public const string ConnectionString = @"XpoProvider=MSSqlServer;data source=win2008R2-VPC;user id=sa;password=cybergene;initial catalog=Enterprise;Persist Security Info=true";
//        public static void Connect(DevExpress.Xpo.DB.AutoCreateOption autoCreateOption)
//        {
//            XpoDefault.DataLayer = XpoDefault.GetDataLayer(ConnectionString, autoCreateOption);
//            XpoDefault.Session = null;
//        }
//        public static DevExpress.Xpo.DB.IDataStore GetConnectionProvider(DevExpress.Xpo.DB.AutoCreateOption autoCreateOption)
//        {
//            return XpoDefault.GetConnectionProvider(ConnectionString, autoCreateOption);
//        }
//        public static DevExpress.Xpo.DB.IDataStore GetConnectionProvider(DevExpress.Xpo.DB.AutoCreateOption autoCreateOption, out IDisposable[] objectsToDisposeOnDisconnect)
//        {
//            return XpoDefault.GetConnectionProvider(ConnectionString, autoCreateOption, out objectsToDisposeOnDisconnect);
//        }
//        public static IDataLayer GetDataLayer(DevExpress.Xpo.DB.AutoCreateOption autoCreateOption)
//        {
//            return XpoDefault.GetDataLayer(ConnectionString, autoCreateOption);
//        }
//    }

    [NonPersistent]
    public class StockInventoryView : PersistentBase
    {
        private string _Tag;
        private string _ItemCode;

        int fWarehouseID;
        public int WarehouseID
        {
            get { return fWarehouseID; }
            set { SetPropertyValue<int>("WarehouseID", ref fWarehouseID, value); }
        }

        int fStockId;
        public int StockId
        {
            get { return fStockId; }
            set { SetPropertyValue<int>("StockId", ref fStockId, value); }
        }
        int fStockInventoryId;
        public int StockInventoryId
        {
            get { return fStockInventoryId; }
            set { SetPropertyValue<int>("StockInventoryId", ref fStockInventoryId, value); }
        }
        string fDescription;
        public string Description
        {
            get { return fDescription; }
            set { SetPropertyValue<string>("Description", ref fDescription, value); }
        }

        string fUnitOfMeasure;
        public string UnitOfMeasure
        {
            get { return fUnitOfMeasure; }
            set { SetPropertyValue<string>("UnitOfMeasure", ref fUnitOfMeasure, value); }
        }
        decimal fOnHand;
        public decimal OnHand
        {
            get { return fOnHand; }
            set { SetPropertyValue<decimal>("OnHand", ref fOnHand, value); }
        }
        decimal fUnitCost;
        public decimal UnitCost
        {
            get { return fUnitCost; }
            set { SetPropertyValue<decimal>("UnitCost", ref fUnitCost, value); }
        }
        decimal fRetailPrice;
        public decimal RetailPrice
        {
            get { return fRetailPrice; }
            set { SetPropertyValue<decimal>("RetailPrice", ref fRetailPrice, value); }
        }
        decimal fWholesalePrice;
        public decimal WholesalePrice
        {
            get { return fWholesalePrice; }
            set { SetPropertyValue<decimal>("WholesalePrice", ref fWholesalePrice, value); }
        }
        bool fIsConsigned;
        public bool IsConsigned
        {
            get { return fIsConsigned; }
            set { SetPropertyValue<bool>("IsConsigned", ref fIsConsigned, value); }
        }
        decimal fCashPrice;
        public decimal CashPrice
        {
            get { return fCashPrice; }
            set { SetPropertyValue<decimal>("CashPrice", ref fCashPrice, value); }
        }
        string fClassName;
        public string ClassName
        {
            get { return fClassName; }
            set { SetPropertyValue<string>("ClassName", ref fClassName, value); }
        }
        string fGenericName;
        public string GenericName
        {
            get { return fGenericName; }
            set { SetPropertyValue<string>("GenericName", ref fGenericName, value); }
        }
        string fFamilyName;
        public string FamilyName
        {
            get { return fFamilyName; }
            set { SetPropertyValue<string>("FamilyName", ref fFamilyName, value); }
        }
        string fCategoryName;
        public string CategoryName
        {
            get { return fCategoryName; }
            set { SetPropertyValue<string>("CategoryName", ref fCategoryName, value); }
        }
        string fLocation;
        public string Location
        {
            get { return fLocation; }
            set { SetPropertyValue<string>("Location", ref fLocation, value); }
        }
        decimal fTermPrice;
        public decimal TermPrice
        {
            get { return fTermPrice; }
            set { SetPropertyValue<decimal>("TermPrice", ref fTermPrice, value); }

        }

        public string ItemCode
        {
            get
            {
                return _ItemCode;
            }
            set
            {
                SetPropertyValue("ItemCode", ref _ItemCode, value);
            }
        }


        public string Tag
        {
            get
            {
                return _Tag;
            }
            set
            {
                SetPropertyValue("Tag", ref _Tag, value);
            }
        }
        public StockInventoryView(Session session) : base(session) { }
        public StockInventoryView() : base(new Session()) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }
    public static partial class EnterpriseSprocHelper
    {

        public static DevExpress.Xpo.DB.SelectedData ExecGetStockInventoryView(Session session)
        {
            return session.ExecuteSproc("StockInventoryView");
        }

        public static System.Collections.Generic.ICollection<StockInventoryView> ExecGetStockInventoryViewIntoObjects(Session session)
        {
            return session.GetObjectsFromSproc<StockInventoryView>("StockInventoryView");
        }

        public static XPDataView ExecGetStockInventoryViewIntoDataView(Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("StockInventoryView");
            return new XPDataView(session.Dictionary, session.GetClassInfo(typeof(StockInventoryView)), sprocData);
        }
        public static void ExecGetStockInventoryViewIntoDataView(XPDataView dataView, Session session)
        {
            DevExpress.Xpo.DB.SelectedData sprocData = session.ExecuteSproc("StockInventoryView");
            dataView.PopulateProperties(session.GetClassInfo(typeof(StockInventoryView)));
            dataView.LoadData(sprocData);
        }
    }


}
