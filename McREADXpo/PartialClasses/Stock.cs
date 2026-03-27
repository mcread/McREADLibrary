using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{

    public partial class Stock
    {

        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(Stock));
        }


        public Stock Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as Stock;
        }


        public static Stock GetByStockId(int stockId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return (Stock)session.GetObjectByKey(typeof(Stock), stockId);

        }

        public static Stock GetByStockCode(string itemCode, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "StockCode='" + itemCode.ToString() + "'";
            Stock stock = null;
            MeasurementUnit uom = null;
            XPCollection stockList = new XPCollection(session, typeof(Stock), CriteriaOperator.Parse(criteria));
            if (stockList.Count > 0)
            {
                stock = stockList[0] as Stock;
                uom = MeasurementUnit.GetByUoM(stock.UnitOfMeasure, session);

                //if (stock.ParentStockCode != null)
                //    stock = Stock.GetByItemCode(stock.ParentStockCode);

                return stock;
            }
            else
                return null;
        }
 
        public static Stock GetByPartNumber(string partNumber, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            var criteria = new BinaryOperator("PartNumber", partNumber, BinaryOperatorType.Equal);
            Stock stock = null;
            MeasurementUnit uom = null;
            XPCollection stockList = new XPCollection(session, typeof(Stock), criteria);
            if (stockList.Count > 0)
            {
                return stockList[0] as Stock;
              //  uom = MeasurementUnit.GetByUoM(stock.UnitOfMeasure, session);

                //if (stock.ParentStockCode != null)
                //    stock = Stock.GetByItemCode(stock.ParentStockCode);

               // return stock;
            }
            else
                return null;
        }
 public static Stock GetByBarCode(string barCode, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "Barcode='" + barCode.ToString().Trim() + "'";
            Stock stock = null;
            MeasurementUnit uom = null;
            XPCollection stockList = new XPCollection(session, typeof(Stock), CriteriaOperator.Parse(criteria));
            if (stockList.Count > 0)
            {
                stock = stockList[0] as Stock;
                uom = MeasurementUnit.GetByUoM(stock.UnitOfMeasure, session);

                //if (stock.ParentStockCode != null)
                //    stock = Stock.GetByItemCode(stock.ParentStockCode);

                return stock;
            }
            else
                return null;
        }
        public static string GetUoM(int stockId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var stock = (Stock)session.GetObjectByKey(typeof(Stock), Convert.ToInt32(stockId));
            return stock.UnitOfMeasure.ToString();
        }
        public static ICollection GetByStockClassId(int stockClassId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            string criteria = "Select * from Stock where StockClassId=" + stockClassId.ToString();

            Stock invstock = new XPO.Stock();
            ICollection list = session.GetObjectsByKeyFromQuery(invstock.ClassInfo, true, criteria);

            return list;
        }

        public static XPCollection GetByStockCategoryId(int stockCategoryId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            string criteria = "StockCategoryId=" + stockCategoryId.ToString();

            return new XPCollection(session, typeof(Stock), CriteriaOperator.Parse(criteria));
        }


        public static XPCollection GetByAll(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            return new XPCollection(session, typeof(Stock));
        }

        public static bool HasDuplicate(string description, string uom, out int? stockId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            bool retval = false;
            Stock stock = null;
            stockId = null;
            description = description.Replace("'", " ");
            description = description.Replace('"',Convert.ToChar(" "));
            XPCollection stocks = new XPCollection(session, typeof(Stock), CriteriaOperator.Parse("Description='" + description + "' AND UnitOfMeasure='" + uom + "'"));
            if (stocks.Count > 0)
            {
                retval = true;
                stock = stocks[0] as Stock;
                stockId = stock.StockId;
                stock = null;
            }
            stocks = null;
            return retval;
        }


        public static bool HasDuplicate(string columnName, string value, string uom, out int? stockId, Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            bool retval = false;
            Stock stock = null;
            stockId = null;
            value = value.Replace("'", " ");
            value = value.Replace('"',Convert.ToChar(" "));
            XPCollection stocks = new XPCollection(session, typeof(Stock), CriteriaOperator.Parse(columnName + "='" + value + "' AND UnitOfMeasure='" + uom + "'"));
            if (stocks.Count > 0)
            {
                retval = true;
                stock = stocks[0] as Stock;
                stockId = stock.StockId;
                stock = null;
            }
            stocks = null;
            return retval;
        }


    }
}
