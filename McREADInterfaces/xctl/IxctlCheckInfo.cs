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
    public interface IxctlCheckInfo
    {
        CheckRegister LoadCheck(int voucherId, decimal checkAmount = 0, Session session = null);
        void LoadCashMovement(CashMovementRegister Check, Session session = null);
        CashMovementRegister LoadCashMovement(int voucherDetailId, Session session = null);
        void SaveCheckChanges(bool showNotification = false, int? documentId = null, string action = "Create Check", Session session = null);
        CheckRegister SaveMergedCheck(string reference, string voucherIds, string action = "Create Check", bool showNotification = false, Session session = null);
        void SaveCashMovementChanges(bool showNotification = false, int? documentId = null, string action = "Create CashMovement", Session session = null);
        void Display();
        void ClearEntries();
        CheckRegister SaveCheckPayment(VoucherHeader voucherHeader, CheckRegister check = null, Session session = null);
        CashMovementRegister SaveCashMovement(VoucherHeader voucherHeader, CashMovementRegister cashMovementEntry = null, Session session = null);
        CheckReceipt SaveCheckReceipt(CashReceipt cashReceipt, Session session);
        BankDeposit SaveBankDeposit(CashReceipt cashReceipt, Session session);
        void IssueCheck();
        void CancelCheck();
        void PrintCheck(bool IsPrintDirectly = false);
        void ShowBankCodes(bool Show);
        void RestoreLayout(XtraForm frm, bool IsRestoreFromCommon = false);
        void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        void SaveLayout(string frmName, bool IsSaveToCommon = false);
        void SaveLayout(XtraForm frm, bool IsSaveToCommon = false);
        void InitComponent();
    }
}
