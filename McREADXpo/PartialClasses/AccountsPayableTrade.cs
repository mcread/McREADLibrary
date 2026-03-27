using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using System.Collections;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class AccountsPayableTrade
    {
        public AccountsPayableTrade Load(Int32 AccountsPayableTradeId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, AccountsPayableTradeId, true) as AccountsPayableTrade;

        }

        public static AccountsPayableTrade GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection AccountsPayableTradeList = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse(criteria));
            if (AccountsPayableTradeList.Count > 0)
                return AccountsPayableTradeList[0] as AccountsPayableTrade;
            return null;
        }


        public static AccountsPayableTrade GetByAccountsPayableTradeId(Int32 AccountsPayableTradeId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(AccountsPayableTrade), AccountsPayableTradeId, true) as AccountsPayableTrade;
        }

        public XPCollection GetUnPaidPayablesByProviderId(int ProviderId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND Balance > 0 AND IsCancelled=0 AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade apt in AccountsPayableTrades)
            {
                //   XPCollection paidAP = new XPCollection(session, typeof(VoucherDetail), CriteriaOperator.Parse("AccountsPayableId=" + apt.AccountsPayableId + " AND IsCancelled=0" ));
                var aptt = AccountsPayableTrade.GetByAccountsPayableTradeId(apt.AccountsPayableId, session);
                if (aptt != null)
                {

                }
            }
            return AccountsPayableTrades;
        }


        public XPCollection GetUnPaidPayablesByProviderId(int ProviderId, string strWhere, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND Balance > 0 AND IsCancelled=0 AND "+ strWhere));
            foreach (AccountsPayableTrade apt in AccountsPayableTrades)
            {
                //   XPCollection paidAP = new XPCollection(session, typeof(VoucherDetail), CriteriaOperator.Parse("AccountsPayableId=" + apt.AccountsPayableId + " AND IsCancelled=0" ));
                var aptt = AccountsPayableTrade.GetByAccountsPayableTradeId(apt.AccountsPayableId, session);
                if (aptt != null)
                {

                }
            }
            return AccountsPayableTrades;
        }


        public XPCollection GetUnPaidPayablesByBranchId(int BranchId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND Balance > 0 AND IsCancelled=0 AND HostBranchId=" + hostBranchId.ToString()));
            return AccountsPayableTrades;
        }

        public XPCollection GetUnPaidPayablesByBranchId(int BranchId, string strWhere, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND Balance > 0 AND IsCancelled=0 AND " + strWhere));
            return AccountsPayableTrades;
        }
        public XPCollection GetUnPaidPayablesBySubsidiaryAccountId(int SubsidiaryAccountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            return AccountsPayableTrades;
        }

        public XPCollection GetUnPaidPayablesBySubsidiaryAccountId(int SubsidiaryAccountId, string strWhere, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND Balance > 0 AND IsCancelled=0  AND " + strWhere));
            return AccountsPayableTrades;
        }



        public XPCollection GetAllUnPaidPayables(int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse(" Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            return AccountsPayableTrades;
        }

        public XPCollection GetUnPaidPayablesByMemberId(int MemberId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            return AccountsPayableTrades;
        }
        public XPCollection GetUnPaidPayablesByMemberId(int MemberId, string strWhere, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = null;

            AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND Balance > 0 AND IsCancelled=0  AND " + strWhere));

            return AccountsPayableTrades;
        }


        public XPCollection GetUnPaidPayablesByClientId(int ClientId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            return AccountsPayableTrades;
        }
        public XPCollection GetUnPaidPayablesByClientId(int ClientId, string strWhere, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            XPCollection AccountsPayableTrades = null;

            AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND Balance > 0 AND IsCancelled=0  AND " + strWhere));

            return AccountsPayableTrades;
        }



        public static bool IsExist(int ProviderId, string reference, out XPCollection apTrade, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            apTrade = null;
            if (reference != null)
            {
                //XPCollection AccountsPayableTrades = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND Reference Like '" + reference.Trim() + "%' AND IsCancelled=0"));
                XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse(" Reference Like '" + reference.Trim() + "%' AND IsCancelled=0 AND HostBranchId=" + hostBranchId.ToString()));
                if (AccountsPayableTrades.Count > 0)
                {
                    apTrade = AccountsPayableTrades;
                    AccountsPayableTrades = null;
                    return true;
                }
            }
            return false;
        }



        public static bool IsExist(string reference, out XPCollection apTrade, int hostBranchId, Session session = null, int? providerId = null, int? customerId = null, int? contactId = null, int? personnelId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? clientId = null, int? costCenterId = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            apTrade = null;
            if (reference != null)
            {
                var opReference = new BinaryOperator("Reference", reference.Trim(), BinaryOperatorType.Equal);
                var opHostBranch = new BinaryOperator("HostBranchId", Convert.ToInt32(hostBranchId), BinaryOperatorType.Equal);
                var opCostCenter = new BinaryOperator("CostCenterId", Convert.ToInt32(costCenterId), BinaryOperatorType.Equal);
                var opCancelled = new BinaryOperator("IsCancelled", 0, BinaryOperatorType.Equal);

                var opProvider = new BinaryOperator("ProviderId", Convert.ToInt32(providerId), BinaryOperatorType.Equal);
                var opCustomer = new BinaryOperator("CustomerId", Convert.ToInt32(customerId), BinaryOperatorType.Equal);
                var opContact = new BinaryOperator("ContactId", Convert.ToInt32(contactId), BinaryOperatorType.Equal);
                var opPersonnel = new BinaryOperator("PersonnelId", Convert.ToInt32(personnelId), BinaryOperatorType.Equal);
                var opMember = new BinaryOperator("MemberId", Convert.ToInt32(memberId), BinaryOperatorType.Equal);
                var opSubsidiaryAccount = new BinaryOperator("SubsidiaryAccountId", Convert.ToInt32(subsidiaryAccountId), BinaryOperatorType.Equal);
                var opBranch = new BinaryOperator("BranchId", Convert.ToInt32(branchId), BinaryOperatorType.Equal);
                var opClient = new BinaryOperator("ClientId", Convert.ToInt32(clientId), BinaryOperatorType.Equal);

                var opCombineTarget = GroupOperator.Combine(GroupOperatorType.And, opProvider, opCustomer, opContact, opPersonnel, opBranch, opSubsidiaryAccount, opMember, opClient);

                CriteriaOperator opCombine = null;
                if (costCenterId != null)
                    opCombine = GroupOperator.Combine(GroupOperatorType.And, opReference, opHostBranch, opCostCenter);//, opCancelled, opCombineTarget);
                else
                    opCombine = GroupOperator.Combine(GroupOperatorType.And, opReference, opHostBranch);//, opCancelled, opCombineTarget);

                //XPCollection AccountsPayableTrades = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND Reference Like '" + reference.Trim() + "%' AND IsCancelled=0"));
                // XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse(" Reference Like '" + reference.Trim() + "%' AND IsCancelled=0 AND HostBranchId="+hostBranchId.ToString()));
                XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), opCombine);
                if (AccountsPayableTrades.Count > 0)
                {
                    apTrade = AccountsPayableTrades;
                    AccountsPayableTrades = null;
                    return true;
                }
            }
            return false;
        }

        public static string GetByReferenceByAccountsPayableTradeId(Int32 AccountsPayableTradeId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var apHeader = session.GetObjectByKey(typeof(AccountsPayableTrade), AccountsPayableTradeId, true) as AccountsPayableTrade;
            string refDoc = "";
            if (apHeader != null)
            {
                var docLog = DocumentLog.GetByDocumentId(apHeader.DocumentId, session);
                if (docLog != null)
                {
                    var branch = Branch.GetByBranchId(Convert.ToInt32(docLog.HostBranchId), session).OfficeCode;
                    refDoc = " " + branch + "-" + docLog.BranchDocNo;
                }
                if (apHeader.Reference != null)
                {
                    refDoc += " - " + apHeader.TransactionDate.ToShortDateString() + " - " + apHeader.Reference.Trim();
                    apHeader = null;
                }
            }
            return refDoc;
        }



        public bool HasVoucher(string apIds = null)
        {
            bool isExist = false;

            if (apIds != null)
            {
                if (this.LiquidationVoucherDetailIds != null)
                {
                    int[] nums = Array.ConvertAll(this.LiquidationVoucherDetailIds.Split(','), int.Parse);
                    int[] num2 = Array.ConvertAll(apIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        foreach (int m in num2)
                            if (n == m)
                            {
                                isExist = true;
                                break;
                            }
                    }

                }
            }


            return isExist;
        }
       
        public bool HasVoucher()
        {
            bool isExist = false;

            if (this.LiquidationVoucherDetailIds != null)
            {
                isExist = true;

            }
            return isExist;
        }


        public ICollection GetUnpaidByProviderIdAndWhereCondition(Int32 providerId, string strWhere = null)
        {
            string criteria = "ProviderId=" + providerId.ToString();// + " AND SumDebit < SumCredit ";

            if (strWhere != null)
                criteria += " AND "+ strWhere;

            string selectQry = "Select * from UnpaidAPTradeView Where " + criteria + " Order By AccountsPayableId";

            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);

            return LedgerList;
        }

        public ICollection GetUnPaidByProviderIdAndHostBranchId(int ProviderId, int hostBranchId)
        {
            string selectQry = "Select * from UnpaidAPTradeView Where HostBranchId=" + hostBranchId.ToString() +" AND ProviderId="+ ProviderId+ " Order By AccountsPayableId";

            ICollection AccountsPayableTrades = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
         
            return AccountsPayableTrades;
        }


        public AccountsPayableTrade UpdateLiquidationVoucherDetailIds(int? voucherDetailId, bool isRemove = false)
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


        public AccountsPayableTrade UpdateAdjustmentVoucherDetailIds(int? voucherDetailId, bool isRemove = false)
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
        public static XPCollection GetAccountsPayablesTradeByCustomerIdAndAccountId(Int32 customerId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId.ToString() + "  AND HostBranchId=" + hostBranchId.ToString()));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            // return accountsPayableTrades;
        }

        public static XPCollection GetUnPaidAccountsPayablesTradeByCustomerIdAndAccountId(Int32 customerId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsPayableTrade accountsPayableTrade = null;
            //XPCollection AccountsPayableTrades = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            //return accountsPayableTrade;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance > 0  AND HostBranchId=" + hostBranchId.ToString()));
        }

        public static double GetUnPaidAmountByCustomerIdAndAccountId(Int32 customerId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + " AND AccountId=" + accountId + " AND Balance > 0  AND HostBranchId=" + hostBranchId.ToString()));
            double unpaidAmount = 0;
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByCustomerIdAndCreditAccountId(Int32 customerId, Int32 creditAccountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            string strSQL = "Select sum(AccountsPayableTrade.Balance) from AccountsPayableTrade inner join AccountsPayableConfig ON AccountsPayableTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableTrade.CustomerId=" + customerId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableTrade.Balance > 0  AND HostBranchId=" + hostBranchId.ToString();
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidPayablesByCustomerId(int customerId, int hostBranchId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + strFilter + " AND  NOT IsCancelled  AND HostBranchId=" + hostBranchId.ToString()));
            return AccountsPayableTrades;
        }

        public XPCollection GetPaidPayablesByCustomerId(int customerId, int hostBranchId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0  AND HostBranchId=" + hostBranchId.ToString();

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("CustomerId=" + customerId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableTrades;
        }

        #endregion

        #region "Branch"
        public static XPCollection GetByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + "  AND HostBranchId=" + hostBranchId.ToString() + "  AND AccountId=" + accountId));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            // return accountsPayableTrades;
        }

        //public static XPCollection GetUnPaidByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, int hostBranchId, Session session = null)
        //{
        //    if (session == null)
        //    { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
        //    //AccountsPayableTrade accountsPayableTrade = null;
        //    //XPCollection AccountsPayableTrades = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0"));
        //    //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
        //    //    accountsPayableTrade = AccountsPayableTrade;
        //    //return accountsPayableTrade;
        //    return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0  AND HostBranchId=" + hostBranchId.ToString()));
        //}

        public static double GetUnPaidAmountByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0  AND HostBranchId=" + hostBranchId.ToString()));
            double unpaidAmount = 0;
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByBranchIdAndCreditAccountId(Int32 BranchId, Int32 creditAccountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            string strSQL = "Select sum(AccountsPayableTrade.Balance) from AccountsPayableTrade inner join AccountsPayableConfig ON AccountsPayableTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableTrade.BranchId=" + BranchId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableTrade.Balance > 0  AND HostBranchId=" + hostBranchId.ToString();
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidByBranchId(int BranchId, int hostBranchId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + strFilter + " AND  NOT IsCancelled  AND HostBranchId=" + hostBranchId.ToString()));
            return AccountsPayableTrades;
        }

        public XPCollection GetPaidByBranchId(int BranchId, int hostBranchId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0  AND HostBranchId=" + hostBranchId.ToString();

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableTrades;
        }

        #endregion

        #region "Member"
        public static XPCollection GetByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            // return accountsPayableTrades;
        }

        public static XPCollection GetUnPaidByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsPayableTrade accountsPayableTrade = null;
            //XPCollection AccountsPayableTrades = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            //return accountsPayableTrade;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByMemberIdAndCreditAccountId(Int32 MemberId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            string strSQL = "Select sum(AccountsPayableTrade.Balance) from AccountsPayableTrade inner join AccountsPayableConfig ON AccountsPayableTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableTrade.MemberId=" + MemberId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidByMemberId(int MemberId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableTrades;
        }

        public XPCollection GetPaidByMemberId(int MemberId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableTrades;
        }
        #endregion

        #region "Personnel"

        public static XPCollection GetByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            // return accountsPayableTrades;
        }

        public static XPCollection GetUnPaidByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsPayableTrade accountsPayableTrade = null;
            //XPCollection AccountsPayableTrades = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            //return accountsPayableTrade;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByPersonnelIdAndCreditAccountId(Int32 PersonnelId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            string strSQL = "Select sum(AccountsPayableTrade.Balance) from AccountsPayableTrade inner join AccountsPayableConfig ON AccountsPayableTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableTrade.PersonnelId=" + PersonnelId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidByPersonnelId(int PersonnelId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableTrades;
        }

        public XPCollection GetPaidByPersonnelId(int PersonnelId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableTrades;
        }

        #endregion

        #region "Provider"
        public static XPCollection GetByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND HostBranchId = " + hostBranchId.ToString() + "  AND AccountId=" + accountId));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            // return accountsPayableTrades;
        }

        public static AccountsPayableTrade GetUnPaidByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse($"ProviderId={ProviderId} AND AccountId={accountId} AND Balance > 0 AND IsCancelled=0  AND HostBranchId={hostBranchId} "));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }

        public static XPCollection GetUnPaidAccountsPayablesTradeByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsPayableTrade accountsPayableTrade = null;
            //XPCollection AccountsPayableTrades = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            //return accountsPayableTrade;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0  AND HostBranchId=" + hostBranchId.ToString()));
        }

        public static double GetUnPaidAmountByProviderIdAndAccountId(Int32 ProviderId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + " AND AccountId=" + accountId + " AND Balance > 0  AND HostBranchId=" + hostBranchId.ToString()));
            double unpaidAmount = 0;
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByProviderIdAndCreditAccountId(Int32 ProviderId, Int32 creditAccountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            string strSQL = "Select sum(AccountsPayableTrade.Balance) from AccountsPayableTrade inner join AccountsPayableConfig ON AccountsPayableTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableTrade.ProviderId=" + ProviderId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableTrade.Balance > 0  AND HostBranchId=" + hostBranchId.ToString();
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public XPCollection GetUnPaidPayablesByProviderId(int ProviderId, bool IsGreaterZeroOnly, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + strFilter + " AND  NOT IsCancelled  AND HostBranchId=" + hostBranchId.ToString()));
            return AccountsPayableTrades;
        }

        public XPCollection GetPaidPayablesByProviderId(int ProviderId, int hostBranchId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0  AND HostBranchId=" + hostBranchId.ToString();

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ProviderId=" + ProviderId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableTrades;
        }
        #endregion

        #region "Contact"
        public static XPCollection GetByContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            // return accountsPayableTrades;
        }

        public static AccountsPayableTrade GetUnPaidByContactIdAndAccountId(Int32 ContactId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }



        public static XPCollection GetUnPaidContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            //AccountsPayableTrade accountsPayableTrade = null;
            //XPCollection AccountsPayableTrades = new XPCollection(new Session(), typeof(AccountsPayableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0"));
            //foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
            //    accountsPayableTrade = AccountsPayableTrade;
            //return accountsPayableTrade;
            return new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0"));
        }

        public static double GetUnPaidAmountByContactIdAndAccountId(Int32 ContactId, Int32 accountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + " AND AccountId=" + accountId + " AND Balance > 0"));
            double unpaidAmount = 0;
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                unpaidAmount += Convert.ToDouble(AccountsPayableTrade.Balance);
            return unpaidAmount;
        }
        public static double GetUnPaidAmountByContactIdAndCreditAccountId(Int32 ContactId, Int32 creditAccountId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // AccountsPayableTrade accountsPayableTrade = null;
            string strSQL = "Select sum(AccountsPayableTrade.Balance) from AccountsPayableTrade inner join AccountsPayableConfig ON AccountsPayableTrade.AccountsPayableConfigId=AccountsPayableConfig.AccountsPayableConfigId WHERE AccountsPayableTrade.ContactId=" + ContactId + " AND AccountsPayableConfig.CreditAccountId=" + creditAccountId + " AND AccountsPayableTrade.Balance > 0";
            var TotalBalance = session.ExecuteScalar(strSQL);
            double unpaidAmount = 0;
            if (TotalBalance != null)
                unpaidAmount = Convert.ToDouble(TotalBalance);
            return unpaidAmount;
        }

        public static XPCollection GetUnPaidByContactId(int ContactId, bool IsGreaterZeroOnly = true, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance > 0 ";
            if (!IsGreaterZeroOnly)
                strFilter = " AND Balance <> 0 ";
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableTrades;
        }

        public static XPCollection GetPaidPayablesByContactId(int ContactId, Session session = null) //, bool IsGreaterZeroOnly=true)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string strFilter = " AND Balance <= 0 ";

            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ContactId=" + ContactId + strFilter + " AND  NOT IsCancelled"));
            return AccountsPayableTrades;
        }

        #endregion


        #region "Misc"


        public static AccountsPayableTrade GetUnPaidByBranchIdAndAccountId(Int32 BranchId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("BranchId=" + BranchId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }

        public static AccountsPayableTrade GetUnPaidByPersonnelIdAndAccountId(Int32 PersonnelId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("PersonnelId=" + PersonnelId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }
        public static AccountsPayableTrade GetUnPaidByCustomerIdAndAccountId(Int32 CustomerId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("CustomerId=" + CustomerId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }

        public static AccountsPayableTrade GetUnPaidByClientIdAndAccountId(Int32 ClientId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("ClientId=" + ClientId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }

        public static AccountsPayableTrade GetUnPaidByMemberIdAndAccountId(Int32 MemberId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("MemberId=" + MemberId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }

        public static AccountsPayableTrade GetUnPaidBySubsidiaryAccountIdAndAccountId(Int32 SubsidiaryAccountId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("SubsidiaryAccountId=" + SubsidiaryAccountId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }

        public static AccountsPayableTrade GetUnPaidByDepartmentIdAndAccountId(Int32 DepartmentId, int accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("DepartmentId=" + DepartmentId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }

        public static AccountsPayableTrade GetUnPaidByDivisionIdAndAccountId(Int32 DivisionId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("DivisionId=" + DivisionId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }

        public static AccountsPayableTrade GetUnPaidBySectionIdAndAccountId(Int32 SectionId, Int32 accountId, int hostBranchId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            AccountsPayableTrade accountsPayableTrade = null;
            XPCollection AccountsPayableTrades = new XPCollection(session, typeof(AccountsPayableTrade), CriteriaOperator.Parse("SectionId=" + SectionId + " AND AccountId=" + accountId + " AND Balance > 0 AND IsCancelled=0  AND HostBranchId=" + hostBranchId.ToString()));
            foreach (AccountsPayableTrade AccountsPayableTrade in AccountsPayableTrades)
                accountsPayableTrade = AccountsPayableTrade;
            return accountsPayableTrade;
        }




        #endregion "Misc"

        #endregion


    }
}
