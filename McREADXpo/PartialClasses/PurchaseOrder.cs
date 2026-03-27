using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;
using System.Windows.Forms;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class PurchaseOrder : IEntityReadOnly
    {

     
   public PurchaseOrder Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as PurchaseOrder;
        }

     public static PurchaseOrder GetByPurchaseOrderId(Int32 id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(PurchaseOrder), id, true) as PurchaseOrder;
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
        private DateTime _DateOfApproval;
        private bool _IsApproved;
        private int _ApprovedBy;

        public int ApprovedBy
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

        //public PurchaseOrder GetByDocumentId(Int32 documentId)
        //{
        //    ICollection purchaseOrders;
        //    PurchaseOrder purchaseOrder = null;
        //    string criteria = "DocumentId=" + documentId.ToString();
        //    SortingCollection sortCollection = new SortingCollection();

        //    sortCollection.Add(new SortProperty("PurchaseOrderId", SortingDirection.Ascending));


        //    purchaseOrders = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);


        //    foreach (PurchaseOrder header in purchaseOrders)
        //    {
        //        purchaseOrder = header;
        //    }
        //    return purchaseOrder;
        //}


        public static PurchaseOrder GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection PurchaseOrderList = new XPCollection(session, typeof(PurchaseOrder), CriteriaOperator.Parse(criteria));
            if (PurchaseOrderList.Count > 0)
                return PurchaseOrderList[0] as PurchaseOrder;
            else
                return null;
        }

        public static PurchaseOrder GetByPrepaymentCheckVoucherDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "CheckVoucherDocumentId=" + documentId.ToString();
            XPCollection PurchaseOrderList = new XPCollection(session, typeof(PurchaseOrder), CriteriaOperator.Parse(criteria));
            if (PurchaseOrderList.Count > 0)
                return PurchaseOrderList[0] as PurchaseOrder;
            else
                return null;
        }

        public static PurchaseOrder GetByPONo(string poNo, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocNo='" + poNo.ToString() +"'";
            XPCollection PurchaseOrderList = new XPCollection(session, typeof(DocumentLog), CriteriaOperator.Parse(criteria));
            if (PurchaseOrderList.Count > 0)
            {
               DocumentLog docLog = PurchaseOrderList[0] as DocumentLog;
                return PurchaseOrder.GetByDocumentId(docLog.DocumentId);
            }
            else
                return null;
        }
        public void Approve(Personnel approvingPersonnel)
        {
            this.IsApproved = true;
            this.ApprovedBy = approvingPersonnel.PersonnelId;
            this.DateOfApproval = DateTime.Now;
            //this.TransactionDate = DateTime.Now.Date;

            this.Save();
            this.Reload();
        }
       
        public bool Approve(Personnel approvingPersonnel, DateTime approvalDate, bool IsDoNotChangeTransactionDate = false, DocumentType docType = null)
        {
            int actionTakenId = Convert.ToInt32(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
            if (docType == null)
            {
                var docLog = DocumentLog.GetByDocumentId(this.DocumentId);
                docType = DocumentType.GetByDocCode(docLog.DocCode);

            }

            DocumentLog doc = DocumentLog.GetByDocumentId(this.DocumentId);
            var docTakenLog = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsNotActionTakenYet(approvingPersonnel.PersonnelId, this.DocumentId, actionTakenId, session: this.Session);
            if ( docTakenLog == null)
            {
                if (docType.NumberOfApprovingPersonnel == 1 || docType.NumberOfApprovingPersonnel == 0)
                {
                    this.IsApproved = true;
                   // this.IsHold = false;
                    this.ApprovedBy = approvingPersonnel.PersonnelId;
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

                int numberOfApprovers = docType.NumberOfApprovingPersonnel;
                int numberOfApproved = DocumentActionLog.CountNumberOfActionTakenByDocumentIdAndActionTaken((int)this.DocumentId, (byte)Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);

                this.IsApproved = Enterprise.Types.GeneratedTypes.XPO.DocumentActionLog.IsActionTaken(this.DocumentId, actionTakenId, docType.NumberOfApprovingPersonnel);
                
                if (!this.IsApproved)
                {
                    if (numberOfApproved < numberOfApprovers && numberOfApprovers > 0 && numberOfApproved > 0)
                        this.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.PartiallyApproved);

                }

                //if (numberOfApproved >= numberOfApprovers && numberOfApprovers > 0)
                //    this.IsApproved = true;
                //else
                //    this.IsApproved = false;


                //if (numberOfApproved + 1 >= numberOfApprovers)
                //    this.IsApproved = true;
                //else
                //    this.IsApproved = false;


                if (this.IsApproved)
                    this.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Approved);
                this.Save();
                this.Reload();

            }
            else
              MessageBox.Show($"You have already approved this document on {docTakenLog.DateOfAction.ToShortDateString()}", "Approve Document", MessageBoxButtons.OK, MessageBoxIcon.Information);

            return this.IsApproved;
        }


        public static bool HasItems(int purchaseOrderId)
        {

            object resultSet = 0;

            resultSet = new Session().ExecuteScalar(" SELECT COUNT(*) from PurchaseOrderDetailForStock where PurchaseOrderId=" + purchaseOrderId);
            if (Convert.ToInt32(resultSet) > 0)
                return true;



            return false;

        }

        public void UpdatePOStatus(Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string strSQL = " SELECT count(*) from PurchaseOrderDetailForStock where (Quantity - QuantityServed > 0  OR PackedQty - PackedQtyServed > 0) AND PurchaseOrderDetailForStock.PurchaseOrderId=" + this.PurchaseOrderId;
            string strSQLServed = " SELECT count(*) from PurchaseOrderDetailForStock where (Quantity = QuantityServed   OR PackedQty = PackedQtyServed ) AND PurchaseOrderDetailForStock.PurchaseOrderId=" + this.PurchaseOrderId;
            string strSQL2 = " SELECT count(*) from PurchaseOrderDetailForStock where ((QuantityServed > 0 AND QuantityServed < Quantity) OR (PackedQtyServed > 0 AND PackedQtyServed < PackedQty) )  AND PurchaseOrderDetailForStock.PurchaseOrderId=" + this.PurchaseOrderId;
            string strSQL3 = " SELECT count(*) from PurchaseOrderDetailForStock where PurchaseOrderDetailForStock.PurchaseOrderId=" + this.PurchaseOrderId;

            int count = Convert.ToInt32(session.ExecuteScalar(strSQL));
            int totalItemCountPartiallyServed = Convert.ToInt32(session.ExecuteScalar(strSQL2));
            int totalItemCount = Convert.ToInt32(session.ExecuteScalar(strSQL3));
            int totalItemServed = Convert.ToInt32(session.ExecuteScalar(strSQLServed));

            if (totalItemCount == totalItemServed)
                this.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
            else
            {
                if (totalItemCountPartiallyServed > 0|| ( totalItemServed > 0 && totalItemServed <  totalItemCount ))
                    this.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);
                else
                    this.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);
            }
            this.Save();
            this.Reload();
        }


        public void UpdatePOStatus(int PoId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }


            string strSQL = " SELECT count(*) from PurchaseOrderDetailForStock where (Quantity - QuantityServed > 0  OR PackedQty - PackedQtyServed > 0) AND PurchaseOrderDetailForStock.PurchaseOrderId=" + this.PurchaseOrderId;
            string strSQLServed = " SELECT count(*) from PurchaseOrderDetailForStock where (Quantity = QuantityServed   OR PackedQty = PackedQtyServed ) AND PurchaseOrderDetailForStock.PurchaseOrderId=" + this.PurchaseOrderId;
            string strSQL2 = " SELECT count(*) from PurchaseOrderDetailForStock where ((QuantityServed > 0 AND QuantityServed < Quantity) OR (PackedQtyServed > 0 AND PackedQtyServed < PackedQty) )  AND PurchaseOrderDetailForStock.PurchaseOrderId=" + this.PurchaseOrderId;
            string strSQL3 = " SELECT count(*) from PurchaseOrderDetailForStock where PurchaseOrderDetailForStock.PurchaseOrderId=" + this.PurchaseOrderId;

            int count = Convert.ToInt32(session.ExecuteScalar(strSQL));
            int totalItemCountPartiallyServed = Convert.ToInt32(session.ExecuteScalar(strSQL2));
            int totalItemCount = Convert.ToInt32(session.ExecuteScalar(strSQL3));
            int totalItemServed = Convert.ToInt32(session.ExecuteScalar(strSQLServed));

            if (totalItemCount == totalItemServed)
                this.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Served);
            else
            {
                if (totalItemCountPartiallyServed > 0 || totalItemServed < totalItemCount)
                    this.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Partial);
                else
                    this.POStatus = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Pending);
            }
            this.Save();
            this.Reload();
        }



        public PurchaseOrder UpdateCheckVoucherDocumentIds(int? checkVoucherDocumentId, bool isRemove = false)
        {
            if (checkVoucherDocumentId != null)
            {
                if (this.CheckVoucherDocumentIds == null)
                    this.CheckVoucherDocumentIds = checkVoucherDocumentId.ToString();
                else
                {
                    bool isCheckVoucherDocumentIdExists = false;
                    int[] nums = Array.ConvertAll(this.CheckVoucherDocumentIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == checkVoucherDocumentId)
                        {
                            isCheckVoucherDocumentIdExists = true;
                            break;
                        }
                    }
                    if (!isCheckVoucherDocumentIdExists && !isRemove)
                        this.CheckVoucherDocumentIds += "," + checkVoucherDocumentId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, checkVoucherDocumentId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != checkVoucherDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.CheckVoucherDocumentIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.CheckVoucherDocumentIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }



    }
}
