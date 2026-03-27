using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockFamily
    {

        public XPCollection GetByFamilyName(string strFamilyName)
        {
            // bool bolRetVal = false;
            // Brand brand = new Brand();
            XPCollection FamilyNames = new XPCollection(this.Session, typeof(StockFamily), CriteriaOperator.Parse("FamilyName = '" + strFamilyName + "'"));
            return FamilyNames;
        }


        public static StockFamily AddIfNotExist(string stockFamilyName, Session session = null )
        {
            if (session == null)
                session = new Session();
            StockFamily stockFamily = new StockFamily(session);
            XPCollection stockFamilyNames = new XPCollection(stockFamily.Session, typeof(StockFamily), CriteriaOperator.Parse("FamilyName='" + stockFamilyName.Trim() + "'"));
            if (stockFamilyNames.Count == 0)
            {
                stockFamily.FamilyName = stockFamilyName.Trim();
                stockFamily.Save();
                return stockFamily;

            }
            else
            {
                foreach (StockFamily st in stockFamilyNames)
                {
                    return st;
                }

            }
            return null;
        }


    }
}
