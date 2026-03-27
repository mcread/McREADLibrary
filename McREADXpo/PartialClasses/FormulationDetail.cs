using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class FormulationDetail
    {

        #region Methods
        public FormulationDetail Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as FormulationDetail;
        }

        public static FormulationDetail GetByFormulationDetailId(Int32 id, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            return session.GetObjectByKey(typeof(FormulationDetail), id) as FormulationDetail;
        }


        public static int GetRowCount(Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rows = session.ExecuteScalar("Select Count(*) From FormulationDetail");
            return Convert.ToInt32(rows);
        }

        public static FormulationDetail GetByFormulationIdAndStockId(int stockId, int formulationId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "StockId=" + stockId.ToString() + " AND FormulationId=" + formulationId.ToString();
            FormulationDetail formulationDetail = null;
            MeasurementUnit uom = null;
            XPCollection formulationDetailList = new XPCollection(session, typeof(FormulationDetail), CriteriaOperator.Parse(criteria));
            if (formulationDetailList.Count > 0)
            {
                formulationDetail = formulationDetailList[0] as FormulationDetail;

                return formulationDetail;
            }
            else
                return null;
        }

        public static XPCollection GetByFormulationId(int formulationId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "FormulationId=" + formulationId.ToString();
            //FormulationDetail formulationDetail = null;
            //MeasurementUnit uom = null;
            XPCollection formulationDetailList = new XPCollection(session, typeof(FormulationDetail), CriteriaOperator.Parse(criteria));
            return formulationDetailList;
            //if (formulationDetailList.Count > 0)
            //{
            //    formulationDetail = formulationDetailList[0] as FormulationDetail;

            //    return formulationDetail;
            //}
            //else
            //    return null;
        }
  public static int GetItemCountByFormulationId(int formulationId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}

            string criteria = "FormulationId=" + formulationId.ToString();
            //FormulationDetail formulationDetail = null;
            //MeasurementUnit uom = null;
            XPCollection formulationDetailList = new XPCollection(session, typeof(FormulationDetail), CriteriaOperator.Parse(criteria));
            return formulationDetailList.Count;
            //if (formulationDetailList.Count > 0)
            //{
            //    formulationDetail = formulationDetailList[0] as FormulationDetail;

            //    return formulationDetail;
            //}
            //else
            //    return null;
        }
        public static XPCollection GetInventoryIDsByFormulationIdAndWarehouseId(int formulationId, int warehouseId, Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            Package pack = new XPO.Package();
            XPCollection formulationDetails = FormulationDetail.GetByFormulationId(formulationId, session);

            foreach (FormulationDetail item in formulationDetails)
            {
                Stock stock = Stock.GetByStockId(item.StockId, session);
                pack = pack.GetByUnitOfMeasureAndContents(stock.UnitOfMeasure, 1, true);
                XPCollection stockInventoryList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId(item.StockId, warehouseId, pack.PackageId, session);
                StockInventory stockInventory = null;
                if (stockInventoryList.Count == 0)
                {
                    stockInventory = new StockInventory();
                    stockInventory = stockInventory.InitInventoryItem(stock, warehouseId, stockInventoryList);
                }
                else
                    stockInventory = stockInventoryList[0] as StockInventory;
                item.StockInventoryId = stockInventory.StockInventoryId;
              }

            return formulationDetails;
        }

     public static decimal GetUnitCostByFormulationIdAndWarehouseId(int formulationId, int warehouseId, Session session = null)
        {
            decimal unitCost = 0;

            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            Package pack = new XPO.Package();
            XPCollection formulationDetails = FormulationDetail.GetByFormulationId(formulationId, session);

            foreach (FormulationDetail item in formulationDetails)
            {
                Stock stock = Stock.GetByStockId(item.StockId, session);
                pack = pack.GetByUnitOfMeasureAndContents(stock.UnitOfMeasure, 1, true);
                XPCollection stockInventoryList = StockInventory.GetByStockIdAndWarehouseIdAndPackageId(item.StockId, warehouseId, pack.PackageId, session);
                StockInventory stockInventory = null;
                if (stockInventoryList.Count == 0)
                {
                    stockInventory = new StockInventory();
                    stockInventory = stockInventory.InitInventoryItem(stock, warehouseId, stockInventoryList);
                }
                else
                    stockInventory = stockInventoryList[0] as StockInventory;
                item.StockInventoryId = stockInventory.StockInventoryId;

                unitCost += (decimal)item.Composition * stockInventory.UnitCost; //get Total Cost for the set
            }

            return unitCost;
        }

        public static int GetRowCount(int FormulationId,Session session = null)
        {
            if (session == null)
                 { if (XpoDefault.Session == null) session = new Session(); else session=XpoDefault.Session;}
            var rows = session.ExecuteScalar("Select Count(*) from FormulationDetail where FormulationId="+FormulationId.ToString());
            return Convert.ToInt32(rows);
        }

        #endregion
    }
}
