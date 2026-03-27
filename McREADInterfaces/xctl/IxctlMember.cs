using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxctlMember
    {
        ContactInfo SaveMemberContactInfo();
        Contact SaveContactPerson();
        Member SaveMember();
        void DisplayMember(Int32 memberId);
        void RestoreLayout(string name, bool IsRestoreFromCommon = false);
        void SaveLayout(string name);
        void LoadRef();
    }
}
