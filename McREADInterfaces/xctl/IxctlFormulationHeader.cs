using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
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
