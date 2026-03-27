using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlCashReceiptDetails
    {
        void SetChartOfAccountFilter(string criteria);
        void ClearPaymentItems();
        void AddPaymentItem(int AccountId, decimal Amount, string additionalInfo = "", string remarks = "", int accountsReceivableId = 0, int accountsReceivableNonTradeId = 0, int customerId = 0, int contactId = 0, int clientId = 0, int personnelId = 0, int providerId = 0, bool IsUseShortName = false, int? AccountsReceivableConfigId = null, int branchId = 0, int memberId = 0, int subsidiaryAccountId = 0, int cashReceiptId = 0, int cashReceiptDetailId = 0);
        void AddAdjustItem(int AccountId, decimal Amount, string additionalInfo = "", string remarks = "", int? accountsPayableId = null, int? accountsPayableNonTradeId = null, int? customerId = null, int? contactId = null, int? clientId = null, int? personnelId = null, int? providerId = null, bool IsUseShortName = false, int? memberId = null, int? subsidiaryAccountId = null, int? branchId = null, bool isCredit = true);
        void saveVoucherDetail(VoucherHeader voucherHeader, Decimal debitAmount, int debitAccountId, JournalHeader journalHeader, Session session);
        void saveExpensesToVoucherDetails(VoucherHeader voucherHeader, Decimal creditAmount, int creditAccountId, JournalHeader journalHeader, Session session = null);
        void SaveCashReceiptDetail(int cashReceiptId, int documentId, Session session);
        void SaveCashReceiptDetail(int cashReceiptId, VoucherHeader receiptHeader, Session session, bool IsUpdateLedger = true);
        void SetReceiptIds(int cashReceiptDetailId, int cashReceiptId);
        void UpdateSubsidiaryLedgers(int cashReceiptId, VoucherHeader receiptHeader, ref Customer customer);
        void LoadEntries0(int voucherId);
        void LoadCashReceiptDetailEntries(int voucherId);
        void LoadEntries(int voucherId, Session session = null);
        void ChangeCaption(string caption = null);
        void SaveAdjustment(int cashReceiptId, VoucherHeader receiptHeader);
        void DeductItems(Decimal percentage);
        void DeductItems(DataRowCollection rows);
        void ChangeGridViewEmptyBackColor(Color color, Color color2);
        void ShowColumnHeaders(bool IsShown);
        void RestoreLayout(string parentForm, bool IsRestoreFromCommon = false);
        void SaveLayout(string parentForm, bool IsSaveToCommon = false);
        void SetCreditAmountToFocusedRow(decimal creditAmount);
        void SetDebitAmountToFocusedRow(decimal debitAmount);
    }
}
