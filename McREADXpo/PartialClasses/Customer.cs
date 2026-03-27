using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Customer
    {

        #region Methods

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Customer));
        }


        public Customer Load(Int32 customerId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, customerId) as Customer;

        }

        public static Customer GetByCustomerId(Int32 customerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(Customer), customerId) as Customer;

        }


        public static Customer GetByCustomerName(string customerName, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = $"CustomerName='{customerName}'";
            XPCollection CustomerList = new XPCollection(session, typeof(Customer), CriteriaOperator.Parse(criteria));
            if (CustomerList.Count > 0)
                return CustomerList[0] as Customer;
            else
                return null;
        }

        public String FullNameWithMiddleInitial()
        {
            String _Name = "";

            if (this.TitleOfCourtesy != null)
            {
                if (this.TitleOfCourtesy != "")
                    _Name = this.TitleOfCourtesy;
            }
            if (this.FirstName != null)
            {
                _Name += this.FirstName;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName.Substring(0, 1) + ".";
            }
            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += " " + this.LastName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += ", " + this.NameSuffix;
            }
            return _Name;

        }

        public String FullNameWithMiddleName()
        {
            String _Name = "";

            if (this.TitleOfCourtesy != null)
            {
                if (this.TitleOfCourtesy != "")
                    _Name = this.TitleOfCourtesy;
            }
            if (this.FirstName != null)
            {
                _Name += this.FirstName;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName;
            }
            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += " " + this.LastName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += ", " + this.NameSuffix;
            }
            return _Name;

        }

        public String FullNameWithLastNameFirstMiddleInitital()
        {
            String _Name = "";

            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += this.LastName;
            }
            if (this.FirstName != null)
            {
                if (this.FirstName != "")
                    _Name += ", " + this.FirstName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += " " + this.NameSuffix;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName.Substring(0, 1) + ".";
            }
            return _Name;

        }

        public String FullNameWithLastNameFirstFullMiddle()
        {
            String _Name = "";

            if (this.LastName != null)
            {
                if (this.LastName != "")
                    _Name += this.LastName;
            }
            if (this.FirstName != null)
            {
                if (this.FirstName != "")
                    _Name += ", " + this.FirstName;
            }
            if (this.NameSuffix != null)
            {
                if (this.NameSuffix != "")
                    _Name += " " + this.NameSuffix;
            }
            if (this.MiddleName != null)
            {
                if (this.MiddleName != "")
                    _Name += " " + this.MiddleName;
            }
            return _Name;

        }

        public static int GetRowCount(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from Customer");
            return Convert.ToInt32(rows);
        }

        public static bool HasDuplicate(string businessName, out int customerId)
        {
            bool retval = false;
            customerId = 0;
            //businessName = businessName.Replace("'", "''");
            //businessName = businessName.Replace('"', Convert.ToChar(" "));
            XPCollection names = new XPCollection(new Session(), typeof(Customer), new BinaryOperator("CustomerName", businessName, BinaryOperatorType.Equal));
            if (names.Count > 0)
            {
                customerId = ((Customer)names[0]).CustomerId;
                retval = true;
            }
            names = null;
            return retval;
        }

        //public static int GetRowCount(Session session)
        //{
        //    var rows = session.ExecuteScalar("Select Count(*) from Customer");
        //    return Convert.ToInt32(rows);
        //}
        public static SelectedData GetCustomers(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SelectedData resultSet = null;
            if (Customer.GetRowCount() > 0)
            {
                resultSet = session.ExecuteQuery(" SELECT Customer.CustomerName, ContactInfo.Address1, ContactInfo.Address2, ContactInfo.Phone, ContactInfo.Fax, ContactInfo.Email, Customer.ContactPerson, Customer.ContactTitle, Customer.CustomerType, ContactInfo.PhoneGlb, ContactInfo.phoneSun,Customer.IsActive, Customer.HousingUnitId, Customer.BranchId, Customer.ResumeId, Customer.CustomerCode, ContactInfo.SubdivisionName, ContactInfo.LotNo, ContactInfo.BlockNo, ContactInfo.Phase, ContactInfo.SubdivisionId, ContactInfo.ContactInfoId, Customer.CustomerId FROM Customer LEFT OUTER JOIN ContactInfo ON Customer.CustomerId = ContactInfo.CustomerId WHERE (Customer.IsActive = 1) ORDER BY Customer.CustomerName");

            }

            return resultSet;
        }

        public static SelectedData GetCustomersByBranchId(int BranchId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SelectedData resultSet = null;
            if (Customer.GetRowCount() > 0)
            {
                resultSet = session.ExecuteQuery(" SELECT Customer.CustomerName, ContactInfo.Address1, ContactInfo.Address2, ContactInfo.Phone, ContactInfo.Fax, ContactInfo.Email, Customer.ContactPerson, Customer.ContactTitle, Customer.CustomerType, ContactInfo.PhoneGlb, ContactInfo.phoneSun,Customer.IsActive, Customer.HousingUnitId, Customer.BranchId, Customer.ResumeId, Customer.CustomerCode, ContactInfo.SubdivisionName, ContactInfo.LotNo, ContactInfo.BlockNo, ContactInfo.Phase, ContactInfo.SubdivisionId, ContactInfo.ContactInfoId, Customer.CustomerId FROM Customer LEFT OUTER JOIN ContactInfo ON Customer.CustomerId = ContactInfo.CustomerId WHERE (Customer.IsActive = 1 AND BranchId=" + BranchId + ") ORDER BY Customer.CustomerName");
            }

            return resultSet;

        }


        public static SelectedData GetCustomersByCompanyId(int CompanyId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SelectedData resultSet = null;
            if (Customer.GetRowCount() > 0)
            {
                resultSet = session.ExecuteQuery("SELECT Customer.CustomerName, ContactInfo.Address1, ContactInfo.Address2, ContactInfo.Phone, ContactInfo.Fax, ContactInfo.Email, Customer.ContactPerson, Customer.ContactTitle, Customer.CustomerType, ContactInfo.PhoneGlb, ContactInfo.phoneSun,Customer.IsActive, Customer.HousingUnitId, Customer.BranchId, Customer.ResumeId, Customer.CustomerCode, ContactInfo.SubdivisionName, ContactInfo.LotNo, ContactInfo.BlockNo, ContactInfo.Phase, ContactInfo.SubdivisionId, ContactInfo.ContactInfoId, Customer.CustomerId FROM Customer LEFT OUTER JOIN ContactInfo ON Customer.CustomerId = ContactInfo.CustomerId WHERE (Customer.IsActive = 1 AND CompanyId=" + CompanyId + ") ORDER BY Customer.CustomerName");

            }
            return resultSet;
        }

        public static XPDataView GetCustomerLookupByCompanyId(int CompanyId, Session session = null)
        {
            XPDataView xpd = null;
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            if (Customer.GetRowCount(session) > 0)
            {
                SelectedData resultSet = session.ExecuteQuery("SELECT Customer.CustomerName, Customer.CustomerId, Customer.IsActive FROM Customer  WHERE (CompanyId=" + CompanyId + ") ORDER BY Customer.CustomerName");

                xpd = new XPDataView();
                xpd.AddProperty("CustomerName", typeof(string));
                xpd.AddProperty("CustomerId", typeof(int));
                xpd.AddProperty("IsActive", typeof(bool));
                xpd.LoadData(resultSet);
            }
            return xpd;
        }

        static SelectedData selectedDataCustomersByCompanyAndBranchId = null;
        public static XPDataView GetCustomerLookupByCompanyIdAndBranchId(int CompanyId, int BranchId, bool IsRefresh = false, bool IsIncludeRoaming = true,  Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            XPDataView xpd = null;
            xpd = new XPDataView();
            xpd.AddProperty("CustomerName", typeof(string));
            xpd.AddProperty("CustomerId", typeof(int));
            xpd.AddProperty("IsActive", typeof(bool));

            if (Customer.GetRowCount() > 0 && (selectedDataCustomersByCompanyAndBranchId == null || IsRefresh))
            {
                string strSQL = "SELECT Customer.CustomerName, Customer.CustomerId, Customer.IsActive FROM Customer  WHERE (Customer.CustomerName <> ''  AND CompanyId=" + CompanyId + " AND (BranchId=" + BranchId + (IsIncludeRoaming ? " OR AccountIsRoaming=1" : "" ) + ")) ORDER BY Customer.CustomerName";
                selectedDataCustomersByCompanyAndBranchId = session.ExecuteQuery(strSQL);

            }

            xpd.LoadData(selectedDataCustomersByCompanyAndBranchId);

            return xpd;
        }
   
        public static SelectedData GetAccountsReceivableTradeSummaryByCustomerIdAndAccountId(int customerId, int accountId)
        {
            SelectedData resultSet = null;
            if (AccountsReceivableTrade.GetRowCount() > 0)
            {
                resultSet = new Session().ExecuteQuery("SELECT CustomerId, SUM(Amount) AS SumOfAmount, SUM(AmountPaid) AS SumOfAmountPaid, SUM(Balance) AS SumOfBalance, COUNT(CustomerId) AS CountOfRows FROM AccountsReceivableTrade WHERE (CustomerId =" + customerId + ") AND (AccountId=" + accountId + ")  AND (Balance <> 0) GROUP BY CustomerId");
            }
            return resultSet;
            //excluded fields
            // SUM(SalesTaxAmount) AS SumOfSalesTaxAmount, SUM(SalesDiscount) AS SumOfSalesDiscount, SUM(AmountPending) AS SumOfAmountPending, 
        }

        public static SelectedData GetAccountsReceivableTradeSummaryByCustomerIdAndAccountIdExcludingDocumentId(int customerId, int accountId, int documentId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            SelectedData resultSet = null;

            if (AccountsReceivableTrade.GetRowCount() > 0)
            {
                resultSet = session.ExecuteQuery("SELECT CustomerId, SUM(Amount) AS SumOfAmount, SUM(AmountPaid) AS SumOfAmountPaid, SUM(Balance) AS SumOfBalance, COUNT(CustomerId) AS CountOfRows FROM AccountsReceivableTrade WHERE (CustomerId =" + customerId + ") AND (AccountId=" + accountId + ") AND (DocumentId<>" + documentId + ") AND (Balance <> 0) + GROUP BY CustomerId");
            }
            return resultSet;
            //excluded fields
            // SUM(SalesTaxAmount) AS SumOfSalesTaxAmount, SUM(SalesDiscount) AS SumOfSalesDiscount, SUM(AmountPending) AS SumOfAmountPending,
        }

        public static object GetAccountsReceivableTradeBalanceByCustomerIdAndAccountIdExcludingAccountsReceivableId(int customerId, int accountId, int ARAccountsReceivableId = 0, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string qryString;
            double resultSet = 0;
            if (AccountsReceivableTrade.GetRowCount() > 0)
            {
                if (ARAccountsReceivableId != 0)
                    qryString = "SELECT SUM(Balance) AS SumOfBalance FROM AccountsReceivableTrade WHERE (CustomerId=" + customerId + ") AND (AccountId=" + accountId + ") AND (AccountsReceivableId<>" + ARAccountsReceivableId + ") AND (Balance <> 0) GROUP BY CustomerId";
                else
                    qryString = "SELECT SUM(Balance) AS SumOfBalance FROM AccountsReceivableTrade WHERE (CustomerId=" + customerId + ") AND (AccountId=" + accountId + ") AND (Balance <> 0) GROUP BY CustomerId";

                resultSet = Convert.ToDouble(session.ExecuteScalar(qryString));

            }
            return resultSet;
            //excluded fields
            // SUM(SalesTaxAmount) AS SumOfSalesTaxAmount, SUM(SalesDiscount) AS SumOfSalesDiscount, SUM(AmountPending) AS SumOfAmountPending,
        }

        public static object GetAccountsReceivableTradeBalanceBySubsidiaryAccountIdAndAccountIdExcludingAccountsReceivableId(int SubsidiaryAccountId, int accountId, int ARAccountsReceivableId = 0, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string qryString;
            double resultSet = 0;
            if (AccountsReceivableTrade.GetRowCount() > 0)
            {
                if (ARAccountsReceivableId != 0)
                    qryString = "SELECT SUM(Balance) AS SumOfBalance FROM AccountsReceivableTrade WHERE (SubsidiaryAccountId=" + SubsidiaryAccountId + ") AND (AccountId=" + accountId + ") AND (AccountsReceivableId<>" + ARAccountsReceivableId + ") AND (Balance <> 0) AND IsCancelled=0 GROUP BY SubsidiaryAccountId";
                else
                    qryString = "SELECT SUM(Balance) AS SumOfBalance FROM AccountsReceivableTrade WHERE (SubsidiaryAccountId=" + SubsidiaryAccountId + ") AND (AccountId=" + accountId + ") AND (Balance <> 0) AND IsCancelled=0 GROUP BY SubsidiaryAccountId";

                resultSet = Convert.ToDouble(session.ExecuteScalar(qryString));

            }
            return resultSet;
            //excluded fields
            // SUM(SalesTaxAmount) AS SumOfSalesTaxAmount, SUM(SalesDiscount) AS SumOfSalesDiscount, SUM(AmountPending) AS SumOfAmountPending,
        }


        public static string GetAccountsReceivableTradeBalanceBySubsidiaryAccountIdAndAccountIdExcludingAccountsReceivableIdAsRemarks(int subsidiaryAccountId, int accountId, int ARAccountsReceivableId = 0, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string qryString;
            double resultSet = 0;
            string remarks = string.Empty;

            if (AccountsReceivableTrade.GetRowCount() > 0)
            {
                if (ARAccountsReceivableId != 0)
                    qryString = "SELECT Balance, AccountsReceivableId,BillMonth,Remarks,TotalConsumption  FROM AccountsReceivableTradeWaterBillView WHERE (SubsidiaryAccountId=" + subsidiaryAccountId + ") AND (AccountId=" + accountId + ") AND (AccountsReceivableId<>" + ARAccountsReceivableId + ") AND (Balance <> 0) ";
                else
                    qryString = "SELECT Balance, AccountsReceivableId,BillMonth,Remarks,TotalConsumption  FROM AccountsReceivableTradeWaterBillView WHERE (SubsidiaryAccountId=" + subsidiaryAccountId + ") AND (AccountId=" + accountId + ") AND (Balance <> 0) ";

                var result = session.ExecuteQuery(qryString);
                XPDataView xpd = new XPDataView();
                xpd.AddProperty("Balance", typeof(decimal));
                xpd.AddProperty("AccountsReceivableId", typeof(int));
                xpd.AddProperty("BillMonth", typeof(string));
                xpd.AddProperty("Remarks", typeof(string));
                xpd.AddProperty("TotalConsumption", typeof(decimal));
                xpd.LoadData(result);

                remarks = string.Empty;
                foreach (DataViewRecord rec in xpd)
                {
                    var rem = rec["Remarks"];
                    var bm = rec["BillMonth"];
                    if (remarks != string.Empty)
                        remarks += ", ";
                    remarks += bm == null ? Convert.ToString(rem).Trim() : Convert.ToString(rec["BillMonth"]);
                    if (Convert.ToDecimal(rec["TotalConsumption"]) > 0)
                        remarks += " (" + string.Format("{0:n0}", Convert.ToDecimal(rec["TotalConsumption"])) + " cu.M)";
                    remarks += ": " + string.Format("{0:n2}", Convert.ToDecimal(rec["Balance"]));

                }


            }
            return remarks;
            //excluded fields
            // SUM(SalesTaxAmount) AS SumOfSalesTaxAmount, SUM(SalesDiscount) AS SumOfSalesDiscount, SUM(AmountPending) AS SumOfAmountPending,
        }



        public static XPDataView GetCustomerLookupByBranchIdAndCustomerIdList(int branchId, string CustomerIdList, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strWhere = null; ;
            XPDataView xpd = null;
            string[] CustomerIds = null;
            if (Customer.GetRowCount() > 0)
            {
                if (CustomerIdList != null)
                {
                    CustomerIds = CustomerIdList.Split(',');
                    if (CustomerIds.Length > 1)
                    {


                        strWhere = " CustomerId IN (" + CustomerIdList.Trim() + ")";
                    }
                    else
                        strWhere = " CustomerId LIKE '" + CustomerIdList + "%'";
                }
                else
                    strWhere = " CustomerClass='G' OR CustomerClass='S' OR CustomerClass='GS' ";

                var strSQL = "SELECT Customer.CustomerName, Customer.CustomerId FROM Customer  WHERE (Customer.IsActive = 1 AND " + strWhere + " AND (BranchId=" + branchId + " OR AccountIsRoaming=1)) ORDER BY Customer.CustomerName";
                SelectedData resultSet = session.ExecuteQuery(strSQL);

                xpd = new XPDataView();
                xpd.AddProperty("CustomerName", typeof(string));
                xpd.AddProperty("CustomerId", typeof(int));
                xpd.LoadData(resultSet);
            }

            return xpd;
        }



        #endregion

        #region Properties
        // Fields...
        private int _CompanyId;
        private int? _AccountsReceivableTradeId;
        private int? _AccountsReceivableNonTradeId;

        private string _CustomerCode;
        private Nullable<int> _BranchId;
        private Nullable<int> _ResumeId;
        int? fHousingUnitId;
        public int? HousingUnitId
        {
            get { return fHousingUnitId; }
            set { SetPropertyValue<int?>("HousingUnitId", ref fHousingUnitId, value); }
        }
        public Nullable<int> ResumeId
        {
            get
            {
                return _ResumeId;
            }
            set
            {
                SetPropertyValue("ResumeId", ref _ResumeId, value);
            }
        }


        public Nullable<int> BranchId
        {
            get
            {
                return _BranchId;
            }
            set
            {
                SetPropertyValue("BranchId", ref _BranchId, value);
            }
        }

        public static bool HasDuplicate(string firstName, string lastName, out object foundCustomer, Customer customer = null)
        {
            bool retval = false; object testedCustomer = null;
            XPCollection names = new XPCollection(new Session(), typeof(Customer), CriteriaOperator.Parse("LastName='" + lastName + "' AND FirstName='" + firstName + "'"));
            if (names.Count > 0)
            {

                retval = true;

                if (customer != null)
                {

                    foreach (Customer item in names)
                    {
                        testedCustomer = (Customer)item;
                        if (item.CustomerId == customer.CustomerId)
                        {
                            retval = false;
                            break;
                        }
                    }

                }
                else
                {
                    if (names.Count == 1)
                        testedCustomer = (Customer)names[0] as Customer;
                    else
                        testedCustomer = names;
                }
            }
            names = null;
            foundCustomer = testedCustomer;
            return retval;
        }

        [Size(10)]
        public string CustomerCode
        {
            get
            {
                return _CustomerCode;
            }
            set
            {
                SetPropertyValue("CustomerCode", ref _CustomerCode, value);
            }
        }



        public int CompanyId
        {
            get
            {
                return _CompanyId;
            }
            set
            {
                SetPropertyValue("CompanyId", ref _CompanyId, value);
            }
        }



        public int? AccountsReceivableNonTradeId
        {
            get
            {
                return _AccountsReceivableNonTradeId;
            }
            set
            {
                SetPropertyValue("AccountsReceivableNonTradeId", ref _AccountsReceivableNonTradeId, value);
            }
        }



        public int? AccountsReceivableTradeId
        {
            get
            {
                return _AccountsReceivableTradeId;
            }
            set
            {
                SetPropertyValue("AccountsReceivableTradeId", ref _AccountsReceivableTradeId, value);
            }
        }




        #endregion

    }
}
