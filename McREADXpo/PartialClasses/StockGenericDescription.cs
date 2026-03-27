using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering ;
using DevExpress.Xpo.DB ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockGenericDescription
    {
        public StockGenericDescription Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockGenericDescription;
        }
   public static StockGenericDescription GetByStockGenericId(Int32 id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return session.GetObjectByKey(typeof(StockGenericDescription), id, true) as StockGenericDescription;
        }
        public int AddNewStockGenericDescription(string stockDescription, string specs=null, int stockClassId=0, int stockCategoryId=0)
        {
            StockGenericDescription stock = new XPO.StockGenericDescription();

            if (stockClassId > 0)
            stock.StockClassId = stockClassId;

            if (stockCategoryId > 0)
                stock.StockCategoryId = Convert.ToInt32(stockCategoryId);
            if (specs != null)
                stock.Specs = specs.ToString();
            stock.IsActive = true;
            stock.Save();
            return stock.StockGenericDescriptionId;
        }
        public XPCollection GetByCategoryId(Int32 categoryId)
        {

            XPCollection genCat = new XPCollection(new Session(), typeof(StockGenericDescription), CriteriaOperator.Parse("StockCategoryId=" + categoryId));
            return genCat;
        }

        public XPCollection GetByClassId(int classId)
        {
            XPCollection genClass = new XPCollection(new Session(), typeof(StockGenericDescription), CriteriaOperator.Parse("StockClassId=" + classId));
            return genClass;


        }

        public ICollection  GetByClassName(StockClass stockClass)
        {
            ICollection genClass = this.Session.GetObjectsFromQuery(this.ClassInfo, "Select StockGenericDescription.StockGenericDescriptionId,StockGenericDescription.StockClassId,StockGenericDescription.StockCategoryId,StockGenericDescription.Specs,StockGenericDescription.IsActive,StockGenericDescription.OptimisticLockField,StockGenericDescription.GCRecord from StockGenericDescription inner join StockClass on StockGenericDescription.StockClassId=StockClass.StockClassId where StockClass.ClassName='" + stockClass.ClassName + "' AND StockGenericDescription.StockClassId <> " + stockClass.StockClassId);
            return genClass;
        }
    }

}
