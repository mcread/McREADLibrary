using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using McREAD.Interfaces.ParameterClasses;
using DevExpress.XtraEditors;

namespace McREAD.Interfaces
{
    public interface IxctlAREntry
    {
        //AccountsReceivableTrade SaveARTradeEntry(ARParameter ar = null, bool isNotify = true, VoucherHeader voucherHeader = null, Session session = null);
        //VoucherHeader SaveARTradeEntry2(ARParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null);
        //VoucherHeader AdjustARTradeEntry(ARParameter app = null, bool isNotify = true, bool IsEdit = false, Session session = null);
        //VoucherHeader SaveCREntry(CRParameter crParameter = null, bool isNotify = true, bool IsEdit = false, Session session = null);
        VoucherHeader SaveCREntry3(CRParameter crParameter = null, bool isNotify = true, bool IsEdit = false, Session session = null);
        //void LoadRef();
        //void SaveARNonTradeEntry(ARParameter ar = null);
        //void RestoreLayout(XtraForm frm);
        //void RestoreLayout(string frmName, bool IsRestoreFromCommon = false);
        //void RestoreDefaultLayout(string frmName);
        //void SaveLayout(string frmName);
        //void SaveLayout(XtraForm frm, bool IsSaveToCommon = false);
        //void setCustomerId(int customerId);
        //void ClearEntries();
        //void LoadEntries(AccountsReceivableTrade arTrade);
        //void EnableEditing(bool IsEdit = false);
        //void EnableAmountEditing(bool IsEdit = false);
        //void ModifyARTradeEntry(ARParameter ar = null, bool isNotify = true);
        //void SetDefaultNameClass(string classname);
        //void LoadCostCenter();
    }
}
