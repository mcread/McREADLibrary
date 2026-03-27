using System;
using System.Data.SqlClient;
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
    public partial class DocumentInfoView
    {      
        public static XPDataView DocInfoView;
        public static void InitDocInfoView(SqlConnection SQLConn)
        {
            DocInfoView = new XPDataView();
            TypeHelper.PopulateProperties(DocInfoView, TypeHelper.GetViewSchema("DocumentInfoView", sqlConn: SQLConn));
        }

        public static void InitDocInfoView(Session session)
        {
            DocInfoView = new XPDataView();
            DocInfoView.PopulateProperties(session.GetClassInfo(typeof(DocumentInfoView)));
        }

        public static DataViewRecord GetDocumentInfoViewByDocumentId(XPDataView xpd, int documentId)
        {
            if (xpd != null)
            {
                string strSQL = "SELECT " + TypeHelper.GetFields(xpd) + " FROM DocumentInfoView ";

                strSQL += " WHERE DocumentId=" + documentId;

                xpd.LoadData(new Session().ExecuteQuery(strSQL));

                foreach (DataViewRecord rec in xpd)
                {
                    return rec;
                }

            }

            return null;
        }

        public static DataViewRecord GetDocumentInfoViewByDocumentId(XPDataView xpd, int documentId, Session session = null)
        {
            if (xpd != null)
            {
                string strSQL = string.Empty;

                foreach (DataViewProperty itm in DocInfoView.Properties)
                {
                    strSQL +=( strSQL != string.Empty ? ", " : string.Empty) + itm.Name;
                }

                strSQL = "SELECT " + strSQL + " FROM DocumentInfoView WHERE DocumentId=" + documentId;

                xpd.LoadData(new Session().ExecuteQuery(strSQL));

                foreach (DataViewRecord rec in xpd)
                {
                    return rec;
                }

            }

            return null;
        }
      
        
        public static DocumentInfoView GetByDocumentId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " DocumentId=" + id.ToString();
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(DocumentInfoView), session);

            string strSQL = "SELECT " + strFields + " FROM DocumentInfoView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var docs = session.GetObjectsFromQuery<DocumentInfoView>(strSQL);

            DocumentInfoView doclog = null;

            if (docs.Count == 1)
                foreach (DocumentInfoView doc in docs)
                {
                    doclog = doc as DocumentInfoView;
                    break;
                }
            return doclog;
        }
     
     
        public static DocumentInfoView GetByReferenceDoc(string id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " ReferenceDoc='" + id.ToString() + "'";
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(DocumentInfoView), session);

            string strSQL = "SELECT " + strFields + " FROM DocumentInfoView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var docs = session.GetObjectsFromQuery<DocumentInfoView>(strSQL);

            DocumentInfoView doclog = null;

            if (docs.Count == 1)
                foreach (DocumentInfoView doc in docs)
                {
                    doclog = doc as DocumentInfoView;
                    break;
                }
            return doclog;
        }
     
        
   
        public static DocumentInfoView GetByDocNo(string id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string WhereClause = " DocNo='" + id.ToString() + "'";
            string strFields = TypesHelper.GetObjectPropertiesAsStringList(typeof(DocumentInfoView), session);

            string strSQL = "SELECT " + strFields + " FROM DocumentInfoView ";

            if (WhereClause != null)
                strSQL += " WHERE " + WhereClause;

            var docs = session.GetObjectsFromQuery<DocumentInfoView>(strSQL);

            DocumentInfoView doclog = null;

            if (docs.Count == 1)
                foreach (DocumentInfoView doc in docs)
                {
                    doclog = doc as DocumentInfoView;
                    break;
                }
            return doclog;
        }


        public static string GetDocNo(int docId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var docInfo = DocumentInfoView.GetByDocumentId(docId, session);

            if (docInfo != null)
                return docInfo.DocNo;
            else
                return string.Empty;
        }

        public DocumentInfoView(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
