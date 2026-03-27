using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.Generated.XPO.Database
{

    public partial class BranchView
    {

        public static BranchView GetByBranchId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " BranchId=" + id.ToString();
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(BranchView), session);

            string strSQL = "SELECT " + strFields + " FROM BranchView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var branches = session.GetObjectsFromQuery<BranchView>(strSQL);

            BranchView branch = null;

            if (branches.Count == 1)
                foreach (BranchView branchView in branches)
                {
                    branch = branchView as BranchView;
                    break;
                }
            return branch;
        }


        public BranchView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
