using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class Brand
    {

        public Brand Load(Int32 brandId)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, brandId) as Brand;
            ;
        }


        public XPCollection GetByBrandName(string strBrand)
        {
            // bool bolRetVal = false;
            // Brand brand = new Brand();
            XPCollection brandNames = new XPCollection(this.Session, typeof(Brand), CriteriaOperator.Parse("BrandName = '" + strBrand + "'"));
            //if (brandNames.Count > 0)
            //    bolRetVal = true;
            //brandNames = null;
            return brandNames;
            //foreach (Brand brnd in brandNames)
            //    brand = brnd;
            //return brand;
        }

        public static Brand AddIfNotExist(string brandName)
        {
            Brand brand = new Brand();
            XPCollection brandNames = new XPCollection(brand.Session, typeof(Brand), CriteriaOperator.Parse("BrandName='" + brandName.Trim() + "'"));
            if (brandNames.Count == 0)
            {
                brand.BrandName = brandName.Trim();
                brand.Save();
                brand.Reload();
                return brand;

            }
            else
            {
                foreach (Brand st in brandNames)
                {
                    return st;
                }

            }
            return null;
        }


    }
}
