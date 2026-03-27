using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Formulation
    {

        #region Methods
        public Formulation Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as Formulation;
        }

        public static Formulation GetByFormulationId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(Formulation), id) as Formulation;
        }


        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rows = session.ExecuteScalar("Select Count(*) From Formulation");
            return Convert.ToInt32(rows);
        }

        public static Formulation GetByStockId(int stockId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "StockId=" + stockId.ToString();
            Formulation formulation = null;
            MeasurementUnit uom = null;
            XPCollection formulationList = new XPCollection(session, typeof(Formulation), CriteriaOperator.Parse(criteria));
            if (formulationList.Count > 0)
            {
                formulation = formulationList[0] as Formulation;

                return formulation;
            }
            else
                return null;
        }
        #endregion
    }
}
