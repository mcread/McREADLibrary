using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace McREAD.Interfaces
{
    public interface IxctlAccountDetails
    {
        //void InitProgressBar(int MaxCount);
        void saveVoucherDetail(VoucherHeader voucherHeader, JournalHeader journalHeader, bool IsAccountInitialization = false, Session session = null);
        void saveVoucherDetail(Dictionary<string, object> Parameters, TaskCompletionSource<bool> previewShownTcs = null);
        //bool IsValid();
        void saveVoucherDetail(ref BeginningBalance begBal);
        VoucherHeader TranslateFromBeginningBalance(BeginningBalance begBal, Personnel pers);
        //void UpdateSubsidiaryLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, DateTime DateLastUpdated, out Object returnObject, AccountsReceivableConfig arConfig = null, AccountsPayableConfig apConfig = null, bool IsBeginningBalance = false, bool IsForce = false);
        //bool UpdateOtherLedgers(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, VoucherDetail voucherDetail = null, Session session = null, bool IsForce = false);
        //void CheckForSubsidiary();
        //void ImportBegBalance();
        //void LoadEntries(int voucherId, Session session = null);
        //void AddDebitItem(int AccountId, decimal Amount, string additionalInfo = "", int? accountsReceivableId = null, int? accountsReceivableNonTradeId = null, int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, string remarks = null, int? accountsPayableConfigId = null, int? accountsReceivableConfigId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? costCenterId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null, int? voucherDetailId = null);
        //void AddCreditItem(int AccountId, decimal Amount, string additionalInfo = "", int? accountsReceivableId = null, int? accountsReceivableNonTradeId = null, int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, string remarks = null, int? accountsPayableConfigId = null, int? accountsReceivableConfigId = null, int? memberId = null, int? branchId = null, int? subsidiaryAccountId = null, int? costCenterId = null, int? departmentId = null, int? divisionId = null, int? sectionId = null, int? voucherDetailId = null);
        //void ClearItems();
        //System.Collections.Generic.List<Object> UpdateSubsidiaryLedgers(ref VoucherHeader voucherHeader, Session session = null, bool IsForce = false);
        //void ReverseEntries(int voucherId, Session session = null);
        //void ReverseEntries2();
        //void UpdateARTrade(ref AccountsReceivableTrade arTrade, DataRowView drv, VoucherHeader voucherHeader, DateTime DateLastUpdated, string remarks = "", int CustomerId = 0, string reference = "", bool IsAdjustAmount = false, bool IsAdjustPaidAmount = false, bool IsForced = false);
        //void UpdateARNonTrade(ref AccountsReceivableNonTrade arNonTrade, DataRowView drv, VoucherHeader voucherHeader, string remarks, string reference, DateTime DateLastUpdated, int CustomerId = 0, bool IsForced = false);
        //int UpdateAPTrade(AccountsPayableTrade apTrade, DataRowView drv, VoucherHeader voucherHeader, string remarks, string reference, DateTime DateLastUpdated, int SupplierId = 0, AccountsPayableConfig apConfig = null, bool IsForced = false);
        //void UpdateAPNonTrade(AccountsPayableNonTrade apNTrade, DataRowView drv, VoucherHeader voucherHeader, string remarks, string reference, DateTime DateLastUpdated, int ContactId = 0, bool IsForced = false);
        //void UpdateContactLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdatePersonnelLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdateCustomerLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdateProviderLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, bool IsForce = false, Session session = null);
        //void UpdateMemberLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdateClientLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdateSubsidiaryAccountLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdateBranchLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdateDepartmentLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdateDivisionLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdateSectionLedger(ref VoucherHeader voucherHeader, ref ChartOfAccount account, ref DataRowView drv, string reference, string remarks, Session session, bool IsForce = false);
        //void UpdateLedger<TVoucherHeader, TChartOfAccount>(ref TVoucherHeader voucherHeader, ref TChartOfAccount account, ref DataRowView drv, string reference, string remarks, bool isForce = false, Session session = null) where TVoucherHeader : VoucherHeader where TChartOfAccount : ChartOfAccount;
        //void ClearReceivables(XPView customers);
        //void ChkCustomerReceivables(int customerId, bool IsNotify = true, bool IsClearItems = true);
        //void AddDecimalDataColumn(string columnName);
        //void SaveLayout(string name, bool IsSaveToCommon = false);
        //void RestoreLayout(string name, bool IsRestoreFromCommon = false);
        //bool IsSummaryBalanced();
    }
}
