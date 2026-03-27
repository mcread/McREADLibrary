using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo ;
using DevExpress.Data.Filtering;
using System.Runtime.InteropServices.WindowsRuntime;
using Enterprise.Types.Generated.XPO;

namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockInventory
    {
        public static XPCollection GetAll(Session session = null)
        {

            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            // string criteria = "VoucherId=" + VoucherId.ToString();

            return new XPCollection(session, typeof(StockInventory));
        }

        public StockInventory Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id) as StockInventory;
        }

        public static StockInventory GetByInventoryId(int id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            return (StockInventory)session.GetObjectByKey(typeof(StockInventory), id);

        }

        public static XPCollection GetByStockIdAndWarehouseIdAndPackageId(int id, int whseId, int packageId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            string criteria = "StockId=" + id.ToString() + " AND WarehouseId=" + whseId.ToString();
            if (Convert.ToInt32(packageId) > 0)
                criteria += " AND PackageId=" + packageId.ToString();

            return new XPCollection(session, typeof(StockInventory), CriteriaOperator.Parse(criteria));

            //if (stockList.Count > 0)
            //    return stockList[0] as StockInventory;
            //else return null;
        }

        public static StockInventory GetByBarcodeAndWarehouseId(string id, int whseId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            string criteria = "Barcode='" + id.ToString().Trim() + "' AND WarehouseId=" + whseId.ToString();

            //if (packageId != null)
            //    criteria += " AND PackageId=" + packageId.ToString();

            XPCollection stockList = new XPCollection(new Session(), typeof(StockInventory), CriteriaOperator.Parse(criteria));

            if (stockList.Count > 0)
                return stockList[0] as StockInventory;
            else
                return null;
        }


        public static StockInventory GetByBarCodeAndWarehouseId(string id, int whseId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            string criteria = "Barcode='" + id.ToString().Trim() + "' AND WarehouseId=" + whseId.ToString();

            //if (packageId != null)
            //    criteria += " AND PackageId=" + packageId.ToString();

            XPCollection stockList = new XPCollection(new Session(), typeof(StockInventory), CriteriaOperator.Parse(criteria));

            if (stockList.Count > 0)
                return stockList[0] as StockInventory;
            else
                return null;
        }

        public static ICollection GetByStockClassIdAndWarehouseId(int id, int whseId, int? packageId = null, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            string criteria = "Select * from StockInventory inner join Stock on Stock.StockId= StockInventory.StockId where Stock.StockClassId=" + id.ToString() + " AND StockInventory.WarehouseId=" + whseId.ToString();
            if (packageId != null)
                criteria += " AND PackageId=" + packageId.ToString();
            StockInventory invstock = new XPO.StockInventory();
            ICollection list = session.GetObjectsByKeyFromQuery(invstock.ClassInfo, true, criteria);
            // return new XPCollection(new Session(), typeof(StockInventory),, CriteriaOperator.Parse(criteria));
            return list;
            //if (stockList.Count > 0)
            //    return stockList[0] as StockInventory;
            //else return null;
        }
        public static ICollection GetByAllByWarehouseId(int whseId, int? packageId = null, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            string criteria = "Select * from StockInventory where  StockInventory.WarehouseId=" + whseId.ToString();
            if (packageId != null)
                criteria += " AND PackageId=" + packageId.ToString();
            StockInventory invstock = new XPO.StockInventory();
            ICollection list = session.GetObjectsByKeyFromQuery(invstock.ClassInfo, true, criteria);
            // return new XPCollection(new Session(), typeof(StockInventory),, CriteriaOperator.Parse(criteria));
            return list;
            //if (stockList.Count > 0)
            //    return stockList[0] as StockInventory;
            //else return null;
        }
        public static ICollection GetByStockClassIdAndWarehouseId(int[] stockClassIdList)
        {
            ICollection list = null;

            foreach (int id in stockClassIdList)
            {

            } //else return null;
            return list;
        }


        // Fields...
        #region "Update"


        public Int32 Update(StockReceiptDetail stockReceiptDetail, Stock stock, StockReceipt stockReceipt, Int32 transactionId, XPCollection stockInvList, Object retailPrice, Object wholesalePrice, Object packageId, Object tag, Int32 warehouseId, Boolean isGiveaway, Boolean storeAsPacked, int hostBranchId, bool MergeConsignmentsOfTheSameProvider = true, Session session = null, object expiryDate = null)
        {

            if (session == null)
                session = new Session();

            Decimal nAverageCost = 0;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(session);
            StockInventory stockInv = null;
            StockMovementLedger lastMovementLedger = null;
            StockMovementLedger associatedStockMovementLedger = null;

            if (stockReceiptDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId), session: session);
                stockInv = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
                if (associatedStockMovementLedger.LastStockMovementId != null || associatedStockMovementLedger.LastStockMovementId == 0)
                {
                    lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId), session: session);
                    if (lastMovementLedger == null)
                        lastMovementLedger = new StockMovementLedger(session);
                }
                else
                    lastMovementLedger = new StockMovementLedger(session);

            }
            //Test if already present in stock inventory
            if (stockInvList == null)
                stockInvList = new XPCollection(session, typeof(StockInventory), false);

            if (stockInvList.Count == 0 && this.StockInventoryId == 0)  //If not yet present
            {
                this.StockId = Convert.ToInt32(stockReceiptDetail.StockId);
                this.OnHand = Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                this.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);

                this.IsConsigned = stockReceipt.IsConsignment;

                if (Convert.ToBoolean(this.IsConsigned) && !MergeConsignmentsOfTheSameProvider)
                {
                    Provider provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(stockReceipt.ProviderId));
                    this.Tag = Convert.ToString(stockReceiptDetail.StockReceiptDetailId).Trim() + "-" + provider.ProviderName.PadRight(5);
                }

                decimal nAddedCost = 0;
                nAddedCost = stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge : 0;
                nAddedCost += stockReceiptDetail.FreightOutCharge > 0 ? stockReceiptDetail.FreightOutCharge : 0;

                if (stockReceiptDetail.QuantityIn > 0)
                {
                    this.AddedCost = nAddedCost / Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                    //nerageCost = (nValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockReceiptDetail.QuantityIn));
                    nAverageCost = Math.Round((Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost)) / Convert.ToDecimal(stockReceiptDetail.QuantityIn), 2);

                    // decimal addedUnitCost = stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / (decimal)stockReceiptDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;
                }
                if (wholesalePrice != null)
                {
                    this.WholesalePrice = Convert.ToDecimal(wholesalePrice);
                }
                if (retailPrice != null)
                {
                    this.RetailPrice = Convert.ToDecimal(retailPrice);
                }
                if (stockReceiptDetail.FreightCharge > 0)
                {

                }
                this.WarehouseId = warehouseId;
                if (storeAsPacked)
                {
                    if (packageId != null)
                        if (!Convert.IsDBNull(packageId))
                            if (Convert.ToInt32(packageId) > 0)
                            {
                                this.PackageId = Convert.ToInt32(packageId);
                            }
                }
                else
                {
                    if (packageId != null)
                        if (!Convert.IsDBNull(packageId))
                            if (Convert.ToInt32(packageId) > 0)
                            {
                                this.PackageId = Convert.ToInt32(packageId);
                            }
                }
                if (tag != null)
                {
                    //  if (!Convert.ToBoolean(this.IsConsigned))
                    //   {
                    this.Tag = tag as String;
                    //  }
                }

                if (expiryDate != null)
                    if (!Convert.IsDBNull(expiryDate))
                    {
                        DateTime expiry = Convert.ToDateTime(expiryDate);
                        if (expiry != DateTime.MinValue)
                        {
                            this.ExpiryDate = Convert.ToDateTime(expiry);

                            if (this.ExpiryDate.Day == DateTime.DaysInMonth(this.ExpiryDate.Year, this.ExpiryDate.Month))
                                this.Tag = "Expiry: " + this.ExpiryDate.DateAsMonthYearPart();
                            else
                                this.Tag = "Expiry: " + this.ExpiryDate.ToShortDateString();
                        }
                    }

                this.IsOnline = true;

                this.Save();
                this.Reload();
                stockInv = this;
            }

            else  //elseif already present in stock inventory
            {
                if (associatedStockMovementLedger != null)
                {
                    Decimal nValuation = 0;

                    if (lastMovementLedger.UnitCost == 0 && stockReceiptDetail.UnitCostTaxIncluded > 0)
                        nValuation = Convert.ToDecimal(lastMovementLedger.EndingBalance) * Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0);
                    else
                       if (lastMovementLedger.AverageCost > 0)
                        nValuation = Convert.ToDecimal(associatedStockMovementLedger.EndingBalance) * Convert.ToDecimal(lastMovementLedger.AverageCost);
                    else
                    {
                        nValuation = 0;
                        stockInv = new StockInventory(session);
                    }
                    if ((Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockReceiptDetail.QuantityIn) > 0))
                    {
                        decimal nAddedCost = 0;
                        nAddedCost = stockReceiptDetail.FreightCharge;
                        decimal nTotalValuation = nValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded) + nAddedCost;
                        decimal nTotalBalance = Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                        nAverageCost = Math.Round((nTotalValuation) / (nTotalBalance), 2);
                        if (stockReceiptDetail.QuantityIn > 0)
                        {
                            decimal addedUnitCost = stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge / (decimal)stockReceiptDetail.QuantityIn : 0;
                            addedUnitCost += stockReceiptDetail.FreightOutCharge > 0 ? stockReceiptDetail.FreightOutCharge / (decimal)stockReceiptDetail.QuantityIn : 0;
                            //nAverageCost = Math.Round((Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded) + Convert.ToDecimal(addedUnitCost)) / Convert.ToDecimal(stockReceiptDetail.QuantityIn), 2);
                            associatedStockMovementLedger.AddedUnitCost = addedUnitCost;
                            associatedStockMovementLedger.AddedCost = nAddedCost;
                        }
                    }
                    if (stock.CostingMethod != null)
                    {
                        if (stock.CostingMethod == "Average")
                        {
                            associatedStockMovementLedger.AverageCost = Convert.ToDecimal(nAverageCost);
                        }
                        else if (stock.CostingMethod == "FIFO")
                        {

                        }
                        else if (stock.CostingMethod == "LIFO")
                        {
                            associatedStockMovementLedger.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);
                        }
                        else //If individual discrete
                        {
                            associatedStockMovementLedger.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);
                        }

                    }
                    else //default to Average Costing if no costing method specified
                    {
                        associatedStockMovementLedger.UnitCost = Convert.ToDecimal(nAverageCost);
                    }
                }
                else
                {
                    if (stockInvList.Count > 0 && this.StockInventoryId == 0)
                    {
                        foreach (StockInventory stockInventory in stockInvList)
                        {
                            Decimal nValuation = 0;

                            if (stockInventory.UnitCost == 0 && stockReceiptDetail.UnitCostTaxIncluded > 0)
                                nValuation = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * (Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0)), 2);
                            else
                                nValuation = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * (Convert.ToDecimal(stockInventory.UnitCost + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0)), 2);
                            if ((Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(stockReceiptDetail.QuantityIn) > 0))
                            {
                                nAverageCost = (nValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded) + stockReceiptDetail.FreightCharge) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(stockReceiptDetail.QuantityIn));
                                nAverageCost = Math.Round(nAverageCost, 2);
                            }
                            if (stock.CostingMethod != null)
                            {
                                if (stock.CostingMethod == "Average")
                                {
                                    stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                                }
                                else if (stock.CostingMethod == "FIFO")
                                {

                                }
                                else if (stock.CostingMethod == "LIFO")
                                {
                                    stockInventory.UnitCost = stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn : 0;
                                }
                                else //If individual discrete
                                {
                                    stockInventory.UnitCost = stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn : 0;
                                }

                            }


                            else //default to Average Costing if no costing method specified
                            {
                                stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                            }
                            stockInventory.OnHand += Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                            stockInventory.IsOnline = true;
                            stockInventory.Save();
                            stockInventory.Reload();
                            stockInv = stockInventory;
                        }
                    }
                    else
                    {
                        Decimal nValuation = 0;

                        if (this.UnitCost == 0 && stockReceiptDetail.UnitCostTaxIncluded > 0)
                            nValuation = Convert.ToDecimal(this.OnHand) * (Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded) + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0);
                        else
                        {
                            decimal nAddedCost = 0;
                            nAddedCost = stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge : 0;
                            nAddedCost += stockReceiptDetail.FreightOutCharge > 0 ? stockReceiptDetail.FreightOutCharge : 0;
                            this.AddedCost = nAddedCost / Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                            decimal nCurrentValuation = Convert.ToDecimal(this.OnHand) * Convert.ToDecimal(this.UnitCost);
                            decimal nTotalValuation = nCurrentValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded) + nAddedCost;
                            decimal nTotalBalance = Convert.ToDecimal(this.OnHand) + Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                            if (nTotalBalance > 0)
                                this.AverageCost = Math.Round((nTotalValuation) / (nTotalBalance), 2);
                            else
                                this.AverageCost = 0;
                        }
                        if (stock.CostingMethod != null)
                        {
                            if (stock.CostingMethod == "Average")
                            {
                                this.UnitCost = Convert.ToDecimal(nAverageCost);
                            }
                            else if (stock.CostingMethod == "FIFO")
                            {

                            }
                            else if (stock.CostingMethod == "LIFO")
                            {
                                this.UnitCost = stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0;
                            }
                            else //If individual discrete
                            {
                                this.UnitCost = stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0;
                            }

                        }
                        else //default to Average Costing if no costing method specified
                        {
                            this.UnitCost = Convert.ToDecimal(nAverageCost);
                        }

                        this.OnHand += Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                        this.IsOnline = true;
                        this.Save();
                        this.Reload();
                        stockInv = this;
                    }
                }
            }
            if (stockReceiptDetail.StockMovementId != null)
            {
                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockReceiptDetail.StockMovementId));
                stockMovementLedger.Edit(stockReceiptDetail, stockInv, stockReceipt.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));
                stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);

            }
            else
            {
                stockInv.LastStockMovementId = stockMovementLedger.Append(stockReceiptDetail, stockInv, stockReceipt.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));

                if (!stockInv.IsActive)
                    stockInv.IsActive = true;
                stockInv.IsOnline = true;
                stockInv.Save();
                stockInv.Reload();
                stockReceiptDetail.StockMovementId = stockInv.LastStockMovementId;
                stockReceiptDetail.InventoryId = stockInv.StockInventoryId;
                stockReceiptDetail.Save();
                stockReceiptDetail.Reload();
            }
            stockMovementLedger = null;
            return stockInv.StockInventoryId;


        }


        public Int32 Update(SalesReturnDetail salesReturnDetail, Stock stock, SalesReturn salesReturn, Int32 transactionId, XPCollection stockInvList, Object retailPrice, Object wholesalePrice, Object packageId, Object tag, Int32 warehouseId, Boolean isGiveaway, Boolean storeAsPacked, int hostBranchId, bool MergeConsignmentsOfTheSameProvider = true, Session session = null, object expiryDate = null)
        {

            if (session == null)
                session = new Session();

            Decimal nAverageCost = 0;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(session);
            StockInventory stockInv = null;
            StockMovementLedger lastMovementLedger = null;
            StockMovementLedger associatedStockMovementLedger = null;

            if (salesReturnDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(salesReturnDetail.StockMovementId), session: session);
                stockInv = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
                if (associatedStockMovementLedger.LastStockMovementId != null || associatedStockMovementLedger.LastStockMovementId == 0)
                {
                    lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId), session: session);
                    if (lastMovementLedger == null)
                        lastMovementLedger = new StockMovementLedger(session);
                }
                else
                    lastMovementLedger = new StockMovementLedger(session);

            }
            //Test if already present in stock inventory
            if (stockInvList == null)
                stockInvList = new XPCollection(session, typeof(StockInventory), false);

            if (stockInvList.Count == 0 && this.StockInventoryId == 0)  //If not yet present
            {
                this.StockId = Convert.ToInt32(salesReturnDetail.StockId);
                this.OnHand = Convert.ToDecimal(salesReturnDetail.QuantityIn);
                this.UnitCost = Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded);

                this.IsConsigned = salesReturn.IsConsignment;

                if (Convert.ToBoolean(this.IsConsigned) && !MergeConsignmentsOfTheSameProvider)
                {
                    Provider provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(salesReturn.ProviderId));
                    this.Tag = Convert.ToString(salesReturnDetail.SalesReturnDetailId).Trim() + "-" + provider.ProviderName.PadRight(5);
                }

                decimal nAddedCost = 0;
                nAddedCost = salesReturnDetail.FreightCharge > 0 ? salesReturnDetail.FreightCharge : 0;
                nAddedCost += salesReturnDetail.FreightOutCharge > 0 ? salesReturnDetail.FreightOutCharge : 0;

                if (salesReturnDetail.QuantityIn > 0)
                {
                    this.AddedCost = nAddedCost / Convert.ToDecimal(salesReturnDetail.QuantityIn);
                    //nerageCost = (nValuation + Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(salesReturnDetail.QuantityIn));
                    nAverageCost = Math.Round((Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost)) / Convert.ToDecimal(salesReturnDetail.QuantityIn), 2);

                    // decimal addedUnitCost = salesReturnDetail.FreightCharge > 0 ? Math.Round(salesReturnDetail.FreightCharge / (decimal)salesReturnDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;
                }
                if (wholesalePrice != null)
                {
                    this.WholesalePrice = Convert.ToDecimal(wholesalePrice);
                }
                if (retailPrice != null)
                {
                    this.RetailPrice = Convert.ToDecimal(retailPrice);
                }
                if (salesReturnDetail.FreightCharge > 0)
                {

                }
                this.WarehouseId = warehouseId;
                if (storeAsPacked)
                {
                    if (packageId != null)
                        if (!Convert.IsDBNull(packageId))
                            if (Convert.ToInt32(packageId) > 0)
                            {
                                this.PackageId = Convert.ToInt32(packageId);
                            }
                }
                else
                {
                    if (packageId != null)
                        if (!Convert.IsDBNull(packageId))
                            if (Convert.ToInt32(packageId) > 0)
                            {
                                this.PackageId = Convert.ToInt32(packageId);
                            }
                }
                if (tag != null)
                {
                    //  if (!Convert.ToBoolean(this.IsConsigned))
                    //   {
                    this.Tag = tag as String;
                    //  }
                }

                if (expiryDate != null)
                    if (!Convert.IsDBNull(expiryDate))
                    {
                        DateTime expiry = Convert.ToDateTime(expiryDate);
                        if (expiry != DateTime.MinValue)
                        {
                            this.ExpiryDate = Convert.ToDateTime(expiry);

                            if (this.ExpiryDate.Day == DateTime.DaysInMonth(this.ExpiryDate.Year, this.ExpiryDate.Month))
                                this.Tag = "Expiry: " + this.ExpiryDate.DateAsMonthYearPart();
                            else
                                this.Tag = "Expiry: " + this.ExpiryDate.ToShortDateString();
                        }
                    }

                this.IsOnline = true;

                this.Save();
                this.Reload();
                stockInv = this;
            }

            else  //elseif already present in stock inventory
            {
                if (associatedStockMovementLedger != null)
                {
                    Decimal nValuation = 0;

                    if (lastMovementLedger.UnitCost == 0 && salesReturnDetail.UnitCostTaxIncluded > 0)
                        nValuation = Convert.ToDecimal(lastMovementLedger.EndingBalance) * Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded + salesReturnDetail.FreightCharge > 0 ? Math.Round(salesReturnDetail.FreightCharge / salesReturnDetail.QuantityIn, 2) : 0);
                    else
                       if (lastMovementLedger.AverageCost > 0)
                        nValuation = Convert.ToDecimal(associatedStockMovementLedger.EndingBalance) * Convert.ToDecimal(lastMovementLedger.AverageCost);
                    else
                    {
                        nValuation = 0;
                        stockInv = new StockInventory(session);
                    }
                    if ((Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(salesReturnDetail.QuantityIn) > 0))
                    {
                        decimal nAddedCost = 0;
                        nAddedCost = salesReturnDetail.FreightCharge;
                        decimal nTotalValuation = nValuation + Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded) + nAddedCost;
                        decimal nTotalBalance = Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(salesReturnDetail.QuantityIn);
                        nAverageCost = Math.Round((nTotalValuation) / (nTotalBalance), 2);
                        if (salesReturnDetail.QuantityIn > 0)
                        {
                            decimal addedUnitCost = salesReturnDetail.FreightCharge > 0 ? salesReturnDetail.FreightCharge / (decimal)salesReturnDetail.QuantityIn : 0;
                            addedUnitCost += salesReturnDetail.FreightOutCharge > 0 ? salesReturnDetail.FreightOutCharge / (decimal)salesReturnDetail.QuantityIn : 0;
                            //nAverageCost = Math.Round((Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded) + Convert.ToDecimal(addedUnitCost)) / Convert.ToDecimal(salesReturnDetail.QuantityIn), 2);
                            associatedStockMovementLedger.AddedUnitCost = addedUnitCost;
                            associatedStockMovementLedger.AddedCost = nAddedCost;
                        }
                    }
                    if (stock.CostingMethod != null)
                    {
                        if (stock.CostingMethod == "Average")
                        {
                            associatedStockMovementLedger.AverageCost = Convert.ToDecimal(nAverageCost);
                        }
                        else if (stock.CostingMethod == "FIFO")
                        {

                        }
                        else if (stock.CostingMethod == "LIFO")
                        {
                            associatedStockMovementLedger.UnitCost = Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded);
                        }
                        else //If individual discrete
                        {
                            associatedStockMovementLedger.UnitCost = Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded);
                        }

                    }
                    else //default to Average Costing if no costing method specified
                    {
                        associatedStockMovementLedger.UnitCost = Convert.ToDecimal(nAverageCost);
                    }
                }
                else
                {
                    if (stockInvList.Count > 0 && this.StockInventoryId == 0)
                    {
                        foreach (StockInventory stockInventory in stockInvList)
                        {
                            Decimal nValuation = 0;

                            if (stockInventory.UnitCost == 0 && salesReturnDetail.UnitCostTaxIncluded > 0)
                                nValuation = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * (Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded + salesReturnDetail.FreightCharge > 0 ? Math.Round(salesReturnDetail.FreightCharge / salesReturnDetail.QuantityIn, 2) : 0)), 2);
                            else
                                nValuation = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * (Convert.ToDecimal(stockInventory.UnitCost + salesReturnDetail.FreightCharge > 0 ? Math.Round(salesReturnDetail.FreightCharge / salesReturnDetail.QuantityIn, 2) : 0)), 2);
                            if ((Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(salesReturnDetail.QuantityIn) > 0))
                            {
                                nAverageCost = (nValuation + Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded) + salesReturnDetail.FreightCharge) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(salesReturnDetail.QuantityIn));
                                nAverageCost = Math.Round(nAverageCost, 2);
                            }
                            if (stock.CostingMethod != null)
                            {
                                if (stock.CostingMethod == "Average")
                                {
                                    stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                                }
                                else if (stock.CostingMethod == "FIFO")
                                {

                                }
                                else if (stock.CostingMethod == "LIFO")
                                {
                                    stockInventory.UnitCost = salesReturnDetail.UnitCostTaxIncluded + salesReturnDetail.FreightCharge > 0 ? salesReturnDetail.FreightCharge / salesReturnDetail.QuantityIn : 0;
                                }
                                else //If individual discrete
                                {
                                    stockInventory.UnitCost = salesReturnDetail.UnitCostTaxIncluded + salesReturnDetail.FreightCharge > 0 ? salesReturnDetail.FreightCharge / salesReturnDetail.QuantityIn : 0;
                                }

                            }


                            else //default to Average Costing if no costing method specified
                            {
                                stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                            }
                            stockInventory.OnHand += Convert.ToDecimal(salesReturnDetail.QuantityIn);
                            stockInventory.IsOnline = true;
                            stockInventory.Save();
                            stockInventory.Reload();
                            stockInv = stockInventory;
                        }
                    }
                    else
                    {
                        Decimal nValuation = 0;

                        if (this.UnitCost == 0 && salesReturnDetail.UnitCostTaxIncluded > 0)
                            nValuation = Convert.ToDecimal(this.OnHand) * (Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded) + salesReturnDetail.FreightCharge > 0 ? Math.Round(salesReturnDetail.FreightCharge / salesReturnDetail.QuantityIn, 2) : 0);
                        else
                        {
                            decimal nAddedCost = 0;
                            nAddedCost = salesReturnDetail.FreightCharge > 0 ? salesReturnDetail.FreightCharge : 0;
                            nAddedCost += salesReturnDetail.FreightOutCharge > 0 ? salesReturnDetail.FreightOutCharge : 0;
                            this.AddedCost = nAddedCost / Convert.ToDecimal(salesReturnDetail.QuantityIn);
                            decimal nCurrentValuation = Convert.ToDecimal(this.OnHand) * Convert.ToDecimal(this.UnitCost);
                            decimal nTotalValuation = nCurrentValuation + Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded) + nAddedCost;
                            decimal nTotalBalance = Convert.ToDecimal(this.OnHand) + Convert.ToDecimal(salesReturnDetail.QuantityIn);
                            if (nTotalBalance > 0)
                                this.AverageCost = Math.Round((nTotalValuation) / (nTotalBalance), 2);
                            else
                                this.AverageCost = 0;
                        }
                        if (stock.CostingMethod != null)
                        {
                            if (stock.CostingMethod == "Average")
                            {
                                this.UnitCost = Convert.ToDecimal(nAverageCost);
                            }
                            else if (stock.CostingMethod == "FIFO")
                            {

                            }
                            else if (stock.CostingMethod == "LIFO")
                            {
                                this.UnitCost = salesReturnDetail.UnitCostTaxIncluded + salesReturnDetail.FreightCharge > 0 ? Math.Round(salesReturnDetail.FreightCharge / salesReturnDetail.QuantityIn, 2) : 0;
                            }
                            else //If individual discrete
                            {
                                this.UnitCost = salesReturnDetail.UnitCostTaxIncluded + salesReturnDetail.FreightCharge > 0 ? Math.Round(salesReturnDetail.FreightCharge / salesReturnDetail.QuantityIn, 2) : 0;
                            }

                        }
                        else //default to Average Costing if no costing method specified
                        {
                            this.UnitCost = Convert.ToDecimal(nAverageCost);
                        }

                        this.OnHand += Convert.ToDecimal(salesReturnDetail.QuantityIn);
                        this.IsOnline = true;
                        this.Save();
                        this.Reload();
                        stockInv = this;
                    }
                }
            }
            if (salesReturnDetail.StockMovementId != null)
            {
                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(salesReturnDetail.StockMovementId));
                stockMovementLedger.Edit(salesReturnDetail, stockInv, salesReturn.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));
                stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);

            }
            else
            {
                stockInv.LastStockMovementId = stockMovementLedger.Append(salesReturnDetail, stockInv, salesReturn.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));

                if (!stockInv.IsActive)
                    stockInv.IsActive = true;
                stockInv.IsOnline = true;
                stockInv.Save();
                stockInv.Reload();
                salesReturnDetail.StockMovementId = stockInv.LastStockMovementId;
                salesReturnDetail.InventoryId = stockInv.StockInventoryId;
                salesReturnDetail.Save();
                salesReturnDetail.Reload();
            }
            stockMovementLedger = null;
            return stockInv.StockInventoryId;


        }



        /*
        public Int32 Update<TStockInDetail,TStockInHeader>(TStockInDetail stockReceiptDetail, Stock stock, TStockInHeader stockReceipt, StockInItem stockInItem,bool MergeConsignmentsOfTheSameProvider = true, Session session = null, object expiryDate = null)
        {

            if (session == null)
                session = new Session();

            Decimal nAverageCost = 0;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(session);
            StockInventory stockInv = null;
            StockMovementLedger lastMovementLedger = null;
            StockMovementLedger associatedStockMovementLedger = null;

            int? stockMovementId = 0;
            if (stockReceiptDetail is StockReceiptDetail)
            {
                var stockInDtl = stockReceiptDetail  as StockReceiptDetail;
                stockMovementId = stockInDtl.StockMovementId;
            }
            if (stockReceiptDetail is StockConversionInDetail)
            {
                var stockInDtl = stockReceiptDetail as StockConversionInDetail;
                stockMovementId = stockInDtl.StockMovementId;
            }
            if (stockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockMovementId), session:session);
                stockInv = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
                if (associatedStockMovementLedger.LastStockMovementId != null || associatedStockMovementLedger.LastStockMovementId == 0)
                {
                    lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId), session:session);
                    if (lastMovementLedger == null)
                        lastMovementLedger = new StockMovementLedger(session);
                }
                else
                    lastMovementLedger = new StockMovementLedger(session);

            }
            //Test if already present in stock inventory
            if (stockInItem.StockInventoryList == null)
                stockInItem.StockInventoryList = new XPCollection(session, typeof(StockInventory), false);

            if (stockInItem.StockInventoryList.Count == 0 && this.StockInventoryId == 0)  //If not yet present
            {
                this.StockId = Convert.ToInt32(stockReceiptDetail.StockId);
                this.OnHand = Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                this.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);

                this.IsConsigned = stockReceipt.IsConsignment;

                if (Convert.ToBoolean(this.IsConsigned) && !MergeConsignmentsOfTheSameProvider)
                {
                    Provider provider = new Provider(session);
                    provider = provider.Load(Convert.ToInt32(stockReceipt.ProviderId));
                    this.Tag = Convert.ToString(stockReceiptDetail.StockReceiptDetailId).Trim() + "-" + provider.ProviderName.PadRight(5);
                }

                decimal nAddedCost = 0;
                nAddedCost = stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge : 0;
                nAddedCost += stockReceiptDetail.FreightOutCharge > 0 ? stockReceiptDetail.FreightOutCharge : 0;

                if (stockReceiptDetail.QuantityIn > 0)
                {
                    this.AddedCost = nAddedCost / Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                    //nerageCost = (nValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockReceiptDetail.QuantityIn));
                    nAverageCost = Math.Round((Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost)) / Convert.ToDecimal(stockReceiptDetail.QuantityIn), 2);

                    // decimal addedUnitCost = stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / (decimal)stockReceiptDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;
                }
                if (wholesalePrice != null)
                {
                    this.WholesalePrice = Convert.ToDecimal(wholesalePrice);
                }
                if (retailPrice != null)
                {
                    this.RetailPrice = Convert.ToDecimal(retailPrice);
                }
                if (stockReceiptDetail.FreightCharge > 0)
                {

                }
                this.WarehouseId = warehouseId;
                if (storeAsPacked)
                {
                    if (packageId != null)
                        if (!Convert.IsDBNull(packageId))
                            if (Convert.ToInt32(packageId) > 0)
                            {
                                this.PackageId = Convert.ToInt32(packageId);
                            }
                }
                else
                {
                    if (packageId != null)
                        if (!Convert.IsDBNull(packageId))
                            if (Convert.ToInt32(packageId) > 0)
                            {
                                this.PackageId = Convert.ToInt32(packageId);
                            }
                }
                if (tag != null)
                {
                    //  if (!Convert.ToBoolean(this.IsConsigned))
                    //   {
                    this.Tag = tag as String;
                    //  }
                }

                if (expiryDate != null)
                    if (!Convert.IsDBNull(expiryDate))
                    {
                        DateTime expiry = Convert.ToDateTime(expiryDate);
                        if (expiry != DateTime.MinValue)
                        {
                            this.ExpiryDate = Convert.ToDateTime(expiry);

                            if (this.ExpiryDate.Day == DateTime.DaysInMonth(this.ExpiryDate.Year, this.ExpiryDate.Month))
                                this.Tag = "Expiry: " + this.ExpiryDate.DateAsMonthYearPart();
                            else
                                this.Tag = "Expiry: " + this.ExpiryDate.ToShortDateString();
                        }
                    }

                this.IsOnline = true;

                this.Save();
                this.Reload();
                stockInv = this;
            }

            else  //elseif already present in stock inventory
            {
                if (associatedStockMovementLedger != null)
                {
                    Decimal nValuation = 0;

                    if (lastMovementLedger.UnitCost == 0 && stockReceiptDetail.UnitCostTaxIncluded > 0)
                        nValuation = Convert.ToDecimal(lastMovementLedger.EndingBalance) * Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0);
                    else
                       if (lastMovementLedger.AverageCost > 0)
                        nValuation = Convert.ToDecimal(associatedStockMovementLedger.EndingBalance) * Convert.ToDecimal(lastMovementLedger.AverageCost);
                    else
                    {
                        nValuation = 0;
                        stockInv = new StockInventory(session);
                    }
                    if ((Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockReceiptDetail.QuantityIn) > 0))
                    {
                        decimal nAddedCost = 0;
                        nAddedCost = stockReceiptDetail.FreightCharge;
                        decimal nTotalValuation = nValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded) + nAddedCost;
                        decimal nTotalBalance = Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                        nAverageCost = Math.Round((nTotalValuation) / (nTotalBalance), 2);
                        if (stockReceiptDetail.QuantityIn > 0)
                        {
                            decimal addedUnitCost = stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge / (decimal)stockReceiptDetail.QuantityIn : 0;
                            addedUnitCost += stockReceiptDetail.FreightOutCharge > 0 ? stockReceiptDetail.FreightOutCharge / (decimal)stockReceiptDetail.QuantityIn : 0;
                            //nAverageCost = Math.Round((Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded) + Convert.ToDecimal(addedUnitCost)) / Convert.ToDecimal(stockReceiptDetail.QuantityIn), 2);
                            associatedStockMovementLedger.AddedUnitCost = addedUnitCost;
                            associatedStockMovementLedger.AddedCost = nAddedCost;
                        }
                    }
                    if (stock.CostingMethod != null)
                    {
                        if (stock.CostingMethod == "Average")
                        {
                            associatedStockMovementLedger.AverageCost = Convert.ToDecimal(nAverageCost);
                        }
                        else if (stock.CostingMethod == "FIFO")
                        {

                        }
                        else if (stock.CostingMethod == "LIFO")
                        {
                            associatedStockMovementLedger.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);
                        }
                        else //If individual discrete
                        {
                            associatedStockMovementLedger.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);
                        }

                    }
                    else //default to Average Costing if no costing method specified
                    {
                        associatedStockMovementLedger.UnitCost = Convert.ToDecimal(nAverageCost);
                    }
                }
                else
                {
                    if (stockInvList.Count > 0 && this.StockInventoryId == 0)
                    {
                        foreach (StockInventory stockInventory in stockInvList)
                        {
                            Decimal nValuation = 0;

                            if (stockInventory.UnitCost == 0 && stockReceiptDetail.UnitCostTaxIncluded > 0)
                                nValuation = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * (Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0)), 2);
                            else
                                nValuation = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * (Convert.ToDecimal(stockInventory.UnitCost + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0)), 2);
                            if ((Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(stockReceiptDetail.QuantityIn) > 0))
                            {
                                nAverageCost = (nValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded) + stockReceiptDetail.FreightCharge) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(stockReceiptDetail.QuantityIn));
                                nAverageCost = Math.Round(nAverageCost, 2);
                            }
                            if (stock.CostingMethod != null)
                            {
                                if (stock.CostingMethod == "Average")
                                {
                                    stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                                }
                                else if (stock.CostingMethod == "FIFO")
                                {

                                }
                                else if (stock.CostingMethod == "LIFO")
                                {
                                    stockInventory.UnitCost = stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn : 0;
                                }
                                else //If individual discrete
                                {
                                    stockInventory.UnitCost = stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn : 0;
                                }

                            }


                            else //default to Average Costing if no costing method specified
                            {
                                stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                            }
                            stockInventory.OnHand += Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                            stockInventory.IsOnline = true;
                            stockInventory.Save();
                            stockInventory.Reload();
                            stockInv = stockInventory;
                        }
                    }
                    else
                    {
                        Decimal nValuation = 0;

                        if (this.UnitCost == 0 && stockReceiptDetail.UnitCostTaxIncluded > 0)
                            nValuation = Convert.ToDecimal(this.OnHand) * (Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded) + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0);
                        else
                        {
                            decimal nAddedCost = 0;
                            nAddedCost = stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge : 0;
                            nAddedCost += stockReceiptDetail.FreightOutCharge > 0 ? stockReceiptDetail.FreightOutCharge : 0;
                          this.AddedCost = nAddedCost / Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                            decimal nCurrentValuation = Convert.ToDecimal(this.OnHand) * Convert.ToDecimal(this.UnitCost);
                            decimal nTotalValuation = nCurrentValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded) + nAddedCost;
                            decimal nTotalBalance = Convert.ToDecimal(this.OnHand) + Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                            if (nTotalBalance > 0)
                                this.AverageCost = Math.Round((nTotalValuation) / (nTotalBalance), 2);
                            else
                                this.AverageCost = 0;
                        }
                        if (stock.CostingMethod != null)
                        {
                            if (stock.CostingMethod == "Average")
                            {
                                this.UnitCost = Convert.ToDecimal(nAverageCost);
                            }
                            else if (stock.CostingMethod == "FIFO")
                            {

                            }
                            else if (stock.CostingMethod == "LIFO")
                            {
                                this.UnitCost = stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0;
                            }
                            else //If individual discrete
                            {
                                this.UnitCost = stockReceiptDetail.UnitCostTaxIncluded + stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / stockReceiptDetail.QuantityIn, 2) : 0;
                            }

                        }
                        else //default to Average Costing if no costing method specified
                        {
                            this.UnitCost = Convert.ToDecimal(nAverageCost);
                        }

                        this.OnHand += Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                        this.IsOnline = true;
                        this.Save();
                        this.Reload();
                        stockInv = this;
                    }
                }
            }
            if (stockReceiptDetail.StockMovementId != null)
            {
                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockReceiptDetail.StockMovementId));
                stockMovementLedger.Edit(stockReceiptDetail, stockInv, stockReceipt.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));
                stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);

            }
            else
            {
                stockInv.LastStockMovementId = stockMovementLedger.Append(stockReceiptDetail, stockInv, stockReceipt.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));

                if (!stockInv.IsActive)
                    stockInv.IsActive = true;
                stockInv.IsOnline = true;
                stockInv.Save();
                stockInv.Reload();
                stockReceiptDetail.StockMovementId = stockInv.LastStockMovementId;
                stockReceiptDetail.InventoryId = stockInv.StockInventoryId;
                stockReceiptDetail.Save();
                stockReceiptDetail.Reload();
            }
            stockMovementLedger = null;
            return stockInv.StockInventoryId;


        }
*/

        public Int32 Update(StockConversionInDetail StockConversionInDetail, Stock stock, StockConversion stockConversion, Int32 transactionId, XPCollection stockInvList, Object retailPrice, Object wholesalePrice, Object packageId, Object tag, Int32 warehouseId, Boolean isGiveaway, Boolean storeAsPacked, int hostBranchId, bool MergeConsignmentsOfTheSameProvider = true, Session session = null, object expiryDate = null)
        {

            if (session == null)
                session = new Session();

            Decimal nAverageCost = 0;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(session);
            StockInventory stockInv = null;
            StockMovementLedger lastMovementLedger = null;
            StockMovementLedger associatedStockMovementLedger = null;

            if (StockConversionInDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(StockConversionInDetail.StockMovementId), session:session);
                stockInv = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
                if (associatedStockMovementLedger.LastStockMovementId != null || associatedStockMovementLedger.LastStockMovementId == 0)
                {
                    lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId), session:session);
                    if (lastMovementLedger == null)
                        lastMovementLedger = new StockMovementLedger(session);
                }
                else
                    lastMovementLedger = new StockMovementLedger(session);

            }
            //Test if already present in stock inventory
            if (stockInvList == null)
                stockInvList = new XPCollection(session, typeof(StockInventory), false);

            if (stockInvList.Count == 0 && this.StockInventoryId == 0)  //If not yet present
            {
                this.StockId = Convert.ToInt32(StockConversionInDetail.StockId);
                this.OnHand = Convert.ToDecimal(StockConversionInDetail.QuantityIn);
                this.UnitCost = Convert.ToDecimal(StockConversionInDetail.UnitCostTaxIncluded);

               // this.IsConsigned = stockConversion.IsConsignment;

                //if (Convert.ToBoolean(this.IsConsigned) && !MergeConsignmentsOfTheSameProvider)
                //{
                //    Provider provider = new Provider(session);
                //    provider = provider.Load(Convert.ToInt32(stockConversion.ProviderId));
                //    this.Tag = Convert.ToString(StockConversionInDetail.StockConversionInDetailId).Trim() + "-" + provider.ProviderName.PadRight(5);
                //}

                decimal nAddedCost = 0;
                nAddedCost = StockConversionInDetail.FreightCharge > 0 ? StockConversionInDetail.FreightCharge : 0;

                if (StockConversionInDetail.QuantityIn > 0)
                {
                    this.AddedCost = nAddedCost / Convert.ToDecimal(StockConversionInDetail.QuantityIn);
                    //nerageCost = (nValuation + Convert.ToDecimal(stockConversionInDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockConversionInDetail.QuantityIn));
                    nAverageCost = Math.Round((Convert.ToDecimal(StockConversionInDetail.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost)) / Convert.ToDecimal(StockConversionInDetail.QuantityIn), 2);

                    // decimal addedUnitCost = stockConversionInDetail.FreightCharge > 0 ? Math.Round(stockConversionInDetail.FreightCharge / (decimal)stockConversionInDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;
                }
                if (wholesalePrice != null)
                {
                    this.WholesalePrice = Convert.ToDecimal(wholesalePrice);
                }
                if (retailPrice != null)
                {
                    this.RetailPrice = Convert.ToDecimal(retailPrice);
                }
                if (StockConversionInDetail.FreightCharge > 0)
                {

                }
                this.WarehouseId = warehouseId;
                if (storeAsPacked)
                {
                    if (packageId != null)
                        if (!Convert.IsDBNull(packageId))
                            if (Convert.ToInt32(packageId) > 0)
                            {
                                this.PackageId = Convert.ToInt32(packageId);
                            }
                }
                else
                {
                    if (packageId != null)
                        if (!Convert.IsDBNull(packageId))
                            if (Convert.ToInt32(packageId) > 0)
                            {
                                this.PackageId = Convert.ToInt32(packageId);
                            }
                }
                if (tag != null)
                {
                    //  if (!Convert.ToBoolean(this.IsConsigned))
                    //   {
                    this.Tag = tag as String;
                    //  }
                }

                if (expiryDate != null)
                    if (!Convert.IsDBNull(expiryDate))
                    {
                        DateTime expiry = Convert.ToDateTime(expiryDate);
                        if (expiry != DateTime.MinValue)
                        {
                            this.ExpiryDate = Convert.ToDateTime(expiry);

                            if (this.ExpiryDate.Day == DateTime.DaysInMonth(this.ExpiryDate.Year, this.ExpiryDate.Month))
                                this.Tag = "Expiry: " + this.ExpiryDate.DateAsMonthYearPart();
                            else
                                this.Tag = "Expiry: " + this.ExpiryDate.ToShortDateString();
                        }
                    }

                this.IsOnline = true;

                this.Save();
                this.Reload();
                stockInv = this;
            }

            else  //elseif already present in stock inventory
            {
                if (associatedStockMovementLedger != null)
                {
                    Decimal nValuation = 0;

                    if (lastMovementLedger.UnitCost == 0 && StockConversionInDetail.UnitCostTaxIncluded > 0)
                        nValuation = Convert.ToDecimal(lastMovementLedger.EndingBalance) * Convert.ToDecimal(StockConversionInDetail.UnitCostTaxIncluded + StockConversionInDetail.FreightCharge > 0 ? Math.Round(StockConversionInDetail.FreightCharge / StockConversionInDetail.QuantityIn, 2) : 0);
                    else
                       if (lastMovementLedger.AverageCost > 0)
                        nValuation = Convert.ToDecimal(associatedStockMovementLedger.EndingBalance) * Convert.ToDecimal(lastMovementLedger.AverageCost);
                    else
                    {
                        nValuation = 0;
                        stockInv = new StockInventory(session);
                    }
                    if ((Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(StockConversionInDetail.QuantityIn) > 0))
                    {
                        decimal nAddedCost = 0;
                        nAddedCost = StockConversionInDetail.FreightCharge;
                        decimal nTotalValuation = nValuation + Convert.ToDecimal(StockConversionInDetail.TotalCostTaxIncluded) + nAddedCost;
                        decimal nTotalBalance = Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(StockConversionInDetail.QuantityIn);
                        nAverageCost = Math.Round((nTotalValuation) / (nTotalBalance), 2);
                        if (StockConversionInDetail.QuantityIn > 0)
                        {
                            decimal addedUnitCost = StockConversionInDetail.FreightCharge > 0 ? StockConversionInDetail.FreightCharge / (decimal)StockConversionInDetail.QuantityIn : 0;
                            //nAverageCost = Math.Round((Convert.ToDecimal(stockConversionInDetail.UnitCostTaxIncluded) + Convert.ToDecimal(addedUnitCost)) / Convert.ToDecimal(stockConversionInDetail.QuantityIn), 2);
                            associatedStockMovementLedger.AddedUnitCost = addedUnitCost;
                            associatedStockMovementLedger.AddedCost = nAddedCost;
                        }
                    }
                    if (stock.CostingMethod != null)
                    {
                        if (stock.CostingMethod == "Average")
                        {
                            associatedStockMovementLedger.AverageCost = Convert.ToDecimal(nAverageCost);
                        }
                        else if (stock.CostingMethod == "FIFO")
                        {

                        }
                        else if (stock.CostingMethod == "LIFO")
                        {
                            associatedStockMovementLedger.UnitCost = Convert.ToDecimal(StockConversionInDetail.UnitCostTaxIncluded);
                        }
                        else //If individual discrete
                        {
                            associatedStockMovementLedger.UnitCost = Convert.ToDecimal(StockConversionInDetail.UnitCostTaxIncluded);
                        }

                    }
                    else //default to Average Costing if no costing method specified
                    {
                        associatedStockMovementLedger.UnitCost = Convert.ToDecimal(nAverageCost);
                    }
                }
                else
                {
                    if (stockInvList.Count > 0 && this.StockInventoryId == 0)
                    {
                        foreach (StockInventory stockInventory in stockInvList)
                        {
                            Decimal nValuation = 0;

                            if (stockInventory.UnitCost == 0 && StockConversionInDetail.UnitCostTaxIncluded > 0)
                                nValuation = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * (Convert.ToDecimal(StockConversionInDetail.UnitCostTaxIncluded + StockConversionInDetail.FreightCharge > 0 ? Math.Round(StockConversionInDetail.FreightCharge / StockConversionInDetail.QuantityIn, 2) : 0)), 2);
                            else
                                nValuation = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * (Convert.ToDecimal(stockInventory.UnitCost + StockConversionInDetail.FreightCharge > 0 ? Math.Round(StockConversionInDetail.FreightCharge / StockConversionInDetail.QuantityIn, 2) : 0)), 2);
                            if ((Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(StockConversionInDetail.QuantityIn) > 0))
                            {
                                nAverageCost = (nValuation + Convert.ToDecimal(StockConversionInDetail.TotalCostTaxIncluded) + StockConversionInDetail.FreightCharge) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(StockConversionInDetail.QuantityIn));
                                nAverageCost = Math.Round(nAverageCost, 2);
                            }
                            if (stock.CostingMethod != null)
                            {
                                if (stock.CostingMethod == "Average")
                                {
                                    stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                                }
                                else if (stock.CostingMethod == "FIFO")
                                {

                                }
                                else if (stock.CostingMethod == "LIFO")
                                {
                                    stockInventory.UnitCost = StockConversionInDetail.UnitCostTaxIncluded + StockConversionInDetail.FreightCharge > 0 ? StockConversionInDetail.FreightCharge / StockConversionInDetail.QuantityIn : 0;
                                }
                                else //If individual discrete
                                {
                                    stockInventory.UnitCost = StockConversionInDetail.UnitCostTaxIncluded + StockConversionInDetail.FreightCharge > 0 ? StockConversionInDetail.FreightCharge / StockConversionInDetail.QuantityIn : 0;
                                }

                            }


                            else //default to Average Costing if no costing method specified
                            {
                                stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                            }
                            stockInventory.OnHand += Convert.ToDecimal(StockConversionInDetail.QuantityIn);
                            stockInventory.IsOnline = true;
                            stockInventory.Save();
                            stockInventory.Reload();
                            stockInv = stockInventory;
                        }
                    }
                    else
                    {
                        Decimal nValuation = 0;

                        if (this.UnitCost == 0 && StockConversionInDetail.UnitCostTaxIncluded > 0)
                            nValuation = Convert.ToDecimal(this.OnHand) * (Convert.ToDecimal(StockConversionInDetail.UnitCostTaxIncluded) + StockConversionInDetail.FreightCharge > 0 ? Math.Round(StockConversionInDetail.FreightCharge / StockConversionInDetail.QuantityIn, 2) : 0);
                        else
                        {
                            decimal nAddedCost = 0;
                            nAddedCost = StockConversionInDetail.FreightCharge > 0 ? StockConversionInDetail.FreightCharge : 0;
                            this.AddedCost = nAddedCost / Convert.ToDecimal(StockConversionInDetail.QuantityIn);
                            decimal nCurrentValuation = Convert.ToDecimal(this.OnHand) * Convert.ToDecimal(this.UnitCost);
                            decimal nTotalValuation = nCurrentValuation + Convert.ToDecimal(StockConversionInDetail.TotalCostTaxIncluded) + nAddedCost;
                            decimal nTotalBalance = Convert.ToDecimal(this.OnHand) + Convert.ToDecimal(StockConversionInDetail.QuantityIn);
                            if (nTotalBalance > 0)
                                this.AverageCost = Math.Round((nTotalValuation) / (nTotalBalance), 2);
                            else
                                this.AverageCost = 0;
                        }
                        if (stock.CostingMethod != null)
                        {
                            if (stock.CostingMethod == "Average")
                            {
                                this.UnitCost = Convert.ToDecimal(nAverageCost);
                            }
                            else if (stock.CostingMethod == "FIFO")
                            {

                            }
                            else if (stock.CostingMethod == "LIFO")
                            {
                                this.UnitCost = StockConversionInDetail.UnitCostTaxIncluded + StockConversionInDetail.FreightCharge > 0 ? Math.Round(StockConversionInDetail.FreightCharge / StockConversionInDetail.QuantityIn, 2) : 0;
                            }
                            else //If individual discrete
                            {
                                this.UnitCost = StockConversionInDetail.UnitCostTaxIncluded + StockConversionInDetail.FreightCharge > 0 ? Math.Round(StockConversionInDetail.FreightCharge / StockConversionInDetail.QuantityIn, 2) : 0;
                            }

                        }
                        else //default to Average Costing if no costing method specified
                        {
                            this.UnitCost = Convert.ToDecimal(nAverageCost);
                        }

                        this.OnHand += Convert.ToDecimal(StockConversionInDetail.QuantityIn);
                        this.IsOnline = true;
                        this.Save();
                        this.Reload();
                        stockInv = this;
                    }
                }
            }
            if (StockConversionInDetail.StockMovementId != null)
            {
                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(StockConversionInDetail.StockMovementId));
                stockMovementLedger.Edit(StockConversionInDetail, stockInv, stockConversion.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));
                stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);

            }
            else
            {
                stockInv.LastStockMovementId = stockMovementLedger.Append(StockConversionInDetail, stockInv, stockConversion.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));

                if (!stockInv.IsActive)
                    stockInv.IsActive = true;
                stockInv.IsOnline = true;
                stockInv.Save();
                stockInv.Reload();
                StockConversionInDetail.StockMovementId = stockInv.LastStockMovementId;
                StockConversionInDetail.InventoryId = stockInv.StockInventoryId;
                StockConversionInDetail.Save();
                StockConversionInDetail.Reload();
            }
            stockMovementLedger = null;
            return stockInv.StockInventoryId;


        }


        public Int32 Update(StockConversionOutDetail stockConversionOutDetail, Stock stock, StockConversion stockConversion, bool IsCancellItem = false, decimal quantityChange = 0)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockInventory parentInventory = null;

            //Test if already present in stock inventory
            //  {
            if (stockConversionOutDetail.InventoryId > 0)
            {
                stockInventory = this.Load(Convert.ToInt32(stockConversionOutDetail.InventoryId));
                if (stockInventory != null)
                { //.ParentInventoryId != null)
                  //    if (stockInventory.ParentInventoryId > 0)
                  //     stockInventory = StockInventory.GetByInventoryId(stockInventory.ParentInventoryId);

                    Decimal nValuation = 0;
                    if (stockInventory.LastStockMovementId != null)
                    {
                        if (stockInventory.LastStockMovementId > 0)
                        {
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                            if (stockMovementLedger != null)
                                if (stockMovementLedger.AverageCost > 0)
                                    nAverageCost = stockMovementLedger.AverageCost;
                            stockMovementLedger = new StockMovementLedger();
                        }
                    }
                    else
                    {
                        nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                        if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                        {
                            nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                        }
                    }
                    if (!IsCancellItem)
                        if (quantityChange != 0)
                            stockInventory.OnHand += Convert.ToDecimal(quantityChange);
                        else
                            stockInventory.OnHand -= Convert.ToDecimal(stockConversionOutDetail.Quantity);
                    else
                        stockInventory.OnHand += Convert.ToDecimal(stockConversionOutDetail.Quantity);

                    if ((stockInventory.UnitCost == 0 && stockConversionOutDetail.UnitCost > 0))
                    {
                        stockInventory.UnitCost = stockConversionOutDetail.UnitCost;
                    }
                    if ((stockInventory.RetailPrice == 0 && stockConversionOutDetail.UnitPrice > 0))
                    {
                        stockInventory.RetailPrice = stockConversionOutDetail.UnitPrice;
                    }

                    stockInventory.Save();

                    // }
                    stockInventory.LastStockMovementId = stockMovementLedger.Append(stockConversionOutDetail, stockInventory, stockConversion, Convert.ToDecimal(nAverageCost), IsCancelItem: IsCancellItem, quantityChange: quantityChange);
                    stockInventory.Save();
                    stockInventory.Reload();
                    stockConversionOutDetail.StockMovementId = stockInventory.LastStockMovementId;
                    stockConversionOutDetail.Save();
                    stockConversionOutDetail.Reload();
                    stockMovementLedger = null;
                    stockConversion = null;
                    return stockInventory.StockInventoryId;
                }
                else
                    return 0;
            }
            else
                return 0;
        }




        public Int32 Update(SalesDetail salesDetail, Stock stock, SalesHeader salesHeader, bool IsCancellItem = false, decimal quantityChange = 0)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockInventory parentInventory = null;

            //Test if already present in stock inventory
            //  {
            if (salesDetail.InventoryId > 0)
            {
                stockInventory = this.Load(Convert.ToInt32(salesDetail.InventoryId));
                if (stockInventory != null)
                { //.ParentInventoryId != null)
                  //    if (stockInventory.ParentInventoryId > 0)
                  //     stockInventory = StockInventory.GetByInventoryId(stockInventory.ParentInventoryId);

                    Decimal nValuation = 0;
                    if (stockInventory.LastStockMovementId != null)
                    {
                        if (stockInventory.LastStockMovementId > 0)
                        {
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                            if (stockMovementLedger != null)
                                if (stockMovementLedger.AverageCost != null)
                                    nAverageCost = stockMovementLedger.AverageCost;
                            stockMovementLedger = new StockMovementLedger();
                        }
                    }
                    else
                    {
                        nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                        if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                        {
                            nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                        }
                    }
                    if (!IsCancellItem)
                        if (quantityChange != 0)
                            stockInventory.OnHand += Convert.ToDecimal(quantityChange);
                        else
                            stockInventory.OnHand -= Convert.ToDecimal(salesDetail.Quantity);
                    else
                        stockInventory.OnHand += Convert.ToDecimal(salesDetail.Quantity);

                    if ((stockInventory.UnitCost == 0 && salesDetail.UnitCost > 0))
                    {
                        stockInventory.UnitCost = salesDetail.UnitCost;
                    }
                    if ((stockInventory.RetailPrice == 0 && salesDetail.UnitPrice > 0))
                    {
                        stockInventory.RetailPrice = salesDetail.UnitPrice;
                    }

                    stockInventory.Save();

                    // }
                    stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost), IsCancelItem: IsCancellItem, quantityChange: quantityChange);
                    stockInventory.Save();
                    stockInventory.Reload();
                    salesDetail.StockMovementId = stockInventory.LastStockMovementId;
                    salesDetail.Save();
                    salesDetail.Reload();
                    stockMovementLedger = null;
                    salesHeader = null;
                    return stockInventory.StockInventoryId;
                }
                else
                    return 0;
            }
            else
                return 0;
        }


        public Int32 Update(JobOrderDetail jobOrderDetail, Stock stock, JobOrder jobOrder, bool IsCancellItem = false, decimal quantityChange = 0)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockInventory parentInventory = null;

            //Test if already present in stock inventory
            //  {
            if (jobOrderDetail.InventoryId > 0)
            {
                stockInventory = this.Load(Convert.ToInt32(jobOrderDetail.InventoryId));
                if (stockInventory != null)
                { //.ParentInventoryId != null)
                  //    if (stockInventory.ParentInventoryId > 0)
                  //     stockInventory = StockInventory.GetByInventoryId(stockInventory.ParentInventoryId);

                    Decimal nValuation = 0;
                    if (stockInventory.LastStockMovementId != null)
                    {
                        if (stockInventory.LastStockMovementId > 0)
                        {
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                            if (stockMovementLedger != null)
                                if (stockMovementLedger.AverageCost != null)
                                    nAverageCost = stockMovementLedger.AverageCost;
                            stockMovementLedger = new StockMovementLedger();
                        }
                    }
                    else
                    {
                        nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                        if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                        {
                            nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                        }
                    }
                    if (!IsCancellItem)
                        if (quantityChange != 0)
                            stockInventory.OnHand += Convert.ToDecimal(quantityChange);
                        else
                            stockInventory.OnHand -= Convert.ToDecimal(jobOrderDetail.Quantity);
                    else
                        stockInventory.OnHand += Convert.ToDecimal(jobOrderDetail.Quantity);

                    if ((stockInventory.UnitCost == 0 && jobOrderDetail.UnitCost > 0))
                    {
                        stockInventory.UnitCost = jobOrderDetail.UnitCost;
                    }
                    if ((stockInventory.RetailPrice == 0 && jobOrderDetail.UnitPrice > 0))
                    {
                        stockInventory.RetailPrice = jobOrderDetail.UnitPrice;
                    }

                    stockInventory.Save();

                    // }
                    stockInventory.LastStockMovementId = stockMovementLedger.Append(jobOrderDetail, stockInventory, jobOrder, Convert.ToDecimal(nAverageCost), IsCancelItem: IsCancellItem, quantityChange: quantityChange);
                    stockInventory.Save();
                    stockInventory.Reload();
                    jobOrderDetail.StockMovementId = stockInventory.LastStockMovementId;
                    jobOrderDetail.Save();
                    jobOrderDetail.Reload();
                    stockMovementLedger = null;
                    jobOrder = null;
                    return stockInventory.StockInventoryId;
                }
                else
                    return 0;
            }
            else
                return 0;
        }



        public Int32 Update(OrderExInclusion salesDetail, Stock stock, SalesHeader salesHeader, bool IsCancellItem = false, decimal quantityChange = 0)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockInventory parentInventory = null;
            //Test if already present in stock inventory
            {
                stockInventory = this.Load(Convert.ToInt32(salesDetail.StockInventoryId));
                //if (stockInventory.ParentInventoryId != null)
                //    if (stockInventory.ParentInventoryId > 0)
                //     stockInventory = StockInventory.GetByInventoryId(stockInventory.ParentInventoryId);

                Decimal nValuation = 0;
                if (stockInventory.LastStockMovementId != null)
                {
                    if (stockInventory.LastStockMovementId > 0)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                        if (stockMovementLedger != null)
                            if (stockMovementLedger.AverageCost != 0)
                                nAverageCost = stockMovementLedger.AverageCost;
                        stockMovementLedger = new StockMovementLedger();
                    }
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                }
                if (!IsCancellItem)
                    if (quantityChange != 0)
                        stockInventory.OnHand += Convert.ToDecimal(quantityChange);
                    else
                        stockInventory.OnHand -= Convert.ToDecimal(salesDetail.Quantity);
                else
                    stockInventory.OnHand += Convert.ToDecimal(salesDetail.Quantity);

                if ((stockInventory.UnitCost == 0 && salesDetail.UnitCost > 0))
                {
                    stockInventory.UnitCost = salesDetail.UnitCost;
                }
                if ((stockInventory.RetailPrice == 0 && salesDetail.UnitPrice > 0))
                {
                    stockInventory.RetailPrice = salesDetail.UnitPrice;
                }

                stockInventory.Save();
            }
            stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost), IsCancelItem: IsCancellItem, quantityChange: quantityChange);
            stockInventory.Save();
            stockInventory.Reload();
            salesDetail.StockMovementId = stockInventory.LastStockMovementId;
            salesDetail.Save();
            salesDetail.Reload();
            stockMovementLedger = null;
            salesHeader = null;
            return stockInventory.StockInventoryId;


        }

        public Int32 Update(DataViewRecord salesDetail, Stock stock, StockInventory stockInventory, SalesHeader salesHeader)
        {
            Decimal nAverageCost = 0;
            // StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockInventory parentInventory = null;
            //Test if already present in stock inventory
            {
                // stockInventory = this.Load(Convert.ToInt32(salesDetail.InventoryId));
                //if (stockInventory.ParentInventoryId != null)
                //    if (stockInventory.ParentInventoryId > 0)
                //     stockInventory = StockInventory.GetByInventoryId(stockInventory.ParentInventoryId);

                Decimal nValuation = 0;
                if (stockInventory.LastStockMovementId != null)
                {
                    if (stockInventory.LastStockMovementId > 0)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                        if (stockMovementLedger.AverageCost != null)
                            nAverageCost = stockMovementLedger.AverageCost;
                        stockMovementLedger = new StockMovementLedger();
                    }
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                }

                stockInventory.OnHand -= Convert.ToDecimal(salesDetail["Quantity"]);

                //if (salesDetail["UnitCost"] != null)
                //    if ((stockInventory.UnitCost == 0 && Convert.ToDecimal(salesDetail["UnitCost"]) > 0))
                //    {
                //        stockInventory.UnitCost = Convert.ToDecimal(salesDetail["UnitCost"]);
                //    }
                if (salesDetail["Unit_Price"] != null)
                    if ((stockInventory.RetailPrice == 0 && Convert.ToDecimal(salesDetail["Unit_Price"]) > 0))
                    {
                        stockInventory.RetailPrice = Convert.ToDecimal(salesDetail["Unit_Price"]);
                    }

                stockInventory.Save();
            }
            // SalesDetail stl
            stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
            stockInventory.Save();
            stockInventory.Reload();
            stockMovementLedger = null;
            salesHeader = null;
            return stockInventory.StockInventoryId;


        }

        public Int32 Update(DeliveryDetail issueDetail, Stock stock, Delivery issueHeader)
        {
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockMovementLedger associatedStockMovementLedger = null;
            if (issueDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(issueDetail.StockMovementId));
                if (associatedStockMovementLedger != null)
                    stockInventory = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
            }

            if (associatedStockMovementLedger == null || issueDetail.StockMovementId == null)//Test if already present in stock inventory
            {
                stockInventory = this.Load(Convert.ToInt32(issueDetail.InventoryId));
            }

            Decimal nValuation = 0;
            nOldQuantity = stockInventory.OnHand;
            bool IsModified = false;
            if (stockInventory.LastStockMovementId != null)
                if (stockInventory.LastStockMovementId > 0)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                    if (stockMovementLedger != null)
                        nAverageCost = stockMovementLedger.AverageCost;
                    else
                    {
                        nAverageCost = 0;
                        IsModified = true;
                        Enterprise.Types.GeneratedTypes.XPO.StockInventoryToBeUpdated.AddToBeUpdated(stockInventory.StockInventoryId, (int)stockInventory.LastStockMovementId);
                    }
                    stockMovementLedger = new StockMovementLedger();
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(issueDetail.Quantity) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(issueDetail.Quantity));
                    }
                }

            stockInventory.OnHand -= Convert.ToDecimal(issueDetail.Quantity);
            if ((stockInventory.UnitCost == 0 && issueDetail.UnitCost > 0))
            {
                stockInventory.UnitCost = issueDetail.UnitCost;
            }

            if ((stockInventory.RetailPrice == 0 && issueDetail.UnitPrice > 0))
            {
                stockInventory.RetailPrice = issueDetail.UnitPrice;
            }

            stockInventory.Save();
            stockInventory.Reload();
            if (issueDetail.StockMovementId != null)
            {
                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(issueDetail.StockMovementId));
                if (stockMovementLedger != null)
                {
                    stockMovementLedger.Edit(issueDetail, issueHeader, stockInventory, issueHeader.DocumentId, Convert.ToInt32(issueHeader.TransactionId), Convert.ToDecimal(nAverageCost));
                    stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                }
            }
            if (stockMovementLedger == null || issueDetail.StockMovementId == null)
            {
                if (stockMovementLedger == null)
                    stockMovementLedger = new StockMovementLedger();
                stockInventory.LastStockMovementId = stockMovementLedger.Append(issueDetail, this as StockInventory, issueHeader, Convert.ToDecimal(nAverageCost));
                stockInventory.Save();
                stockInventory.Reload();
                issueDetail.StockMovementId = stockInventory.LastStockMovementId;
                issueDetail.Save();
                issueDetail.Reload();
            }
            stockMovementLedger = null;
            issueHeader = null;
            return stockInventory.StockInventoryId;
        }

        public Int32 Update(StockIssuanceDetail issueDetail, Stock stock, StockIssuance issueHeader)
        {
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockMovementLedger associatedStockMovementLedger = null;
            if (issueDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(issueDetail.StockMovementId));
                if (associatedStockMovementLedger != null)
                    stockInventory = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
            }

            if (associatedStockMovementLedger == null || issueDetail.StockMovementId == null)//Test if already present in stock inventory
            {
                stockInventory = this.Load(Convert.ToInt32(issueDetail.InventoryId));
            }

            Decimal nValuation = 0;
            nOldQuantity = stockInventory.OnHand;
            bool IsModified = false;
            if (stockInventory.LastStockMovementId != null)
                if (stockInventory.LastStockMovementId > 0)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                    if (stockMovementLedger != null)
                        nAverageCost = stockMovementLedger.AverageCost;
                    else
                    {
                        nAverageCost = 0;
                        IsModified = true;
                        Enterprise.Types.GeneratedTypes.XPO.StockInventoryToBeUpdated.AddToBeUpdated(stockInventory.StockInventoryId, (int)stockInventory.LastStockMovementId);
                    }
                    stockMovementLedger = new StockMovementLedger();
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(issueDetail.Quantity) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(issueDetail.Quantity));
                    }
                }

            stockInventory.OnHand -= Convert.ToDecimal(issueDetail.Quantity);
            if ((stockInventory.UnitCost == 0 && issueDetail.UnitCost > 0))
            {
                stockInventory.UnitCost = issueDetail.UnitCost;
            }

            if ((stockInventory.RetailPrice == 0 && issueDetail.UnitPrice > 0))
            {
                stockInventory.RetailPrice = issueDetail.UnitPrice;
            }

            stockInventory.Save();
            stockInventory.Reload();
            if (issueDetail.StockMovementId != null)
            {
                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(issueDetail.StockMovementId));
                if (stockMovementLedger != null)
                {
                    stockMovementLedger.Edit(issueDetail, issueHeader, stockInventory, issueHeader.DocumentId, Convert.ToInt32(issueHeader.TransactionId), Convert.ToDecimal(nAverageCost));
                    stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                }
            }
            if (stockMovementLedger == null || issueDetail.StockMovementId == null)
            {
                if (stockMovementLedger == null)
                    stockMovementLedger = new StockMovementLedger();
                stockInventory.LastStockMovementId = stockMovementLedger.Append(issueDetail, this as StockInventory, issueHeader, Convert.ToDecimal(nAverageCost));
                stockInventory.Save();
                stockInventory.Reload();

                issueDetail.StockMovementId = stockInventory.LastStockMovementId;
                issueDetail.Save();
                issueDetail.Reload();
            }
            stockMovementLedger = null;
            issueHeader = null;
            return stockInventory.StockInventoryId;
        }

        public Int32 Update(StockAdjustmentDetail adjustDetail, Stock stock, StockAdjustment adjustHeader)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();

            //Test if already present in stock inventory
            {
                //stockInventory = this.Load(Convert.ToInt32(adjustDetail.InventoryId));
                Decimal nValuation = 0;

                if (stockInventory.LastStockMovementId != null)
                    if (stockInventory.LastStockMovementId > 0)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                        nAverageCost = stockMovementLedger.AverageCost;
                        stockMovementLedger = new StockMovementLedger();
                    }
                    else
                    {
                        nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                        if ((Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(adjustDetail.Quantity) > 0))
                        {
                            nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(adjustDetail.Quantity));
                        }
                    }

                stockInventory.OnHand += Convert.ToDecimal(adjustDetail.Quantity);
                if ((stockInventory.UnitCost == 0 && adjustDetail.UnitCost > 0))
                {
                    stockInventory.UnitCost = adjustDetail.UnitCost;
                }
                //if ((stockInventory.RetailPrice == 0 && adjustDetail.UnitPrice > 0))
                //{
                //    stockInventory.RetailPrice = adjustDetail.UnitPrice;
                //}

                stockInventory.Save();
                stockInventory.Reload();
            }
            stockInventory.LastStockMovementId = stockMovementLedger.Append(adjustDetail, this as StockInventory, adjustHeader, Convert.ToDecimal(nAverageCost));
            stockInventory.Save();
            stockInventory.Reload();

            adjustDetail.StockMovementId = stockInventory.LastStockMovementId;
            adjustDetail.Save();
            adjustDetail.Reload();
            stockMovementLedger = null;
            adjustHeader = null;
            return stockInventory.StockInventoryId;
        }

        //public Int32 Update(DeliveryDetail purchaseReturnDetail, Stock stock, Delivery issueHeader)
        //{
        //    Decimal nAverageCost = 0;
        //    StockInventory stockInventory = this;
        //    StockMovementLedger stockMovementLedger = new StockMovementLedger();

        //    //Test if already present in stock inventory
        //    {
        //        stockInventory = this.Load(Convert.ToInt32(purchaseReturnDetail.InventoryId));
        //        Decimal nValuation = 0;

        //        if (stockInventory.LastStockMovementId != null)
        //            if (stockInventory.LastStockMovementId > 0)
        //            {
        //                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
        //                nAverageCost = stockMovementLedger.AverageCost;
        //                stockMovementLedger = new StockMovementLedger();
        //            }
        //            else
        //            {
        //                nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
        //                if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(purchaseReturnDetail.Quantity) > 0))
        //                {
        //                    nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(purchaseReturnDetail.Quantity));
        //                }
        //            }

        //        stockInventory.OnHand -= Convert.ToDecimal(purchaseReturnDetail.Quantity);
        //        if ((stockInventory.UnitCost == 0 && purchaseReturnDetail.UnitCost > 0))
        //        {
        //            stockInventory.UnitCost = purchaseReturnDetail.UnitCost;
        //        }
        //        //if ((stockInventory.RetailPrice == 0 && issueDetail.UnitPrice > 0))
        //        //{
        //        //    stockInventory.RetailPrice = issueDetail.UnitPrice;
        //        //}

        //        stockInventory.Save();
        //    }
        //    stockInventory.LastStockMovementId = stockMovementLedger.Append(purchaseReturnDetail, this as StockInventory, issueHeader, Convert.ToDecimal(nAverageCost));
        //    stockInventory.Save();
        //    purchaseReturnDetail.StockMovementId = Convert.ToInt32(stockInventory.LastStockMovementId);
        //    purchaseReturnDetail.Save();
        //    stockMovementLedger = null;
        //    issueHeader = null;
        //    return stockInventory.StockInventoryId;

        //}

        //public Int32 Update(StockConversionDetail wholesaleToRetail, Stock stock, stockConversion wholesaleToRetailHeader, Int32 transactionId, XPCollection stockInvList, Object retailPrice, Object wholesalePrice, Object packageId, Object tag, Int32 warehouseId, Boolean isGiveaway, Boolean storeAsPacked)
        //{
        //    Decimal nAverageCost = 0;
        //    StockMovementLedger stockMovementLedger = new StockMovementLedger();
        //    StockInventory stockInv = null;
        //    //Test if already present in stock inventory
        //    if (stockInvList.Count == 0) //If not yet present
        //    {
        //        this.StockId = Convert.ToInt32(wholesaleToRetail.InStockId);
        //        this.OnHand = Convert.ToDecimal(wholesaleToRetail.QuantityIn);
        //        this.UnitCost = Convert.ToDecimal(wholesaleToRetail.InUnitCost);
        //        this.IsConsigned = false; //wholesaleToRetailHeader.IsConsignment;
        //        nAverageCost = Convert.ToDecimal(wholesaleToRetail.InUnitCost);
        //        if (wholesalePrice != null)
        //        {
        //            this.WholesalePrice = Convert.ToDecimal(wholesalePrice);
        //        }
        //        if (retailPrice != null)
        //        {
        //            this.RetailPrice = Convert.ToDecimal(retailPrice);
        //        }
        //        this.WarehouseId = warehouseId;
        //        //if (storeAsPacked)
        //        //{
        //        //    if (packageId != null)
        //        //    {
        //        this.PackageId = Convert.ToInt32(packageId);
        //        //    }
        //        //}
        //        if (tag != null)
        //        {
        //            if (!Convert.ToBoolean(this.IsConsigned))
        //            {
        //                this.Tag = tag as String;
        //            }
        //        }
        //        this.IsOnline = true;
        //        this.Save();
        //        this.Reload();

        //        stockInv = this;

        //    }
        //    else  //elseif already present in stock inventory
        //    {
        //        foreach (StockInventory stockInventory in stockInvList)
        //        {
        //            Decimal nValuation = 0;

        //            nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);

        //            if (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(wholesaleToRetail.QuantityIn) > 0)
        //                nAverageCost = (nValuation + Convert.ToDecimal(wholesaleToRetail.InTotalCost)) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(wholesaleToRetail.QuantityIn));
        //            else
        //                nAverageCost = 0;
        //            if (stock.CostingMethod != null)
        //            {
        //                if (stock.CostingMethod == "Average")
        //                {
        //                    stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
        //                }
        //                else if (stock.CostingMethod == "FIFO")
        //                {

        //                }
        //                else if (stock.CostingMethod == "LIFO")
        //                {
        //                    stockInventory.UnitCost = wholesaleToRetail.InUnitCost;
        //                }
        //                else //If individual discrete
        //                {
        //                    stockInventory.UnitCost = wholesaleToRetail.InUnitCost;
        //                }

        //            }
        //            else //default to Average Costing if no costing method specified
        //            {
        //                stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
        //            }
        //            stockInventory.OnHand += Convert.ToDecimal(wholesaleToRetail.QuantityIn);
        //            stockInventory.IsOnline = true;
        //            stockInventory.Save();
        //            stockInventory.Reload();

        //            stockInv = stockInventory;
        //        }
        //    }
        //    stockInv.LastStockMovementId = stockMovementLedger.Append(wholesaleToRetail, stockInv, wholesaleToRetailHeader.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));

        //    stockInv.Save();
        //    stockInv.Reload();
        //    wholesaleToRetail.StockMovementId = stockInv.LastStockMovementId;
        //    wholesaleToRetail.Save();
        //    wholesaleToRetail.Reload();
        //    stockMovementLedger = null;
        //    return stockInv.StockInventoryId;


        //}

        //public Int32 Update(StockConversionDetail storeStockDetail, Stock stock, stockConversion storeStockHeader)
        //{
        //    Decimal nAverageCost = 0;
        //    StockInventory stockInventory = this;
        //    StockMovementLedger stockMovementLedger = new StockMovementLedger();

        //    //Test if already present in stock inventory
        //    {
        //        stockInventory = this.Load(Convert.ToInt32(storeStockDetail.InventoryId));
        //        Decimal nValuation = 0;
        //        if (stockInventory != null)
        //        {
        //            if (stockInventory.LastStockMovementId != null)
        //            {
        //                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
        //                if (stockMovementLedger != null)
        //                    nAverageCost = stockMovementLedger.AverageCost;
        //                else
        //                {
        //                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
        //                    if ((Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(storeStockDetail.QuantityOut) > 0))
        //                    {
        //                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(storeStockDetail.QuantityOut));
        //                    }
        //                }
        //                stockMovementLedger = new StockMovementLedger();
        //            }
        //            else
        //            {
        //                nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
        //                if ((Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(storeStockDetail.QuantityOut) > 0))
        //                {
        //                    nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(storeStockDetail.QuantityOut));
        //                }
        //            }

        //            stockInventory.OnHand -= Convert.ToDecimal(storeStockDetail.QuantityOut);
        //            if ((stockInventory.UnitCost == 0 && storeStockDetail.UnitCost > 0))
        //            {
        //                stockInventory.UnitCost = storeStockDetail.UnitCost;
        //            }
        //            //if ((stockInventory.RetailPrice == 0 && wholesaleToRetail.UnitPrice > 0))
        //            //{
        //            //    stockInventory.RetailPrice = wholesaleToRetail.UnitPrice;
        //            //}

        //            stockInventory.Save();
        //           // stockInventory.Reload();

        //        }
        //    }
        //    stockInventory.LastStockMovementId = stockMovementLedger.Append(storeStockDetail, this as StockInventory, storeStockHeader, Convert.ToDecimal(nAverageCost));
        //    stockInventory.Save();
        //    stockInventory.Reload();
        //    storeStockDetail.StockMovementId = stockInventory.LastStockMovementId;
        //    storeStockDetail.Save();
        //    storeStockDetail.Reload();
        //    stockMovementLedger = null;
        //    storeStockHeader = null;
        //    return stockInventory.StockInventoryId;


        //}

        public Int32 Update(StockBeginningBalanceDetail stockReceiptDetail, Stock stock, StockBeginningBalanceHeader stockReceipt, Int32 transactionId, XPCollection stockInvList, Object retailPrice, Object wholesalePrice, Object packageId, Object tag, Int32 warehouseId, Boolean isGiveaway, Boolean storeAsPacked)
        {
            Decimal nAverageCost = 0;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockInventory stockInv = null;
            //Test if already present in stock inventory
            if (stockInvList.Count == 0) //If not yet present
            {
                this.StockId = Convert.ToInt32(stockReceiptDetail.StockId);
                this.OnHand = Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                if (stockReceiptDetail.UnitCost > 0)
                    this.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCost);

                this.IsConsigned = stockReceipt.IsConsignment;
                if (Convert.ToBoolean(this.IsConsigned))
                {
                    Provider provider = new Provider();
                    provider = provider.Load(Convert.ToInt32(stockReceipt.ProviderId));
                    this.Tag = Convert.ToString(stockReceiptDetail.StockBeginningBalanceDetailId).Trim() + "-" + provider.ProviderName.PadRight(5);
                }
                nAverageCost = Convert.ToDecimal(stockReceiptDetail.UnitCost);
                if (wholesalePrice != null)
                {
                    this.WholesalePrice = Convert.ToDecimal(wholesalePrice);
                }
                if (retailPrice != null)
                {
                    this.RetailPrice = Convert.ToDecimal(retailPrice);
                }
                this.WarehouseId = warehouseId;
                if (storeAsPacked)
                {
                    if (packageId != null)
                    {
                        this.PackageId = Convert.ToInt32(packageId);
                    }
                }
                else
                {

                    this.PackageId = stock.PackageId;

                }
                if (tag != null)
                {
                    if (!Convert.ToBoolean(this.IsConsigned))
                    {
                        this.Tag = tag as String;
                    }
                }
                this.IsOnline = true;
                this.Save();
                this.Reload();
                stockInv = this;

            }
            else  //elseif already present in stock inventory
            {
                foreach (StockInventory stockInventory in stockInvList)
                {
                    Decimal nValuation = 0;

                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(stockReceiptDetail.QuantityIn) > 0)
                        nAverageCost = (nValuation + Convert.ToDecimal(stockReceiptDetail.TotalCost)) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(stockReceiptDetail.QuantityIn));
                    if (stock.CostingMethod != null)
                    {
                        if (stock.CostingMethod == "Average")
                        {
                            stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                        }
                        else if (stock.CostingMethod == "FIFO")
                        {

                        }
                        else if (stock.CostingMethod == "LIFO")
                        {
                            stockInventory.UnitCost = stockReceiptDetail.UnitCost;
                        }
                        else //If individual discrete
                        {
                            stockInventory.UnitCost = stockReceiptDetail.UnitCost;
                        }

                    }
                    else //default to Average Costing if no costing method specified
                    {
                        stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                    }
                    stockInventory.OnHand += Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                    stockInventory.IsOnline = true;
                    stockInventory.Save();
                    stockInventory.Reload();

                    stockInv = stockInventory;
                }
            }

            if (stockReceiptDetail.StockMovementId != null)
            {
                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockReceiptDetail.StockMovementId));
                stockMovementLedger.Edit(stockReceiptDetail, stockInv, stockReceipt.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));
                stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);

            }
            else
            {
                stockInv.LastStockMovementId = stockMovementLedger.Append(stockReceiptDetail, stockInv, stockReceipt.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));
                if (!stockInv.IsActive)
                    stockInv.IsActive = true;
                stockInv.IsOnline = true;
                stockInv.Save();
                stockInv.Reload();
                stockReceiptDetail.StockMovementId = stockInv.LastStockMovementId;
                stockReceiptDetail.Save();
                stockReceiptDetail.Reload();
            }
            //stockMovementLedger = null;
            return stockInv.StockInventoryId;


        }

        public Int32 Update(SalesDetail salesDetail, Stock stock, StockReceipt stockReceipt, Int32 transactionId, XPCollection stockInvList, Object retailPrice, Object wholesalePrice, Object packageId, Object tag, Int32 warehouseId, Boolean isGiveaway, Boolean storeAsPacked)
        {
            Decimal nAverageCost = 0;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockInventory stockInv = null;
            {
                foreach (StockInventory stockInventory in stockInvList)
                {
                    Decimal nValuation = 0;

                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    nAverageCost = (nValuation + Convert.ToDecimal(salesDetail.TotalCost)) / (Convert.ToDecimal(stockInventory.OnHand) + Convert.ToDecimal(salesDetail.Quantity));
                    if (stock.CostingMethod != null)
                    {
                        if (stock.CostingMethod == "Average")
                        {
                            stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                        }
                        else if (stock.CostingMethod == "FIFO")
                        {

                        }
                        else if (stock.CostingMethod == "LIFO")
                        {
                            stockInventory.UnitCost = salesDetail.UnitCost;
                        }
                        else //If individual discrete
                        {
                            stockInventory.UnitCost = salesDetail.UnitCost;
                        }

                    }
                    else //default to Average Costing if no costing method specified
                    {
                        stockInventory.UnitCost = Convert.ToDecimal(nAverageCost);
                    }
                    stockInventory.OnHand += Convert.ToDecimal(salesDetail.Quantity);
                    stockInventory.Save();
                    stockInventory.Reload();

                    stockInv = stockInventory;
                }
            }
            stockInv.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInv, stockReceipt.DocumentId, Convert.ToInt32(transactionId), Convert.ToDecimal(nAverageCost));
            stockInv.Save();
            stockInv.Reload();
            salesDetail.StockMovementId = stockInv.LastStockMovementId;
            salesDetail.Save();
            salesDetail.Reload();
            stockMovementLedger = null;
            return stockInv.StockInventoryId;


        }


        public Int32 Update(PurchaseReturnDetail purchaseReturnDetail, Stock stock, PurchaseReturn purchaseReturnHeader)
        {
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockMovementLedger associatedStockMovementLedger = null;
            if (purchaseReturnDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(purchaseReturnDetail.StockMovementId));
                if (associatedStockMovementLedger != null)
                    stockInventory = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
            }

            if (associatedStockMovementLedger == null || purchaseReturnDetail.StockMovementId == null)//Test if already present in stock inventory
            {
                stockInventory = this.Load(Convert.ToInt32(purchaseReturnDetail.StockInventoryId));
            }

            Decimal nValuation = 0;
            nOldQuantity = stockInventory.OnHand;
            bool IsModified = false;
            if (stockInventory.LastStockMovementId != null)
                if (stockInventory.LastStockMovementId > 0)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                    if (stockMovementLedger != null)
                        nAverageCost = stockMovementLedger.AverageCost;
                    else
                    {
                        nAverageCost = 0;
                        IsModified = true;
                        Enterprise.Types.GeneratedTypes.XPO.StockInventoryToBeUpdated.AddToBeUpdated(stockInventory.StockInventoryId, (int)stockInventory.LastStockMovementId);
                    }
                    stockMovementLedger = new StockMovementLedger();
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(purchaseReturnDetail.Quantity) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(purchaseReturnDetail.Quantity));
                    }
                }

            stockInventory.OnHand -= Convert.ToDecimal(purchaseReturnDetail.Quantity);
            if ((stockInventory.UnitCost == 0 && purchaseReturnDetail.UnitCost > 0))
            {
                stockInventory.UnitCost = purchaseReturnDetail.UnitCost;
            }

            if ((stockInventory.RetailPrice == 0 && purchaseReturnDetail.UnitPrice > 0))
            {
                stockInventory.RetailPrice = purchaseReturnDetail.UnitPrice;
            }

            stockInventory.Save();
            stockInventory.Reload();
            if (purchaseReturnDetail.StockMovementId != null)
            {
                stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(purchaseReturnDetail.StockMovementId));
                if (stockMovementLedger != null)
                {
                    stockMovementLedger.Edit(purchaseReturnDetail, purchaseReturnHeader, stockInventory, purchaseReturnHeader.DocumentId, Convert.ToInt32(purchaseReturnHeader.TransactionId), Convert.ToDecimal(nAverageCost));
                    stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                }
            }
            if (stockMovementLedger == null || purchaseReturnDetail.StockMovementId == null)
            {
                if (stockMovementLedger == null)
                    stockMovementLedger = new StockMovementLedger();
                stockInventory.LastStockMovementId = stockMovementLedger.Append(purchaseReturnDetail, this as StockInventory, purchaseReturnHeader, Convert.ToDecimal(nAverageCost));
                stockInventory.Save();
                stockInventory.Reload();
                purchaseReturnDetail.StockMovementId = stockInventory.LastStockMovementId;
                purchaseReturnDetail.Save();
                purchaseReturnDetail.Reload();
            }
            stockMovementLedger = null;
            purchaseReturnHeader = null;
            return stockInventory.StockInventoryId;
        }



        #endregion #Update"


        public StockInventory InitInventoryItem(Stock stock, int warehouseId, XPCollection inventoryList, decimal retailPrice = 0, Object wholesalePrice = null, Object packageId = null, Object tag = null, bool storeAsPacked = false, decimal UnitCost = 0, decimal? OnHand = null, decimal? averageCost = null, decimal? lastPurchaseCost = null)
        {
            Decimal nAverageCost = 0;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockInventory stockInv = null;
            var wareHouse = Warehouse.GetByWarehouseId(warehouseId);

            this.StockId = Convert.ToInt32(stock.StockId);

            if (stock.Barcode != null)
                this.Barcode = stock.Barcode;

            this.OnHand = Convert.ToDecimal(OnHand);

            // if ((this.UnitCost = 0) &&  (UnitCost > 0))
            if (UnitCost > 0)
                this.UnitCost = Convert.ToDecimal(UnitCost);

            if (retailPrice != 0)
            {
                //if (this.RetailPrice = 0 && Convert.ToDecimal(retailPrice) > 0)
                this.RetailPrice = Convert.ToDecimal(retailPrice);
            }

            if (averageCost != null)
                this.AverageCost = Convert.ToDecimal(averageCost);
            if (lastPurchaseCost != null)
                this.LastPurchaseCost = Convert.ToDecimal(lastPurchaseCost);
            this.IsConsigned = false;

            // nAverageCost = Convert.ToDecimal(0);
            if (inventoryList != null)
            {
                if (inventoryList.Count == 0)
                {

                    if (wholesalePrice != null)
                    {
                        this.WholesalePrice = Convert.ToDecimal(wholesalePrice);
                    }

                    if (retailPrice != 0)
                    {
                        this.RetailPrice = Convert.ToDecimal(retailPrice);
                    }
                    this.WarehouseId = warehouseId;
                    this.HostBranchId = wareHouse.HostBranchId;
                    if (storeAsPacked)
                    {
                        if (packageId != null)
                        {
                            this.PackageId = Convert.ToInt32(packageId);
                        }
                    }
                    else
                    {
                        if (stock.PackageId == 0 || stock.PackageId == null)
                        {
                            Package pack = new Package();
                            pack = pack.GetByUnitOfMeasureAndContents(stock.UnitOfMeasure, 1, true);
                            this.PackageId = pack.PackageId;
                        }
                        else
                            this.PackageId = stock.PackageId;

                    }
                    if (tag != null)
                    {
                        if (!Convert.ToBoolean(this.IsConsigned))
                        {
                            this.Tag = tag as String;
                        }
                    }
                    if (OnHand > 0)
                        this.IsOnline = true;

                    this.Save();
                    this.Reload();
                }
                else
                {
                    this.Save();
                    this.Reload();
                }
            }
            else
            {

                if (wholesalePrice != null)
                {
                    this.WholesalePrice = Convert.ToDecimal(wholesalePrice);
                }

                if (retailPrice != 0)
                {
                    this.RetailPrice = Convert.ToDecimal(retailPrice);
                }
                this.WarehouseId = warehouseId;
                this.HostBranchId = wareHouse.HostBranchId;

                if (storeAsPacked)
                {
                    if (packageId != null)
                    {
                        this.PackageId = Convert.ToInt32(packageId);
                    }
                }
                else
                {
                    if (stock.PackageId == 0 || stock.PackageId == null)
                    {
                        Package pack = new Package();
                        pack = pack.GetByUnitOfMeasureAndContents(stock.UnitOfMeasure, 1, true);
                        this.PackageId = pack.PackageId;
                    }
                    else
                        this.PackageId = stock.PackageId;

                }
                if (tag != null)
                {
                    if (!Convert.ToBoolean(this.IsConsigned))
                    {
                        this.Tag = tag as String;
                    }
                }
                if (OnHand > 0)
                    this.IsOnline = true;

                this.Save();
                this.Reload();

            }
            
            stockInv = this;

            return this;
        }
        public StockInventory InitInventoryItem(Stock stock, int warehouseId, bool IsNew, Object retailPrice = null, Object wholesalePrice = null, Object packageId = null, Object tag = null, bool storeAsPacked = false, decimal UnitCost = 0, decimal OnHand = 0, decimal averageCost = 0)
        {
            Decimal nAverageCost = 0;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockInventory stockInv = null;
            var wareHouse = Warehouse.GetByWarehouseId(warehouseId);



            this.StockId = Convert.ToInt32(stock.StockId);
            if (stock.Barcode != null)
                this.Barcode = stock.Barcode;
            this.OnHand = Convert.ToDecimal(OnHand);
            this.UnitCost = Convert.ToDecimal(UnitCost);

            this.IsConsigned = false;

            this.AverageCost = Convert.ToDecimal(averageCost);

            if (IsNew)
            {
                if (wholesalePrice != null)
                {
                    this.WholesalePrice = Convert.ToDecimal(wholesalePrice);
                }
                if (retailPrice != null)
                {
                    this.RetailPrice = Convert.ToDecimal(retailPrice);
                }
                this.WarehouseId = warehouseId;
                this.HostBranchId = wareHouse.HostBranchId;
                if (storeAsPacked)
                {
                    if (packageId != null)
                    {
                        this.PackageId = Convert.ToInt32(packageId);
                    }
                }
                else
                {
                    if (stock.PackageId == 0 || stock.PackageId == null)
                    {
                        Package pack = new Package();
                        pack = pack.GetByUnitOfMeasureAndContents(stock.UnitOfMeasure, 1, true);
                        this.PackageId = pack.PackageId;
                    }
                    else
                        this.PackageId = stock.PackageId;

                }
                if (tag != null)
                {
                    if (!Convert.ToBoolean(this.IsConsigned))
                    {
                        this.Tag = tag as String;
                    }
                }

                if (OnHand > 0)
                    this.IsOnline = true;
                this.Save();
                this.Reload();
            }
            stockInv = this;


            return this;


        }


        #region "Change"
        public Int32 Change(SalesDetail salesDetailDifference, Stock stock, SalesHeader salesHeader, SalesDetail newSalesItemEntry, Session session)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(session);

            //Test if already present in stock inventory

            stockInventory = this.Load(Convert.ToInt32(salesDetailDifference.InventoryId));
            Decimal nValuation = 0;
            if (stockInventory.LastStockMovementId != null)
            {
                //get last averageCost
                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockInventory.LastStockMovementId), session);
                nAverageCost = stockMovementLedger.AverageCost;
                stockMovementLedger = new StockMovementLedger(session);
            }
            else
            {
                nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                {
                    nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                }
            }

            stockInventory.OnHand += Convert.ToDecimal(salesDetailDifference.Quantity);
            if ((stockInventory.UnitCost == 0 && salesDetailDifference.UnitCost > 0))
            {
                stockInventory.UnitCost += salesDetailDifference.UnitCost;
            }
            else if ((stockInventory.RetailPrice == 0 && salesDetailDifference.UnitPrice > 0))
            {
                stockInventory.RetailPrice += salesDetailDifference.UnitPrice;
            }
            else
                stockInventory.UnitCost = nAverageCost;

            stockInventory.Save();
            stockInventory.Reload();

            stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(salesDetailDifference.StockMovementId), session: session);
          
            if (stockMovementLedger != null)
                stockMovementLedger.EditEntry(newSalesItemEntry);

            //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
            //stockInventory.Save();

            stockMovementLedger = null;
            salesHeader = null;
            return stockInventory.StockInventoryId;


        }

        public int? Change(StockIssuanceDetail stockIssuanceDetail, Stock stock, StockIssuance issuanceHeader, StockIssuanceDetail newIssuanceItemEntry)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();

            //Test if already present in stock inventory
            if (stockIssuanceDetail.StockMovementId != null)
            {
                stockInventory = this.Load(Convert.ToInt32(stockIssuanceDetail.InventoryId));
                Decimal nValuation = 0;
                if (stockInventory.LastStockMovementId != null)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                    nAverageCost = stockMovementLedger.AverageCost;
                    stockMovementLedger = new StockMovementLedger();
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                }

                stockInventory.OnHand -= Convert.ToDecimal(stockIssuanceDetail.Quantity);
                if ((stockInventory.UnitCost == 0 && stockIssuanceDetail.UnitCost > 0))
                {
                    stockInventory.UnitCost += stockIssuanceDetail.UnitCost;
                }
                else if ((stockInventory.RetailPrice == 0 && stockIssuanceDetail.UnitPrice > 0))
                {
                    stockInventory.RetailPrice += stockIssuanceDetail.UnitPrice;
                }
                else
                    stockInventory.UnitCost = nAverageCost;

                stockInventory.Save();
                stockInventory.Reload();

                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(newIssuanceItemEntry.StockMovementId));//.(issuanceHeader.DocumentId, stockInventory.StockInventoryId);
                stockMovementLedger.EditEntry(newIssuanceItemEntry);
                //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
                //stockInventory.Save();
                stockMovementLedger = null;
                issuanceHeader = null;
                return stockInventory.StockInventoryId;

            }
            else
                return null;
        }

        public int? Change(DeliveryDetail stockIssuanceDetail, Stock stock, Delivery issuanceHeader, DeliveryDetail newIssuanceItemEntry)
        {
            Decimal nAverageCost = 0;
            this.Reload();
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();

            //Test if already present in stock inventory
            if (stockIssuanceDetail.StockMovementId != null)
            {
                stockInventory = this.Load(Convert.ToInt32(stockIssuanceDetail.InventoryId));
                Decimal nValuation = 0;
                if (stockInventory.LastStockMovementId != null)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                    nAverageCost = stockMovementLedger.AverageCost;
                    stockMovementLedger = new StockMovementLedger();
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                }

                stockInventory.OnHand -= Convert.ToDecimal(stockIssuanceDetail.Quantity);
                if ((stockInventory.UnitCost == 0 && stockIssuanceDetail.UnitCost > 0))
                {
                    stockInventory.UnitCost += stockIssuanceDetail.UnitCost;
                }
                else if ((stockInventory.RetailPrice == 0 && stockIssuanceDetail.UnitPrice > 0))
                {
                    stockInventory.RetailPrice += stockIssuanceDetail.UnitPrice;
                }
                else
                    stockInventory.UnitCost = nAverageCost;

                stockInventory.Save();
                stockInventory.Reload();

                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(newIssuanceItemEntry.StockMovementId));//.(issuanceHeader.DocumentId, stockInventory.StockInventoryId);
                if (stockMovementLedger != null)
                    stockMovementLedger.EditEntry(newIssuanceItemEntry);
                //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
                //stockInventory.Save();
                stockMovementLedger = null;
                issuanceHeader = null;
                return stockInventory.StockInventoryId;

            }
            else
                return null;
        }

        public int? Change(StockReceiptDetail stockReceiptDetail, Stock stock, StockReceipt stockReceiptHeader, StockReceiptDetail newStockReceiptItemEntry)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger lastStockMovementLedger = null;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);

            bool IsEditOk = false;
            if (stockReceiptDetail.StockMovementId != null)
            {
                //Test if already present in stock inventory
                // if (this.StockInventoryId!=stockReceiptDetail.InventoryId)
                //     if 
                //    stockInventory = this.Load(Convert.ToInt32(stockReceiptDetail.InventoryId));

                decimal nValuation = 0;
                if (newStockReceiptItemEntry.StockMovementId != null)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(newStockReceiptItemEntry.StockMovementId));

                    if (stockMovementLedger == null)
                        nAverageCost = Convert.ToDecimal(newStockReceiptItemEntry.UnitCostTaxIncluded);
                    else
                    {
                        if (this.LastStockMovementId == stockMovementLedger.StockMovementId)
                        {
                            IsEditOk = true; //GetAll edit if lastentry

                            nAverageCost = stockMovementLedger.AverageCost;

                            if (stockMovementLedger.LastStockMovementId != null)
                                if (stockMovementLedger.LastStockMovementId > 0)
                                {
                                    lastStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockMovementLedger.LastStockMovementId), this.Session);
                                    if (lastStockMovementLedger.AdjustedAverageCost != null)
                                    {
                                        if (lastStockMovementLedger.AdjustedAverageCost > 0)
                                            nAverageCost = Convert.ToDecimal(lastStockMovementLedger.AdjustedAverageCost);
                                    }
                                    else
                                    {
                                        if (lastStockMovementLedger.AverageCost > 0)
                                            nAverageCost = lastStockMovementLedger.AverageCost;
                                    }
                                }
                        }
                    }
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                    //decimal nAddedCost = 0;
                }

                if (IsEditOk)
                {
                    this.OnHand += Convert.ToDecimal(stockReceiptDetail.QuantityIn);

                    if ((stockInventory.UnitCost == 0 && stockReceiptDetail.UnitCostTaxIncluded > 0))
                    {
                        stockInventory.UnitCost += Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);
                    }
                    //else if ((stockInventory.RetailPrice == 0 && stockReceiptDetail.UnitPrice > 0))
                    //{
                    //    stockInventory.RetailPrice += stockReceiptDetail.UnitPrice;
                    //}
                    else
                        this.UnitCost = nAverageCost;

                    decimal nAddedCost = 0;

                    nAddedCost = newStockReceiptItemEntry.FreightCharge > 0 ? newStockReceiptItemEntry.FreightCharge : 0;

                    if (newStockReceiptItemEntry.QuantityIn > 0)
                        this.AddedCost = nAddedCost / Convert.ToDecimal(newStockReceiptItemEntry.QuantityIn);
                    //nAverageCost = (nValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockReceiptDetail.QuantityIn));

                    var totalValuation = Convert.ToDecimal(newStockReceiptItemEntry.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost);

                    if (lastStockMovementLedger != null)
                        totalValuation += (lastStockMovementLedger.EndingBalance * lastStockMovementLedger.AverageCost);
                    if (this.OnHand > 0)
                        nAverageCost = Math.Round(totalValuation / Convert.ToDecimal(this.OnHand), 2);

                    // decimal addedUnitCost = stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / (decimal)stockReceiptDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;

                    if (!this.ExpiryDate.Equals(stockReceiptDetail.ExpiryDate))
                    {
                        this.ExpiryDate = stockReceiptDetail.ExpiryDate;
                    }
                    this.Save();
                    this.Reload();
                }

                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(newStockReceiptItemEntry.StockMovementId), session: this.Session);//.(issuanceHeader.DocumentId, stockInventory.StockInventoryId);
           
                if (stockMovementLedger.PackageId != stockInventory.PackageId)
                    stockMovementLedger.PackageId = (stockInventory.PackageId!=null? (int)stockInventory.PackageId : 0) ;
                if (stockMovementLedger.WarehouseId == null)
                    stockMovementLedger.WarehouseId = stockInventory.WarehouseId;
                
                stockMovementLedger.EditEntry(stockReceiptDetail);
                //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
                //stockInventory.Save();
                stockMovementLedger = null;
                stockReceiptHeader = null;
                return this.StockInventoryId;

            }


            return null;

        }

        public int? Change(StockReceiptDetail stockReceiptDetail, Stock stock, StockReceipt stockReceiptHeader)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger lastStockMovementLedger = null;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);

            bool IsEditOk = false;
            if (stockReceiptDetail.StockMovementId != null)
            {
                //Test if already present in stock inventory
                // if (this.StockInventoryId!=stockReceiptDetail.InventoryId)
                //     if 
                //    stockInventory = this.Load(Convert.ToInt32(stockReceiptDetail.InventoryId));

                decimal nValuation = 0;
                if (stockReceiptDetail.StockMovementId != null)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockReceiptDetail.StockMovementId));

                    if (stockMovementLedger == null)
                        nAverageCost = Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);
                    else
                    {
                        if (this.LastStockMovementId == stockMovementLedger.StockMovementId)
                        {
                            IsEditOk = true; //GetAll edit if lastentry

                            nAverageCost = stockMovementLedger.AverageCost;

                            if (stockMovementLedger.LastStockMovementId != null)
                                if (stockMovementLedger.LastStockMovementId > 0)
                                {
                                    lastStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockMovementLedger.LastStockMovementId), this.Session);
                                    if (lastStockMovementLedger.AdjustedAverageCost != null)
                                    {
                                        if (lastStockMovementLedger.AdjustedAverageCost > 0)
                                            nAverageCost = Convert.ToDecimal(lastStockMovementLedger.AdjustedAverageCost);
                                    }
                                    else
                                    {
                                        if (lastStockMovementLedger.AverageCost > 0)
                                            nAverageCost = lastStockMovementLedger.AverageCost;
                                    }
                                }
                        }
                    }
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                    //decimal nAddedCost = 0;
                }

                if (IsEditOk)
                {
                    this.OnHand += Convert.ToDecimal(stockReceiptDetail.QuantityIn);

                    if ((stockInventory.UnitCost == 0 && stockReceiptDetail.UnitCostTaxIncluded > 0))
                    {
                        stockInventory.UnitCost += Convert.ToDecimal(stockReceiptDetail.UnitCostTaxIncluded);
                    }
                    //else if ((stockInventory.RetailPrice == 0 && stockReceiptDetail.UnitPrice > 0))
                    //{
                    //    stockInventory.RetailPrice += stockReceiptDetail.UnitPrice;
                    //}
                    else
                        this.UnitCost = nAverageCost;

                    decimal nAddedCost = 0;

                    nAddedCost = stockReceiptDetail.FreightCharge > 0 ? stockReceiptDetail.FreightCharge : 0;

                    if (stockReceiptDetail.QuantityIn > 0)
                        this.AddedCost = nAddedCost / Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                    //nAverageCost = (nValuation + Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockReceiptDetail.QuantityIn));

                    var totalValuation = Convert.ToDecimal(stockReceiptDetail.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost);

                    if (lastStockMovementLedger != null)
                        totalValuation += (lastStockMovementLedger.EndingBalance * lastStockMovementLedger.AverageCost);

                    nAverageCost = Math.Round(totalValuation / Convert.ToDecimal(this.OnHand), 2);



                    // decimal addedUnitCost = stockReceiptDetail.FreightCharge > 0 ? Math.Round(stockReceiptDetail.FreightCharge / (decimal)stockReceiptDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;



                    this.Save();
                    this.Reload();
                }

                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId), session: this.Session);//.(issuanceHeader.DocumentId, stockInventory.StockInventoryId);
                stockMovementLedger.EditEntry(stockReceiptDetail);
                //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
                //stockInventory.Save();
                stockMovementLedger = null;
                stockReceiptHeader = null;
                return this.StockInventoryId;

            }

            return null;

        }

    public int? Change(StockConversionInDetail stockConversionInDetail, Stock stock, StockConversion stockConversion, StockConversionInDetail newStockConversionItemEntry)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger lastStockMovementLedger = null;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);

            bool IsEditOk = false;
            if (stockConversionInDetail.StockMovementId != null)
            {
                //Test if already present in stock inventory
                // if (this.StockInventoryId!=stockConversionInDetail.InventoryId)
                //     if 
                //    stockInventory = this.Load(Convert.ToInt32(stockConversionInDetail.InventoryId));

                decimal nValuation = 0;
                if (newStockConversionItemEntry.StockMovementId != null)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(newStockConversionItemEntry.StockMovementId));

                    if (stockMovementLedger == null)
                        nAverageCost = Convert.ToDecimal(newStockConversionItemEntry.UnitCostTaxIncluded);
                    else
                    {
                        if (this.LastStockMovementId == stockMovementLedger.StockMovementId)
                        {
                            IsEditOk = true; //GetAll edit if lastentry

                            nAverageCost = stockMovementLedger.AverageCost;

                            if (stockMovementLedger.LastStockMovementId != null)
                                if (stockMovementLedger.LastStockMovementId > 0)
                                {
                                    lastStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockMovementLedger.LastStockMovementId), this.Session);
                                    if (lastStockMovementLedger.AdjustedAverageCost != null)
                                    {
                                        if (lastStockMovementLedger.AdjustedAverageCost > 0)
                                            nAverageCost = Convert.ToDecimal(lastStockMovementLedger.AdjustedAverageCost);
                                    }
                                    else
                                    {
                                        if (lastStockMovementLedger.AverageCost > 0)
                                            nAverageCost = lastStockMovementLedger.AverageCost;
                                    }
                                }
                        }
                    }
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                    //decimal nAddedCost = 0;
                }

                if (IsEditOk)
                {
                    this.OnHand += Convert.ToDecimal(stockConversionInDetail.QuantityIn);

                    if ((stockInventory.UnitCost == 0 && stockConversionInDetail.UnitCostTaxIncluded > 0))
                    {
                        stockInventory.UnitCost += Convert.ToDecimal(stockConversionInDetail.UnitCostTaxIncluded);
                    }
                    //else if ((stockInventory.RetailPrice == 0 && stockConversionInDetail.UnitPrice > 0))
                    //{
                    //    stockInventory.RetailPrice += stockConversionInDetail.UnitPrice;
                    //}
                    else
                        this.UnitCost = nAverageCost;

                    decimal nAddedCost = 0;

                    nAddedCost = newStockConversionItemEntry.FreightCharge > 0 ? newStockConversionItemEntry.FreightCharge : 0;

                    if (newStockConversionItemEntry.QuantityIn > 0)
                        this.AddedCost = nAddedCost / Convert.ToDecimal(newStockConversionItemEntry.QuantityIn);
                    //nAverageCost = (nValuation + Convert.ToDecimal(stockConversionInDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockConversionInDetail.QuantityIn));

                    var totalValuation = Convert.ToDecimal(newStockConversionItemEntry.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost);

                    if (lastStockMovementLedger != null)
                        totalValuation += (lastStockMovementLedger.EndingBalance * lastStockMovementLedger.AverageCost);
                    if (this.OnHand > 0)
                        nAverageCost = Math.Round(totalValuation / Convert.ToDecimal(this.OnHand), 2);

                    // decimal addedUnitCost = stockConversionInDetail.FreightCharge > 0 ? Math.Round(stockConversionInDetail.FreightCharge / (decimal)stockConversionInDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;

                    if (!this.ExpiryDate.Equals(stockConversionInDetail.ExpiryDate))
                    {
                        this.ExpiryDate = stockConversionInDetail.ExpiryDate;
                    }
                    this.Save();
                    this.Reload();
                }

                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(newStockConversionItemEntry.StockMovementId), session: this.Session);//.(issuanceHeader.DocumentId, stockInventory.StockInventoryId);
           
                if (stockMovementLedger.PackageId != stockInventory.PackageId)
                    stockMovementLedger.PackageId = (stockInventory.PackageId!=null? (int)stockInventory.PackageId : 0) ;
                if (stockMovementLedger.WarehouseId == null)
                    stockMovementLedger.WarehouseId = stockInventory.WarehouseId;
                
                stockMovementLedger.EditEntry(stockConversionInDetail);
                //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
                //stockInventory.Save();
                stockMovementLedger = null;
                stockConversion = null;
                return this.StockInventoryId;

            }


            return null;

        }

        public int? Change(StockConversionInDetail stockConversionInDetail, Stock stock, StockConversion stockConversion)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger lastStockMovementLedger = null;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);

            bool IsEditOk = false;
            if (stockConversionInDetail.StockMovementId != null)
            {
                //Test if already present in stock inventory
                // if (this.StockInventoryId!=stockConversionInDetail.InventoryId)
                //     if 
                //    stockInventory = this.Load(Convert.ToInt32(stockConversionInDetail.InventoryId));

                decimal nValuation = 0;
                if (stockConversionInDetail.StockMovementId != null)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockConversionInDetail.StockMovementId));

                    if (stockMovementLedger == null)
                        nAverageCost = Convert.ToDecimal(stockConversionInDetail.UnitCostTaxIncluded);
                    else
                    {
                        if (this.LastStockMovementId == stockMovementLedger.StockMovementId)
                        {
                            IsEditOk = true; //GetAll edit if lastentry

                            nAverageCost = stockMovementLedger.AverageCost;

                            if (stockMovementLedger.LastStockMovementId != null)
                                if (stockMovementLedger.LastStockMovementId > 0)
                                {
                                    lastStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockMovementLedger.LastStockMovementId), this.Session);
                                    if (lastStockMovementLedger.AdjustedAverageCost != null)
                                    {
                                        if (lastStockMovementLedger.AdjustedAverageCost > 0)
                                            nAverageCost = Convert.ToDecimal(lastStockMovementLedger.AdjustedAverageCost);
                                    }
                                    else
                                    {
                                        if (lastStockMovementLedger.AverageCost > 0)
                                            nAverageCost = lastStockMovementLedger.AverageCost;
                                    }
                                }
                        }
                    }
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                    //decimal nAddedCost = 0;
                }

                if (IsEditOk)
                {
                    this.OnHand += Convert.ToDecimal(stockConversionInDetail.QuantityIn);

                    if ((stockInventory.UnitCost == 0 && stockConversionInDetail.UnitCostTaxIncluded > 0))
                    {
                        stockInventory.UnitCost += Convert.ToDecimal(stockConversionInDetail.UnitCostTaxIncluded);
                    }
                    //else if ((stockInventory.RetailPrice == 0 && stockConversionInDetail.UnitPrice > 0))
                    //{
                    //    stockInventory.RetailPrice += stockConversionInDetail.UnitPrice;
                    //}
                    else
                        this.UnitCost = nAverageCost;

                    decimal nAddedCost = 0;

                    nAddedCost = stockConversionInDetail.FreightCharge > 0 ? stockConversionInDetail.FreightCharge : 0;

                    if (stockConversionInDetail.QuantityIn > 0)
                        this.AddedCost = nAddedCost / Convert.ToDecimal(stockConversionInDetail.QuantityIn);
                    //nAverageCost = (nValuation + Convert.ToDecimal(stockConversionInDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(stockConversionInDetail.QuantityIn));

                    var totalValuation = Convert.ToDecimal(stockConversionInDetail.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost);

                    if (lastStockMovementLedger != null)
                        totalValuation += (lastStockMovementLedger.EndingBalance * lastStockMovementLedger.AverageCost);

                    nAverageCost = Math.Round(totalValuation / Convert.ToDecimal(this.OnHand), 2);



                    // decimal addedUnitCost = stockConversionInDetail.FreightCharge > 0 ? Math.Round(stockConversionInDetail.FreightCharge / (decimal)stockConversionInDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;



                    this.Save();
                    this.Reload();
                }

                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockConversionInDetail.StockMovementId), session: this.Session);//.(issuanceHeader.DocumentId, stockInventory.StockInventoryId);
                stockMovementLedger.EditEntry(stockConversionInDetail);
                //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
                //stockInventory.Save();
                stockMovementLedger = null;
                stockConversion = null;
                return this.StockInventoryId;

            }

            return null;

        }

        public int? Change(SalesReturnDetail salesReturnDetail, Stock stock, SalesReturn salesReturnHeader, SalesReturnDetail newSalesReturnItemEntry)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger lastStockMovementLedger = null;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);

            bool IsEditOk = false;
            if (salesReturnDetail.StockMovementId != null)
            {
                //Test if already present in stock inventory
                // if (this.StockInventoryId!=salesReturnDetail.InventoryId)
                //     if 
                //    stockInventory = this.Load(Convert.ToInt32(salesReturnDetail.InventoryId));

                decimal nValuation = 0;
                if (newSalesReturnItemEntry.StockMovementId != null)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(newSalesReturnItemEntry.StockMovementId));

                    if (stockMovementLedger == null)
                        nAverageCost = Convert.ToDecimal(newSalesReturnItemEntry.UnitCostTaxIncluded);
                    else
                    {
                        if (this.LastStockMovementId == stockMovementLedger.StockMovementId)
                        {
                            IsEditOk = true; //GetAll edit if lastentry

                            nAverageCost = stockMovementLedger.AverageCost;

                            if (stockMovementLedger.LastStockMovementId != null)
                                if (stockMovementLedger.LastStockMovementId > 0)
                                {
                                    lastStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockMovementLedger.LastStockMovementId), this.Session);
                                    if (lastStockMovementLedger.AdjustedAverageCost != null)
                                    {
                                        if (lastStockMovementLedger.AdjustedAverageCost > 0)
                                            nAverageCost = Convert.ToDecimal(lastStockMovementLedger.AdjustedAverageCost);
                                    }
                                    else
                                    {
                                        if (lastStockMovementLedger.AverageCost > 0)
                                            nAverageCost = lastStockMovementLedger.AverageCost;
                                    }
                                }
                        }
                    }
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                    //decimal nAddedCost = 0;
                }

                if (IsEditOk)
                {
                    this.OnHand += Convert.ToDecimal(salesReturnDetail.QuantityIn);

                    if ((stockInventory.UnitCost == 0 && salesReturnDetail.UnitCostTaxIncluded > 0))
                    {
                        stockInventory.UnitCost += Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded);
                    }
                    //else if ((stockInventory.RetailPrice == 0 && salesReturnDetail.UnitPrice > 0))
                    //{
                    //    stockInventory.RetailPrice += salesReturnDetail.UnitPrice;
                    //}
                    else
                        this.UnitCost = nAverageCost;

                    decimal nAddedCost = 0;

                    nAddedCost = newSalesReturnItemEntry.FreightCharge > 0 ? newSalesReturnItemEntry.FreightCharge : 0;

                    if (newSalesReturnItemEntry.QuantityIn > 0)
                        this.AddedCost = nAddedCost / Convert.ToDecimal(newSalesReturnItemEntry.QuantityIn);
                    //nAverageCost = (nValuation + Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(salesReturnDetail.QuantityIn));

                    var totalValuation = Convert.ToDecimal(newSalesReturnItemEntry.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost);

                    if (lastStockMovementLedger != null)
                        totalValuation += (lastStockMovementLedger.EndingBalance * lastStockMovementLedger.AverageCost);
                    if (this.OnHand > 0)
                        nAverageCost = Math.Round(totalValuation / Convert.ToDecimal(this.OnHand), 2);

                    // decimal addedUnitCost = salesReturnDetail.FreightCharge > 0 ? Math.Round(salesReturnDetail.FreightCharge / (decimal)salesReturnDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;

                    if (!this.ExpiryDate.Equals(salesReturnDetail.ExpiryDate))
                    {
                        this.ExpiryDate = salesReturnDetail.ExpiryDate;
                    }
                    this.Save();
                    this.Reload();
                }

                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(newSalesReturnItemEntry.StockMovementId), session: this.Session);//.(issuanceHeader.DocumentId, stockInventory.StockInventoryId);

                if (stockMovementLedger.PackageId != stockInventory.PackageId)
                    stockMovementLedger.PackageId = (stockInventory.PackageId != null ? (int)stockInventory.PackageId : 0);
                if (stockMovementLedger.WarehouseId == null)
                    stockMovementLedger.WarehouseId = stockInventory.WarehouseId;

                stockMovementLedger.EditEntry(salesReturnDetail);
                //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
                //stockInventory.Save();
                stockMovementLedger = null;
                salesReturnHeader = null;
                return this.StockInventoryId;

            }


            return null;

        }

        public int? Change(SalesReturnDetail salesReturnDetail, Stock stock, SalesReturn salesReturnHeader)
        {
            Decimal nAverageCost = 0;
            StockInventory stockInventory = this;
            StockMovementLedger lastStockMovementLedger = null;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);

            bool IsEditOk = false;
            if (salesReturnDetail.StockMovementId != null)
            {
                //Test if already present in stock inventory
                // if (this.StockInventoryId!=salesReturnDetail.InventoryId)
                //     if 
                //    stockInventory = this.Load(Convert.ToInt32(salesReturnDetail.InventoryId));

                decimal nValuation = 0;
                if (salesReturnDetail.StockMovementId != null)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(salesReturnDetail.StockMovementId));

                    if (stockMovementLedger == null)
                        nAverageCost = Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded);
                    else
                    {
                        if (this.LastStockMovementId == stockMovementLedger.StockMovementId)
                        {
                            IsEditOk = true; //GetAll edit if lastentry

                            nAverageCost = stockMovementLedger.AverageCost;

                            if (stockMovementLedger.LastStockMovementId != null)
                                if (stockMovementLedger.LastStockMovementId > 0)
                                {
                                    lastStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockMovementLedger.LastStockMovementId), this.Session);
                                    if (lastStockMovementLedger.AdjustedAverageCost != null)
                                    {
                                        if (lastStockMovementLedger.AdjustedAverageCost > 0)
                                            nAverageCost = Convert.ToDecimal(lastStockMovementLedger.AdjustedAverageCost);
                                    }
                                    else
                                    {
                                        if (lastStockMovementLedger.AverageCost > 0)
                                            nAverageCost = lastStockMovementLedger.AverageCost;
                                    }
                                }
                        }
                    }
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                    //decimal nAddedCost = 0;
                }

                if (IsEditOk)
                {
                    this.OnHand += Convert.ToDecimal(salesReturnDetail.QuantityIn);

                    if ((stockInventory.UnitCost == 0 && salesReturnDetail.UnitCostTaxIncluded > 0))
                    {
                        stockInventory.UnitCost += Convert.ToDecimal(salesReturnDetail.UnitCostTaxIncluded);
                    }
                    //else if ((stockInventory.RetailPrice == 0 && salesReturnDetail.UnitPrice > 0))
                    //{
                    //    stockInventory.RetailPrice += salesReturnDetail.UnitPrice;
                    //}
                    else
                        this.UnitCost = nAverageCost;

                    decimal nAddedCost = 0;

                    nAddedCost = salesReturnDetail.FreightCharge > 0 ? salesReturnDetail.FreightCharge : 0;

                    if (salesReturnDetail.QuantityIn > 0)
                        this.AddedCost = nAddedCost / Convert.ToDecimal(salesReturnDetail.QuantityIn);
                    //nAverageCost = (nValuation + Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded + nAddedCost)) / (Convert.ToDecimal(lastMovementLedger.EndingBalance) + Convert.ToDecimal(salesReturnDetail.QuantityIn));

                    var totalValuation = Convert.ToDecimal(salesReturnDetail.TotalCostTaxIncluded) + Convert.ToDecimal(nAddedCost);

                    if (lastStockMovementLedger != null)
                        totalValuation += (lastStockMovementLedger.EndingBalance * lastStockMovementLedger.AverageCost);

                    nAverageCost = Math.Round(totalValuation / Convert.ToDecimal(this.OnHand), 2);



                    // decimal addedUnitCost = salesReturnDetail.FreightCharge > 0 ? Math.Round(salesReturnDetail.FreightCharge / (decimal)salesReturnDetail.QuantityIn, 2) : 0;

                    this.AverageCost = nAverageCost;



                    this.Save();
                    this.Reload();
                }

                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(salesReturnDetail.StockMovementId), session: this.Session);//.(issuanceHeader.DocumentId, stockInventory.StockInventoryId);
                stockMovementLedger.EditEntry(salesReturnDetail);
                //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
                //stockInventory.Save();
                stockMovementLedger = null;
                salesReturnHeader = null;
                return this.StockInventoryId;

            }

            return null;

        }

        public int? Change(PurchaseReturnDetail purchaseReturnDetail, Stock stock, PurchaseReturn purchaseReturnHeader, PurchaseReturnDetail newIssuanceItemEntry)
        {
            Decimal nAverageCost = 0;
            this.Reload();
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();

            //Test if already present in stock inventory
            if (purchaseReturnDetail.StockMovementId != null)
            {
                stockInventory = this.Load(Convert.ToInt32(purchaseReturnDetail.StockInventoryId));
                Decimal nValuation = 0;
                if (stockInventory.LastStockMovementId != null)
                {
                    stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                    nAverageCost = stockMovementLedger.AverageCost;
                    stockMovementLedger = new StockMovementLedger();
                }
                else
                {
                    nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                    if ((Convert.ToDecimal(stockInventory.OnHand) > 0))
                    {
                        nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand));
                    }
                }

                stockInventory.OnHand -= Convert.ToDecimal(purchaseReturnDetail.Quantity);
                if ((stockInventory.UnitCost == 0 && purchaseReturnDetail.UnitCost > 0))
                {
                    stockInventory.UnitCost += purchaseReturnDetail.UnitCost;
                }
                else if ((stockInventory.RetailPrice == 0 && purchaseReturnDetail.UnitPrice > 0))
                {
                    stockInventory.RetailPrice += purchaseReturnDetail.UnitPrice;
                }
                else
                    stockInventory.UnitCost = nAverageCost;

                stockInventory.Save();
                stockInventory.Reload();

                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(newIssuanceItemEntry.StockMovementId));//.(purchaseReturnHeader.DocumentId, stockInventory.StockInventoryId);
                if (stockMovementLedger != null)
                    stockMovementLedger.EditEntry(newIssuanceItemEntry);
                //stockInventory.LastStockMovementId = stockMovementLedger.Append(salesDetail, stockInventory, salesHeader, Convert.ToDecimal(nAverageCost));
                //stockInventory.Save();
                stockMovementLedger = null;
                purchaseReturnHeader = null;
                return stockInventory.StockInventoryId;

            }
            else
                return null;
        }




        #endregion "Change"

        #region "Reverse Entry"

        public int? ReverseEntry(StockIssuanceDetail issueDetail, Stock stock, StockIssuance issueHeader, bool IsEditMovementLedger = false)
        {
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockMovementLedger associatedStockMovementLedger = null;

            if (issueDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(issueDetail.StockMovementId));
                if (associatedStockMovementLedger != null)
                    stockInventory = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
                else
                    stockInventory = StockInventory.GetByInventoryId(issueDetail.InventoryId);

                //}
                //else //Test if already present in stock inventory
                //{
                //    stockInventory = this.Load(Convert.ToInt32(issueDetail.InventoryId));
                //}

                Decimal nValuation = 0;
                nOldQuantity = stockInventory.OnHand;
                if (stockInventory.LastStockMovementId != null)
                    if (stockInventory.LastStockMovementId > 0)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                        nAverageCost = stockMovementLedger.AverageCost;
                        stockMovementLedger = new StockMovementLedger();
                    }
                    else
                    {
                        nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                        if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(issueDetail.Quantity) > 0))
                        {
                            nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(issueDetail.Quantity));
                        }
                    }

                stockInventory.OnHand += Convert.ToDecimal(issueDetail.Quantity);
                //update stock Inventory unitCost
                //   if ((stockInventory.UnitCost == 0 && issueDetail.UnitCost > 0))
                //   {
                //       stockInventory.UnitCost = issueDetail.UnitCost;
                //   }

                if ((stockInventory.RetailPrice == 0 && issueDetail.UnitPrice > 0))
                {
                    stockInventory.RetailPrice = issueDetail.UnitPrice;
                }


                bool IsMovementLedgerEdited = false;
                stockInventory.Save();
                stockInventory.Reload();

                if (IsEditMovementLedger)
                {
                    if (issueDetail.StockMovementId != null)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(issueDetail.StockMovementId));
                        stockMovementLedger.Edit(issueDetail, issueHeader, stockInventory, issueHeader.DocumentId, Convert.ToInt32(issueHeader.TransactionId), Convert.ToDecimal(nAverageCost));
                        stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                        IsMovementLedgerEdited = true;
                    }
                }
                if (!IsMovementLedgerEdited)
                {
                    stockInventory.LastStockMovementId = stockMovementLedger.Append(issueDetail, this as StockInventory, issueHeader, Convert.ToDecimal(nAverageCost));
                    stockInventory.Save();
                    stockInventory.Reload();

                    //issueDetail.StockMovementId = stockInventory.LastStockMovementId;
                    // issueDetail.Save();
                }
                stockMovementLedger = null;
                issueHeader = null;
                return stockInventory.StockInventoryId;
            }
            else
                return null;
        }

        public int? ReverseEntry(DeliveryDetail issueDetail, Stock stock, Delivery issueHeader, bool IsEditMovementLedger = false)
        {
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockMovementLedger associatedStockMovementLedger = null;

            if (issueDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(issueDetail.StockMovementId));
                if (associatedStockMovementLedger != null)
                    stockInventory = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
                else
                    stockInventory = StockInventory.GetByInventoryId(issueDetail.InventoryId);

                //}
                //else //Test if already present in stock inventory
                //{
                //    stockInventory = this.Load(Convert.ToInt32(issueDetail.InventoryId));
                //}

                Decimal nValuation = 0;
                nOldQuantity = stockInventory.OnHand;
                if (stockInventory.LastStockMovementId != null)
                    if (stockInventory.LastStockMovementId > 0)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                        nAverageCost = stockMovementLedger.AverageCost;
                        stockMovementLedger = new StockMovementLedger();
                    }
                    else
                    {
                        nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                        if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(issueDetail.Quantity) > 0))
                        {
                            nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(issueDetail.Quantity));
                        }
                    }

                stockInventory.OnHand += Convert.ToDecimal(issueDetail.Quantity);
                //update stock Inventory unitCost
                //   if ((stockInventory.UnitCost == 0 && issueDetail.UnitCost > 0))
                //   {
                //       stockInventory.UnitCost = issueDetail.UnitCost;
                //   }

                if ((stockInventory.RetailPrice == 0 && issueDetail.UnitPrice > 0))
                {
                    stockInventory.RetailPrice = issueDetail.UnitPrice;
                }


                bool IsMovementLedgerEdited = false;
                stockInventory.Save();
                stockInventory.Reload();

                if (IsEditMovementLedger)
                {
                    if (issueDetail.StockMovementId != null)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(issueDetail.StockMovementId));
                        stockMovementLedger.Edit(issueDetail, issueHeader, stockInventory, issueHeader.DocumentId, Convert.ToInt32(issueHeader.TransactionId), Convert.ToDecimal(nAverageCost));
                        stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                        IsMovementLedgerEdited = true;
                    }
                }
                if (!IsMovementLedgerEdited)
                {
                    stockInventory.LastStockMovementId = stockMovementLedger.Append(issueDetail, this as StockInventory, issueHeader, Convert.ToDecimal(nAverageCost),IsOut: false);
                    stockInventory.Save();
                    stockInventory.Reload();


                    if (issueDetail.StockMovementId != null)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(issueDetail.StockMovementId));
                        stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                        IsMovementLedgerEdited = false;
                    }
                }
                stockMovementLedger = null;
                issueHeader = null;
                return stockInventory.StockInventoryId;
            }
            else
                return null;
        }

        public int? ReverseEntry(StockReceiptDetail stockReceiptDetail, Stock stock, StockReceipt stockReceiptHeader, string remarks, int transId, bool IsEditMovementLedger = false)
        {
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);
            StockMovementLedger associatedStockMovementLedger = null;
            bool IsModified = false;
            if (stockReceiptDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId),session: this.Session);
                if (associatedStockMovementLedger != null)
                    stockInventory = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId, session: this.Session);
                else
                {
                    stockInventory = StockInventory.GetByInventoryId((int)stockReceiptDetail.InventoryId);
                    IsModified = true;
                }

                //}
                //else //Test if already present in stock inventory
                //{
                //    stockInventory = this.Load(Convert.ToInt32(stockReceiptDetail.InventoryId));
                //}

                Decimal nValuation = 0;
                if (stockInventory != null)
                {
                    nOldQuantity = stockInventory.OnHand;
                    if (stockInventory.LastStockMovementId != null)
                        if (stockInventory.LastStockMovementId > 0)
                        {
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                            nAverageCost = stockMovementLedger.AverageCost;
                            stockMovementLedger = new StockMovementLedger();
                        }
                        else
                        {
                            nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                            if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(stockReceiptDetail.QuantityIn) > 0))
                            {
                                nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(stockReceiptDetail.QuantityIn));                            }
                        }

                    stockInventory.OnHand -= Convert.ToDecimal(stockReceiptDetail.QuantityIn);
                    if ((stockInventory.UnitCost == 0 && stockReceiptDetail.UnitCost > 0))
                    {
                        stockInventory.UnitCost = stockReceiptDetail.UnitCost;
                    }

                    bool IsMovementLedgerEdited = false;
                    stockInventory.Save();
                    stockInventory.Reload();

                    if (IsEditMovementLedger)
                    {
                        if (stockReceiptDetail.StockMovementId != null)
                        {
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockReceiptDetail.StockMovementId));
                            stockMovementLedger.Edit(stockReceiptDetail, stockInventory, stockReceiptHeader.DocumentId, Convert.ToInt32(stockReceiptHeader.TransactionId), Convert.ToDecimal(nAverageCost));
                            stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                            IsMovementLedgerEdited = true;
                        }
                    }
                    if (!IsMovementLedgerEdited)
                    {
                        stockInventory.LastStockMovementId = stockMovementLedger.Append(stockReceiptDetail, this as StockInventory, stockReceiptHeader, "ReverseEntry", transId, IsStoreMovementLedgerId: false);
                        if (IsModified)
                            Enterprise.Types.GeneratedTypes.XPO.StockInventoryToBeUpdated.AddToBeUpdated(stockInventory.StockInventoryId, (int)stockInventory.LastStockMovementId);
                        stockInventory.Save();
                        stockInventory.Reload();

                        //stockReceiptDetail.StockMovementId = stockInventory.LastStockMovementId;
                        // stockReceiptDetail.Save();
                    }
                    stockMovementLedger = null;
                    stockReceiptHeader = null;
                    return stockInventory.StockInventoryId;
                }
                return null;
            }
            else
                return null;
        }

        public int? ReverseEntry(SalesReturnDetail salesReturnDetail, Stock stock, SalesReturn salesReturnHeader, string remarks, int transId, bool IsEditMovementLedger = false)
        {
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);
            StockMovementLedger associatedStockMovementLedger = null;
            bool IsModified = false;
            if (salesReturnDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(salesReturnDetail.StockMovementId), session: this.Session);
                if (associatedStockMovementLedger != null)
                    stockInventory = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId, session: this.Session);
                else
                {
                    stockInventory = StockInventory.GetByInventoryId((int)salesReturnDetail.InventoryId);
                    IsModified = true;
                }

                //}
                //else //Test if already present in stock inventory
                //{
                //    stockInventory = this.Load(Convert.ToInt32(salesReturnDetail.InventoryId));
                //}

                Decimal nValuation = 0;
                if (stockInventory != null)
                {
                    nOldQuantity = stockInventory.OnHand;
                    if (stockInventory.LastStockMovementId != null)
                        if (stockInventory.LastStockMovementId > 0)
                        {
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                            nAverageCost = stockMovementLedger.AverageCost;
                            stockMovementLedger = new StockMovementLedger();
                        }
                        else
                        {
                            nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                            if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(salesReturnDetail.QuantityIn) > 0))
                            {
                                nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(salesReturnDetail.QuantityIn));
                            }
                        }

                    stockInventory.OnHand -= Convert.ToDecimal(salesReturnDetail.QuantityIn);
                    if ((stockInventory.UnitCost == 0 && salesReturnDetail.UnitCost > 0))
                    {
                        stockInventory.UnitCost = salesReturnDetail.UnitCost;
                    }

                    bool IsMovementLedgerEdited = false;
                    stockInventory.Save();
                    stockInventory.Reload();

                    if (IsEditMovementLedger)
                    {
                        if (salesReturnDetail.StockMovementId != null)
                        {
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(salesReturnDetail.StockMovementId));
                            stockMovementLedger.Edit(salesReturnDetail, stockInventory, salesReturnHeader.DocumentId, Convert.ToInt32(salesReturnHeader.TransactionId), Convert.ToDecimal(nAverageCost));
                            stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                            IsMovementLedgerEdited = true;
                        }
                    }
                    if (!IsMovementLedgerEdited)
                    {
                        stockInventory.LastStockMovementId = stockMovementLedger.Append(salesReturnDetail: salesReturnDetail, this as StockInventory, salesReturnHeader, "ReverseEntry", transId, IsStoreMovementLedgerId: false);
                        if (IsModified)
                            Enterprise.Types.GeneratedTypes.XPO.StockInventoryToBeUpdated.AddToBeUpdated(stockInventory.StockInventoryId, (int)stockInventory.LastStockMovementId);
                        stockInventory.Save();
                        stockInventory.Reload();

                        //salesReturnDetail.StockMovementId = stockInventory.LastStockMovementId;
                        // salesReturnDetail.Save();
                    }
                    stockMovementLedger = null;
                    salesReturnHeader = null;
                    return stockInventory.StockInventoryId;
                }
                return null;
            }
            else
                return null;
        }

        public int? ReverseEntry(PurchaseReturnDetail purchaseReturnDetail, Stock stock, PurchaseReturn purchaseReturnHeader, bool IsEditMovementLedger = false)
        {
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger();
            StockMovementLedger associatedStockMovementLedger = null;

            if (purchaseReturnDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(purchaseReturnDetail.StockMovementId));
                if (associatedStockMovementLedger != null)
                    stockInventory = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId);
                else
                    stockInventory = StockInventory.GetByInventoryId(purchaseReturnDetail.StockInventoryId);

                //}
                //else //Test if already present in stock inventory
                //{
                //    stockInventory = this.Load(Convert.ToInt32(purchaseReturnDetail.InventoryId));
                //}

                Decimal nValuation = 0;
                nOldQuantity = stockInventory.OnHand;
                if (stockInventory.LastStockMovementId != null)
                    if (stockInventory.LastStockMovementId > 0)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                        nAverageCost = stockMovementLedger.AverageCost;
                        stockMovementLedger = new StockMovementLedger();
                    }
                    else
                    {
                        nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                        if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(purchaseReturnDetail.Quantity) > 0))
                        {
                            nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(purchaseReturnDetail.Quantity));
                        }
                    }

                stockInventory.OnHand += Convert.ToDecimal(purchaseReturnDetail.Quantity);
                //update stock Inventory unitCost
                //   if ((stockInventory.UnitCost == 0 && purchaseReturnDetail.UnitCost > 0))
                //   {
                //       stockInventory.UnitCost = purchaseReturnDetail.UnitCost;
                //   }

                if ((stockInventory.RetailPrice == 0 && purchaseReturnDetail.UnitPrice > 0))
                {
                    stockInventory.RetailPrice = purchaseReturnDetail.UnitPrice;
                }


                bool IsMovementLedgerEdited = false;
                stockInventory.Save();
                stockInventory.Reload();

                if (IsEditMovementLedger)
                {
                    if (purchaseReturnDetail.StockMovementId != null)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(purchaseReturnDetail.StockMovementId));
                        stockMovementLedger.Edit(purchaseReturnDetail, purchaseReturnHeader, stockInventory, purchaseReturnHeader.DocumentId, Convert.ToInt32(purchaseReturnHeader.TransactionId), Convert.ToDecimal(nAverageCost));
                        stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                        IsMovementLedgerEdited = true;
                    }
                }
                if (!IsMovementLedgerEdited)
                {
                    stockInventory.LastStockMovementId = stockMovementLedger.Append(purchaseReturnDetail, this as StockInventory, purchaseReturnHeader, Convert.ToDecimal(nAverageCost), IsOut: false);
                    stockInventory.Save();
                    stockInventory.Reload();


                    if (purchaseReturnDetail.StockMovementId != null)
                    {
                        stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(purchaseReturnDetail.StockMovementId));
                        stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                        IsMovementLedgerEdited = false;
                    }
                }
                stockMovementLedger = null;
                purchaseReturnHeader = null;
                return stockInventory.StockInventoryId;
            }
            else
                return null;
        }



        public int? ReverseEntry(StockConversionInDetail stockConversionInDetail, Stock stock, StockConversion stockConversion, string remarks, int transId, bool IsEditMovementLedger = false)
        {
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);
            StockMovementLedger associatedStockMovementLedger = null;
            bool IsModified = false;
            if (stockConversionInDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockConversionInDetail.StockMovementId),session: this.Session);
                if (associatedStockMovementLedger != null)
                    stockInventory = StockInventory.GetByInventoryId(associatedStockMovementLedger.StockInventoryId, session: this.Session);
                else
                {
                    stockInventory = StockInventory.GetByInventoryId((int)stockConversionInDetail.InventoryId);
                    IsModified = true;
                }

                //}
                //else //Test if already present in stock inventory
                //{
                //    stockInventory = this.Load(Convert.ToInt32(stockConversionInDetail.InventoryId));
                //}

                Decimal nValuation = 0;
                if (stockInventory != null)
                {
                    nOldQuantity = stockInventory.OnHand;
                    if (stockInventory.LastStockMovementId != null)
                        if (stockInventory.LastStockMovementId > 0)
                        {
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockInventory.LastStockMovementId));
                            nAverageCost = stockMovementLedger.AverageCost;
                            stockMovementLedger = new StockMovementLedger();
                        }
                        else
                        {
                            nValuation = Convert.ToDecimal(stockInventory.OnHand) * Convert.ToDecimal(stockInventory.UnitCost);
                            if ((Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(stockConversionInDetail.QuantityIn) > 0))
                            {
                                nAverageCost = (nValuation) / (Convert.ToDecimal(stockInventory.OnHand) - Convert.ToDecimal(stockConversionInDetail.QuantityIn));                            }
                        }

                    stockInventory.OnHand -= Convert.ToDecimal(stockConversionInDetail.QuantityIn);
                    if ((stockInventory.UnitCost == 0 && stockConversionInDetail.UnitCost > 0))
                    {
                        stockInventory.UnitCost = stockConversionInDetail.UnitCost;
                    }

                    bool IsMovementLedgerEdited = false;
                    stockInventory.Save();
                    stockInventory.Reload();

                    if (IsEditMovementLedger)
                    {
                        if (stockConversionInDetail.StockMovementId != null)
                        {
                            stockMovementLedger = stockMovementLedger.Load(Convert.ToInt32(stockConversionInDetail.StockMovementId));
                            stockMovementLedger.Edit(stockConversionInDetail, stockInventory, stockConversion.DocumentId, Convert.ToInt32(stockConversion.TransactionId), Convert.ToDecimal(nAverageCost));
                            stockMovementLedger.UpdateStockMovementBalancesRestDownward(stockMovementLedger);
                            IsMovementLedgerEdited = true;
                        }
                    }
                    if (!IsMovementLedgerEdited)
                    {
                        stockInventory.LastStockMovementId = stockMovementLedger.Append(stockConversionInDetail, this as StockInventory, stockConversion, "ReverseEntry", transId, IsStoreMovementLedgerId: false);
                        if (IsModified)
                            Enterprise.Types.GeneratedTypes.XPO.StockInventoryToBeUpdated.AddToBeUpdated(stockInventory.StockInventoryId, (int)stockInventory.LastStockMovementId);
                        stockInventory.Save();
                        stockInventory.Reload();

                        //stockConversionInDetail.StockMovementId = stockInventory.LastStockMovementId;
                        // stockConversionInDetail.Save();
                    }
                    stockMovementLedger = null;
                    stockConversion = null;
                    return stockInventory.StockInventoryId;
                }
                return null;
            }
            else
                return null;
        }
 
            public bool UndoEntry(StockConversionInDetail StockConversionInDetail, Stock stock, StockConversion StockConversionHeader, string remarks, int transId, bool IsEditMovementLedger = false)
        {
            bool retVal = false;
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);
            StockMovementLedger associatedStockMovementLedger = null;
            bool IsModified = false;
            if (StockConversionInDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(StockConversionInDetail.StockMovementId), session: this.Session);

                if (associatedStockMovementLedger != null)
                    if (associatedStockMovementLedger.StockInventoryId == StockConversionInDetail.InventoryId)
                        if (this.StockInventoryId == associatedStockMovementLedger.StockInventoryId)
                        {
                            retVal = true;
                            stockInventory.LastStockMovementId = associatedStockMovementLedger.LastStockMovementId;
                            if (associatedStockMovementLedger.LastStockMovementId != null)


                                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId));

                            nOldQuantity = stockInventory.OnHand;

                            if (stockMovementLedger != null)
                                stockInventory.UnitCost = Convert.ToDecimal(stockMovementLedger.UnitCost + stockMovementLedger.AddedUnitCost);


                            stockInventory.OnHand -= Convert.ToDecimal(StockConversionInDetail.QuantityIn);


                            bool IsMovementLedgerEdited = false;


                            stockInventory.Save();
                            stockInventory.Reload();

                            associatedStockMovementLedger.Delete();
                            stockMovementLedger = null;
                            StockConversionHeader = null;
                            return retVal;
                        }
                return false;
            }
            else
                return false;
        }

    
            public bool UndoEntry(StockReceiptDetail stockReceiptDetail, Stock stock, StockReceipt stockReceiptHeader, string remarks, int transId, bool IsEditMovementLedger = false)
        {
            bool retVal = false;
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);
            StockMovementLedger associatedStockMovementLedger = null;
            bool IsModified = false;
            if (stockReceiptDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId), session: this.Session);

                if (associatedStockMovementLedger != null)
                    if (associatedStockMovementLedger.StockInventoryId == stockReceiptDetail.InventoryId)
                        if (this.StockInventoryId == associatedStockMovementLedger.StockInventoryId)
                        {
                            retVal = true;
                            stockInventory.LastStockMovementId = associatedStockMovementLedger.LastStockMovementId;
                            if (associatedStockMovementLedger.LastStockMovementId != null)


                                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId));

                            nOldQuantity = stockInventory.OnHand;

                            if (stockMovementLedger != null)
                                stockInventory.UnitCost = Convert.ToDecimal(stockMovementLedger.UnitCost + stockMovementLedger.AddedUnitCost);


                            stockInventory.OnHand -= Convert.ToDecimal(stockReceiptDetail.QuantityIn);


                            bool IsMovementLedgerEdited = false;


                            stockInventory.Save();
                            stockInventory.Reload();

                            associatedStockMovementLedger.Delete();
                            stockMovementLedger = null;
                            stockReceiptHeader = null;
                            return retVal;
                        }
                return false;
            }
            else
                return false;
        }

        public bool UndoEntry(StockBeginningBalanceDetail stockBegginingBalanceDetail, Stock stock, StockBeginningBalanceHeader stockBeginningBalanceHeader, string remarks, int transId, bool IsEditMovementLedger = false)
        {
            bool retVal = false;
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);
            StockMovementLedger associatedStockMovementLedger = null;
            bool IsModified = false;
            if (stockBegginingBalanceDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockBegginingBalanceDetail.StockMovementId), session: this.Session);

                if (associatedStockMovementLedger != null)
                    if (associatedStockMovementLedger.StockInventoryId == stockBegginingBalanceDetail.InventoryId)
                        if (this.StockInventoryId == associatedStockMovementLedger.StockInventoryId)
                        {
                            retVal = true;
                            stockInventory.LastStockMovementId = associatedStockMovementLedger.LastStockMovementId;
                            if (associatedStockMovementLedger.LastStockMovementId != null)


                                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId));

                            nOldQuantity = stockInventory.OnHand;

                            if (stockMovementLedger != null)
                                stockInventory.UnitCost = Convert.ToDecimal(stockMovementLedger.UnitCost + stockMovementLedger.AddedUnitCost);


                            stockInventory.OnHand -= Convert.ToDecimal(stockBegginingBalanceDetail.QuantityIn);


                            bool IsMovementLedgerEdited = false;


                            stockInventory.Save();
                            stockInventory.Reload();

                            associatedStockMovementLedger.Delete();
                            stockMovementLedger = null;
                            stockBeginningBalanceHeader = null;
                            return retVal;
                        }
                return false;
            }
            else
                return false;
        }



        public bool UndoEntry(DeliveryDetail purchaseReturnDetail, Stock stock, Delivery purchaseReturnHeader, string remarks, int transId, bool IsEditMovementLedger = false)
        {
            bool retVal = false;
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);
            StockMovementLedger associatedStockMovementLedger = null;
            bool IsModified = false;
            if (purchaseReturnDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(purchaseReturnDetail.StockMovementId), session: this.Session);

                if (associatedStockMovementLedger != null)
                    if (associatedStockMovementLedger.StockInventoryId == purchaseReturnDetail.InventoryId)
                        if (this.StockInventoryId == associatedStockMovementLedger.StockInventoryId)
                        {
                            retVal = true;
                            stockInventory.LastStockMovementId = associatedStockMovementLedger.LastStockMovementId;
                            if (associatedStockMovementLedger.LastStockMovementId != null)


                                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId));

                            nOldQuantity = stockInventory.OnHand;

                            if (stockMovementLedger != null)
                                stockInventory.UnitCost = Convert.ToDecimal(stockMovementLedger.UnitCost + stockMovementLedger.AddedUnitCost);


                            stockInventory.OnHand += Convert.ToDecimal(purchaseReturnDetail.Quantity);


                            bool IsMovementLedgerEdited = false;


                            stockInventory.Save();
                            stockInventory.Reload();

                            associatedStockMovementLedger.Delete();
                            stockMovementLedger = null;
                            purchaseReturnHeader = null;
                            return retVal;
                        }
                return false;
            }
            else
                return false;
        }


        public bool UndoEntry(SalesDetail salesDetail, Stock stock, SalesHeader salesHeader, string remarks, int transId, bool IsEditMovementLedger = false)
        {
            bool retVal = false;
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);
            StockMovementLedger associatedStockMovementLedger = null;
            bool IsModified = false;
            if (salesDetail.DeliveryDetailId == null)
            {
                if (salesDetail.StockMovementId != null)
                {
                    associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(salesDetail.StockMovementId), session: this.Session);

                    if (associatedStockMovementLedger != null)
                        if (associatedStockMovementLedger.StockInventoryId == salesDetail.InventoryId)
                            if (this.StockInventoryId == associatedStockMovementLedger.StockInventoryId)
                            {
                                retVal = true;
                                stockInventory.LastStockMovementId = associatedStockMovementLedger.LastStockMovementId;
                                if (associatedStockMovementLedger.LastStockMovementId != null)


                                    stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId));

                                nOldQuantity = stockInventory.OnHand;

                                if (stockMovementLedger != null)
                                    stockInventory.UnitCost = Convert.ToDecimal(stockMovementLedger.UnitCost + stockMovementLedger.AddedUnitCost);


                                stockInventory.OnHand += Convert.ToDecimal(salesDetail.Quantity);


                                bool IsMovementLedgerEdited = false;


                                stockInventory.Save();
                                stockInventory.Reload();

                                associatedStockMovementLedger.Delete();
                                stockMovementLedger = null;
                                salesHeader = null;
                                return retVal;
                            }
                    return false;
                }
                else
                    return false;
            }
            return true;
        }

        public bool UndoEntry(SalesReturnDetail salesReturnDetail, Stock stock, SalesReturn salesReturnHeader, string remarks, int transId, bool IsEditMovementLedger = false)
        {
            bool retVal = false;
            Decimal nAverageCost = 0;
            Decimal nOldQuantity = 0;
            StockInventory stockInventory = this;
            StockMovementLedger stockMovementLedger = new StockMovementLedger(this.Session);
            StockMovementLedger associatedStockMovementLedger = null;
            bool IsModified = false;
            if (salesReturnDetail.StockMovementId != null)
            {
                associatedStockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(salesReturnDetail.StockMovementId), session: this.Session);

                if (associatedStockMovementLedger != null)
                    if (associatedStockMovementLedger.StockInventoryId == salesReturnDetail.InventoryId)
                        if (this.StockInventoryId == associatedStockMovementLedger.StockInventoryId)
                        {
                            retVal = true;
                            stockInventory.LastStockMovementId = associatedStockMovementLedger.LastStockMovementId;
                            if (associatedStockMovementLedger.LastStockMovementId != null)


                                stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(associatedStockMovementLedger.LastStockMovementId));

                            nOldQuantity = stockInventory.OnHand;

                            if (stockMovementLedger != null)
                                stockInventory.UnitCost = Convert.ToDecimal(stockMovementLedger.UnitCost + stockMovementLedger.AddedUnitCost);


                            stockInventory.OnHand -= Convert.ToDecimal(salesReturnDetail.QuantityIn);


                            bool IsMovementLedgerEdited = false;


                            stockInventory.Save();
                            stockInventory.Reload();

                            associatedStockMovementLedger.Delete();
                            stockMovementLedger = null;
                            salesReturnHeader = null;
                            return retVal;
                        }
                return false;
            }
            else
                return false;
        }




        #endregion "Reverse Entry"

        public static StockInventory GetByItemCode(string itemCode, string UoM)
        {

            Stock stock = Stock.GetByStockCode(itemCode);
            StockInventory targetStockInv = null;
            //int klk = 0;
            if (stock != null)
            {
                string criteria = "StockId=" + stock.StockId.ToString();
                XPCollection stockInvList = new XPCollection(new Session(), typeof(StockInventory), CriteriaOperator.Parse(criteria));

                if (stockInvList.Count > 0)
                    foreach (StockInventory item in stockInvList)
                    {
                        Package pack = new Package();
                        pack = pack.Load(Convert.ToInt32(item.PackageId));
                        if (pack != null)
                        {
                            if (pack.StockPackageType.Trim() == UoM)
                            {
                                targetStockInv = item;
                                targetStockInv.IsQtyOnHandWeightBased = MeasurementUnit.GetByUoM(stock.UnitOfMeasure).IsUoMWeightBased;
                                break;
                            }
                        }


                    }
            }


            return targetStockInv;
        }
        public static StockInventory GetByItemCode(string itemCode, int warehouseId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            Stock stock; // = Stock.GetByItemCode(itemCode, session);
            StockInventory targetStockInv = null;
            //int klk = 0;
            //  if (stock != null)
            {
                // string criteria = "StockId=" + stock.StockId.ToString() + " AND WarehouseId=" + warehouseId.ToString();
                string criteria = "ItemCode=" + itemCode.ToString() + " AND WarehouseId=" + warehouseId.ToString();

                XPCollection stockInvList = new XPCollection(session, typeof(StockInventory), CriteriaOperator.Parse(criteria));
                //  Stock stock;
                if (stockInvList.Count > 0)
                    foreach (StockInventory item in stockInvList)
                    {
                        stock = Stock.GetByStockId(item.StockId);
                        if (item.PackageId != null)
                        {
                            Package pack = new Package(session);
                            pack = pack.Load(Convert.ToInt32(item.PackageId));
                            if (pack != null)
                            {
                                if (pack.StockPackageType.Trim() == stock.UnitOfMeasure)
                                {
                                    targetStockInv = item;
                                    targetStockInv.IsQtyOnHandWeightBased = MeasurementUnit.GetByUoM(stock.UnitOfMeasure, session).IsUoMWeightBased;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            targetStockInv = item;
                            targetStockInv.IsQtyOnHandWeightBased = MeasurementUnit.GetByUoM(stock.UnitOfMeasure, session).IsUoMWeightBased;
                        }


                    }
            }

            return targetStockInv;
        }
        public static StockInventory GetByBarcode(string itemCode, int warehouseId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            Stock stock; // = Stock.GetByItemCode(itemCode, session);
            StockInventory targetStockInv = null;
            //int klk = 0;
            //  if (stock != null)
            {
                // string criteria = "StockId=" + stock.StockId.ToString() + " AND WarehouseId=" + warehouseId.ToString();
                string criteria = "ItemCode=" + itemCode.ToString() + " AND WarehouseId=" + warehouseId.ToString();

                XPCollection stockInvList = new XPCollection(session, typeof(StockInventory), CriteriaOperator.Parse(criteria));
                //  Stock stock;
                if (stockInvList.Count > 0)
                    foreach (StockInventory item in stockInvList)
                    {
                        stock = Stock.GetByStockId(item.StockId);
                        if (item.PackageId != null)
                        {
                            Package pack = new Package(session);
                            pack = pack.Load(Convert.ToInt32(item.PackageId));
                            if (pack != null)
                            {
                                if (pack.StockPackageType.Trim() == stock.UnitOfMeasure)
                                {
                                    targetStockInv = item;
                                    targetStockInv.IsQtyOnHandWeightBased = MeasurementUnit.GetByUoM(stock.UnitOfMeasure, session).IsUoMWeightBased;
                                    break;
                                }
                            }
                        }
                        else
                        {
                            targetStockInv = item;
                            targetStockInv.IsQtyOnHandWeightBased = MeasurementUnit.GetByUoM(stock.UnitOfMeasure, session).IsUoMWeightBased;
                        }


                    }
            }

            return targetStockInv;
        }

        public static XPCollection GetByStockId(int stockId, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }
            Stock stock; // = Stock.GetByItemCode(itemCode, session);
            StockInventory targetStockInv = null;
            //int klk = 0;
            //  if (stock != null)

            // string criteria = "StockId=" + stock.StockId.ToString() + " AND WarehouseId=" + warehouseId.ToString();
            string criteria = "StockId=" + stockId.ToString();

            return new XPCollection(session, typeof(StockInventory), CriteriaOperator.Parse(criteria));
        }

        public string GetUoM()
        {
            if (this.PackageId != null)
                return Package.GetByPackageId(Convert.ToInt32(this.PackageId)).UnitOfMeasure.ToString();
            else
                return Stock.GetUoM(this.StockId);
        }
    }

}
