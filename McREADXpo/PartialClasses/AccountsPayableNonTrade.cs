using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsPayableNonTrade
    {
        public AccountsPayableNonTrade Load(Int32 AccountsPayableNonTradeId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, AccountsPayableNonTradeId) as AccountsPayableNonTrade;
        }


        public static AccountsPayableNonTrade GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection AccountsPayableNonTradeList = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse(criteria));
            if (AccountsPayableNonTradeList.Count > 0)
                return AccountsPayableNonTradeList[0] as AccountsPayableNonTrade;
            return null;
        }


        public static AccountsPayableNonTrade GetByAccountsPayableNonTradeId(Int32 AccountsPayableNonTradeId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(AccountsPayableNonTrade), AccountsPayableNonTradeId, true) as AccountsPayableNonTrade;
        }

        // Fields...
        private bool _IsClosed;

        public bool IsClosed
        {
            get
            {
                return _IsClosed;
            }
            set
            {
                SetPropertyValue("IsClosed", ref _IsClosed, value);
            }
        }

        public AccountsPayableNonTrade GetAccountsPayableTradeByContactIdAndAccountId(int? ContactId, Int32 accountId, Session session = null)
        {

            if (ContactId == null)
                return null;

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsPayableNonTrade accountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session,typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0"));
            foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
                accountsPayableNonTrade = AccountsPayableNonTrade;
            return accountsPayableNonTrade;
        }

        //public AccountsPayableNonTrade GetAccountsPayableTradeByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId)
        //{
        //    AccountsPayableNonTrade accountsPayableNonTrade = null;
        //    XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0"));
        //    foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
        //        accountsPayableNonTrade = AccountsPayableNonTrade;
        //    return accountsPayableNonTrade;
        //}

        public XPCollection GetUnPaidPayablesByContactId(int ContactId, Session session = null, string strWhere = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableNonTrades = null;

            if (strWhere == null)
                AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND Balance > 0 AND IsCancelled=0 "));
            else
                AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND Balance > 0 AND IsCancelled=0 AND " + strWhere));


            return AccountsPayableNonTrades;
        }

        //public XPCollection GetUnPaidPayablesByProviderId(int ProviderId)
        //{
        //    XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND Balance > 0 AND IsCancelled=0 "));
        //    return AccountsPayableNonTrades;
        //}

        public static string GetByReferenceByAccountsPayableNonTradeId(Int32 AccountsPayableNonTradeId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            var apNTHeader = session.GetObjectByKey(typeof(AccountsPayableNonTrade), AccountsPayableNonTradeId, true) as AccountsPayableNonTrade;
            string refDoc = "";
            if (apNTHeader != null)
                if (apNTHeader.Reference != null)
                {
                    var docLog = DocumentLog.GetByDocumentId(apNTHeader.DocumentId, session);
                    if (docLog != null)
                    {
                        var branch = Branch.GetByBranchId(Convert.ToInt32(docLog.HostBranchId), session).OfficeCode;
                        refDoc = " " + branch + "-" + docLog.BranchDocNo;
                    }
                    refDoc = " - " + apNTHeader.TransactionDate.ToShortDateString() + " - " + apNTHeader.Reference.Trim();
                    apNTHeader = null;
                }
            return refDoc;
        }


        public static bool IsExist(Int32 ProviderId, string reference, out XPCollection apTrade, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            apTrade = null;
            if (reference != null)
            {
                //XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND Reference Like '" + reference.Trim() + "%' AND IsCancelled=0"));
                XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse(" Reference Like '" + reference.Trim() + "%' AND IsCancelled=0"));
                if (AccountsPayableNonTrades.Count > 0)
                {
                    apTrade = AccountsPayableNonTrades;
                    AccountsPayableNonTrades = null;
                    return true;
                }
            }
            return false;
        }


        public AccountsPayableNonTrade UpdateLiquidationVoucherDetailIds(int? voucherDetailId, bool isRemove = false)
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


        public AccountsPayableNonTrade UpdateAdjustmentVoucherDetailIds(int? voucherDetailId, bool isRemove = false)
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




        #region "Seller Info"

        #region "Customer"
        public static XPCollection GetAccountsPayablesTradeByCustomerIdAndAccountId(Int32 customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            // return AccountsPayableNonTrades;
        }

        public static XPCollection GetUnPaidAccountsPayablesTradeByCustomerIdAndAccountId(Int32 customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            //AccountsPayableNonTrade AccountsPayableNonTrade = null;
            //XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            //return AccountsPayableNonTrade;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByCustomerIdAndAccountId(Int32 customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableNonTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByCustomerIdAndCreditAccountId(Int32 customerId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            string strSQL = "Select sum(AccountsPayableNonTrade.Balance) from AccountsPayableNonTrade inner join AccountsPayableConfig ON AccountsPayableNonTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableNonTrade.CustomerId=" + customerId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableNonTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidPayablesByCustomerId(int customerId, bool IsGreaterZeroOnly = true, Session session = null, string strWhere = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = null;

            if (strWhere == null)
                AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + strFilter + " AND  NOT IsCancelled"));
            else
                AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + strFilter + " AND  NOT IsCancelled AND " + strWhere));

            return AccountsPayableNonTrades;
        }

        public XPCollection GetPaidPayablesByCustomerId(int customerId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("CustomerId=" + customerId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        #endregion

        #region "Branch"
        public static XPCollection GetByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            // return AccountsPayableNonTrades;
        }

        public static XPCollection GetUnPaidByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            //AccountsPayableNonTrade AccountsPayableNonTrade = null;
            //XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            //return AccountsPayableNonTrade;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableNonTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByBranchIdAndCreditAccountId(Int32 BranchId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            string strSQL = "Select sum(AccountsPayableNonTrade.Balance) from AccountsPayableNonTrade inner join AccountsPayableConfig ON AccountsPayableNonTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableNonTrade.BranchId=" + BranchId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableNonTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidByBranchId(int BranchId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("BranchId=" + BranchId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        public XPCollection GetPaidByBranchId(int BranchId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("BranchId=" + BranchId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        #endregion

        #region "Member"
        public static XPCollection GetByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            // return AccountsPayableNonTrades;
        }

        public static XPCollection GetUnPaidByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            //AccountsPayableNonTrade AccountsPayableNonTrade = null;
            //XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            //return AccountsPayableNonTrade;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableNonTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByMemberIdAndCreditAccountId(Int32 MemberId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            string strSQL = "Select sum(AccountsPayableNonTrade.Balance) from AccountsPayableNonTrade inner join AccountsPayableConfig ON AccountsPayableNonTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableNonTrade.MemberId=" + MemberId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableNonTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidByMemberId(int MemberId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("MemberId=" + MemberId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        public XPCollection GetPaidByMemberId(int MemberId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("MemberId=" + MemberId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }
        #endregion

        #region "Personnel"

        public static XPCollection GetByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            // return AccountsPayableNonTrades;
        }

        public static XPCollection GetUnPaidByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            //AccountsPayableNonTrade AccountsPayableNonTrade = null;
            //XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            //return AccountsPayableNonTrade;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableNonTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByPersonnelIdAndCreditAccountId(Int32 PersonnelId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            string strSQL = "Select sum(AccountsPayableNonTrade.Balance) from AccountsPayableNonTrade inner join AccountsPayableConfig ON AccountsPayableNonTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableNonTrade.PersonnelId=" + PersonnelId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableNonTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidByPersonnelId(int PersonnelId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        public XPCollection GetPaidByPersonnelId(int PersonnelId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        #endregion

        #region "Provider"
        public static XPCollection GetByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            // return AccountsPayableNonTrades;
        }

        public AccountsPayableNonTrade GetUnPaidByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            AccountsPayableNonTrade AccountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0"));
            foreach (AccountsPayableNonTrade accountsPayableNonTrade in AccountsPayableNonTrades)
                AccountsPayableNonTrade = accountsPayableNonTrade;
            return AccountsPayableNonTrade;
        }
        public static XPCollection GetUnPaidAccountsPayablesTradeByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            //AccountsPayableNonTrade AccountsPayableNonTrade = null;
            //XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            //return AccountsPayableNonTrade;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableNonTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByProviderIdAndCreditAccountId(Int32 ProviderId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            string strSQL = "Select sum(AccountsPayableNonTrade.Balance) from AccountsPayableNonTrade inner join AccountsPayableConfig ON AccountsPayableNonTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableNonTrade.ProviderId=" + ProviderId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableNonTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidPayablesByProviderId(int ProviderId, bool IsGreaterZeroOnly, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        public XPCollection GetUnPaidPayablesBySubsidiaryAccountId(int SubsidiaryAccountId, bool IsGreaterZeroOnly, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }
   public XPCollection GetUnPaidPayablesByBranchId(int BranchId, bool IsGreaterZeroOnly, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("BranchId=" + BranchId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        } 
        
        public XPCollection GetUnPaidPayablesByMemberId(int MemberId, bool IsGreaterZeroOnly, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("MemberId=" + MemberId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }
        public XPCollection GetPaidPayablesByProviderId(int ProviderId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }
        #endregion

        #region "Contact"
        public static XPCollection GetByContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            // return AccountsPayableNonTrades;
        }

        public static XPCollection GetUnPaidContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            //AccountsPayableNonTrade AccountsPayableNonTrade = null;
            //XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            //return AccountsPayableNonTrade;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableNonTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByContactIdAndCreditAccountId(Int32 ContactId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            string strSQL = "Select sum(AccountsPayableNonTrade.Balance) from AccountsPayableNonTrade inner join AccountsPayableConfig ON AccountsPayableNonTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableNonTrade.ContactId=" + ContactId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableNonTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidByContactId(int ContactId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ContactId=" + ContactId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        public XPCollection GetPaidPayablesByContactId(int ContactId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ContactId=" + ContactId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        #endregion


        #region "Client"
        public static XPCollection GetAccountsPayablesTradeByClientIdAndAccountId(Int32 ClientId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            // return AccountsPayableNonTrades;
        }

        public static XPCollection GetUnPaidAccountsPayablesTradeByClientIdAndAccountId(Int32 ClientId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            //AccountsPayableNonTrade AccountsPayableNonTrade = null;
            //XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            //return AccountsPayableNonTrade;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByClientIdAndAccountId(Int32 ClientId, Int32 accountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableNonTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByClientIdAndCreditAccountId(Int32 ClientId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            string strSQL = "Select sum(AccountsPayableNonTrade.Balance) from AccountsPayableNonTrade inner join AccountsPayableConfig ON AccountsPayableNonTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableNonTrade.ClientId=" + ClientId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableNonTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidPayablesByClientId(int ClientId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ClientId=" + ClientId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        public XPCollection GetPaidPayablesByClientId(int ClientId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("ClientId=" + ClientId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        #endregion



        #region "SubsidiaryAccount"
        public static XPCollection GetAccountsPayablesTradeBySubsidiaryAccountIdAndAccountId(Int32 SubsidiaryAccountId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            // return AccountsPayableNonTrades;
        }

        public static XPCollection GetUnPaidAccountsPayablesTradeBySubsidiaryAccountIdAndAccountId(Int32 SubsidiaryAccountId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsPayableNonTrade AccountsPayableNonTrade = null;
            //XPCollection AccountsPayableNonTrades = new XPCollection(new Session(), typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
            //    AccountsPayableNonTrade = AccountsPayableNonTrade;
            //return AccountsPayableNonTrade;
            return new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountBySubsidiaryAccountIdAndAccountId(Int32 SubsidiaryAccountId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableNonTrade AccountsPayableNonTrade in AccountsPayableNonTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableNonTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountBySubsidiaryAccountIdAndCreditAccountId(Int32 SubsidiaryAccountId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableNonTrade AccountsPayableNonTrade = null;
            string strSQL = "Select sum(AccountsPayableNonTrade.Balance) from AccountsPayableNonTrade inner join AccountsPayableConfig ON AccountsPayableNonTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableNonTrade.SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableNonTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        //public XPCollection GetUnPaidPayablesBySubsidiaryAccountId(int SubsidiaryAccountId, bool IsGreaterZeroOnly = true, Session session = null)
        //{
        //    if (session == null)
        //    { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

        //    string strFilter = " AND Balance > 0 ";
        //    if (!IsGreaterZeroOnly)
        //        strFilter = " AND Balance <> 0 ";
        //    XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + strFilter + " AND  NOT IsCancelled"));
        //    return AccountsPayableNonTrades;
        //}

        public XPCollection GetPaidPayablesBySubsidiaryAccountId(int SubsidiaryAccountId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableNonTrades = new XPCollection(session, typeof(AccountsPayableNonTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableNonTrades;
        }

        #endregion




        #endregion




    }
}
