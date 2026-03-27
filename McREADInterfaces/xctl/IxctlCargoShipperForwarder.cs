using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlCargoShipperForwarder
    {
        void LoadFreightData(int voucherHeaderId, StockReceipt stockReceipt);
        void SetShipper(int providerId, bool IsFromOutside = true);
        void LoadDocInfo(string docCode);
    }
}
