using System;
using System.Data;
using DevExpress.Xpo;
using McREAD.Types.GeneratedTypes.XPO;
using McREAD.Types.Generated.XPO.Database;
using McREAD.Types.Generated.XPO.Coop;
using System.Drawing;

namespace McREAD.Interfaces
{
    public interface IxdlgLogin
    {
        void DoLogin(bool IsLogin = true, string userName = null,bool IsSystemLogin = false);
     //   void simpleButtonExit_Click(object sender, EventArgs e);
        void AssignUsername(string username);
        void AssignPassword(string password);
    //    void xdlgLogin_Load(object sender, EventArgs e);
        bool AuthenticateLogin();
    }
}
