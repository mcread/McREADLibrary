using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlQuotationHeader
    {
        PriceQuotation SavePriceQuotation();
        void LoadRef();
        void RestoreLayout(string frmName);
        void SaveLayout(string name);
    }
}
