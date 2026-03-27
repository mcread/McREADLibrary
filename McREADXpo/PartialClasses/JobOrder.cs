using System;
using System.Collections;
using System.Linq;
using System.Text;
using  DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class JobOrder : IEntityReadOnly
    {
        public JobOrder Load(Int32 JobOrderId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, JobOrderId) as JobOrder;

        }

        public JobOrder GetByDocumentId(Int32 documentId)
        {
            ICollection JobOrders;
            JobOrder JobOrder = null;
            string criteria = "DocumentId=" + documentId.ToString();
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("JobOrderId", SortingDirection.Ascending));


            JobOrders = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);

            foreach (JobOrder header in JobOrders)
            {
                JobOrder = header;
            }
            return JobOrder;
        }


        public static JobOrder GetByJobOrderId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(JobOrder), id) as JobOrder;
        }


        public void CancelEntry()
        {
            this.IsCancelled = true;
            this.Save();
        }


        public JobOrder UpdateDeliveryDocumentIds(int? DeliveryDocumentId, bool isRemove = false)
        {
            if (DeliveryDocumentId != null)
            {
                if (this.DeliveryDocumentIds == null)
                    this.DeliveryDocumentIds = DeliveryDocumentId.ToString();
                else
                {
                    bool isDeliveryDocumentIdExists = false;
                    int[] nums = Array.ConvertAll(this.DeliveryDocumentIds.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == DeliveryDocumentId)
                        {
                            isDeliveryDocumentIdExists = true;
                            break;
                        }
                    }
                    if (!isDeliveryDocumentIdExists && !isRemove)
                        this.DeliveryDocumentIds += "," + DeliveryDocumentId;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, DeliveryDocumentId);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != DeliveryDocumentId).ToArray();

                        if (nums.Length > 0)
                            this.DeliveryDocumentIds = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            this.DeliveryDocumentIds = null;
                    }
                }
            }

            this.Save();
            this.Reload();
            return this;
        }




    }
}
