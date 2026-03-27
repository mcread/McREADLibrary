using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockDefinitionRequest
    {
        public StockDefinitionRequest Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockDefinitionRequest;
        }
   public static StockDefinitionRequest GetByStockGenericId(Int32 id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(StockDefinitionRequest), id, true) as StockDefinitionRequest;
        }
        public int AddNewStockDefinitionRequest(string stockDescription, string specs=null, int stockClassId=0, int stockCategoryId=0)
        {
            StockDefinitionRequest stock = new XPO.StockDefinitionRequest();

            if (stockClassId > 0)
            stock.StockClassId = stockClassId;

            if (stockCategoryId > 0)
                stock.StockCategoryId = Convert.ToInt32(stockCategoryId);
            if (specs != null)
                stock.Specs = specs.ToString();
           // stock.IsActive = true;
            stock.Save();
            return stock.StockDefinitionRequestId;
        }
        public XPCollection GetByCategoryId(Int32 categoryId)
        {

            XPCollection genCat = new XPCollection(new Session(), typeof(StockDefinitionRequest), CriteriaOperator.Parse("StockCategoryId=" + categoryId));
            return genCat;
        }

        public XPCollection GetByClassId(int classId)
        {
            XPCollection genClass = new XPCollection(new Session(), typeof(StockDefinitionRequest), CriteriaOperator.Parse("StockClassId=" + classId));
            return genClass;


        }

        public ICollection  GetByClassName(StockClass stockClass)
        {
            ICollection genClass = this.Session.GetObjectsFromQuery(this.ClassInfo, "Select StockDefinitionRequest.StockDefinitionRequestId,StockDefinitionRequest.StockClassId,StockDefinitionRequest.StockCategoryId,StockDefinitionRequest.Specs,StockDefinitionRequest.IsActive,StockDefinitionRequest.OptimisticLockField,StockDefinitionRequest.GCRecord from StockDefinitionRequest inner join StockClass on StockDefinitionRequest.StockClassId=StockClass.StockClassId where StockClass.ClassName='" + stockClass.ClassName + "' AND StockDefinitionRequest.StockClassId <> " + stockClass.StockClassId);
            return genClass;
        }
    }

}
