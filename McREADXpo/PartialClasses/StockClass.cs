using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using Enterprise.Types.GeneratedTypes.XPO ;
using DevExpress.Data.Filtering ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockClass
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(StockClass));
        }

        public StockClass Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockClass;
        }


        public  StockClass AddIfNotExist(string stockClassName,Session session=null )
        {
            if (session == null)
                session = new Session();
            StockClass stockClass = new StockClass(session);
            XPCollection stockClassNames = new XPCollection(stockClass.Session,typeof(StockClass),CriteriaOperator.Parse("ClassName='" + stockClassName + "'"));
            if (stockClassNames.Count  ==0)
            {
                stockClass.ClassName = stockClassName;
                stockClass.IsActive = true;
                stockClass.Save();
                return stockClass;

            }
            else
            {
                foreach (StockClass st in stockClassNames)
                {
                    return st;
                }

            }
            return null;
        }

        public void RemoveDuplicates(StockClass stockClass)
        {
           // StockClass stockClass = new StockClass();
            XPCollection stockClassNames = new XPCollection(stockClass.Session, typeof(StockClass), CriteriaOperator.Parse("ClassName='" + stockClass.ClassName + "' AND StockClassId<>" + stockClass.StockClassId.ToString() ));
            if (stockClassNames.Count == 0)
            {
                //stockClass.ClassName = stockClassName;
                //stockClass.Save();
                //return stockClass;
            }
            else
            {
                stockClassNames.DeleteObjectOnRemove = false;
                foreach (StockClass st in stockClassNames)
                {
                    st.IsActive = false;
                    st.Save();
                }
                stockClass.Session.PurgeDeletedObjects();
            }
            return;
        }


        // Fields...
        private bool _IsActive;

        public bool IsActive
        {
            get
            {
                return _IsActive;
            }
            set
            {
                SetPropertyValue("IsActive", ref _IsActive, value);
            }
        }

        public XPCollection GetByClassName(string strClassName)
        {
            // bool bolRetVal = false;
            // Brand brand = new Brand();
            XPCollection ClassNames = new XPCollection(this.Session, typeof(StockClass), CriteriaOperator.Parse("ClassName = '" + strClassName + "'"));
            //if (brandNames.Count > 0)
            //    bolRetVal = true;
            //brandNames = null;
            return ClassNames;
            //foreach (Brand brnd in brandNames)
            //    brand = brnd;
            //return brand;
        }

        public static StockClass GetByStockClassId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(StockClass), id) as StockClass;
        }

    }
}
