using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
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
