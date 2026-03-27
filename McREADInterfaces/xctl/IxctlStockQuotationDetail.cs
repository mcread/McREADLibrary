using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlStockQuotationDetail
    {
        void SaveToQuotation(Int32 priceQuotationID);
        void GetPRStockDetails(Int32 purchaseRequestId);
        void GetPQStockDetails(Int32 priceQuotationId);
        void RestoreLayout(string frmName);
        void SaveLayout(string name);
        void ImportCSV();
    }
}
