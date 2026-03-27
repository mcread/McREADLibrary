using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class PackageType
    {
        public PackageType Load(string id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as PackageType;
        }

        public PackageType GetByUnitOfMeasure(string UoM)
        {
            string criteria = "UnitOfMeasure='" + UoM.ToString() + "'";
            SortingCollection sortCollection = new SortingCollection();
            ICollection packtype;
            PackageType item = null;
            sortCollection.Add(new SortProperty(" StockPackageType", SortingDirection.Ascending));


            packtype = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);
            if (packtype.Count == 1)
                foreach (PackageType pack in packtype)
                {
                    item = pack;
                }
            return item;
        }

        public static PackageType AddIfNotExist(string PackageType)
        {
            PackageType uom = new PackageType();
            XPCollection PackageTypes = new XPCollection(uom.Session, typeof(PackageType), CriteriaOperator.Parse(" StockPackageType='" + PackageType + "'"));
            uom = null;
            if (PackageTypes.Count == 0)
            {
                PackageType unitType = new PackageType();
                unitType.StockPackageType = PackageType;
                unitType.Save();
              
                return unitType;

            }
            else
            {
                foreach (PackageType st in PackageTypes)
                {
                    return st;
                }

            }
            return null;
        }



    }
}
