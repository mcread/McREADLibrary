using System;
using DevExpress.Xpo;
using DevExpress.Xpo.Metadata;
using DevExpress.Data.Filtering;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class DocumentActionLog
    {
        public static DocumentActionLog LogDocumentAction(int personnelId,int documentId, int actionTakenId, DateTime actionTakenDate, Session session=null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            var documentActionLog = new DocumentActionLog(session);

            documentActionLog.PersonnelId = personnelId;
            documentActionLog.DocumentId = documentId;
            documentActionLog.ActionTakenId = actionTakenId;
            documentActionLog.DateOfAction = actionTakenDate; 
            documentActionLog.Save();
            documentActionLog.Reload();

            return documentActionLog;

        }

        public static bool IsActionTaken(int documentId, int actionTakenId, int numOfApprovingOfficer = 0, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
        
            string criteria = "DocumentId='" + documentId.ToString() + "' AND ActionTakenId=" +actionTakenId.ToString();
            var criteria1 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
           // varcriteria2 = new BinaryOperator("PersonnelId", personnelId, BinaryOperatorType.Equal);
            var criteria3 = new BinaryOperator("ActionTakenId", actionTakenId, BinaryOperatorType.Equal);
            XPCollection actionList = new XPCollection(session, typeof(DocumentActionLog), GroupOperator.And(criteria1, criteria3));
           
            if (actionList.Count > 0 && actionList.Count >= numOfApprovingOfficer)
                return true;
            else
                return false;

        }
  public static XPCollection GetPersonnelByActionTakenId(int documentId, int actionTakenId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            
            string criteria = "DocumentId='" + documentId.ToString() + "' AND ActionTakenId=" +actionTakenId.ToString();
            XPCollection actionList = new XPCollection(session, typeof(DocumentActionLog), CriteriaOperator.Parse(criteria));
            if (actionList.Count == 0)
                return null;
            else
                return actionList;
        }
        public static DocumentActionLog IsNotActionTakenYet(int personnelId, int documentId, int actionTakenId, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            string criteria = "DocumentId='" + documentId.ToString() + "' AND PersonnelId=" + personnelId.ToString() + " AND ActionTakenId=" +actionTakenId.ToString();
            var criteria1 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            var criteria2 = new BinaryOperator("PersonnelId", personnelId, BinaryOperatorType.Equal);
            var criteria3 = new BinaryOperator("ActionTakenId", actionTakenId, BinaryOperatorType.Equal);

            XPCollection actionList = new XPCollection(session, typeof(DocumentActionLog), GroupOperator.And(criteria1, criteria2, criteria3)); 

            if (actionList.Count == 0)
                return null;
            else            
                return actionList[0] as DocumentActionLog;
            
        }

        public static int CountNumberOfActionTakenByDocumentIdAndActionTaken(int documentId, int actionTakenId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var criteria1 = new BinaryOperator("DocumentId", documentId, BinaryOperatorType.Equal);
            var criteria2 = new BinaryOperator("ActionTakenId", actionTakenId, BinaryOperatorType.Equal);

            XPCollection actionList = new XPCollection(session, typeof(DocumentActionLog), GroupOperator.And(criteria1, criteria2));

            return actionList.Count;

        }

        public DocumentActionLog() : base(new Session()) { }
        public DocumentActionLog(Session session) : base(session) { }
        public override void AfterConstruction() { base.AfterConstruction(); }
    }

}
