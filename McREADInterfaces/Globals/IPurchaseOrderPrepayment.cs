using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces.Globals
{
    public interface IPurchaseOrderPrepayment
    {
        int BranchId { get; set; }
        int? CheckVoucherId { get; set; }
        int? ProviderId { get; set; }
        decimal PrepaymentAmount { get; set; }
    }
}
