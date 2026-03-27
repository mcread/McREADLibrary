using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering ;
using Enterprise.Types.Generated.XPO;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class MeasurementUnit
    {
        public MeasurementUnit  Load(string id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as MeasurementUnit;
        }

      public static MeasurementUnit  GetByUoM(string id, Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(MeasurementUnit), id, true) as MeasurementUnit;
        }

      public static bool IsWeightBased(string id, Session session = null)
      {
          if (session == null)
               { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
          var item = session.GetObjectByKey(typeof(MeasurementUnit), id, true) as MeasurementUnit;
          return item.IsUoMWeightBased;
      }

      public XPCollection GetUoMListByUoM(string strUoM, Session session = null)
      {
          if (session == null)
               { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
          XPCollection UoMList = new XPCollection(session, typeof(MeasurementUnit), CriteriaOperator.Parse("UnitOfMeasure = '" + strUoM + "'"));
          return UoMList;
      }


        public static MeasurementUnit AddIfNotExist(string MeasurementUnit, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

          MeasurementUnit uom   =  Enterprise.Types.GeneratedTypes.XPO.MeasurementUnit.GetByUoM(MeasurementUnit.Trim(), session);

           // XPCollection MeasurementUnits = new XPCollection(session, typeof(MeasurementUnit), CriteriaOperator.Parse(" UnitOfMeasure='" + MeasurementUnit + "'"));
           
            if (uom==null)
            {
                uom = new MeasurementUnit(session);

                int UoMLength = (int) TypeHelper.GetMaxColumnLength("MeasurementUnit", "UnitOfMeasure");

                if (UoMLength > 0)
                    uom.UnitOfMeasure = MeasurementUnit.Trim().Substring(0, Math.Min(UoMLength, MeasurementUnit.Trim().Length));
                else
                    uom.UnitOfMeasure = MeasurementUnit;

                uom.Save();

                PackageType unitType = PackageType.AddIfNotExist(MeasurementUnit.Trim());

                Package pack = new Package();
                pack.UnitOfMeasure = MeasurementUnit.Trim();
                pack.StockPackageType = unitType.StockPackageType;
                pack.NumberOfContents = 1;
                pack.Save();

                uom.PackageId = pack.PackageId;
                uom.Save();


                return uom;

            }
            else
            {

                return uom;

            }
         
        }


       // Fields...
        private int _PackageId;

        public int PackageId
        {
            get
            {
                return _PackageId;
            }
            set
            {
                SetPropertyValue("PackageId", ref _PackageId, value);
            }
        }

    }
}
