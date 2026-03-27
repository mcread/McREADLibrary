using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.Serialization;
namespace Enterprise.Types.Generated.XPO.Database
{
    [DataContract]
    public partial class VoucherHeaderView
    {


        public static VoucherHeaderView GetByDocumentId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " DocumentId=" + id.ToString();
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(VoucherHeaderView), session);

            string strSQL = "SELECT " + strFields + " FROM VoucherHeaderView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var docs = session.GetObjectsFromQuery<VoucherHeaderView>(strSQL);

            VoucherHeaderView doclog = null;

            if (docs.Count == 1)
                foreach (VoucherHeaderView doc in docs)
                {
                    doclog = doc as VoucherHeaderView;
                    break;
                }
            return doclog;
        }



        public static VoucherHeaderView GetByVoucherId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " VoucherId=" + id.ToString();
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(VoucherHeaderView), session);

            string strSQL = "SELECT " + strFields + " FROM VoucherHeaderView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var docs = session.GetObjectsFromQuery<VoucherHeaderView>(strSQL);

            VoucherHeaderView doclog = null;

            if (docs.Count == 1)
                foreach (VoucherHeaderView doc in docs)
                {
                    doclog = doc as VoucherHeaderView;
                    break;
                }
            return doclog;
        }


        public static ICollection<VoucherHeaderView> GetByDocCodeAndReferenceDoc(string docCode, string id, bool IsIncludeCancelled=false, Session session = null)
        {
            if (session == null)
            { 
                if (XpoDefault.Session == null) 
                    session = new Session();
                else
                    session = XpoDefault.Session; 
            }


            string WhereClause = " DocCode='"+ docCode+"' AND DocReference LIKE '%" + id.ToString() + "%'";
            if (IsIncludeCancelled)
                WhereClause += " AND IsCancelled=1";
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(VoucherHeaderView), session);

            string strSQL = "SELECT " + strFields + " FROM VoucherHeaderView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            return session.GetObjectsFromQuery<VoucherHeaderView>(strSQL);

         
        }




        public VoucherHeaderView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
