using System;
using System.Collections;
using System.Linq;
using System.Text;
using DevExpress.Xpo;
using DevExpress.Xpo.DB;
using DevExpress.Data.Filtering;


namespace Enterprise.Types.GeneratedTypes.XPO
{
    public partial class StockMovementLedger
    {

        public StockMovementLedger Load(Int32 id)
        {
            return this.Session.GetObjectByKey(this.ClassInfo, id, true) as StockMovementLedger;
        }

        public static XPCollection GetByInventoryId(int invId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter = new BinaryOperator("StockInventoryId", invId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(StockMovementLedger), filter);

        }
        public static StockMovementLedger GetByLastStockMovementLedgerId(int invId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter = new BinaryOperator("LastStockMovementId", invId, BinaryOperatorType.Equal);

            XPCollection movementList = new XPCollection(session, typeof(StockMovementLedger), filter);
            if (movementList.Count == 1)
                return movementList[0] as StockMovementLedger;

            return null;

        }
        
        public static XPCollection GetByInventoryIdAndDocumentId(int invId, int docId, Session session = null)
        {
            if (session == null)
                session = new Session();

            CriteriaOperator filter = new BinaryOperator("StockInventoryId", invId, BinaryOperatorType.Equal);
            CriteriaOperator filter2 = new BinaryOperator("DocumentId", docId, BinaryOperatorType.Equal);

            return new XPCollection(session, typeof(StockMovementLedger), GroupOperator.Combine(GroupOperatorType.And, filter, filter2));
        }
        public static StockMovementLedger GetByStockMovementId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            return session.GetObjectByKey(typeof(StockMovementLedger), id) as StockMovementLedger;
        }

        public static bool CheckEntryByStockInventoryId(Int32 id, Session session = null)
        {
            if (session == null)
            { if (XpoDefault.Session == null) session = new Session(); else session = XpoDefault.Session; }

            var strSQL = "Select Count(*) from StockMovementLedger where StockInventoryId=" + id.ToString();

            object result = session.ExecuteScalar(strSQL);
            if (Convert.ToInt32(result) > 0)
                return true;
            return false;
        }

        public ICollection GetByStockInventoryIdAndStartingLedgerId(Int32 StockInventoryId, Int32 startingStockMovementId)
        {
            string criteria = "StockInventoryId=" + StockInventoryId.ToString() + " AND StockMovementId > " + startingStockMovementId.ToString();
            string selectQry = "Select * from StockMovementLedger where " + criteria + " Order By StockMovementId";
            ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);

            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));

            return LedgerList;
        }

        public static XPCollection GetByStockInventoryId(int stockInventoryId, Session session = null)
        {
            if (session == null)
                session = new Session();

            //CriteriaOperator filter1 = new BinaryOperator("StockInventoryLedgerId", ledgerId, BinaryOperatorType.Greater);
            CriteriaOperator filter2 = new BinaryOperator("StockInventoryId", stockInventoryId, BinaryOperatorType.Equal);
            //CriteriaOperator filter3 = new BinaryOperator("AccountId", accountId, BinaryOperatorType.Equal);
            //CriteriaOperator filter4 = new BinaryOperator("HostBranchId", hostBranchId, BinaryOperatorType.Equal);
            //, new BinaryOperator("CompoundKey1.CheckTime", dat1, BinaryOperatorType.GreaterOrEqual), new BinaryOperator("CompoundKey1.CheckTime", dat2, BinaryOperatorType.LessOrEqual));
            SortingCollection sortCollection = new SortingCollection();
            sortCollection.Add(new SortProperty("StockMovementId", SortingDirection.Ascending));
            XPCollection stockMovementList = new XPCollection(session, typeof(StockMovementLedger), filter2);// GroupOperator.Combine(GroupOperatorType.And, filter2, filter3, filter4));
            return stockMovementList;

        }


        public StockMovementLedger GetByDocumentIdAndInventoryId(Int32 documentId, Int32 inventoryId, Session session)
        {
            string criteria = "DocumentId=" + documentId.ToString() + " And StockInventoryId=" + inventoryId.ToString();
            XPCollection VoucherHeaderList = new XPCollection(session, typeof(StockMovementLedger), CriteriaOperator.Parse(criteria));
            if (VoucherHeaderList.Count == 0)
                return null;
            else
                return VoucherHeaderList[0] as StockMovementLedger;
        }

        public StockMovementLedger UpdateStockMovementBalancesRestDownward(StockMovementLedger refStockLedger, Session session = null)
        {
            if (session == null)
                session = new Session();

            string criteria = "StockInventoryId=" + refStockLedger.StockInventoryId.ToString() + " AND StockMovementId > " + refStockLedger.StockMovementId.ToString() + " AND GCRecord Is NULL";
            string selectQry = "Select * from StockMovementLedger where " + criteria + " Order By StockMovementId";

            CriteriaOperator op1 = new BinaryOperator("StockInventoryId", refStockLedger.StockInventoryId, BinaryOperatorType.Equal);
            CriteriaOperator op2 = new BinaryOperator("StockMovementId", refStockLedger.StockMovementId, BinaryOperatorType.Greater);
            SortingCollection sortCollection = new SortingCollection();

            sortCollection.Add(new SortProperty("StockMovementId", SortingDirection.Ascending));
            XPCollection ledgerList = new XPCollection(session, typeof(StockMovementLedger), GroupOperator.Combine(GroupOperatorType.And, op1, op2));

            StockMovementLedger origStockMovementLedger = refStockLedger;

            //  ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            if (ledgerList.Count > 0)
            {
                // StockMovementLedger stockLedger= new StockMovementLedger();
                foreach (StockMovementLedger stockLedger in ledgerList)
                {
                    stockLedger.EndingBalance = refStockLedger.EndingBalance + stockLedger.QuantityIn + stockLedger.QuantityAdjustment - stockLedger.QuantityOut;

                    if (stockLedger.QuantityIn > 0)
                    {
                        if (stockLedger.UnitCost == 0)
                        {
                            stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityIn);
                            //  stockLedger.UnitCost = refStockLedger.UnitCost;
                        }
                        else
                            stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityIn);

                        //stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityIn);
                        if (refStockLedger.EndingBalance > 0)
                        {
                            if (stockLedger.UnitCost > 0)
                                stockLedger.AverageCost = Math.Round((refStockLedger.AverageTotalCost + stockLedger.TotalCost + Convert.ToDecimal(stockLedger.AddedCost)) / Convert.ToDecimal(stockLedger.EndingBalance), 2);
                            else
                                stockLedger.AverageCost = Math.Round(refStockLedger.AverageCost, 2);
                        }
                        else
                            stockLedger.AverageCost = Math.Round((refStockLedger.AverageTotalCost + stockLedger.TotalCost + Convert.ToDecimal(stockLedger.AddedCost)) / Convert.ToDecimal(stockLedger.QuantityIn), 2);
                    }

                    if (stockLedger.QuantityOut > 0)
                    {
                        stockLedger.UnitCost = refStockLedger.AverageCost;
                        stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityOut);
                        stockLedger.AverageCost = refStockLedger.AverageCost;
                    }

                    if ((stockLedger.QuantityAdjustment != 0))
                    {
                        if (stockLedger.QuantityAdjustment > 0)
                        {
                            stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityAdjustment);

                            if (refStockLedger.EndingBalance > 0)
                                stockLedger.AverageCost = Math.Round((refStockLedger.AverageTotalCost + stockLedger.TotalCost) / Convert.ToDecimal(stockLedger.EndingBalance), 2);
                            else
                                stockLedger.AverageCost = Math.Round((refStockLedger.AverageTotalCost + stockLedger.TotalCost) / Convert.ToDecimal(stockLedger.QuantityAdjustment), 2);

                        }
                        else
                        {
                            stockLedger.UnitCost = refStockLedger.AverageCost;
                            stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityAdjustment);
                            stockLedger.AverageCost = refStockLedger.AverageCost;
                        }

                    }
                    if (stockLedger.EndingBalance > 0)
                    {
                        stockLedger.TotalValuation = stockLedger.AverageCost * Convert.ToDecimal(stockLedger.EndingBalance);
                        stockLedger.AverageTotalCost = Math.Round(Convert.ToDecimal(stockLedger.EndingBalance) * stockLedger.AverageCost, 2);
                    }
                    else
                    {
                        stockLedger.TotalValuation = 0;
                        stockLedger.AverageTotalCost = 0;
                        stockLedger.AverageCost = 0;// refStockLedger.AverageCost;
                    }

                    stockLedger.LastStockMovementId = refStockLedger.StockMovementId;

                    stockLedger.Save();
                    stockLedger.Reload();

                    refStockLedger = stockLedger;

                }


                StockInventory StockInv = StockInventory.GetByInventoryId(refStockLedger.StockInventoryId);
                if (StockInv != null)
                {
                    StockInv.AverageCost = refStockLedger.AverageCost;
                    StockInv.UnitCost = refStockLedger.AverageCost;
                    if (StockInv.OnHand != refStockLedger.EndingBalance)
                        StockInv.OnHand = refStockLedger.EndingBalance;
                    if (StockInv.LastStockMovementId != refStockLedger.StockMovementId)
                        StockInv.LastStockMovementId = refStockLedger.StockMovementId;
                    StockInv.Save();
                    StockInv.Reload();
                }
            }
            else
            {
                if (refStockLedger.LastStockMovementId == 0 || refStockLedger.LastStockMovementId == null)
                {
                    StockInventory StockInv = StockInventory.GetByInventoryId(refStockLedger.StockInventoryId);
                    if (StockInv != null)
                    {
                        StockInv.AverageCost = refStockLedger.AverageCost;
                        StockInv.UnitCost = refStockLedger.AverageCost;
                        if (StockInv.OnHand != refStockLedger.EndingBalance)
                            StockInv.OnHand = refStockLedger.EndingBalance;
                        if (StockInv.LastStockMovementId != refStockLedger.StockMovementId)
                            StockInv.LastStockMovementId = refStockLedger.StockMovementId;
                        StockInv.Save();
                        StockInv.Reload();
                    }
                }
                else
                {
                    StockInventory StockInv = StockInventory.GetByInventoryId(refStockLedger.StockInventoryId);
                    if (StockInv != null)
                    {
                        StockInv.AverageCost = refStockLedger.AverageCost;
                        StockInv.UnitCost = refStockLedger.AverageCost;
                        if (StockInv.OnHand != refStockLedger.EndingBalance)
                            StockInv.OnHand = refStockLedger.EndingBalance;
                        if (StockInv.LastStockMovementId != refStockLedger.StockMovementId)
                            StockInv.LastStockMovementId = refStockLedger.StockMovementId;
                        StockInv.Save();
                        StockInv.Reload();
                    }
                }
            }
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));
            ledgerList = null;
            criteria = null;
            selectQry = null;
            return refStockLedger;
        }



        public static StockMovementLedger UpdateStockMovementBalancesRestDownward(int stockInventoryId, Session session = null)
        {
            if (session == null)
                session = new Session();

            StockMovementLedger refStockLedger = null;
            XPCollection ledgerList = StockMovementLedger.GetByStockInventoryId(stockInventoryId);

            StockMovementLedger origStockMovementLedger = refStockLedger;

            //  ICollection LedgerList = this.Session.GetObjectsByKeyFromQuery(this.ClassInfo, true, selectQry);
            if (ledgerList.Count > 0)
            {
                refStockLedger = ledgerList[0] as StockMovementLedger;
                refStockLedger.LastStockMovementId = 0;
                refStockLedger.Save();

                // StockMovementLedger stockLedger= new StockMovementLedger();
                StockMovementLedger stockLedger;
                for (int i = 1; i < ledgerList.Count; i++)
                {
                    stockLedger = ledgerList[i] as StockMovementLedger;
                    stockLedger.EndingBalance = refStockLedger.EndingBalance + stockLedger.QuantityIn + stockLedger.QuantityAdjustment - stockLedger.QuantityOut;

                    if (stockLedger.QuantityIn > 0)
                    {
                        if (stockLedger.UnitCost == 0)
                        {
                            stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityIn);
                            //  stockLedger.UnitCost = refStockLedger.UnitCost;
                        }
                        else
                            stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityIn);

                        //stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityIn);
                        if (refStockLedger.EndingBalance > 0)
                        {
                            if (stockLedger.UnitCost > 0)
                                stockLedger.AverageCost = Math.Round((refStockLedger.AverageTotalCost + stockLedger.TotalCost + Convert.ToDecimal(stockLedger.AddedCost)) / Convert.ToDecimal(stockLedger.EndingBalance), 2);
                            else
                                stockLedger.AverageCost = Math.Round(refStockLedger.AverageCost, 2);
                        }
                        else
                            stockLedger.AverageCost = Math.Round((refStockLedger.AverageTotalCost + stockLedger.TotalCost + Convert.ToDecimal(stockLedger.AddedCost)) / Convert.ToDecimal(stockLedger.QuantityIn), 2);
                    }

                    if (stockLedger.QuantityOut > 0)
                    {
                        stockLedger.UnitCost = refStockLedger.AverageCost;
                        stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityOut);
                        stockLedger.AverageCost = refStockLedger.AverageCost;
                    }

                    if ((stockLedger.QuantityAdjustment != 0))
                    {
                        if (stockLedger.QuantityAdjustment > 0)
                        {
                            stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityAdjustment);

                            if (refStockLedger.EndingBalance > 0)
                                stockLedger.AverageCost = Math.Round((refStockLedger.AverageTotalCost + stockLedger.TotalCost) / Convert.ToDecimal(stockLedger.EndingBalance), 2);
                            else
                                stockLedger.AverageCost = Math.Round((refStockLedger.AverageTotalCost + stockLedger.TotalCost) / Convert.ToDecimal(stockLedger.QuantityAdjustment), 2);

                        }
                        else
                        {
                            stockLedger.UnitCost = refStockLedger.AverageCost;
                            stockLedger.TotalCost = stockLedger.UnitCost * Convert.ToDecimal(stockLedger.QuantityAdjustment);
                            stockLedger.AverageCost = refStockLedger.AverageCost;
                        }

                    }
                    if (stockLedger.EndingBalance > 0)
                    {
                        stockLedger.TotalValuation = stockLedger.AverageCost * Convert.ToDecimal(stockLedger.EndingBalance);
                        stockLedger.AverageTotalCost = Math.Round(Convert.ToDecimal(stockLedger.EndingBalance) * stockLedger.AverageCost, 2);
                    }
                    else
                    {
                        stockLedger.TotalValuation = 0;
                        stockLedger.AverageTotalCost = 0;
                        stockLedger.AverageCost = 0;// refStockLedger.AverageCost;
                    }

                    stockLedger.LastStockMovementId = refStockLedger.StockMovementId;

                    stockLedger.Save();
                    stockLedger.Reload();

                    refStockLedger = stockLedger;

                }


                StockInventory StockInv = StockInventory.GetByInventoryId(refStockLedger.StockInventoryId);
                if (StockInv != null)
                {
                    StockInv.AverageCost = refStockLedger.AverageCost;
                    StockInv.UnitCost = refStockLedger.AverageCost;
                    if (StockInv.OnHand != refStockLedger.EndingBalance)
                        StockInv.OnHand = refStockLedger.EndingBalance;
                    if (StockInv.LastStockMovementId != refStockLedger.StockMovementId)
                        StockInv.LastStockMovementId = refStockLedger.StockMovementId;
                    StockInv.Save();
                    StockInv.Reload();
                }
            }
            else
            {
                if (refStockLedger.LastStockMovementId == 0 || refStockLedger.LastStockMovementId == null)
                {
                    StockInventory StockInv = StockInventory.GetByInventoryId(refStockLedger.StockInventoryId);
                    if (StockInv != null)
                    {
                        StockInv.AverageCost = refStockLedger.AverageCost;
                        StockInv.UnitCost = refStockLedger.AverageCost;
                        if (StockInv.OnHand != refStockLedger.EndingBalance)
                            StockInv.OnHand = refStockLedger.EndingBalance;
                        if (StockInv.LastStockMovementId != refStockLedger.StockMovementId)
                            StockInv.LastStockMovementId = refStockLedger.StockMovementId;
                        StockInv.Save();
                        StockInv.Reload();
                    }
                }
                else
                {
                    StockInventory StockInv = StockInventory.GetByInventoryId(refStockLedger.StockInventoryId);
                    if (StockInv != null)
                    {
                        StockInv.AverageCost = refStockLedger.AverageCost;
                        StockInv.UnitCost = refStockLedger.AverageCost;
                        if (StockInv.OnHand != refStockLedger.EndingBalance)
                            StockInv.OnHand = refStockLedger.EndingBalance;
                        if (StockInv.LastStockMovementId != refStockLedger.StockMovementId)
                            StockInv.LastStockMovementId = refStockLedger.StockMovementId;
                        StockInv.Save();
                        StockInv.Reload();
                    }
                }
            }
            // XPCollection AccountsReceivableTradeLedgerList = new XPCollection(new Session(), typeof(AccountsReceivableTradeLedger), CriteriaOperator.Parse(criteria));
            //AccountsReceivableTradeLedgerList.Sorting.Add(new SortProperty("AccountsReceivableTradeLedgerId", DevExpress.Xpo.DB.SortingDirection.Ascending));
            ledgerList = null;
            //  criteria = null;
            //  selectQry = null;
            return refStockLedger;
        }


        #region "Append"

        public Int32 Append(StockReceiptDetail stockReceiptDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            this.StockId = stockReceiptDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = stockReceiptDetail.ReceiptDate;
            this.QuantityIn = stockReceiptDetail.QuantityIn;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCost);
            this.AddedCost = Convert.ToDecimal(stockReceiptDetail.FreightCharge );
            this.AddedCost += Convert.ToDecimal(stockReceiptDetail.FreightOutCharge );
           decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;
            this.AddedUnitCost = addedUnitCost;
            this.TotalCost = Math.Round((Convert.ToDecimal(this.UnitCost) + addedUnitCost) * Convert.ToDecimal(this.QuantityIn), 2);
            this.TotalValuation = (this.UnitCost + addedUnitCost) * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            if (stockInventory != null)
                this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = stockReceiptDetail.UnitCost;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = StockReceipt.GetByStockReceiptId((int)stockReceiptDetail.StockReceiptId).HostBranchId;
            this.Save();
            stockReceiptDetail.StockMovementId = this.StockMovementId;
            stockReceiptDetail.Save();
            return this.StockMovementId;

        }

        public Int32 Append(StockConversionInDetail stockConversionInDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            this.StockId = stockConversionInDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = stockConversionInDetail.ConversionDate;
            this.QuantityIn = stockConversionInDetail.QuantityIn;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitCost = Convert.ToDecimal(stockConversionInDetail.UnitCost);
            this.AddedCost = Convert.ToDecimal(stockConversionInDetail.FreightCharge);
            this.AddedCost += Convert.ToDecimal(stockConversionInDetail.FreightOutCharge);
      decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;
            this.AddedUnitCost = addedUnitCost;
            this.TotalCost = Math.Round((Convert.ToDecimal(this.UnitCost) + addedUnitCost) * Convert.ToDecimal(this.QuantityIn), 2);
            this.TotalValuation = (this.UnitCost + addedUnitCost) * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            if (stockInventory != null)
                this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = stockConversionInDetail.UnitCost;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = StockConversion.GetByStockConversionId((int)stockConversionInDetail.StockConversionId).HostBranchId;
            this.Save();
            this.Reload();
            stockConversionInDetail.StockMovementId = this.StockMovementId;
            stockConversionInDetail.Save();
            stockConversionInDetail.Reload();
            return this.StockMovementId;

        }


        public Int32 Append(StockConversionOutDetail stockConversionOutDetail, StockInventory stockInventory, StockConversion stockConversion, Decimal averageCost, bool IsCancelItem = false, decimal quantityChange = 0)
        {
            if (stockInventory != null)
            {
                this.StockId = stockConversionOutDetail.StockId;
                this.StockInventoryId = stockInventory.StockInventoryId;
                this.PackageId = Convert.ToInt32(stockInventory.PackageId);
                this.DocumentId = Convert.ToInt32(stockConversion.DocumentId);
                this.TransactionId = stockConversion.TransactionId;
                this.TransactionDate = stockConversion.TransactionDate;
                if (quantityChange == 0)
                {
                    if (!IsCancelItem)
                    {
                        this.QuantityOut = stockConversionOutDetail.Quantity;
                        this.QuantityIn = 0;
                    }
                    else
                    {
                        this.QuantityIn = stockConversionOutDetail.Quantity;
                        this.QuantityOut = 0;
                    }
                }
                else
                {
                    if (quantityChange < 0)
                    {
                        this.QuantityOut = Math.Abs(quantityChange);
                        this.QuantityIn = 0;
                    }
                    else
                    {
                        this.QuantityIn = quantityChange;
                        this.QuantityOut = 0;
                    }
                }
                this.QuantityAdjustment = 0;
                this.EndingBalance = stockInventory.OnHand;
                this.UnitPrice = Convert.ToDecimal(stockConversionOutDetail.UnitPrice);
                this.TotalPrice = Math.Abs(Convert.ToDecimal(stockConversionOutDetail.UnitPrice * stockConversionOutDetail.Quantity));
                this.UnitCost = Convert.ToDecimal(stockConversionOutDetail.UnitCost);
                this.TotalCost = Math.Abs(Convert.ToDecimal(stockConversionOutDetail.UnitCost * stockConversionOutDetail.Quantity));
                this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
                this.AverageCost = averageCost;
                this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
                //this.LIFOUnitCost = stockConversionOutDetail.UnitCost; ;
                //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
                this.Transacted = DateTime.Now;
                this.LastStockMovementId = stockInventory.LastStockMovementId;
                this.WarehouseId = stockInventory.WarehouseId;
                this.HostBranchId = stockConversion.HostBranchId;
                this.Save();
                return this.StockMovementId;
            }
            else
                return 0;
        }


        public Int32 Append(SalesDetail salesDetail, StockInventory stockInventory, SalesHeader salesHeader, Decimal averageCost, bool IsCancelItem = false, decimal quantityChange = 0)
        {
            if (stockInventory != null)
            {
                this.StockId = salesDetail.StockId;
                this.StockInventoryId = stockInventory.StockInventoryId;
                this.PackageId = Convert.ToInt32(stockInventory.PackageId);
                this.DocumentId = Convert.ToInt32(salesHeader.DocumentId);
                this.TransactionId = salesHeader.TransactionId;
                this.TransactionDate = salesHeader.TransactionDate;
                if (quantityChange == 0)
                {
                    if (!IsCancelItem)
                    {
                        this.QuantityOut = salesDetail.Quantity;
                        this.QuantityIn = 0;
                    }
                    else
                    {
                        this.QuantityIn = salesDetail.Quantity;
                        this.QuantityOut = 0;
                    }
                }
                else
                {
                    if (quantityChange < 0)
                    {
                        this.QuantityOut = Math.Abs(quantityChange);
                        this.QuantityIn = 0;
                    }
                    else
                    {
                        this.QuantityIn = quantityChange;
                        this.QuantityOut = 0;
                    }
                }
                this.QuantityAdjustment = 0;
                this.EndingBalance = stockInventory.OnHand;
                this.UnitPrice = Convert.ToDecimal(salesDetail.UnitPrice);
                this.TotalPrice = Math.Abs(Convert.ToDecimal(salesDetail.UnitPrice * salesDetail.Quantity));
                this.UnitCost = Convert.ToDecimal(salesDetail.UnitCost);
                this.TotalCost = Math.Abs(Convert.ToDecimal(salesDetail.UnitCost * salesDetail.Quantity));
                this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
                this.AverageCost = averageCost;
                this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
                //this.LIFOUnitCost = salesDetail.UnitCost; ;
                //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
                this.Transacted = DateTime.Now;
                this.LastStockMovementId = stockInventory.LastStockMovementId;
                this.WarehouseId = stockInventory.WarehouseId;
                this.HostBranchId = salesHeader.HostBranchId;
                this.Save();
                return this.StockMovementId;
            }
            else
                return 0;
        }

        public Int32 Append(JobOrderDetail jobOrderDetail, StockInventory stockInventory, JobOrder jobOrder, Decimal averageCost, bool IsCancelItem = false, decimal quantityChange = 0)
        {
            if (stockInventory != null)
            {
                this.StockId = jobOrderDetail.StockId;
                this.StockInventoryId = stockInventory.StockInventoryId;
                this.PackageId = Convert.ToInt32(stockInventory.PackageId);
                this.DocumentId = Convert.ToInt32(jobOrder.DocumentId);
              //  this.TransactionId = jobOrder.TransactionId;
                this.TransactionDate = jobOrder.TransactionDate;
                if (quantityChange == 0)
                {
                    if (!IsCancelItem)
                    {
                        this.QuantityOut = jobOrderDetail.Quantity;
                        this.QuantityIn = 0;
                    }
                    else
                    {
                        this.QuantityIn = jobOrderDetail.Quantity;
                        this.QuantityOut = 0;
                    }
                }
                else
                {
                    if (quantityChange < 0)
                    {
                        this.QuantityOut = Math.Abs(quantityChange);
                        this.QuantityIn = 0;
                    }
                    else
                    {
                        this.QuantityIn = quantityChange;
                        this.QuantityOut = 0;
                    }
                }
                this.QuantityAdjustment = 0;
                this.EndingBalance = stockInventory.OnHand;
                this.UnitPrice = Convert.ToDecimal(jobOrderDetail.UnitPrice);
                this.TotalPrice = Math.Abs(Convert.ToDecimal(jobOrderDetail.UnitPrice * jobOrderDetail.Quantity));
                this.UnitCost = Convert.ToDecimal(jobOrderDetail.UnitCost);
                this.TotalCost = Math.Abs(Convert.ToDecimal(jobOrderDetail.UnitCost * jobOrderDetail.Quantity));
                this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
                this.AverageCost = averageCost;
                this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
                //this.LIFOUnitCost = salesDetail.UnitCost; ;
                //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
                this.Transacted = DateTime.Now;
                this.LastStockMovementId = stockInventory.LastStockMovementId;
                this.WarehouseId = stockInventory.WarehouseId;
                this.HostBranchId = jobOrder.HostBranchId;
                this.Save();
                return this.StockMovementId;
            }
            else
                return 0;
        }


        public Int32 Append(OrderExInclusion salesDetail, StockInventory stockInventory, SalesHeader salesHeader, Decimal averageCost, bool IsCancelItem = false, decimal quantityChange = 0)
        {
            this.StockId = salesDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(salesHeader.DocumentId);
            this.TransactionId = salesHeader.TransactionId;
            this.TransactionDate = salesHeader.TransactionDate;
            if (quantityChange == 0)
            {
                if (!IsCancelItem)
                {
                    this.QuantityOut = salesDetail.Quantity;
                    this.QuantityIn = 0;
                }
                else
                {
                    this.QuantityIn = salesDetail.Quantity;
                    this.QuantityOut = 0;
                }
            }
            else
            {
                if (quantityChange < 0)
                {
                    this.QuantityOut = Math.Abs(quantityChange);
                    this.QuantityIn = 0;
                }
                else
                {
                    this.QuantityIn = quantityChange;
                    this.QuantityOut = 0;
                }
            }
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitPrice = Convert.ToDecimal(salesDetail.UnitPrice);
            this.TotalPrice = Math.Abs(Convert.ToDecimal(salesDetail.UnitPrice * salesDetail.Quantity));
            this.UnitCost = Convert.ToDecimal(salesDetail.UnitCost);
            this.TotalCost = Math.Abs(Convert.ToDecimal(salesDetail.UnitCost * salesDetail.Quantity));
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            //this.LIFOUnitCost = salesDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = salesHeader.HostBranchId;
            this.Save();
            return this.StockMovementId;

        }
        public Int32 Append(DataViewRecord salesDetail, StockInventory stockInventory, SalesHeader salesHeader, Decimal averageCost)
        {
            this.StockId = stockInventory.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(salesHeader.DocumentId);
            this.TransactionId = salesHeader.TransactionId;
            this.TransactionDate = salesHeader.TransactionDate;
            this.QuantityOut = Convert.ToDecimal(salesDetail["Quantity"]);
            this.QuantityIn = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            if (!Convert.IsDBNull(salesDetail["UnitPrice"]))
                this.UnitPrice = Convert.ToDecimal(salesDetail["UnitPrice"]);
            if (!Convert.IsDBNull(salesDetail["TotalPrice"]))
                this.TotalPrice = Math.Abs(Convert.ToDecimal(salesDetail["UnitPrice"]) * Convert.ToDecimal(salesDetail["Quantity"]));
            if (!Convert.IsDBNull(salesDetail["UnitCost"]))
                this.UnitCost = Convert.ToDecimal(salesDetail["UnitCost"]);
            if (!Convert.IsDBNull(salesDetail["TotalCost"]))
                this.TotalCost = Convert.ToDecimal(salesDetail["TotalCost"]);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            //this.LIFOUnitCost = salesDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = salesHeader.HostBranchId;
            this.Save();
            return this.StockMovementId;

        }
        public Int32 Append(StockIssuanceDetail issueDetail, StockInventory stockInventory, StockIssuance issueHeader, Decimal averageCost)
        {
            this.StockId = issueDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(issueHeader.DocumentId);
            this.TransactionId = issueHeader.TransactionId;
            this.TransactionDate = issueHeader.TransactionDate;
            if (issueDetail.IsCancelled)
            {
                this.QuantityIn = issueDetail.Quantity;
                this.QuantityOut = 0;
                this.Remarks = "**CANCELLED**";
            }
            else
            {
                this.QuantityOut = issueDetail.Quantity;
                this.QuantityIn = 0;
            }
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitPrice = Convert.ToDecimal(issueDetail.UnitPrice);
            this.TotalPrice = Convert.ToDecimal(issueDetail.TotalPrice);
            this.UnitCost = Convert.ToDecimal(issueDetail.UnitCost);
            this.TotalCost = Convert.ToDecimal(issueDetail.TotalCost);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            //this.LIFOUnitCost = issueDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = issueHeader.HostBranchId;


            this.Save();
            issueDetail.StockMovementId = this.StockMovementId;
            issueDetail.Save();
            return this.StockMovementId;

        }
        public Int32 Append(StockReceiptDetail stockReceiptDetail, StockInventory stockInventory, StockReceipt stockReceiptHeader, string remarks, int transactionId, bool IsStoreMovementLedgerId = true)
        {
            this.StockId = stockReceiptDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(stockReceiptHeader.DocumentId);
            this.TransactionId = transactionId;
            this.TransactionDate = stockReceiptHeader.TransactionDate;
            this.QuantityOut = stockReceiptDetail.QuantityIn;
            this.QuantityIn = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            //this.UnitPrice = Convert.ToDecimal(issueDetail.UnitPrice);
            //this.TotalPrice = Convert.ToDecimal(issueDetail.TotalPrice);
            this.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCost);
            this.AddedCost = Convert.ToDecimal(stockReceiptDetail.FreightCharge);
            this.AddedCost += Convert.ToDecimal(stockReceiptDetail.FreightOutCharge);

            decimal addedUnitCost = 0;
            if (Convert.ToDecimal(this.QuantityIn) > 0 )
              addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) /  Convert.ToDecimal(this.QuantityIn)  : 0;
            
            this.AddedUnitCost = addedUnitCost;
            this.TotalCost = Convert.ToDecimal(stockReceiptDetail.TotalCost);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = 0;// averageCost;
            this.AverageTotalCost = 0; // Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            //this.LIFOUnitCost = issueDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.Remarks = remarks;
            this.HostBranchId = stockReceiptHeader.HostBranchId;

            this.Save();
            if (IsStoreMovementLedgerId)
            {
                stockReceiptDetail.StockMovementId = this.StockMovementId;
                stockReceiptDetail.Save();
            }
            return this.StockMovementId;

        }
       public Int32 Append(StockConversionInDetail stockConversionInDetail, StockInventory stockInventory, StockConversion stockConversion, string remarks, int transactionId, bool IsStoreMovementLedgerId = true)
        {
            this.StockId = stockConversionInDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(stockConversion.DocumentId);
            this.TransactionId = transactionId;
            this.TransactionDate = stockConversion.TransactionDate;
            this.QuantityOut = stockConversionInDetail.QuantityIn;
            this.QuantityIn = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            //this.UnitPrice = Convert.ToDecimal(issueDetail.UnitPrice);
            //this.TotalPrice = Convert.ToDecimal(issueDetail.TotalPrice);
            this.UnitCost = Convert.ToDecimal(stockConversionInDetail.UnitCost);
            this.TotalCost = Convert.ToDecimal(stockConversionInDetail.TotalCost);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = 0;// averageCost;
            this.AverageTotalCost = 0; // Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            //this.LIFOUnitCost = issueDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.Remarks = remarks;
            this.HostBranchId = stockConversion.HostBranchId;

            this.Save();
            if (IsStoreMovementLedgerId)
            {
                stockConversionInDetail.StockMovementId = this.StockMovementId;
                stockConversionInDetail.Save();
            }
            return this.StockMovementId;

        }
   public Int32 Append(StockAdjustmentDetail adjustDetail, StockInventory stockInventory, StockAdjustment adjustHeader, Decimal averageCost)
        {
            this.StockId = adjustDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(adjustHeader.DocumentId);
            this.TransactionId = adjustHeader.TransactionId;
            this.TransactionDate = adjustHeader.TransactionDate;
            this.QuantityAdjustment = adjustDetail.Quantity;
            this.QuantityIn = 0;
            this.QuantityOut = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitCost = Convert.ToDecimal(adjustDetail.UnitCost);
            this.TotalCost = Convert.ToDecimal(adjustDetail.TotalCost);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            //this.LIFOUnitCost = adjustDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = adjustHeader.HostBranchId;
            this.Save();
            return this.StockMovementId;

        }
        public Int32 Append(DeliveryDetail deliveryDetail, StockInventory stockInventory, Delivery issueHeader, Decimal averageCost, bool IsOut = true)
        {
            this.StockId = deliveryDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(issueHeader.DocumentId);
            this.TransactionId = issueHeader.TransactionId;
            this.TransactionDate = issueHeader.DeliveryDate;
            if (!IsOut || deliveryDetail.IsItemCancelled)
            {
                this.QuantityIn = deliveryDetail.Quantity;
                this.QuantityOut = 0;
                this.Remarks = "**CANCELLED**";
            }
            else
            {
                this.QuantityOut = deliveryDetail.Quantity;
                this.QuantityIn = 0;
            }
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitPrice = Convert.ToDecimal(deliveryDetail.UnitPrice);
            this.TotalPrice = Convert.ToDecimal((decimal)deliveryDetail.UnitPrice * (decimal)deliveryDetail.Quantity);
            this.UnitCost = Convert.ToDecimal(deliveryDetail.UnitCost);
            this.TotalCost = Convert.ToDecimal((decimal)deliveryDetail.UnitCost * (decimal)deliveryDetail.Quantity);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            //this.LIFOUnitCost = issueDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = issueHeader.HostBranchId;
            this.Save();
            return this.StockMovementId;

        }

        public Int32 Append(PurchaseReturnDetail purchaseReturnDetail, StockInventory stockInventory, PurchaseReturn purchaseReturnHeader, Decimal averageCost, bool IsOut = true)
        {
            this.StockId = purchaseReturnDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(purchaseReturnHeader.DocumentId);
            this.TransactionId = purchaseReturnHeader.TransactionId;
            this.TransactionDate = purchaseReturnHeader.TransactionDate;
           
            if (!IsOut || purchaseReturnDetail.IsItemCancelled)
            {
                this.QuantityIn = purchaseReturnDetail.Quantity;
                this.QuantityOut = 0;
                this.Remarks = "**CANCELLED**";
            }
            else
            {
                this.QuantityOut = purchaseReturnDetail.Quantity;
                this.QuantityIn = 0;
            }
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitPrice = Convert.ToDecimal(purchaseReturnDetail.UnitPrice);
            this.TotalPrice = Convert.ToDecimal((decimal)purchaseReturnDetail.UnitPrice * (decimal)purchaseReturnDetail.Quantity);
            this.UnitCost = Convert.ToDecimal(purchaseReturnDetail.UnitCost);
            this.TotalCost = Convert.ToDecimal((decimal)purchaseReturnDetail.UnitCost * (decimal)purchaseReturnDetail.Quantity);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            //this.LIFOUnitCost = purchaseReturnDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = purchaseReturnHeader.HostBranchId;
            this.Save();
            return this.StockMovementId;

        }


        /*
                public Int32 Append(StockConversionDetail storeStockDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
                {
                    this.StockId = storeStockDetail.InStockId;
                    this.StockInventoryId = stockInventory.StockInventoryId;
                    this.PackageId = Convert.ToInt32(stockInventory.PackageId);
                    this.DocumentId = Convert.ToInt32(DocumentId);
                    this.TransactionId = TransactionId;
                    this.TransactionDate = storeStockDetail.TransactionDate;
                    this.QuantityIn = storeStockDetail.QuantityIn;
                    this.QuantityOut = 0;
                    this.QuantityAdjustment = 0;
                    this.EndingBalance = stockInventory.OnHand;
                    this.UnitCost = Convert.ToDecimal(storeStockDetail.InUnitCost);
                    this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
                    this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
                    this.AverageCost = averageCost;
                    this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
                    this.LIFOUnitCost = storeStockDetail.InUnitCost; ;
                    this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
                    this.Transacted = DateTime.Now;
                    this.LastStockMovementId = stockInventory.LastStockMovementId;
                    this.WarehouseId = stockInventory.WarehouseId;
                    this.HostBranchId = StockConversion.GetByStockConversionId((int)storeStockDetail.StockConversionHeaderId).HostBranchId;
                    this.Save();
                    return this.StockMovementId;

                }

                public Int32 Append(StockConversionDetail storeStockDetail, StockInventory stockInventory, StockConversion storeStockHeader, Decimal averageCost)
                {
                    this.StockId = storeStockDetail.StockId;
                    this.StockInventoryId = stockInventory.StockInventoryId;
                    this.PackageId = Convert.ToInt32(stockInventory.PackageId);
                    this.DocumentId = Convert.ToInt32(storeStockHeader.DocumentId);
                    this.TransactionId = storeStockHeader.TransactionId;
                    this.TransactionDate = storeStockHeader.TransactionDate;
                    this.QuantityOut = storeStockDetail.QuantityOut;
                    this.QuantityIn = 0;
                    this.QuantityAdjustment = 0;
                    this.EndingBalance = stockInventory.OnHand;
                    this.UnitCost = Convert.ToDecimal(storeStockDetail.UnitCost);
                    this.TotalCost = Convert.ToDecimal(storeStockDetail.TotalCost);
                    this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
                    this.AverageCost = averageCost;
                    this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
                    //this.LIFOUnitCost = wholesaleToRetail.UnitCost; ;
                    //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
                    this.Transacted = DateTime.Now;
                    this.LastStockMovementId = stockInventory.LastStockMovementId;
                    this.WarehouseId = stockInventory.WarehouseId;
                    this.HostBranchId = storeStockHeader.HostBranchId;

                    this.Save();
                    return this.StockMovementId;

                }
        */
      
        public Int32 Append(StockBeginningBalanceDetail stockReceiptDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            this.StockId = stockReceiptDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = stockReceiptDetail.ReceiptDate;
            this.QuantityIn = stockReceiptDetail.QuantityIn;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            if (averageCost > 0)
            {
                this.AverageCost = averageCost;
                this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            }

            this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            this.Remarks = "Begginning Balance";
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = StockBeginningBalanceHeader.GetByStockBeginningBalanceHeaderId((int)stockReceiptDetail.StockBeginningBalanceHeaderId).HostBranchId;

            this.Save();
            return this.StockMovementId;

        }

        public Int32 Append(SalesDetail salesDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            this.StockId = salesDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.TransactionId = TransactionId;
            this.TransactionDate = DateTime.Now;
            this.QuantityIn = salesDetail.Quantity;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitCost = Convert.ToDecimal(salesDetail.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = salesDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = SalesHeader.GetBySalesHeaderId(Convert.ToInt32(salesDetail.SalesHeaderId)).HostBranchId;
            this.Save();
            return this.StockMovementId;

        }

        public Int32 Append(SalesReturnDetail salesReturnDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            this.StockId = salesReturnDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = salesReturnDetail.ReceiptDate;
            this.QuantityIn = salesReturnDetail.QuantityIn;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            this.UnitCost = Convert.ToDecimal(salesReturnDetail.UnitCost);
            this.AddedCost = Convert.ToDecimal(salesReturnDetail.FreightCharge);
            this.AddedCost += Convert.ToDecimal(salesReturnDetail.FreightOutCharge);
            decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;
            this.AddedUnitCost = addedUnitCost;
            this.TotalCost = Math.Round((Convert.ToDecimal(this.UnitCost) + addedUnitCost) * Convert.ToDecimal(this.QuantityIn), 2);
            this.TotalValuation = (this.UnitCost + addedUnitCost) * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            if (stockInventory != null)
                this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = salesReturnDetail.UnitCost;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.HostBranchId = SalesReturn.GetBySalesReturnId((int)salesReturnDetail.SalesReturnId).HostBranchId;
            this.Save();
            salesReturnDetail.StockMovementId = this.StockMovementId;
            salesReturnDetail.Save();
            return this.StockMovementId;

        }

        public Int32 Append(SalesReturnDetail salesReturnDetail, StockInventory stockInventory, SalesReturn salesReturnHeader, string remarks, int transactionId, bool IsStoreMovementLedgerId = true)
        {
            this.StockId = salesReturnDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(salesReturnHeader.DocumentId);
            this.TransactionId = transactionId;
            this.TransactionDate = salesReturnHeader.TransactionDate;
            this.QuantityOut = salesReturnDetail.QuantityIn;
            this.QuantityIn = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = stockInventory.OnHand;
            //this.UnitPrice = Convert.ToDecimal(issueDetail.UnitPrice);
            //this.TotalPrice = Convert.ToDecimal(issueDetail.TotalPrice);
            this.UnitCost = Convert.ToDecimal(salesReturnDetail.UnitCost);
            this.AddedCost = Convert.ToDecimal(salesReturnDetail.FreightCharge);
            this.AddedCost += Convert.ToDecimal(salesReturnDetail.FreightOutCharge);

            decimal addedUnitCost = 0;
            if (Convert.ToDecimal(this.QuantityIn) > 0)
                addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;

            this.AddedUnitCost = addedUnitCost;
            this.TotalCost = Convert.ToDecimal(salesReturnDetail.TotalCost);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = 0;// averageCost;
            this.AverageTotalCost = 0; // Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            //this.LIFOUnitCost = issueDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)),2);
            this.Transacted = DateTime.Now;
            this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;
            this.Remarks = remarks;
            this.HostBranchId = salesReturnHeader.HostBranchId;

            this.Save();
            if (IsStoreMovementLedgerId)
            {
                salesReturnDetail.StockMovementId = this.StockMovementId;
                salesReturnDetail.Save();
            }
            return this.StockMovementId;

        }


        #endregion "Append"


        #region "Edit"


        public StockMovementLedger EditUnitCostEntry(Decimal unitCost)
        {
            Decimal previousBalance = this.EndingBalance + this.QuantityIn;
            // this.QuantityIn = newStockReceiptValues.QuantityIn ;
            //this.TransactionDate = DateTime.Now;
            // this.QuantityIn = 0;
            //this.QuantityOut = 0;
            // this.QuantityAdjustment = 0;
            // this.EndingBalance = previousBalance - this.QuantityIn;

            this.UnitCost = Convert.ToDecimal(unitCost);
            if (this.QuantityIn > 0)
                this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            if (this.QuantityOut > 0)
                this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            if (this.QuantityAdjustment != 0)
                this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityAdjustment);


            //this.TotalValuation = this.Unitcost * Convert.ToDecimal(this.EndingBalance);
            //this.AverageCost
            //this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            if (this.LastStockMovementId > 0)
            {
                StockMovementLedger lastStockMovementLedger;
                lastStockMovementLedger = new StockMovementLedger();
                lastStockMovementLedger = lastStockMovementLedger.Load(Convert.ToInt32(this.LastStockMovementId));
                if (lastStockMovementLedger.EndingBalance > 0 && this.QuantityIn > 0)

                    this.AverageCost = (lastStockMovementLedger.TotalValuation + Convert.ToDecimal(this.TotalCost)) / (Convert.ToDecimal(this.EndingBalance));
                else
                    this.AverageCost = this.UnitCost;
                this.TotalValuation = this.AverageCost * Convert.ToDecimal(this.EndingBalance);
            }
            else
            {
                this.AverageCost = this.UnitCost;
                this.TotalValuation = this.AverageCost * Convert.ToDecimal(this.EndingBalance);


            }
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);


            this.Save();

            this.UpdateStockMovementBalancesRestDownward(this);



            return this;

        }


        public void Edit(StockReceiptDetail stockReceiptDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            //StockMovementLedger stockMovementLedger = null;
            //if (stockReceiptDetail.StockMovementId != null)
            //    stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId));
            StockMovementLedger lastMovementLedger = null;
            if (stockInventory == null)
                stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(stockReceiptDetail.InventoryId), session: this.Session);
            if (this.LastStockMovementId != null)
            {
                lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(this.LastStockMovementId), session: this.Session);
                if (lastMovementLedger == null)
                    lastMovementLedger = new StockMovementLedger(this.Session);
            }
            else
            {
                lastMovementLedger = new StockMovementLedger(this.Session);
                lastMovementLedger.EndingBalance = 0;
            }
            this.StockId = stockReceiptDetail.StockId;
            if (this.StockInventoryId == 0 && stockInventory.StockInventoryId > 0)
                this.StockInventoryId = stockInventory.StockInventoryId;

            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = stockReceiptDetail.ReceiptDate;
            this.QuantityIn = stockReceiptDetail.QuantityIn;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = lastMovementLedger.EndingBalance + this.QuantityIn;
            this.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCost);
            this.AddedCost = Convert.ToDecimal(stockReceiptDetail.FreightCharge);
            this.AddedCost += Convert.ToDecimal(stockReceiptDetail.FreightOutCharge);
            decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;
            this.AddedUnitCost = addedUnitCost;
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            // this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;

            this.Save();
            // return this.StockMovementId;

        }


        public void Edit(SalesReturnDetail salesReturnDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            //StockMovementLedger stockMovementLedger = null;
            //if (salesReturnDetail.StockMovementId != null)
            //    stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(salesReturnDetail.StockMovementId));
            StockMovementLedger lastMovementLedger = null;
            if (stockInventory == null)
                stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(salesReturnDetail.InventoryId), session: this.Session);
            if (this.LastStockMovementId != null)
            {
                lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(this.LastStockMovementId), session: this.Session);
                if (lastMovementLedger == null)
                    lastMovementLedger = new StockMovementLedger(this.Session);
            }
            else
            {
                lastMovementLedger = new StockMovementLedger(this.Session);
                lastMovementLedger.EndingBalance = 0;
            }
            this.StockId = salesReturnDetail.StockId;
            if (this.StockInventoryId == 0 && stockInventory.StockInventoryId > 0)
                this.StockInventoryId = stockInventory.StockInventoryId;

            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = salesReturnDetail.ReceiptDate;
            this.QuantityIn = salesReturnDetail.QuantityIn;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = lastMovementLedger.EndingBalance + this.QuantityIn;
            this.UnitCost = Convert.ToDecimal(salesReturnDetail.UnitCost);
            this.AddedCost = Convert.ToDecimal(salesReturnDetail.FreightCharge);
            this.AddedCost += Convert.ToDecimal(salesReturnDetail.FreightOutCharge);
            decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;
            this.AddedUnitCost = addedUnitCost;
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = salesReturnDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            // this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;

            this.Save();
            // return this.StockMovementId;
        }


        public void Edit(StockConversionInDetail StockConversionInDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            //StockMovementLedger stockMovementLedger = null;
            //if (stockConversionInDetail.StockMovementId != null)
            //    stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockConversionInDetail.StockMovementId));
            StockMovementLedger lastMovementLedger = null;
            if (stockInventory == null)
                stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(StockConversionInDetail.InventoryId), session: this.Session);
            if (this.LastStockMovementId != null)
            {
                lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(this.LastStockMovementId), session: this.Session);
                if (lastMovementLedger == null)
                    lastMovementLedger = new StockMovementLedger(this.Session);
            }
            else
            {
                lastMovementLedger = new StockMovementLedger(this.Session);
                lastMovementLedger.EndingBalance = 0;
            }
            this.StockId = StockConversionInDetail.StockId;
            if (this.StockInventoryId == 0 && stockInventory.StockInventoryId > 0)
                this.StockInventoryId = stockInventory.StockInventoryId;

            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = StockConversionInDetail.ConversionDate;
            this.QuantityIn = StockConversionInDetail.QuantityIn;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = lastMovementLedger.EndingBalance + this.QuantityIn;
            this.UnitCost = Convert.ToDecimal(StockConversionInDetail.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = StockConversionInDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            // this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;

            this.Save();
            // return this.StockMovementId;

        }




        public void Edit(StockBeginningBalanceDetail stockReceiptDetail, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            //StockMovementLedger stockMovementLedger = null;
            //if (stockReceiptDetail.StockMovementId != null)
            //    stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId));
            StockMovementLedger lastMovementLedger = null;
            if (stockInventory == null)
                stockInventory = StockInventory.GetByInventoryId(Convert.ToInt32(stockReceiptDetail.InventoryId), session: this.Session);
            if (this.LastStockMovementId != null)
            {
                lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(this.LastStockMovementId), session: this.Session);
                if (lastMovementLedger == null)
                    lastMovementLedger = new StockMovementLedger(this.Session);
            }
            else
            {
                lastMovementLedger = new StockMovementLedger(this.Session);
                lastMovementLedger.EndingBalance = 0;
            }
            this.StockId = stockReceiptDetail.StockId;
            if (this.StockInventoryId == 0 && stockInventory.StockInventoryId > 0)
                this.StockInventoryId = stockInventory.StockInventoryId;

            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = stockReceiptDetail.ReceiptDate;
            this.QuantityIn = stockReceiptDetail.QuantityIn;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = lastMovementLedger.EndingBalance + this.QuantityIn;
            this.UnitCost = Convert.ToDecimal(stockReceiptDetail.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            // this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;

            this.Save();
            this.Reload();
            // return this.StockMovementId;

        }



        public void Edit(StockIssuanceDetail stockIssuanceDetail, StockIssuance issueHeader, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            //StockMovementLedger stockMovementLedger = null;
            //if (stockReceiptDetail.StockMovementId != null)
            //    stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId));

            StockMovementLedger lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(this.LastStockMovementId));

            this.StockId = stockIssuanceDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = issueHeader.TransactionDate;
            this.QuantityOut = stockIssuanceDetail.Quantity;
            this.QuantityIn = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = lastMovementLedger.EndingBalance - this.QuantityOut;
            this.UnitCost = Convert.ToDecimal(stockIssuanceDetail.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = stockIssuanceDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.UnitPrice = stockIssuanceDetail.UnitPrice;
            this.TotalPrice = stockIssuanceDetail.TotalPrice;
            this.Transacted = DateTime.Now;
            // this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;

            this.Save();
            // return this.StockMovementId;

        }


        public void Edit(DeliveryDetail deliveryDetail, Delivery deliveryHeader, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            //StockMovementLedger stockMovementLedger = null;
            //if (stockReceiptDetail.StockMovementId != null)
            //    stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId));

            StockMovementLedger lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(this.LastStockMovementId));

            this.StockId = deliveryDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = deliveryHeader.DeliveryDate;
            this.QuantityOut = deliveryDetail.Quantity;
            this.QuantityIn = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = lastMovementLedger.EndingBalance - this.QuantityOut;
            this.UnitCost = Convert.ToDecimal(deliveryDetail.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = deliveryDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.UnitPrice = deliveryDetail.UnitPrice;
            this.TotalPrice = deliveryDetail.TotalAmount;
            this.Transacted = DateTime.Now;
            // this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;

            this.Save();
            // return this.StockMovementId;

        }


        public void Edit(PurchaseReturnDetail purchaseReturnDetail, PurchaseReturn purchaseReturnHeader, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            //StockMovementLedger stockMovementLedger = null;
            //if (stockReceiptDetail.StockMovementId != null)
            //    stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId));

            StockMovementLedger lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(this.LastStockMovementId));

            this.StockId = purchaseReturnDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = purchaseReturnHeader.TransactionDate;
            this.QuantityOut = purchaseReturnDetail.Quantity;
            this.QuantityIn = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = lastMovementLedger.EndingBalance - this.QuantityOut;
            this.UnitCost = Convert.ToDecimal(purchaseReturnDetail.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = purchaseReturnDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.UnitPrice = purchaseReturnDetail.UnitPrice;
            this.TotalPrice = purchaseReturnDetail.TotalPrice;
            this.Transacted = DateTime.Now;
            // this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;

            this.Save();
            // return this.StockMovementId;

        }



        public StockMovementLedger EditEntry(SalesDetail newSalesEntryValues)
        {
            Decimal previousBalance = this.EndingBalance + this.QuantityOut;
            this.QuantityOut = newSalesEntryValues.Quantity;
            //this.TransactionDate = DateTime.Now;
            this.QuantityIn = 0;
            //this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = previousBalance - this.QuantityOut;
            this.UnitCost = Convert.ToDecimal(newSalesEntryValues.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            //this.AverageCost
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);
            //this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.UnitPrice = newSalesEntryValues.UnitPrice;
            this.TotalPrice = Convert.ToDecimal(newSalesEntryValues.TotalAmount);

            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            this.Save();

            this.UpdateStockMovementBalancesRestDownward(this);



            return this;

        }


        public StockMovementLedger EditEntry(StockConversionOutDetail stockConversionOutDetail)
        {
            Decimal previousBalance = this.EndingBalance + this.QuantityOut;
            this.QuantityOut = stockConversionOutDetail.Quantity;
            //this.TransactionDate = DateTime.Now;
            this.QuantityIn = 0;
            //this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = previousBalance - this.QuantityOut;
            this.UnitCost = Convert.ToDecimal(stockConversionOutDetail.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            //this.AverageCost
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);
            //this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.UnitPrice = stockConversionOutDetail.UnitPrice;
            this.TotalPrice = Convert.ToDecimal(stockConversionOutDetail.TotalAmount);

            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            this.Save();

            this.UpdateStockMovementBalancesRestDownward(this);



            return this;

        }



        public StockMovementLedger EditEntry(StockIssuanceDetail newIssuanceEntryValues)
        {
            Decimal previousBalance = this.EndingBalance + this.QuantityOut;
            this.QuantityOut = newIssuanceEntryValues.Quantity;
            //this.TransactionDate = DateTime.Now;
            this.QuantityIn = 0;
            //this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = previousBalance - this.QuantityOut;
            this.UnitCost = Convert.ToDecimal(newIssuanceEntryValues.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.UnitPrice = Convert.ToDecimal(newIssuanceEntryValues.UnitPrice);
            this.TotalPrice = Convert.ToDecimal(newIssuanceEntryValues.TotalPrice);
            //this.AverageCost
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);
            //this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            this.Save();

            this.UpdateStockMovementBalancesRestDownward(this);



            return this;

        }


        public StockMovementLedger EditEntry(DeliveryDetail newIssuanceEntryValues)
        {
            Decimal previousBalance = this.EndingBalance + this.QuantityOut;
            this.QuantityOut = newIssuanceEntryValues.Quantity;
            //this.TransactionDate = DateTime.Now;
            this.QuantityIn = 0;
            //this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = previousBalance - this.QuantityOut;
            this.UnitCost = Convert.ToDecimal(newIssuanceEntryValues.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.UnitPrice = Convert.ToDecimal(newIssuanceEntryValues.UnitPrice);
            this.TotalPrice = Convert.ToDecimal(newIssuanceEntryValues.TotalAmount);
            //this.AverageCost
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);
            //this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            this.Save();

            this.UpdateStockMovementBalancesRestDownward(this);



            return this;

        }

        public StockMovementLedger EditEntry(StockReceiptDetail newStockReceiptValues)
        {
            Decimal previousBalance = this.EndingBalance - this.QuantityIn;
            if (previousBalance == 0)
            {
                this.AverageCost = Convert.ToDecimal(newStockReceiptValues.UnitCostTaxIncluded);
                this.AverageCost += newStockReceiptValues.FreightCharge / (this.QuantityIn + newStockReceiptValues.QuantityIn);
            }

            this.QuantityIn += newStockReceiptValues.QuantityIn;

           // this.AddedCost = newStockReceiptValues.FreightCharge;
            this.AddedCost = Convert.ToDecimal(newStockReceiptValues.FreightCharge);
            this.AddedCost += Convert.ToDecimal(newStockReceiptValues.FreightOutCharge);
            decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;
            this.AddedUnitCost = addedUnitCost;

            //   this.AddedCost = Convert.ToDecimal(stockReceiptDetail.FreightCharge);

            //this.TransactionDate = DateTime.Now;
            // this.QuantityIn = 0;
            //this.QuantityOut = 0;

            this.QuantityAdjustment = 0;

            this.EndingBalance = previousBalance + this.QuantityIn;

            this.UnitCost = Convert.ToDecimal(newStockReceiptValues.UnitCostTaxIncluded);
           // decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;

          //  this.AddedUnitCost = addedUnitCost;

            decimal totalCost = (Convert.ToDecimal(this.UnitCost) + addedUnitCost) * Convert.ToDecimal(this.QuantityIn);
            this.TotalCost = Math.Round(totalCost, 2);

            this.TotalValuation = (this.UnitCost + addedUnitCost) * Convert.ToDecimal(this.EndingBalance);

            //  this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            //  this.TotalValuation = (this.UnitCost * Convert.ToDecimal(this.EndingBalance) + Convert.ToDecimal(this.AddedCost));
            if (this.LastStockMovementId != null)
            {
                var previousStockMovementLedger = StockMovementLedger.GetByStockMovementId((int)this.LastStockMovementId);
                var totalValuation = (previousStockMovementLedger.EndingBalance * previousStockMovementLedger.AverageCost) + totalCost;
                if (this.EndingBalance > 0)
                    this.AverageCost = totalValuation / this.EndingBalance;
                else
                    this.AverageCost = 0;
            }
            else
            {
                if (this.EndingBalance > 0)
                    this.AverageCost = this.TotalValuation / Convert.ToDecimal(this.EndingBalance);
                else
                    this.AverageCost = 0;
            }
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);

            //  this.TotalValuation = (this.UnitCost + addedUnitCost) * Convert.ToDecimal(this.EndingBalance);
            this.LIFOUnitCost = Convert.ToDecimal(newStockReceiptValues.UnitCostTaxIncluded);
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(this.EndingBalance)), 2);

            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            this.Save();
            this.UpdateStockMovementBalancesRestDownward(this);
            return this;

        }


        public StockMovementLedger EditEntry(StockConversionInDetail newStockConversionValues)
        {
            Decimal previousBalance = this.EndingBalance - this.QuantityIn;
            if (previousBalance == 0)
            {
                this.AverageCost = Convert.ToDecimal(newStockConversionValues.UnitCostTaxIncluded);
                this.AverageCost += newStockConversionValues.FreightCharge / (this.QuantityIn + newStockConversionValues.QuantityIn);
            }

            this.QuantityIn += newStockConversionValues.QuantityIn;

            this.AddedCost = newStockConversionValues.FreightCharge;

            //   this.AddedCost = Convert.ToDecimal(StockConversionInDetail.FreightCharge);

            //this.TransactionDate = DateTime.Now;
            // this.QuantityIn = 0;
            //this.QuantityOut = 0;

            this.QuantityAdjustment = 0;

            this.EndingBalance = previousBalance + this.QuantityIn;

            this.UnitCost = Convert.ToDecimal(newStockConversionValues.UnitCostTaxIncluded);
            decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;

            this.AddedUnitCost = addedUnitCost;

            decimal totalCost = (Convert.ToDecimal(this.UnitCost) + addedUnitCost) * Convert.ToDecimal(this.QuantityIn);
            this.TotalCost = Math.Round(totalCost, 2);

            this.TotalValuation = (this.UnitCost + addedUnitCost) * Convert.ToDecimal(this.EndingBalance);

            //  this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            //  this.TotalValuation = (this.UnitCost * Convert.ToDecimal(this.EndingBalance) + Convert.ToDecimal(this.AddedCost));
            if (this.LastStockMovementId != null)
            {
                var previousStockMovementLedger = StockMovementLedger.GetByStockMovementId((int)this.LastStockMovementId);
                var totalValuation = (previousStockMovementLedger.EndingBalance * previousStockMovementLedger.AverageCost) + totalCost;
                if (this.EndingBalance > 0)
                    this.AverageCost = totalValuation / this.EndingBalance;
                else
                    this.AverageCost = 0;
            }
            else
            {
                if (this.EndingBalance > 0)
                    this.AverageCost = this.TotalValuation / Convert.ToDecimal(this.EndingBalance);
                else
                    this.AverageCost = 0;
            }
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);

            //  this.TotalValuation = (this.UnitCost + addedUnitCost) * Convert.ToDecimal(this.EndingBalance);
            this.LIFOUnitCost = Convert.ToDecimal(newStockConversionValues.UnitCostTaxIncluded);
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(this.EndingBalance)), 2);

            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            this.Save();
            this.UpdateStockMovementBalancesRestDownward(this);
            return this;

        }


        public StockMovementLedger EditEntry(SalesReturnDetail newSalesReturnValues)
        {
            Decimal previousBalance = this.EndingBalance - this.QuantityIn;
            if (previousBalance == 0)
            {
                this.AverageCost = Convert.ToDecimal(newSalesReturnValues.UnitCostTaxIncluded);
                this.AverageCost += newSalesReturnValues.FreightCharge / (this.QuantityIn + newSalesReturnValues.QuantityIn);
            }

            this.QuantityIn += newSalesReturnValues.QuantityIn;

            // this.AddedCost = newSalesReturnValues.FreightCharge;
            this.AddedCost = Convert.ToDecimal(newSalesReturnValues.FreightCharge);
            this.AddedCost += Convert.ToDecimal(newSalesReturnValues.FreightOutCharge);
            decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;
            this.AddedUnitCost = addedUnitCost;

            //   this.AddedCost = Convert.ToDecimal(salesReturnDetail.FreightCharge);

            //this.TransactionDate = DateTime.Now;
            // this.QuantityIn = 0;
            //this.QuantityOut = 0;

            this.QuantityAdjustment = 0;

            this.EndingBalance = previousBalance + this.QuantityIn;

            this.UnitCost = Convert.ToDecimal(newSalesReturnValues.UnitCostTaxIncluded);
            // decimal addedUnitCost = Convert.ToDecimal(this.AddedCost) > 0 ? Convert.ToDecimal(this.AddedCost) / Convert.ToDecimal(this.QuantityIn) : 0;

            //  this.AddedUnitCost = addedUnitCost;

            decimal totalCost = (Convert.ToDecimal(this.UnitCost) + addedUnitCost) * Convert.ToDecimal(this.QuantityIn);
            this.TotalCost = Math.Round(totalCost, 2);

            this.TotalValuation = (this.UnitCost + addedUnitCost) * Convert.ToDecimal(this.EndingBalance);

            //  this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            //  this.TotalValuation = (this.UnitCost * Convert.ToDecimal(this.EndingBalance) + Convert.ToDecimal(this.AddedCost));
            if (this.LastStockMovementId != null)
            {
                var previousStockMovementLedger = StockMovementLedger.GetByStockMovementId((int)this.LastStockMovementId);
                var totalValuation = (previousStockMovementLedger.EndingBalance * previousStockMovementLedger.AverageCost) + totalCost;
                if (this.EndingBalance > 0)
                    this.AverageCost = totalValuation / this.EndingBalance;
                else
                    this.AverageCost = 0;
            }
            else
            {
                if (this.EndingBalance > 0)
                    this.AverageCost = this.TotalValuation / Convert.ToDecimal(this.EndingBalance);
                else
                    this.AverageCost = 0;
            }
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);

            //  this.TotalValuation = (this.UnitCost + addedUnitCost) * Convert.ToDecimal(this.EndingBalance);
            this.LIFOUnitCost = Convert.ToDecimal(newSalesReturnValues.UnitCostTaxIncluded);
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(this.EndingBalance)), 2);

            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            this.Save();
            this.UpdateStockMovementBalancesRestDownward(this);
            return this;

        }

        public StockMovementLedger EditEntry(PurchaseReturnDetail newIssuanceEntryValues)
        {
            Decimal previousBalance = this.EndingBalance + this.QuantityOut;
            this.QuantityOut = newIssuanceEntryValues.Quantity;
            //this.TransactionDate = DateTime.Now;
            this.QuantityIn = 0;
            //this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = previousBalance - this.QuantityOut;
            this.UnitCost = Convert.ToDecimal(newIssuanceEntryValues.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
           // this.UnitPrice = Convert.ToDecimal(newIssuanceEntryValues.UnitPrice);
           // this.TotalPrice = Convert.ToDecimal(newIssuanceEntryValues.TotalAmount);
            //this.AverageCost
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);
            //this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            this.Save();

            this.UpdateStockMovementBalancesRestDownward(this);



            return this;

        }




        /*
                public StockMovementLedger EditEntry(StockConversionDetail newStockReceiptValues)
                {
                    Decimal previousBalance = this.EndingBalance + this.QuantityIn;
                    this.QuantityIn = newStockReceiptValues.QuantityOut.Quantity;
                    //this.TransactionDate = DateTime.Now;
                    //this.QuantityIn = 0;
                    //this.QuantityOut = 0;
                    this.QuantityAdjustment = 0;
                    this.EndingBalance = previousBalance - this.QuantityIn;
                    this.UnitCost = Convert.ToDecimal(newStockReceiptValues.InUnitCost);
                    this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
                    this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
                    //this.AverageCost
                    this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);
                    //this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
                    //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
                    this.Transacted = DateTime.Now;
                    //this.LastStockMovementId = stockInventory.LastStockMovementId;

                    this.Save();

                    this.UpdateStockMovementBalancesRestDownward(this);



                    return this;

                }

        */

        #endregion "Edit"

        #region "ReverseEntry"

        public void ReverseEntry(StockIssuanceDetail stockIssuanceDetail, StockIssuance issueHeader, StockInventory stockInventory, int DocumentId, Int32 TransactionId, Decimal averageCost)
        {
            //StockMovementLedger stockMovementLedger = null;
            //if (stockReceiptDetail.StockMovementId != null)
            //    stockMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(stockReceiptDetail.StockMovementId));

            StockMovementLedger lastMovementLedger = StockMovementLedger.GetByStockMovementId(Convert.ToInt32(this.LastStockMovementId));

            this.StockId = stockIssuanceDetail.StockId;
            this.StockInventoryId = stockInventory.StockInventoryId;
            this.PackageId = Convert.ToInt32(stockInventory.PackageId);
            this.DocumentId = Convert.ToInt32(DocumentId);
            this.TransactionId = TransactionId;
            this.TransactionDate = issueHeader.TransactionDate;
            this.QuantityIn = stockIssuanceDetail.Quantity;
            this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = lastMovementLedger.EndingBalance + this.QuantityIn;
            this.UnitCost = Convert.ToDecimal(stockIssuanceDetail.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityOut);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            this.AverageCost = averageCost;
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(stockInventory.OnHand) * averageCost, 2);
            this.LIFOUnitCost = stockIssuanceDetail.UnitCost; ;
            this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.UnitPrice = stockIssuanceDetail.UnitPrice;
            this.TotalPrice = stockIssuanceDetail.TotalPrice;
            this.Transacted = DateTime.Now;
            // this.LastStockMovementId = stockInventory.LastStockMovementId;
            this.WarehouseId = stockInventory.WarehouseId;

            this.Save();
            // return this.StockMovementId;

        }


        public StockMovementLedger ReverseEntry(StockReceiptDetail newStockReceiptValues)
        {
            Decimal previousBalance = this.EndingBalance - this.QuantityIn;
            if (previousBalance == 0)
                this.AverageCost = Convert.ToDecimal(newStockReceiptValues.UnitCost);
            this.QuantityIn += newStockReceiptValues.QuantityIn;
            //this.TransactionDate = DateTime.Now;
            // this.QuantityIn = 0;
            //this.QuantityOut = 0;
            this.QuantityAdjustment = 0;
            this.EndingBalance = previousBalance + this.QuantityIn;
            this.UnitCost = Convert.ToDecimal(newStockReceiptValues.UnitCost);
            this.TotalCost = this.UnitCost * Convert.ToDecimal(this.QuantityIn);
            this.TotalValuation = this.UnitCost * Convert.ToDecimal(this.EndingBalance);
            //this.AverageCost
            this.AverageTotalCost = Math.Round(Convert.ToDecimal(this.EndingBalance) * this.AverageCost, 2);
            //this.LIFOUnitCost = stockReceiptDetail.UnitCost; ;
            //this.LIFOTotalCost = Math.Round(Convert.ToDecimal(this.LIFOUnitCost * Convert.ToDecimal(stockInventory.OnHand)), 2);
            this.Transacted = DateTime.Now;
            //this.LastStockMovementId = stockInventory.LastStockMovementId;

            this.Save();

            this.UpdateStockMovementBalancesRestDownward(this);



            return this;

        }


        #endregion "ReverseEntry"

    }
}
