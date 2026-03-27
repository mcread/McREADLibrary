using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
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
