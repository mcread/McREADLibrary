using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using Enterprise.Types.GeneratedTypes.XPO;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using McREAD.Utilities.Database.MsSql;

namespace Enterprise.Controls.InheritedControls
{
    [ToolboxItem(true)]
    public class xpDataViewARTradeSummary : DevExpress.Xpo.XPDataView
    {
        public xpDataViewARTradeSummary()
        {
            InitializeComponent();
            PopulateProperties();
        }
        private void InitializeComponent()
        {
            DevExpress.Xpo.DataViewProperty dataViewProperty1 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty2 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty3 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty4 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty5 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty6 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty7 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty8 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty9 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty10 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty11 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty12 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty13 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty14 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty15 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty16 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty17 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty18 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty19 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty20 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty21 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty22 = new DevExpress.Xpo.DataViewProperty();
            DevExpress.Xpo.DataViewProperty dataViewProperty23 = new DevExpress.Xpo.DataViewProperty();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // xpDataViewARRegister
            // 
            dataViewProperty1.Name = "DocumentId";
            dataViewProperty1.ValueType = typeof(int);
            dataViewProperty2.Name = "SalesHeaderId";
            dataViewProperty2.ValueType = typeof(int);
            dataViewProperty3.Name = "ContactId";
            dataViewProperty3.ValueType = typeof(int);
            dataViewProperty4.Name = "DocNo";
            dataViewProperty4.ValueType = typeof(string);
            dataViewProperty5.Name = "TransactionDate";
            dataViewProperty5.ValueType = typeof(System.DateTime);
            dataViewProperty6.Name = "CustomerId";
            dataViewProperty6.ValueType = typeof(int);
            dataViewProperty7.Name = "CollectorId";
            dataViewProperty7.ValueType = typeof(int);
            dataViewProperty8.Name = "PaymentInterval";
            dataViewProperty8.ValueType = typeof(byte);
            dataViewProperty9.Name = "DueDate";
            dataViewProperty9.ValueType = typeof(System.DateTime);
            dataViewProperty10.Name = "Amount";
            dataViewProperty10.ValueType = typeof(decimal);
            dataViewProperty11.Name = "SalesTaxAmount";
            dataViewProperty11.ValueType = typeof(decimal);
            dataViewProperty12.Name = "SalesDiscount";
            dataViewProperty12.ValueType = typeof(decimal);
            dataViewProperty13.Name = "Reference";
            dataViewProperty13.ValueType = typeof(string);
            dataViewProperty14.Name = "AmountPaid";
            dataViewProperty14.ValueType = typeof(decimal);
            dataViewProperty15.Name = "Balance";
            dataViewProperty15.ValueType = typeof(decimal);
            dataViewProperty16.Name = "AmountPending";
            dataViewProperty16.ValueType = typeof(decimal);
            dataViewProperty17.Name = "DateLastPaid";
            dataViewProperty17.ValueType = typeof(System.DateTime);
            dataViewProperty18.Name = "IsCancelled";
            dataViewProperty18.ValueType = typeof(bool);
            dataViewProperty19.Name = "AccountId";
            dataViewProperty19.ValueType = typeof(int);
            dataViewProperty20.Name = "CustomerName";
            dataViewProperty20.ValueType = typeof(string);
            dataViewProperty21.Name = "Shortname";
            dataViewProperty21.ValueType = typeof(string);
            dataViewProperty22.Name = "CustomerReference";
            dataViewProperty22.ValueType = typeof(string);
            dataViewProperty23.Name = "AccountsReceivableId";
            dataViewProperty23.ValueType = typeof(int);
            this.Properties.AddRange(new DevExpress.Xpo.DataViewProperty[] {
            dataViewProperty1,
            dataViewProperty2,
            dataViewProperty3,
            dataViewProperty4,
            dataViewProperty5,
            dataViewProperty6,
            dataViewProperty7,
            dataViewProperty8,
            dataViewProperty9,
            dataViewProperty10,
            dataViewProperty11,
            dataViewProperty12,
            dataViewProperty13,
            dataViewProperty14,
            dataViewProperty15,
            dataViewProperty16,
            dataViewProperty17,
            dataViewProperty18,
            dataViewProperty19,
            dataViewProperty20,
            dataViewProperty21,
            dataViewProperty22,
            dataViewProperty23});
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        //public xpDataViewAPConfig(IContainer container)
        //{
        //    container.Add(this);

        //    InitializeComponent();
        //}

        public string WhereClause
        {
            get;
            set;
        }
        public void PopulateProperties()
        {

            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {

                this.Properties.Clear();

                // this.PopulateProperties(new Session().GetClassInfo(typeof(CashRegisterTransactionDetail)));
                McREAD.Utilities.Database.CFunctions.PopulateProperties(this, McREAD.Utilities.Database.CFunctions.GetViewSchema("ARTradeSummaryByCustomerMonthYear", sqlConn: Enterprise.Controls.Globals.DefaultSqlConnection));
                LoadData();
            }
        }

        public void LoadData()
        {
            if (!Enterprise.Controls.Globals.IsInDesignMode())
            {
                string strSQL = "SELECT " +
McREAD.Utilities.MoreFunctions.GetFields(this) + " FROM ARTradeSummaryByCustomerMonthYear";
                if (WhereClause != null)
                    strSQL += " WHERE " + WhereClause;

                this.LoadData(new Session().ExecuteQuery(strSQL));
            }
        }
    }
}
