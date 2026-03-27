using System;
using System.Data;
using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlPersonalInfo
    {
        void RestoreLayout();
        void SetPersonnel();
        void SavePersonnelInfo(Session session = null);
        void SaveLayout();
        void Display(ref Enterprise.Types.GeneratedTypes.XPO.Customer customer);
        void DisplayPersonnel(int personnelId, Session session = null);
        void SavePersonnelInfo(int PersonnelId, Session session = null);
    }
}
