using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;
using Enterprise.Types.GeneratedTypes.XPO;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockClassBrand
    {

        public static XPCollection GetByStockClassIdAndBrandId(int stockClassId, int brandId)
        {
            XPCollection stockBrands = new XPCollection(new Session(), typeof(StockClassBrand), CriteriaOperator.Parse("StockClassId=" + stockClassId + " AND BrandId =" + brandId));

            return stockBrands;
        }

        public static StockClassBrand AddIfNotExist(int stockClassId, int brandId)
        {
            var session = new Session();
            StockClassBrand stockBrand = null;

            var op1 = new BinaryOperator("StockClassId", stockClassId, BinaryOperatorType.Equal);
            var op2 = new BinaryOperator("BrandId", brandId, BinaryOperatorType.Equal);
            XPCollection brandNames = new XPCollection(session, typeof(StockClassBrand), GroupOperator.Combine(GroupOperatorType.And, op1, op2));
            if (brandNames.Count == 0)
            {
                if (stockClassId > 0 && brandId > 0)
                {
                    stockBrand = new StockClassBrand();
                    stockBrand.StockClassId = stockClassId;
                    stockBrand.BrandId = brandId;
                    stockBrand.Save();
                    stockBrand.Reload();
                    return stockBrand;
                }
                else
                    return null;

            }
            else
            {
                return brandNames[0] as StockClassBrand;

            }

        }
    }
}

