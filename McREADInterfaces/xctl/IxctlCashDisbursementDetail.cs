using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlCashDisbursementDetail
    {
        void SetChartOfAccountFilter(string criteria);
        void ClearPaymentItems();
        void AddPaymentItem(int AccountId, decimal Amount, string additionalInfo = "", string remarks = "", int accountsReceivableId = 0, int accountsReceivableNonTradeId = 0, int customerId = 0, int contactId = 0, int memberId = 0, int personnelId = 0, int providerId = 0, bool IsUseShortName = false, int? AccountsReceivableConfigId = null, int branchId = 0, int? SubsidiaryAccountId = null);
        void AddExpenseItem(int AccountId, decimal Amount, string additionalInfo = "", string remarks = "", int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? memberId = null, int? personnelId = null, int? providerId = null, bool IsUseShortName = false, int? branchId = null, int? subsidiaryAccountId = null);
        void saveVoucherDetail(VoucherHeader voucherHeader, Decimal debitAmount, int debitAccountId, JournalHeader journalHeader);
        void saveExpensesToVoucherDetails(VoucherHeader voucherHeader, Decimal creditAmount, int creditAccountId, int SourceFundSubsidiaryAccountId, JournalHeader journalHeader, Session session = null);
        void SaveCashReceiptDetail(int cashReceiptId, int documentId);
        void SaveCashReceiptDetail(int cashReceiptId, VoucherHeader receiptHeader);
        void UpdateSubsidiaryLedgers(int cashReceiptId, VoucherHeader receiptHeader, ref Customer customer);
        void LoadEntries(int voucherId);
        void ChangeCaption(string caption = null);
        void SaveAdjustment(int cashReceiptId, VoucherHeader receiptHeader);
        void DeductItems(Decimal percentage);
        void DeductItems(DataRowCollection rows);
        void ChangeGridViewEmptyBackColor(Color color, Color color2);
        void ShowColumnHeaders(bool IsShown);
        void RestoreLayout(string parentForm);
        void SaveLayout(string parentForm);
    }
}
