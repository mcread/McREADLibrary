using DevExpress.Data.Filtering;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class PurchaseRequest : IEntityReadOnly
    {
        public PurchaseRequest Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as PurchaseRequest;
        }

     public static PurchaseRequest GetByPurchaseRequestId(Int32 id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(PurchaseRequest), id) as PurchaseRequest;
        }

        public static PurchaseRequest GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection PurchaseRequestList = new XPCollection(session, typeof(PurchaseRequest), CriteriaOperator.Parse(criteria));
            if (PurchaseRequestList.Count > 0)
                return PurchaseRequestList[0] as PurchaseRequest;
            else
                return null;
        }

        public byte Approve(Personnel approvingPersonnel, DateTime approvalDate, bool IsDoNotChangeTransactionDate = false, DocumentType docType = null)
        {
            int actionTakenId = Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
            if (docType == null)
            {
                var docLog = DocumentLog.GetByDocumentId(this.DocumentId);
                docType = DocumentType.GetByDocCode(docLog.DocCode);

            }

            DocumentLog doc = DocumentLog.GetByDocumentId(this.DocumentId);

            var docTakenLog = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsNotActionTakenYet(approvingPersonnel.PersonnelId, this.DocumentId, actionTakenId, session: this.Session);

            if (docTakenLog==null)
            {
                if (docType.NumberOfApprovingPersonnel == 1 || docType.NumberOfApprovingPersonnel == 0)
                {
                   // this.IsApproved = true;
                    // this.IsHold = false;
                   // this.ApprovedBy = approvingPersonnel.PersonnelId;
                    this.DateOfApproval = approvalDate;
                    //Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(approvingPersonnel.PersonnelId, this.DocumentId, 100);
                }

                if (doc.DocNo.Substring(0, 2) == docType.DocCode)
                {
                    if (approvalDate < DateTime.Now.Date)
                    {
                        if (IsDoNotChangeTransactionDate)
                        { }
                        else
                            this.TransactionDate = approvalDate;
                        this.DateOfApproval = approvalDate;
                    }
                    else
                    {
                        this.DateOfApproval = approvalDate;
                        if (approvalDate > DateTime.Now.Date)
                            if (IsDoNotChangeTransactionDate)
                            { }
                            else
                                this.TransactionDate = DateTime.Now;
                        else
                        {
                            if (IsDoNotChangeTransactionDate)
                            { }
                            else
                                this.TransactionDate = this.DateOfApproval;
                        }
                    }
                }

                Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(approvingPersonnel.PersonnelId, this.DocumentId, actionTakenId, approvalDate);
                //this.NumberOfApprovingPersonnel = Convert.ToInt16(docType.NumberOfApprovingPersonnel);
                // var PRStatus = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsActionTaken(this.DocumentId, actionTakenId, docType.NumberOfApprovingPersonnel);
               
                this.PRStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);

                this.Save();
                this.Reload();

            }
            else
                MessageBox.Show($"You have already approved this document on {docTakenLog.DateOfAction.ToShortDateString()}", "Approve Document", MessageBoxButtons.OK, MessageBoxIcon.Information);


            return PRStatus;
        }



    }
}
