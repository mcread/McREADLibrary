using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using DevExpress.Xpo.DB;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Package
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Package));
        }

        public Package Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as Package;
        }
        public static Package GetByPackageId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(Package), id, true) as Package;
        }
        public Package GetByPackageTypeAndContents(string packageType, decimal contents)
        {
            string criteria = "StockPackageType='" + packageType.ToString() + "' AND NumberOfContents=" + contents.ToString();
            SortingCollection sortCollection = new SortingCollection();
            ICollection packQty;
            Package item = null;
            sortCollection.Add(new SortProperty(" NumberOfContents", SortingDirection.Ascending));


            packQty = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);
            if (packQty.Count == 1)
                foreach (Package pack in packQty)
                {
                    item = pack;
                }
            return item;
        }



        public  Package GetByStockId(int stockId,Session session=null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            string criteria = "StockId=" + stockId.ToString();
            SortingCollection sortCollection = new SortingCollection();
            ICollection packQty;
            Package item = null;
            sortCollection.Add(new SortProperty("NumberOfContents", SortingDirection.Ascending));


            packQty = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);
            if (packQty.Count == 1)
                foreach (Package pack in packQty)
                {
                    item = pack;
                }
            return item;
        }


        public  Package GetByUnitOfMeasureAndContents(string UoM, decimal contents, bool AddIfNotFound = false, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "UnitOfMeasure='" + UoM.ToString() + "' AND NumberOfContents=" + contents.ToString();
            SortingCollection sortCollection = new SortingCollection();
            ICollection packQty;
            Package item = null;
            sortCollection.Add(new SortProperty(" NumberOfContents", SortingDirection.Ascending));


            packQty = this.Session.GetObjects(this.ClassInfo, CriteriaOperator.Parse(criteria), sortCollection, 1, false, true);
            if (packQty.Count == 1)
                foreach (Package pack in packQty)
                {
                    item = pack;
                }
            else if (packQty.Count == 0 && AddIfNotFound)
            {
                Package package = new Package();
                package.UnitOfMeasure = UoM;
                package.fNumberOfContents = contents;
                package.Save();
                return package;
            }
            return item;
        }
    }
}
