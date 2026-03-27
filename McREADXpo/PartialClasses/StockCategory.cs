using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using Enterprise.Types.GeneratedTypes.XPO ;
using DevExpress.Data.Filtering;
namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockCategory
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(StockCategory));
        }


         
        public StockCategory Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockCategory;
        }

        public StockCategory AddIfNotExist(string categoryName)
        {
            StockCategory category = new StockCategory();
            XPCollection categoryNames = new XPCollection(category.Session, typeof(StockCategory), CriteriaOperator.Parse(" CategoryName='" + categoryName.Trim() + "'"));
            if (categoryNames.Count == 0)
            {
                category.CategoryName = categoryName.Trim();
                category.IsActive = true;
                category.Save();
                return category;

            }
            else
            {
                foreach ( StockCategory st in categoryNames)
                {
                    return st;
                }

            }
            return null;
        }



        public XPCollection GetByCategoryName(string strCategory)
        {
            // bool bolRetVal = false;
            // Category Category = new Category();
            XPCollection CategoryNames = new XPCollection(this.Session, typeof(StockCategory), CriteriaOperator.Parse("CategoryName = '" + strCategory + "'"));
            //if (CategoryNames.Count > 0)
            //    bolRetVal = true;
            //CategoryNames = null;
            return CategoryNames;
            //foreach (Brand brnd in brandNames)
            //    brand = brnd;
            //return brand;
        }

    }
}
