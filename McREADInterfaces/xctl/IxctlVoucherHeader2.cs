using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using DevExpress.XtraEditors;

namespace McREAD.Interfaces
{
    public interface IxctlVoucherHeader2
    {
        void LoadDocInfo();
        void GetActiveBranchCompanyAccountingSetup();
        void GetNextDocNo();
        VoucherHeader Save(string actionTaken, bool isValidated, int? transactionId = null, Session session = null, string forcedDocNo = null);
        VoucherHeader Save(VoucherHeader VoucherHeader, string actionTaken, bool isValidated = false, int? transactionId = null, Session session = null);
        void DisplayVoucherHeader();
        void ClearEntries();
        CashReceipt GetCashReceipHeader(VoucherHeader voucherHeader, Session session);
        AccountsReceivableNonTrade GetARNonTradeHeader(VoucherHeader voucherHeader);
        AccountsReceivableTrade GetARTradeHeader(VoucherHeader voucherHeader);
        BeginningBalance GetBeginningBalanceHeader(string actionTaken, string docCode);
        VoucherHeader TranslateFromBeginningBalance(BeginningBalance begBal, Personnel pers, DocumentLog docLog);
        VoucherHeader Validate(ref VoucherHeader voucherHeader, string actionTaken, bool isValidated = false);
        void SetDocReference(string docReference);
        void RestoreLayout(XtraForm frm);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void SaveLayout(XtraForm frm, bool IsSaveToCommon = false);
        void SetDefaultNameClass(string classname);
        void SetForLiquidation(bool isForLiquidation);
        void SetVoucherDocumentId(int documentId);
        object GetDefaultNameClass();
        void LabelBiggerOrSmaller(bool IsGrow = true);
        void DataFontBiggerOrSmaller(bool IsBig = true);
        void PutParticulars(string text);
        void PutCostCenter(int costCenterId);
        void PutCustomerId(int customerId);
        void PutContactId(int contactId);
        void PutProviderId(int providerId);
        bool IsValid();
        void SetDefaultCreditAccountId(int? creditAccountId);
        void xctlNameType1_OnCustomerSelectedEvent(object sender, EventArgs e);
        void ChangeCaption(string DocCode);
        void ShowEntities();
        void LoadCostCenter();
    }
}
