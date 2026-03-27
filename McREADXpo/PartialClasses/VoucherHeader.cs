using DevExpress.Data.Filtering ;
using DevExpress.Xpo ;
using Enterprise.Types.Generated.XPO.Database;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using System.Xml.Serialization;


namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class VoucherHeader: IEntityReadOnly
    {
        // Fields...
        private bool _IsMarked;
        private int? _CancelledBy;
        private DateTime _DateCancelled;
        private int? _PaidBy;
        private DateTime _DateOfPayment;
        private bool _IsPaid;
        private bool _IsHold;
        private DateTime _DateOfDisapproval;
        private int? _DisApprovedBy;
        private int? _ApprovedBy;
        private int? _ApprovedBy2;
        private DateTime _DateOfApproval;
        private bool _IsApproved;


        public bool IsMarked
        {
            get
            {
                return _IsMarked;
            }
            set
            {
                SetPropertyValue("IsMarked", ref _IsMarked, value);
            }
        }

        public bool IsHold
        {
            get
            {
                return _IsHold;
            }
            set
            {
                SetPropertyValue("IsHold", ref _IsHold, value);
            }
        }

        public int? ApprovedBy
        {
            get
            {
                return _ApprovedBy;
            }
            set
            {
                SetPropertyValue("ApprovedBy", ref _ApprovedBy, value);
            }
        }
        public int? ApprovedBy2
        {
            get
            {
                return _ApprovedBy2;
            }
            set
            {
                SetPropertyValue("ApprovedBy", ref _ApprovedBy2, value);
            }
        }
        public DateTime DateOfApproval
        {
            get
            {
                return _DateOfApproval;
            }
            set
            {
                SetPropertyValue("DateOfApproval", ref _DateOfApproval, value);
            }
        }
        public bool IsApproved
        {
            get
            {
                return _IsApproved;
            }
            set
            {
                SetPropertyValue("IsApproved", ref _IsApproved, value);
            }
        }


        public DateTime DateOfDisapproval
        {
            get
            {
                return _DateOfDisapproval;
            }
            set
            {
                SetPropertyValue("DateOfDisapproval", ref _DateOfDisapproval, value);
            }
        }

        public int? DisApprovedBy
        {
            get
            {
                return _DisApprovedBy;
            }
            set
            {
                SetPropertyValue("DisApprovedBy", ref _DisApprovedBy, value);
            }
        }

        public VoucherHeader Load(Int32 VoucherHeaderId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, VoucherHeaderId) as VoucherHeader;

        }

        public static VoucherHeader GetByVoucherId(Int32 VoucherHeaderId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(VoucherHeader), VoucherHeaderId) as VoucherHeader;

        }

        //public static VoucherHeader GetByVoucherId(Int32 VoucherHeaderId, Session session = null)
        //{
        //    if (session == null)
        //         { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
        //    return session.GetObjectByKey(typeof(VoucherHeader), VoucherHeaderId) as VoucherHeader;

        //}
        public int? PaidBy
        {
            get
            {
                return _PaidBy;
            }
            set
            {
                SetPropertyValue("PaidBy", ref _PaidBy, value);
            }
        }

        public DateTime DateOfPayment
        {
            get
            {
                return _DateOfPayment;
            }
            set
            {
                SetPropertyValue("DateOfPayment", ref _DateOfPayment, value);
            }
        }
        public bool IsPaid
        {
            get
            {
                return _IsPaid;
            }
            set
            {
                SetPropertyValue("IsPaid", ref _IsPaid, value);
            }
        }

        public DateTime DateCancelled
        {
            get
            {
                return _DateCancelled;
            }
            set
            {
                SetPropertyValue("DateCancelled", ref _DateCancelled, value);
            }
        }

        public int? CancelledBy
        {
            get
            {
                return _CancelledBy;
            }
            set
            {
                SetPropertyValue("CancelledBy", ref _CancelledBy, value);
            }
        }

        public bool CancelEntry(Personnel loggedPersonnel)
        {
            if (!this.IsCancelled)
            {
                this.IsCancelled = true;
                this.DateCancelled = DateTime.Now;
                this.CancelledBy = Convert.ToInt32(loggedPersonnel.PersonnelId);
                this.IsApproved = false;
                this.DisApprovedBy = Convert.ToInt32(loggedPersonnel.PersonnelId);
                this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Cancelled);

                this.Save();
                this.Reload();

                Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(loggedPersonnel.PersonnelId, this.DocumentId, Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Cancelled), DateTime.Now);

                return true;

                //this.NumberOfApprovingPersonnel = Convert.ToInt16(docType.NumberOfApprovingPersonnel);
                //this.IsApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsActionTaken(this.DocumentId, actionTakenId, docType.NumberOfApprovingPersonnel);



            }
            return false;

        }
        public bool Approve(Personnel approvingPersonnel, DateTime approvalDate, bool IsDoNotChangeTransactionDate = false, DocumentType docType = null)
        {
            int actionTakenId = Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
             int cancelTakenId = Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Cancelled);
             int heldTakenId = Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Held);
        
            if (docType == null)
            {
                var docLog = DocumentLog.GetByDocumentId(this.DocumentId);
                docType = DocumentType.GetByDocCode(docLog.DocCode);

            }

            var docTakenLog = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsNotActionTakenYet(approvingPersonnel.PersonnelId, this.DocumentId, actionTakenId, session: this.Session);
            
            bool IsApprovedByThisPersonnel = docTakenLog == null ? true : false;
            bool IsCancelledAlready = DocumentActionLog.IsActionTaken(this.DocumentId,cancelTakenId);
            bool IsHeldAlready = DocumentActionLog.IsActionTaken(this.DocumentId,heldTakenId);
    
            if (IsApprovedByThisPersonnel || IsHeldAlready)           
            {
                if (docType.NumberOfApprovingPersonnel == 1 || docType.NumberOfApprovingPersonnel == 0)
                {
                    this.IsApproved = true;
                    this.IsHold = false;
                    this.ApprovedBy = approvingPersonnel.PersonnelId;
                    this.DateOfApproval = approvalDate;
                    //Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(approvingPersonnel.PersonnelId, this.DocumentId, 100);
                }
                else
                {
                    if (this.ApprovedBy == null)
                        this.ApprovedBy = approvingPersonnel.PersonnelId;
                    else
                    {
                        this.ApprovedBy2 = approvingPersonnel.PersonnelId;
                    }
                    if (this.ApprovedBy != null && this.ApprovedBy2 != null)
                    {
                        this.IsApproved = true;
                        this.IsHold = false;
                        this.DateOfApproval = approvalDate;
                    }
                }
                if (this.VoucherNumber.Substring(0, 2) ==  docType.DocCode)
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
                this.NumberOfApprovingPersonnel = Convert.ToInt16(docType.NumberOfApprovingPersonnel);
                this.IsApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsActionTaken(this.DocumentId, actionTakenId, docType.NumberOfApprovingPersonnel);
                if (this.IsApproved)
                    this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);

                this.Save();
                this.Reload();

            }
            else
                MessageBox.Show($"You have already approved this document on {docTakenLog.DateOfAction.ToShortTimeString()}", "Approve Document", MessageBoxButtons.OK, MessageBoxIcon.Information);


            return this.IsApproved;
        }

        public bool MarkChecked(Personnel checkIngPersonnel, DateTime checkedDate, bool IsDoNotChangeTransactionDate = false, DocumentType docType = null)
        {
            int actionTakenId = Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Checked);
            if (docType == null)
            {
                var docLog = DocumentLog.GetByDocumentId(this.DocumentId);
                docType = DocumentType.GetByDocCode(docLog.DocCode);
            }

            // Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(checkIngPersonnel.PersonnelId, this.DocumentId, Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Cancelled), DateTime.Now);
            var docTakenLog = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsNotActionTakenYet(checkIngPersonnel.PersonnelId, this.DocumentId, actionTakenId, session: this.Session);
            if (docTakenLog==null)
            {
                this.IsChecked = true;
                this.IsHold = false;
                //this.ChecCheckedBy = checkIngPersonnel.PersonnelId;
                //this.DateOfApproval = checkedDate;
                //Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(approvingPersonnel.PersonnelId, this.DocumentId, 100);

                Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(checkIngPersonnel.PersonnelId, this.DocumentId, actionTakenId, checkedDate);
                this.NumberOfApprovingPersonnel = Convert.ToInt16(docType.NumberOfApprovingPersonnel);
                this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Checked);

                // this.IsApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsActionTaken(this.DocumentId, actionTakenId, docType.NumberOfApprovingPersonnel);
                this.Save();
                this.Reload();
            }
            else
                MessageBox.Show($"You have already Checked this document on {docTakenLog.DateOfAction.ToShortDateString()}", "Approve Document", MessageBoxButtons.OK, MessageBoxIcon.Information);





            return this.IsChecked;
        }
      public bool MarkValidated(Personnel validatingPersonnel, DateTime? validationDate = null, bool IsDoNotChangeTransactionDate = false, DocumentType docType = null)
        {
            if (validationDate == null)
                validationDate = DateTime.Now;

            int actionTakenId = Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Validated);
            if (docType == null)
            {
                var docLog = DocumentLog.GetByDocumentId(this.DocumentId);
                docType = DocumentType.GetByDocCode(docLog.DocCode);
            }

            // Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(checkIngPersonnel.PersonnelId, this.DocumentId, Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Cancelled), DateTime.Now);
            var docTakenLog = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsNotActionTakenYet(validatingPersonnel.PersonnelId, this.DocumentId, actionTakenId, session: this.Session);
            if (docTakenLog == null)
            {
                this.IsValidated = true;
                this.IsHold = false;
                //this.ChecCheckedBy = checkIngPersonnel.PersonnelId;
                //this.DateOfApproval = checkedDate;
                //Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(approvingPersonnel.PersonnelId, this.DocumentId, 100);

                Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(validatingPersonnel.PersonnelId, this.DocumentId, actionTakenId, (DateTime) validationDate);
                this.NumberOfApprovingPersonnel = Convert.ToInt16(docType.NumberOfApprovingPersonnel);
                this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Validated);

                // this.IsApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsActionTaken(this.DocumentId, actionTakenId, docType.NumberOfApprovingPersonnel);
                this.Save();
                this.Reload();
            }
            else
                MessageBox.Show($"You have already Validated this document on {docTakenLog.DateOfAction.ToShortTimeString()}", "Validate Document", MessageBoxButtons.OK, MessageBoxIcon.Information);



            return this.IsValidated;
        }

        public void AssignToBranch(Branch targetbranch, int personnelId, Branch hostBranch, string targetDocNo, DocumentLog docLog, string MACAddress)
        {
           // var docLog = DocumentLog.GetByDocumentId(this.DocumentId, this.Session);
            var transLog = new TransactionLog(this.Session);

            var trLogId = transLog.GetTransactionLogId(Convert.ToInt32(personnelId), DateTime.Now,"Assign  " + Convert.ToString(docLog.DocNo) + "From HostBranch:"+hostBranch.BranchCode+ "(" + docLog.BranchDocNo+  ") To " + targetbranch.BranchCode +" ("+ targetDocNo+")", "Change Host Branch", hostBranch: hostBranch, documentId:docLog.DocumentId, MACAddress:MACAddress);

            docLog.HostBranchId = targetbranch.BranchId;
           // docLog.BranchId = targetbranch.BranchId;
            docLog.BranchDocNo = targetDocNo;
            docLog.Save();
            docLog.Reload();

            this.TransactionId = trLogId;
            this.HostBranchId = targetbranch.BranchId;
            this.Save();
            this.Reload();

            return;
        }


        public void AssignToDocumentType(DocumentType targetDocType, int personnelId, Branch hostBranch, string targetDocNo, DocumentLog docLog, string MACAddress)
        {
           // var docLog = DocumentLog.GetByDocumentId(this.DocumentId, this.Session);
            var transLog = new TransactionLog(this.Session);
          //  this.StockAdjustment.DocumentId = this.Document.GetNextDocNo(this.DocumentCode, Globals.LoggedPersonnel, this.TransactionDate, Globals.DefaultBranch.BranchId, session);

            var trLogId = transLog.GetTransactionLogId(Convert.ToInt32(personnelId), DateTime.Now,"Assign  " + Convert.ToString(docLog.DocNo) + "From "+docLog.DocCode + "(" + docLog.BranchDocNo+  ") To "+ targetDocType.DocCode + " ("+ targetDocNo+")", "Change DocumentType", hostBranch: hostBranch, MACAddress:MACAddress, documentId:docLog.DocumentId);

            //docLog.HostBranchId = targetbranch.BranchId;
            docLog.BranchDocNo = targetDocNo;
            docLog.DocCode = targetDocType.DocCode;
            docLog.Save();
            docLog.Reload();

            this.TransactionId = trLogId;
           // this.HostBranchId = targetbranch.BranchId;
            this.Save();
            this.Reload();

            return;
        }

      public void UpdateStatus(Enterprise.Types.Enum.DocumentStatusActionTaken actionTakenId)
        {           
            this.StatusId = Convert.ToByte(actionTakenId);
            this.Save();
            this.Reload();

        }

        public void ToggleMark()
        {
            this.IsMarked = !(this.IsMarked);
            this.Save();
            this.Reload();


        }

        public void MarkPaid(Personnel disbusrsingPersonnel)
        {
           // this.IsApproved = true;
           // this.IsHold = false;
            this.IsPaid = true;
           // this.IsValidated = true;
            this.PaidBy = disbusrsingPersonnel.PersonnelId;
            Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(disbusrsingPersonnel.PersonnelId, this.DocumentId, Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Released), DateTime.Now);

            // this.DateOfPayment = DateTime.Now;
            // this.TransactionDate = DateTime.Now.Date;
            this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Paid);

            this.Save();
            this.Reload();

        }

        public void MarkHeld(Personnel approvingPersonnel)
        {
            this.IsApproved = false;
            this.IsHold = true;
            this.ApprovedBy = null;
            this.IsChecked = false;
            this.DateOfApproval = DateTime.MinValue;
            this.DisApprovedBy = approvingPersonnel.PersonnelId;
            this.DateOfDisapproval = DateTime.Now;
            this.StatusId = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Held);
            this.Save();
            this.Reload();
            Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.LogDocumentAction(approvingPersonnel.PersonnelId, this.DocumentId, Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Held), DateOfDisapproval);
        }

        public  string DocNo
        {
            get { return DocumentInfoView.GetByDocumentId(this.DocumentId, this.Session).DocNo; }
        }

        public static VoucherHeader GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection VoucherHeaderList = new XPCollection(session, typeof(VoucherHeader), CriteriaOperator.Parse(criteria));
            if (VoucherHeaderList.Count > 0)
                return VoucherHeaderList[0] as VoucherHeader;
            else
                return null;
        }
     
        public static VoucherHeader GetByTransactionId(Int32 transactionId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            string criteria = "TransactionId=" + transactionId.ToString();
            XPCollection VoucherHeaderList = new XPCollection(session, typeof(VoucherHeader), CriteriaOperator.Parse(criteria));
            if (VoucherHeaderList.Count > 0)
                return VoucherHeaderList[0] as VoucherHeader;
            else
                return null;
        }

        public static XPCollection GetByCustomerId(Int32 customerId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            string criteria = "CustomerId=" + customerId.ToString();
            XPCollection VoucherHeaderList = new XPCollection(session, typeof(VoucherHeader), CriteriaOperator.Parse(criteria));
            if (VoucherHeaderList.Count > 0)
                return VoucherHeaderList;
            else
                return null;
        }

    }
}
