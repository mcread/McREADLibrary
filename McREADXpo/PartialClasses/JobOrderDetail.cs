using System;
using System.Collections;
using System.Linq;
using System.Text;
using  DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class JobOrderDetail
    {
        public JobOrderDetail Load(Int32 JobOrderDetailId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, JobOrderDetailId) as JobOrderDetail;

        }

        public static XPCollection GetByJobOrderId(Int32 jobOrderId)
        {
          
            string criteria = "JobOrderId=" + jobOrderId.ToString();
         

          return new XPCollection(new Session(), typeof(JobOrderDetail), CriteriaOperator.Parse(criteria)); ;

           
        }


        public static JobOrderDetail GetByJobOrderDetailId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return session.GetObjectByKey(typeof(JobOrderDetail), id) as JobOrderDetail;
        }


        public void CancelEntry()
        {
            this.ItemIsCancelled = true;
            this.Save();
            this.Reload();
        }



    }
}
