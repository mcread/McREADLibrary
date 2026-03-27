using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using Enterprise.Types.GeneratedTypes.XPO ;
using DevExpress.Data.Filtering ;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockGenericName
    {
        public StockGenericName Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockGenericName;
        }


        public StockGenericName AddIfNotExist(string stockGenericName)
        {
            StockGenericName StockGenericName = new StockGenericName();
            XPCollection StockGenericNameNames = new XPCollection(StockGenericName.Session,typeof(StockGenericName),CriteriaOperator.Parse("GenericName='" + stockGenericName + "'"));
            if (StockGenericNameNames.Count  ==0)
            {
                StockGenericName.GenericName = stockGenericName;
                StockGenericName.Save();
                return StockGenericName;

            }
            else
            {
                foreach (StockGenericName st in StockGenericNameNames)
                {
                    return st;
                }

            }
            return null;
        }

        public void RemoveDuplicates(StockGenericName StockGenericName)
        {
           // StockGenericName StockGenericName = new StockGenericName();
            XPCollection StockGenericNameNames = new XPCollection(StockGenericName.Session, typeof(StockGenericName), CriteriaOperator.Parse("GenericName='" + StockGenericName.GenericName  + "' AND StockGenericId<>" + StockGenericName.StockGenericId.ToString() ));
            //XPCollection StockGenericNameList = new XPCollection(StockGenericName.Session, typeof(StockGenericName), CriteriaOperator.Parse("GenericName='" + StockGenericName.GenericName + "' AND StockGenericId<>" + StockGenericName.StockGenericId.ToString() ));
            if (StockGenericNameNames.Count == 0)
            {
                //StockGenericName.ClassName = StockGenericNameName;
                //StockGenericName.Save();
                //return StockGenericName;
            }
            else
            {
                StockGenericNameNames.DeleteObjectOnRemove = false;
                foreach (StockGenericName st in StockGenericNameNames)
                {
                    st.IsActive = false;
                    st.Save();
                }
                StockGenericName.Session.PurgeDeletedObjects();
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



        public XPCollection GetByGenericName(string strGenericName)
        {
            // bool bolRetVal = false;
            // Brand brand = new Brand();
            XPCollection genericNames = new XPCollection(this.Session, typeof(StockGenericName), CriteriaOperator.Parse("GenericName = '" + strGenericName + "'"));
            //if (brandNames.Count > 0)
            //    bolRetVal = true;
            //brandNames = null;
            return genericNames;
            //foreach (Brand brnd in brandNames)
            //    brand = brnd;
            //return brand;
        }
    }
}
