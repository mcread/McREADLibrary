using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsReceivableNonTrade
    {

        private int _HousingUnitId;


        public int HousingUnitId
        {
            get
            {
                return _HousingUnitId;
            }
            set
            {
                SetPropertyValue("HousingUnitId", ref _HousingUnitId, value);
            }
        }

        public AccountsReceivableNonTrade Load(Int32 AccountsReceivableNonTradeId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, AccountsReceivableNonTradeId, true) as AccountsReceivableNonTrade;

        }
  public static AccountsReceivableNonTrade GetByAccountsReceivableNonTradeId(Int32 AccountsReceivableNonTradeId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(AccountsReceivableNonTrade), AccountsReceivableNonTradeId,true) as AccountsReceivableNonTrade;

        }
        public AccountsReceivableNonTrade GetAccountsReceivableNonTradeByContactIdAndAccountId(Int32 contactId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsReceivableNonTrade accountsReceivableNonTrade = null;
            XPCollection AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("ContactId=" + contactId + " AND AccountId=" + accountId));
            foreach (AccountsReceivableNonTrade AccountsReceivableNonTrade in AccountsReceivableNonTrades)
                accountsReceivableNonTrade = AccountsReceivableNonTrade;
            return accountsReceivableNonTrade;
        }
     public AccountsReceivableNonTrade GetAccountsReceivableNonTradeByPersonnelIdAndAccountId(Int32 personnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsReceivableNonTrade accountsReceivableNonTrade = null;
            XPCollection AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("PersonnelId=" + personnelId + " AND AccountId=" + accountId));
            foreach (AccountsReceivableNonTrade AccountsReceivableNonTrade in AccountsReceivableNonTrades)
                accountsReceivableNonTrade = AccountsReceivableNonTrade;
            return accountsReceivableNonTrade;
        }
     public AccountsReceivableNonTrade GetAccountsReceivableNonTradeByCustomerIdAndAccountId(int? customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsReceivableNonTrade accountsReceivableNonTrade = null;
            XPCollection AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId));
            foreach (AccountsReceivableNonTrade AccountsReceivableNonTrade in AccountsReceivableNonTrades)
                accountsReceivableNonTrade = AccountsReceivableNonTrade;
            return accountsReceivableNonTrade;
        }

     public AccountsReceivableNonTrade GetUnPaidAccountsReceivableNonTradeByCustomerIdAndAccountId(int? customerId, Int32 accountId, Session session = null)
        {
            if (customerId == null)
                return null;

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsReceivableNonTrade accountsReceivableNonTrade = null;
         XPCollection AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance <> 0"));
         foreach (AccountsReceivableNonTrade AccountsReceivableNonTrade in AccountsReceivableNonTrades)
             accountsReceivableNonTrade = AccountsReceivableNonTrade;
         return accountsReceivableNonTrade;
     }


        public XPCollection GetUnPaidReceivablesByCustomerId(int customerId, Session session = null, string strWhere = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            XPCollection AccountsReceivableNonTrades = null;

            if (strWhere == null)
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND Balance <> 0"));
            else
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND Balance <> 0 AND " + strWhere));

            return AccountsReceivableNonTrades;
        }

        public XPCollection GetUnPaidReceivablesByPersonnelId(int personnelId, Session session = null, string strWhere = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            XPCollection AccountsReceivableNonTrades = null;
            if (strWhere == null)
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("PersonnelId=" + personnelId + " AND Balance <> 0"));
            else
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("PersonnelId=" + personnelId + " AND Balance <> 0 AND " + strWhere));

            return AccountsReceivableNonTrades;
        }
        public XPCollection GetUnPaidReceivablesByContactId(int contactId, Session session = null, string strWhere = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsReceivableNonTrades = null;

            if (strWhere == null)
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("ContactId=" + contactId + " AND Balance > 0"));
            else
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("ContactId=" + contactId + " AND Balance > 0 AND " + strWhere));

            return AccountsReceivableNonTrades;
        }


        public XPCollection GetUnPaidReceivablesBySubsidiaryAccountId(int SubsidiaryAccountId, Session session = null, string strWhere = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            XPCollection AccountsReceivableNonTrades = null;
            if (strWhere == null)
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND Balance <> 0"));
            else
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND Balance <> 0 AND " + strWhere));


            return AccountsReceivableNonTrades;
        }


        public XPCollection GetUnPaidReceivablesByBranchId(int BranchId, Session session = null, string strWhere = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsReceivableNonTrades = null;
            if (strWhere == null)
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND Balance <> 0"));
            else
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND Balance <> 0 AND " + strWhere));


            return AccountsReceivableNonTrades;
        }



        public XPCollection GetUnPaidReceivablesByMemberId(int MemberId, Session session = null, string strWhere = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            XPCollection AccountsReceivableNonTrades = null;
            if (strWhere == null)
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND Balance <> 0"));
            else
                AccountsReceivableNonTrades = new XPCollection(session, typeof(AccountsReceivableNonTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND Balance <> 0 AND " + strWhere));


            return AccountsReceivableNonTrades;
        }


        public static SelectedData GetCustomers(string strWhere="", Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            SelectedData resultSet =session.ExecuteQuery("SELECT Customer.CustomerName,Customer.CustomerId from Customer INNER JOIN AccountsReceivableNonTrade ON Customer.CustomerId=AccountsReceivableNonTrade.CustomerId " + strWhere + " ORDER BY Customer.CustomerName");
            return resultSet;
        }

        public static string GetByReferenceByAccountsReceivableNonTradeId(Int32 AccountsReceivableNonTradeId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            var arNTHeader = session.GetObjectByKey(typeof(AccountsReceivableNonTrade), AccountsReceivableNonTradeId, true) as AccountsReceivableNonTrade;
            string refDoc = "";
            if (arNTHeader != null)
                if (arNTHeader.Reference != null)
                {
                    var docLog = DocumentLog.GetByDocumentId(arNTHeader.DocumentId, session);
                    if (docLog != null)
                    {
                        var branch = Branch.GetByBranchId(Convert.ToInt32(docLog.HostBranchId), session).OfficeCode;
                        refDoc = " " + branch + "-" + docLog.BranchDocNo;
                    }
                    refDoc = " - " + arNTHeader.TransactionDate.ToShortDateString() + " - " + arNTHeader.Reference.Trim();
                    arNTHeader = null;
                }
            return refDoc;
        }

        public static AccountsReceivableNonTrade GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var op = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection AccountsReceivableNonTradeList = new XPCollection(session, typeof(AccountsReceivableNonTrade), op);
            if (AccountsReceivableNonTradeList.Count > 0)
                return AccountsReceivableNonTradeList[0] as AccountsReceivableNonTrade;
            return null;
        }


        public AccountsReceivableNonTrade UpdateLiquidationVoucherDetailIds(int? voucherDetailId, bool isRemove = false)
        {
            if (voucherDetailId != null)
            {
                if (this.LiquidationVoucherDetailIds == null)
                    this.LiquidationVoucherDetailIds = voucherDetailId.ToString();
                else
                {
                    bool isVoucherDetailIdExists = false;
                    int[] nums = Array.ConvertAll(this.LiquidationVoucherDetailIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == voucherDetailId)
                        {
                            isVoucherDetailIdExists = true;
                            break;
                        }
                    }
                    if (!isVoucherDetailIdExists && !isRemove)
                        this.LiquidationVoucherDetailIds += "," + voucherDetailId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, voucherDetailId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != checkVoucherDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.LiquidationVoucherDetailIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.LiquidationVoucherDetailIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }


        public AccountsReceivableNonTrade UpdateAdjustmentVoucherDetailIds(int? voucherDetailId, bool isRemove = false)
        {
            if (voucherDetailId != null)
            {
                if (this.AdjustmentVoucherDetailIds == null)
                    this.AdjustmentVoucherDetailIds = voucherDetailId.ToString();
                else
                {
                    bool isVoucherDetailIdExists = false;
                    int[] nums = Array.ConvertAll(this.AdjustmentVoucherDetailIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == voucherDetailId)
                        {
                            isVoucherDetailIdExists = true;
                            break;
                        }
                    }
                    if (!isVoucherDetailIdExists && !isRemove)
                        this.AdjustmentVoucherDetailIds += "," + voucherDetailId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, voucherDetailId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != checkVoucherDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.AdjustmentVoucherDetailIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.AdjustmentVoucherDetailIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }


    }
}
