using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlFormulationHeader
    {
        void LoadWarehouse();
        Formulation SaveFormulationHeader(string action, Session session);
        void RestoreLayout(string rootLayoutControlName, bool IsRestoreFromCommon = false);
        void SaveLayout(string rootLayoutControlName, bool IsSaveToCommon = false);
        void LoadRef();
    }
}
