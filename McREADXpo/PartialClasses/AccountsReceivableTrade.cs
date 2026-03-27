using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using Enterprise.Types.Generated.XPO.Database;
using DevExpress.Utils.MVVM.Services;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsReceivableTrade
    {
       
        //public static int GetRowCount()
        //{
        //    return new Session().ExecuteNonQuery("Select Count(*) from AccountsReceivableTrade");
        //}
        public static int GetRowCount(Session session = null)
        {
            // return session.ExecuteNonQuery("Select Count(*) from AccountsReceivableTrade");
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            var rows = session.ExecuteScalar("Select Count(*) from AccountsReceivableTrade");
            return Convert.ToInt32(rows);
        }
        //public static AccountsReceivableTrade GetById(Int32 AccountsReceivableTradeId)
        //{
        //    return new Session().GetObjectByKey(typeof(AccountsReceivableTrade), AccountsReceivableTradeId) as AccountsReceivableTrade;
        //}


        public static AccountsReceivableTrade GetByAccountsReceivableTradeId(Int32 AccountsReceivableTradeId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(AccountsReceivableTrade), AccountsReceivableTradeId, true) as AccountsReceivableTrade;
       
        }

        public static AccountsReceivableTrade GetById(Int32 AccountsReceivableTradeId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(AccountsReceivableTrade), AccountsReceivableTradeId) as AccountsReceivableTrade;
        }
        public static AccountsReceivableTrade GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var op = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            XPCollection AccountsReceivableTradeList = new XPCollection(session, typeof(AccountsReceivableTrade), op);
            if (AccountsReceivableTradeList.Count > 0)
                return AccountsReceivableTradeList[0] as AccountsReceivableTrade;
            return null;
        }

        public static AccountsReceivableTrade GetBySalesHeaderId(Int32 salesHeaderId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var op = new BinaryOperator("SalesHeaderId", salesHeaderId, BinaryOperatorType.Equal);
            XPCollection AccountsReceivableTradeList = new XPCollection(session, typeof(AccountsReceivableTrade), op);
            if (AccountsReceivableTradeList.Count > 0)
                return AccountsReceivableTradeList[0] as AccountsReceivableTrade;
            return null;
        }

        public static AccountsReceivableTrade GetByCustomerIdAndAmount(Int32 customerId, decimal amount, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var op1 = new BinaryOperator("CustomerId", customerId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("Amount", amount, BinaryOperatorType.Equal);
            var op3 = new BinaryOperator("Balance", amount, BinaryOperatorType.Equal);

            XPCollection AccountsReceivableTradeList = new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op1, op2, op3));
            if (AccountsReceivableTradeList.Count > 0)
                return AccountsReceivableTradeList[0] as AccountsReceivableTrade;
            return null;
        }
        public static XPCollection GetUnpaidByCustomerId(Int32 customerId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            var op1 = new BinaryOperator("CustomerId", customerId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);

            return new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op1, op2));


        }


        public static bool IsExist(string reference, out int recordCount, out string TransactionDetail, int? CustomerId = null, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsReceivableTrades = null;
            var op2 = new BinaryOperator("Reference", "%" + reference.Trim() + "%", BinaryOperatorType.Like);

            if (CustomerId != null)
            {
                var op1 = new BinaryOperator("CustomerId", Convert.ToInt32(CustomerId), BinaryOperatorType.Equal);

                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            }
            else
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op2);

            TransactionDetail = "";
            recordCount = AccountsReceivableTrades.Count;
          
            if (AccountsReceivableTrades.Count > 0)
            {

                bool isMultipleEntry = false;
                foreach (AccountsReceivableTrade ar in AccountsReceivableTrades)
                {
                    if (ar.CustomerId != null)
                    {
                        Customer customer = Customer.GetByCustomerId((int)ar.CustomerId, session);
                        if (CustomerId != null)
                        {
                            if (customer.CustomerId == CustomerId)
                            {
                                TransactionDetail += customer.CustomerName.Trim();
                                TransactionDetail += ", Date: " + ar.TransactionDate.ToShortDateString();
                                TransactionDetail += ", Amount: " + string.Format("{0:n2}", ar.Amount);
                                if (ar.IsCancelled)
                                    TransactionDetail += ", Status: CANCELLED";
                                else
                                    TransactionDetail += ", Status: OK";
                            }
                        }
                        else
                        {
                            if (isMultipleEntry)
                                TransactionDetail += " \n ";
                            TransactionDetail += customer.CustomerName.Trim();
                            TransactionDetail += ", Date: " + ar.TransactionDate.ToShortDateString();
                            TransactionDetail += ", Amount: " + string.Format("{0:n2}", ar.Amount);
                            if (ar.IsCancelled)
                                TransactionDetail += ", Status: CANCELLED";
                            else
                                TransactionDetail += ", Status: OK";
                        }
                        isMultipleEntry = true;
                    }
                    else
                    {
                        throw new Exception($"No Customer Info for AR Trade#:{ar.AccountsReceivableId}, Doc#:{ar.DocumentId} Reference:{ar.Reference} Customer Reference:{ar.CustomerReference} Amount:{ar.Amount}" );
                    }
                }
                AccountsReceivableTrades = null;
                return true;
            }
            else
                return false;

        }
        public static bool IsExist(string reference, out int RecordCount, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op1 = new BinaryOperator("IsCancelled", 0, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("Reference", "%" + reference.Trim() + "%", BinaryOperatorType.Like);

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (AccountsReceivableTrades.Count > 0)
            {
                RecordCount = AccountsReceivableTrades.Count;
                AccountsReceivableTrades = null;
                return true;
            }
            else
                RecordCount = 0;
            return false;

        }


        public static bool IsExist(string reference, out XPCollection apTrade, int hostBranchId, Session session = null, int? providerId = null, int? customerId = null, int? contactId = null, int? personnelId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            apTrade = null;
            if (reference != null)
            {
                //XPCollection AccountsPayableTrades = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND Reference Like '" + reference.Trim() + "%' AND IsCancelled=0"));
                XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse(" Reference Like '" + reference.Trim() + "%' AND IsCancelled=0 AND HostBranchId=" + hostBranchId.ToString()));
                if (AccountsReceivableTrades.Count > 0)
                {
                    apTrade = AccountsReceivableTrades;
                    AccountsReceivableTrades = null;
                    return true;
                }
            }
            return false;
        }

        public static string GetByReferenceByAccountsReceivableTradeId(Int32 AccountsReceivableTradeId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var arTHeader = session.GetObjectByKey(typeof(AccountsReceivableTrade), AccountsReceivableTradeId, true) as AccountsReceivableTrade;
            string refDoc = "";
            if (arTHeader != null)
            {
                var docLog = DocumentInfoView.GetByDocumentId(arTHeader.DocumentId, session);
                if (docLog != null)
                {
                   // var branch = Branch.GetByBranchId(Convert.ToInt32(docLog.HostBranchId), session).OfficeCode;
                    refDoc = $" {docLog.DocNo} {(docLog.ReferenceDoc2!=null? docLog.ReferenceDoc2:string.Empty)}";
                }
                if (arTHeader.Reference != null)
                {
                    if (!refDoc.Contains(arTHeader.Reference.Trim()))
                        refDoc += $" - {arTHeader.TransactionDate.ToShortDateString()} - {arTHeader.Reference.Trim()}";
                    arTHeader = null;
                }
            }
            return refDoc;
        }

        public AccountsReceivableTrade UpdateLiquidationVoucherDetailIds(int? voucherDetailId, bool isRemove = false)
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

        public AccountsReceivableTrade UpdateAdjustmentVoucherDetailIds(int? voucherDetailId, bool isRemove = false)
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



        #region "Buyer Info"

        #region "Customer"
        public static XPCollection GetAccountsReceivableTradeByCustomerIdAndAccountId(Int32 customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeByCustomerIdAndAccountId(Int32 customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByCustomerIdAndAccountId(Int32 customerId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByCustomerIdAndCreditAccountId(Int32 customerId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.CustomerId=" + customerId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesByCustomerId(int customerId, bool IsGreaterZeroOnly = true, Session session = null, string strWhere = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsReceivableTrades = null;
            if (strWhere == null)
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + strFilter + " AND  NOT IsCancelled"));
            else
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + strFilter + " AND  NOT IsCancelled AND " + strWhere));

            return AccountsReceivableTrades;
        }
      

        public XPCollection GetPaidReceivablesByCustomerId(int customerId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }
        public XPCollection GetPaidReceivablesBySubsidiaryAccountId(int SubsidiaryAccountId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }
        #endregion

        #region "Branch"
        public static XPCollection GetAccountsReceivableTradeByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByBranchIdAndCreditAccountId(Int32 BranchId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.BranchId=" + BranchId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesByBranchIdInHostBranchId(int BranchId, int hostBranchId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string strFilter = " AND Balance > 0 ";
            XPCollection AccountsReceivableTrades = null;
            var op0 = new BinaryOperator("BranchId", BranchId, BinaryOperatorType.Equal);
            var op1 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            var op5 = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            if (!IsGreaterZeroOnly)
            {
                //  strFilter = " AND Balance <> 0 ";
                var op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op3, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);

            }
            else
            {
                var op4 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op4, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);
            }
            return AccountsReceivableTrades;
        }

        public XPCollection GetUnPaidReceivablesByBranchId(int BranchId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op0 = new BinaryOperator("BranchId", BranchId, BinaryOperatorType.Equal);
            var opIsCancelled = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            BinaryOperator op3 = null;
            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                //strFilter = " AND Balance <> 0 ";
            }
            else
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);

            }
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op0, op3, opIsCancelled));
            return AccountsReceivableTrades;
        }

        public XPCollection GetPaidReceivablesByBranchId(int BranchId, int hostBranchId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + strFilter + " AND  NOT IsCancelled AND HostBranchId=" + hostBranchId));
            return AccountsReceivableTrades;
        }

        #endregion

        #region "Member"
        public static XPCollection GetAccountsReceivableTradeByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByMemberIdAndCreditAccountId(Int32 MemberId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.MemberId=" + MemberId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesByMemberId(int MemberId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }

        public XPCollection GetPaidReceivablesByMemberId(int MemberId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }
        #endregion

        #region "Personnel"

        public static XPCollection GetAccountsReceivableTradeByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByPersonnelIdAndCreditAccountId(Int32 PersonnelId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.PersonnelId=" + PersonnelId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesByPersonnelId(int PersonnelId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }

        public XPCollection GetPaidReceivablesByPersonnelId(int PersonnelId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }

        #endregion

        #region "Provider"
        public static XPCollection GetAccountsReceivableTradeByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByProviderIdAndCreditAccountId(Int32 ProviderId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.ProviderId=" + ProviderId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesByProviderId(int ProviderId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }

        public XPCollection GetPaidReceivablesByProviderId(int ProviderId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }
        #endregion

        #region "Contact"
        public static XPCollection GetAccountsReceivableTradeByContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeByContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByContactIdAndCreditAccountId(Int32 ContactId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.ContactId=" + ContactId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesByContactId(int ContactId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }

        public XPCollection GetPaidReceivablesByContactId(int ContactId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + strFilter + " AND  NOT IsCancelled"));
            return AccountsReceivableTrades;
        }

        public static XPCollection GetAccountsReceivableTradeBySubsidiaryAccountIdAndCreditAccountId(int subsidiaryAccountId, int creditAccountId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + subsidiaryAccountId + " AND AccountId=" + creditAccountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;

        }
        public static XPCollection GetAccountsReceivableTradeBySubsidiaryAccountId(int subsidiaryAccountId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + subsidiaryAccountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;

        }
        #endregion

        #region "Client"
        public static XPCollection GetAccountsReceivableTradeByClientIdAndAccountId(Int32 ClientId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeByClientIdAndAccountId(Int32 ClientId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByClientIdAndAccountId(Int32 ClientId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByClientIdAndCreditAccountId(Int32 ClientId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.ClientId=" + ClientId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesByClientIdInHostClientId(int ClientId, int hostClientId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string strFilter = " AND Balance > 0 ";
            XPCollection AccountsReceivableTrades = null;
            var op0 = new BinaryOperator("ClientId", ClientId, BinaryOperatorType.Equal);
            var op1 = new BinaryOperator("HostClientId", hostClientId, BinaryOperatorType.Equal);
            var op5 = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            if (!IsGreaterZeroOnly)
            {
                //  strFilter = " AND Balance <> 0 ";
                var op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op3, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);

            }
            else
            {
                var op4 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op4, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);
            }
            return AccountsReceivableTrades;
        }

        public XPCollection GetUnPaidReceivablesByClientId(int ClientId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op0 = new BinaryOperator("ClientId", ClientId, BinaryOperatorType.Equal);
            var opIsCancelled = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            BinaryOperator op3 = null;
            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                //strFilter = " AND Balance <> 0 ";
            }
            else
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);

            }
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op0, op3, opIsCancelled));
            return AccountsReceivableTrades;
        }

        public XPCollection GetPaidReceivablesByClientId(int ClientId, int hostClientId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("ClientId=" + ClientId + strFilter + " AND  NOT IsCancelled AND HostClientId=" + hostClientId));
            return AccountsReceivableTrades;
        }

        #endregion

        #region "SubsidiaryAccount"
        public static XPCollection GetAccountsReceivableTradeBySubsidiaryAccountIdAndAccountId(Int32 SubsidiaryAccountId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeBySubsidiaryAccountIdAndAccountId(Int32 SubsidiaryAccountId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountBySubsidiaryAccountIdAndAccountId(Int32 SubsidiaryAccountId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountBySubsidiaryAccountIdAndCreditAccountId(Int32 SubsidiaryAccountId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }
        
        public XPCollection GetUnPaidReceivablesBySubsidiaryAccountIdInHostSubsidiaryAccountId(int SubsidiaryAccountId, int hostSubsidiaryAccountId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string strFilter = " AND Balance > 0 ";
            XPCollection AccountsReceivableTrades = null;
            var op0 = new BinaryOperator("SubsidiaryAccountId", SubsidiaryAccountId, BinaryOperatorType.Equal);
            var op1 = new BinaryOperator("HostSubsidiaryAccountId", hostSubsidiaryAccountId, BinaryOperatorType.Equal);
            var op5 = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            if (!IsGreaterZeroOnly)
            {
                //  strFilter = " AND Balance <> 0 ";
                var op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op3, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);

            }
            else
            {
                var op4 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op4, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);
            }
            return AccountsReceivableTrades;
        }

        public XPCollection GetUnPaidReceivablesBySubsidiaryAccountId(int SubsidiaryAccountId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op0 = new BinaryOperator("SubsidiaryAccountId", SubsidiaryAccountId, BinaryOperatorType.Equal);
            var opIsCancelled = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            BinaryOperator op3 = null;
            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                //strFilter = " AND Balance <> 0 ";
            }
            else
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);

            }
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op0, op3, opIsCancelled));
            return AccountsReceivableTrades;
        }


        //public XPCollection GetUnPaidReceivablesBySubsidiaryAccountId(int SubsidiaryAccountId, bool IsGreaterZeroOnly = true, Session session = null)
        //{
        //    if (session == null)
        //    { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

        //    string strFilter = " AND Balance > 0 ";
        //    if (!IsGreaterZeroOnly)
        //        strFilter = " AND Balance <> 0 ";
        //    XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + strFilter + " AND  NOT IsCancelled"));
        //    return AccountsReceivableTrades;
        //}

        public XPCollection GetPaidReceivablesBySubsidiaryAccountId(int SubsidiaryAccountId, int hostSubsidiaryAccountId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + strFilter + " AND  NOT IsCancelled AND HostSubsidiaryAccountId=" + hostSubsidiaryAccountId));
            return AccountsReceivableTrades;
        }

        #endregion

        #region "Department"
        public static XPCollection GetAccountsReceivableTradeByDepartmentIdAndAccountId(Int32 DepartmentId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DepartmentId=" + DepartmentId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeByDepartmentIdAndAccountId(Int32 DepartmentId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DepartmentId=" + DepartmentId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DepartmentId=" + DepartmentId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByDepartmentIdAndAccountId(Int32 DepartmentId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DepartmentId=" + DepartmentId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByDepartmentIdAndCreditAccountId(Int32 DepartmentId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.DepartmentId=" + DepartmentId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesByDepartmentIdInHostDepartmentId(int DepartmentId, int hostDepartmentId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string strFilter = " AND Balance > 0 ";
            XPCollection AccountsReceivableTrades = null;
            var op0 = new BinaryOperator("DepartmentId", DepartmentId, BinaryOperatorType.Equal);
            var op1 = new BinaryOperator("HostDepartmentId", hostDepartmentId, BinaryOperatorType.Equal);
            var op5 = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            if (!IsGreaterZeroOnly)
            {
                //  strFilter = " AND Balance <> 0 ";
                var op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op3, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);

            }
            else
            {
                var op4 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op4, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);
            }
            return AccountsReceivableTrades;
        }

        public XPCollection GetUnPaidReceivablesByDepartmentId(int DepartmentId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op0 = new BinaryOperator("DepartmentId", DepartmentId, BinaryOperatorType.Equal);
            var opIsCancelled = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            BinaryOperator op3 = null;
            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                //strFilter = " AND Balance <> 0 ";
            }
            else
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);

            }
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op0, op3, opIsCancelled));
            return AccountsReceivableTrades;
        }

        public XPCollection GetPaidReceivablesByDepartmentId(int DepartmentId, int hostDepartmentId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DepartmentId=" + DepartmentId + strFilter + " AND  NOT IsCancelled AND HostDepartmentId=" + hostDepartmentId));
            return AccountsReceivableTrades;
        }

        #endregion

        #region "Division"
        public static XPCollection GetAccountsReceivableTradeByDivisionIdAndAccountId(Int32 DivisionId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DivisionId=" + DivisionId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeByDivisionIdAndAccountId(Int32 DivisionId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DivisionId=" + DivisionId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DivisionId=" + DivisionId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByDivisionIdAndAccountId(Int32 DivisionId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DivisionId=" + DivisionId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByDivisionIdAndCreditAccountId(Int32 DivisionId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.DivisionId=" + DivisionId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesByDivisionIdInHostDivisionId(int DivisionId, int hostDivisionId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string strFilter = " AND Balance > 0 ";
            XPCollection AccountsReceivableTrades = null;
            var op0 = new BinaryOperator("DivisionId", DivisionId, BinaryOperatorType.Equal);
            var op1 = new BinaryOperator("HostDivisionId", hostDivisionId, BinaryOperatorType.Equal);
            var op5 = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            if (!IsGreaterZeroOnly)
            {
                //  strFilter = " AND Balance <> 0 ";
                var op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op3, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);

            }
            else
            {
                var op4 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op4, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);
            }
            return AccountsReceivableTrades;
        }

        public XPCollection GetUnPaidReceivablesByDivisionId(int DivisionId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op0 = new BinaryOperator("DivisionId", DivisionId, BinaryOperatorType.Equal);
            var opIsCancelled = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            BinaryOperator op3 = null;
            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                //strFilter = " AND Balance <> 0 ";
            }
            else
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);

            }
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op0, op3, opIsCancelled));
            return AccountsReceivableTrades;
        }

        public XPCollection GetPaidReceivablesByDivisionId(int DivisionId, int hostDivisionId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("DivisionId=" + DivisionId + strFilter + " AND  NOT IsCancelled AND HostDivisionId=" + hostDivisionId));
            return AccountsReceivableTrades;
        }

        #endregion

        #region "Section"
        public static XPCollection GetAccountsReceivableTradeBySectionIdAndAccountId(Int32 SectionId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SectionId=" + SectionId + " AND AccountId=" + accountId));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            // return accountsReceivableTrades;
        }

        public static XPCollection GetUnPaidAccountsReceivableTradeBySectionIdAndAccountId(Int32 SectionId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsReceivableTrade accountsReceivableTrade = null;
            //XPCollection AccountsReceivableTrades = new XPCollection(new Session(), typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SectionId=" + SectionId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
            //    accountsReceivableTrade = AccountsReceivableTrade;
            //return accountsReceivableTrade;
            return new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SectionId=" + SectionId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountBySectionIdAndAccountId(Int32 SectionId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SectionId=" + SectionId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsReceivableTrade AccountsReceivableTrade in AccountsReceivableTrades)
                unpaidAmount += Convert.ToDouble(AccountsReceivableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountBySectionIdAndCreditAccountId(Int32 SectionId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsReceivableTrade accountsReceivableTrade = null;
            string strSQL = "Select sum(AccountsReceivableTrade.Balance) from AccountsReceivableTrade inner join AccountsReceivableConfig ON AccountsReceivableTrade.AccountsReceivableConfigId=AccountsReceivableConfig.AccountsReceivableConfigId WHERE AccountsReceivableTrade.SectionId=" + SectionId + " AND AccountsReceivableConfig.CreditAccountId=" + creditAccountId + " AND AccountsReceivableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidReceivablesBySectionIdInHostSectionId(int SectionId, int hostSectionId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string strFilter = " AND Balance > 0 ";
            XPCollection AccountsReceivableTrades = null;
            var op0 = new BinaryOperator("SectionId", SectionId, BinaryOperatorType.Equal);
            var op1 = new BinaryOperator("HostSectionId", hostSectionId, BinaryOperatorType.Equal);
            var op5 = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            if (!IsGreaterZeroOnly)
            {
                //  strFilter = " AND Balance <> 0 ";
                var op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op3, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);

            }
            else
            {
                var op4 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);
                var op = GroupOperator.Combine(GroupOperatorType.And, op0, op1, op4, op5);
                AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), op);
            }
            return AccountsReceivableTrades;
        }

        public XPCollection GetUnPaidReceivablesBySectionId(int SectionId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var op0 = new BinaryOperator("SectionId", SectionId, BinaryOperatorType.Equal);
            var opIsCancelled = new BinaryOperator("IsCancelled", false, BinaryOperatorType.Equal);

            BinaryOperator op3 = null;
            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.NotEqual);
                //strFilter = " AND Balance <> 0 ";
            }
            else
            {
                op3 = new BinaryOperator("Balance", 0, BinaryOperatorType.Greater);

            }
            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), GroupOperator.Combine(GroupOperatorType.And, op0, op3, opIsCancelled));
            return AccountsReceivableTrades;
        }

        public XPCollection GetPaidReceivablesBySectionId(int SectionId, int hostSectionId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsReceivableTrades = new XPCollection(session, typeof(AccountsReceivableTrade), CriteriaOperator.Parse("SectionId=" + SectionId + strFilter + " AND  NOT IsCancelled AND HostSectionId=" + hostSectionId));
            return AccountsReceivableTrades;
        }

        #endregion




        #endregion



    }
}
