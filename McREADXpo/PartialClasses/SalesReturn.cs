using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class SalesReturn : IEntityReadOnly
    {
        public SalesReturn Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as SalesReturn;
        }
        public static SalesReturn GetBySalesReturnId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(SalesReturn), id, true) as SalesReturn;
      }
        //public SalesReturn GetByDocumentId(Int32 documentId)
        //{
        //    ICollection stockReceipts;
        //    SalesReturn stockReceipt = null;
        //    string criteria = "DocumentId=" + documentId.ToString();
        //    SortingCollection sortCollection = new SortingCollection();

        //    sortCollection.Add(new SortProperty("SalesReturnId", SortingDirection.Ascending));


        //    stockReceipts = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);


        //    foreach (SalesReturn header in stockReceipts)
        //    {
        //        stockReceipt = header;
        //    }
        //    return stockReceipt;
        //}

        public static SalesReturn GetByDocumentId(Int32 documentId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "DocumentId=" + documentId.ToString();
            XPCollection SalesReturnList = new XPCollection(session, typeof(SalesReturn), CriteriaOperator.Parse(criteria));
            if (SalesReturnList.Count > 0)
                return SalesReturnList[0] as SalesReturn;
            else
                return null;
        }

        public bool CancelEntry(Personnel approvingPersonnel, string strReason)
        {
            if (!this.IsCancelled)
            {
                try
                {
                    this.Remarks = "*** CANCELLED: Reason:" + strReason + "..." + this.Remarks;
                    this.IsCancelled = true;
                    this.Status = Convert.ToByte(Enterprise.Types.Enum.DocumentStatusActionTaken.Cancelled);

                    this.Save();
                    this.Reload();

               
                    return true;
                }
                catch (Exception err)
                {
                    return true;
                }
            }
            return false;

        }




        public SalesReturn UpdateCM_VoucherIds(int? CM_VoucherId, bool isRemove = false)
        {
            if (CM_VoucherId != null)
            {
                if (this.CM_VoucherIds == null)
                    this.CM_VoucherIds = CM_VoucherId.ToString();
                else
                {
                    bool isAP_VoucherIdExists = false;
                    int[] nums = Array.ConvertAll(this.CM_VoucherIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == CM_VoucherId)
                        {
                            isAP_VoucherIdExists = true;
                            break;
                        }
                    }
                    if (!isAP_VoucherIdExists && !isRemove)
                        this.CM_VoucherIds += "," + CM_VoucherId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, CM_VoucherId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != AP_VoucherId).ToArray();

                        if (nums.Length > 0)
                            this.CM_VoucherIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.CM_VoucherIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }



    }
}
