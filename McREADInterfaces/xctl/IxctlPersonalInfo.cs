using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlPersonalInfo
    {
        void RestoreLayout();
        void SetPersonnel();
        void SavePersonnelInfo(Session session = null);
        void SaveLayout();
        void Display(ref McREAD.Types.GeneratedTypes.XPO.Customer customer);
        void DisplayPersonnel(int personnelId, Session session = null);
        void SavePersonnelInfo(int PersonnelId, Session session = null);
    }
}
