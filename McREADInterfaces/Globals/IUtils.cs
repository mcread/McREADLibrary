using System;
using System.Data;
using DevExpress.Utils.Drawing;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Xpo.Metadata;
using DevExpress.XtraReports.UI;
using Enterprise.Types.GeneratedTypes.XPO;
using Enterprise.Types.Generated.XPO.Database;
using Enterprise.Types.Generated.XPO.Coop;
using System.Drawing;
using DevExpress.Data;
using DevExpress.Drawing;
using DevExpress.Utils;
using DevExpress.Utils.About;
using DevExpress.Utils.Design;
using DevExpress.Utils.Serializing;
using DevExpress.Utils.Serializing.Helpers;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;
using DevExpress.XtraPrinting.Native;
using DevExpress.XtraReports.Design;
using DevExpress.XtraReports.Native;
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.UserDesigner;


namespace McREAD.Interfaces.Globals
{
    public interface IUtils
    {
         AccountsPayableConfig SetupAPConfig(ChartOfAccount debitAccount, bool IsTrade, Session session = null);
         AccountsReceivableConfig SetupARConfig(ChartOfAccount creditAccount, bool IsTrade, Session session = null);
         void SendReport<TXtraReport>(TXtraReport rpt, DocumentInfoView DocLog, string contactName, Branch sourceBranch);
         void SendReport<TXtraReport>(TXtraReport rpt, string DocLog, string contactName, Branch sourceBranch);
    }
}
