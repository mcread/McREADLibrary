using DevExpress.Xpo;
using Enterprise.Types.Generated.XPO.HelperClasses;
using Enterprise.Types.GeneratedTypes.XPO;
using Microsoft.Office.Interop.Outlook;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Enterprise.Controls.Liquidation;
using DevExpress.Charts.Designer.Native;

namespace Enterprise.Controls.Liquidation
{
    public static class StockReceivingCostingExtensions
    {
        public static List<StockReceivingCostingInfo> GetTotalByPurchaseOrder0(
            this EnterpriseDataset enterpriseDataset,
            bool isEditMode = false)
        {
            // First, process all rows to clean up data
            ProcessDataRows(enterpriseDataset.StockTransactionDetail.Rows, isEditMode);

            var transactions = enterpriseDataset.StockTransactionDetail.AsEnumerable()
                .Where(row => row.Field<decimal>("Quantity") > 0);

            var result = new List<StockReceivingCostingInfo>();

            // Group by composite key: PurchaseOrderId and PurchaseRequestBranchId
            var purchaseOrderGroups = transactions
                .GroupBy(row => new
                {
                    PurchaseOrderId = row.Field<int>("PurchaseOrderId"),
                    PurchaseRequestBranchId = row.Field<int>("PurchaseRequestBranchId")
                });

            foreach (var poGroup in purchaseOrderGroups)
            {
                var key = poGroup.Key;

                // Process each purchase order group
                var poItem = ProcessPurchaseOrderGroup(poGroup, key.PurchaseOrderId, key.PurchaseRequestBranchId, isEditMode);
                result.Add(poItem);
            }

            return result;
        }


        private static void ProcessDataRows(DataRowCollection rows, bool isEditMode)
        {
            foreach (DataRow row in rows)
            {
                // Handle IsSelected
                if (Convert.IsDBNull(row["IsSelected"]))
                    row["IsSelected"] = false;

                // Handle VoucherId
                row["VoucherId"] = GetValidVoucherId(row, "VoucherId");

                // Handle LiquidationVoucherId
                if (row.Table.Columns.Contains("LiquidationVoucherId"))
                {
                    row["LiquidationVoucherId"] = GetValidVoucherId(row, "LiquidationVoucherId");
                }

                // Set default values for null fields
                SetDefaultIfNull(row, "PurchaseOrderId", 0);
                SetDefaultIfNull(row, "PurchaseRequestBranchId", 0);
                SetDefaultIfNull(row, "Quantity", 0);
                SetDefaultIfNull(row, "VAT_InputAmount", 0m);
                SetDefaultIfNull(row, "Discount", 0m);
                SetDefaultIfNull(row, "FreightIn", 0m);
                SetDefaultIfNull(row, "StockReceiptDetailId", 0);
                SetDefaultIfNull(row, "CostCenterId", 0);
                SetDefaultIfNull(row, "PrepaymentDocumentIds", string.Empty);
                SetDefaultIfNull(row, "StockReceiptId", 0);
                SetDefaultIfNull(row, "PurchaseOrderStockId", 0);
                SetDefaultIfNull(row, "VoucherId", 0);

                // Handle new columns for edit mode
                if (isEditMode)
                {
                    if (row.Table.Columns.Contains("LiquidationDocumentIds"))
                        SetDefaultIfNull(row, "LiquidationDocumentIds", string.Empty);

                    if (row.Table.Columns.Contains("APDocumentIds"))
                        SetDefaultIfNull(row, "APDocumentIds", string.Empty);
                }
            }
        }

        private static object GetValidVoucherId(DataRow row, string columnName)
        {
            if (!row.Table.Columns.Contains(columnName) || Convert.IsDBNull(row[columnName]))
                return 0;

            var voucherId = Convert.ToInt32(row[columnName]);
            if (voucherId == 0) return 0;

            var vHeader = VoucherHeader.GetByVoucherId(voucherId);
            return vHeader?.IsCancelled == true ? 0 : voucherId;
        }

        private static void SetDefaultIfNull(DataRow row, string column, object defaultValue)
        {
            if (row.Table.Columns.Contains(column) && Convert.IsDBNull(row[column]))
            {
                row[column] = defaultValue;
            }
        }

        private static StockReceivingCostingInfo ProcessPurchaseOrderGroup(
            IGrouping<dynamic, DataRow> poGroup,
            int purchaseOrderId,
            int purchaseRequestBranchId,
            bool isEditMode)
        {
            var poItem = new StockReceivingCostingInfo
            {
                PurchaseOrderId = purchaseOrderId,
                PurchaseRequestBranchId = purchaseRequestBranchId,
                StockWithPOItems = new List<StockReceivingCostingInfo>(),
                StockWithoutPOItems = new List<StockReceivingCostingInfo>() // Initialize empty for PO items
            };

            if (purchaseOrderId > 0)
            {
                // This is a PO item - get common PO-level fields from first row
                var firstRow = poGroup.First();
                poItem.CostCenterId = firstRow.Field<int>("CostCenterId");
                // Group by line item details within this PO
                var lineItemGroups = poGroup
                    .GroupBy(row => new
                    {
                        //VoucherId = row.Field<int>("VoucherId"),
                         PurchaseOrderStockId = row.Field<int>("PurchaseOrderStockId"),
                         StockReceiptId = row.Field<int>("StockReceiptId"),
                         StockReceiptDetailId = row.Field<int>("StockReceiptDetailId"),
                        // PrepaymentDocumentIds = row.Field<string>("PrepaymentDocumentIds") ?? string.Empty,
                        // Include existing document IDs for edit mode
                        // ExistingLiquidationDocumentIds = isEditMode ?
                       //     row.Field<string>("LiquidationDocumentIds") ?? string.Empty : string.Empty,
                       //  ExistingAPDocumentIds = isEditMode ?
                        //    row.Field<string>("APDocumentIds") ?? string.Empty : string.Empty,
                        // For grouping identical line items
                           });

                foreach (var lineGroup in lineItemGroups)
                {
                    var lineItem = CreateLineItem(lineGroup, purchaseOrderId, purchaseRequestBranchId, isEditMode);
                    poItem.StockWithPOItems.Add(lineItem);
                }

                // Aggregate totals at PO level
                poItem.TotalCost = poItem.StockWithPOItems.Sum(x => x.TotalCost);
                poItem.TotalCostTaxExcluded = poItem.StockWithPOItems.Sum(x => x.TotalCostTaxExcluded);
                poItem.TotalCostTaxIncluded = poItem.StockWithPOItems.Sum(x => x.TotalCostTaxIncluded);
                poItem.VAT_InputAmount = poItem.StockWithPOItems.Sum(x => x.VAT_InputAmount);
                poItem.Discount = poItem.StockWithPOItems.Sum(x => x.Discount);
                poItem.FreightIn = poItem.StockWithPOItems.Sum(x => x.FreightIn);
                poItem.Quantity = poItem.StockWithPOItems.Sum(x => x.Quantity);

                // Combine document IDs from all line items at PO level for edit mode
                //if (isEditMode)
                //{
                    poItem.LiquidationDocumentIds = string.Join(", ", poItem.StockWithPOItems
                        .Where(x => !string.IsNullOrEmpty(x.LiquidationDocumentIds))
                        .SelectMany(x => GetIdsFromString(x.LiquidationDocumentIds))
                        .Distinct()
                        .OrderBy(id => id)
                        .Select(id => id.ToString()));

                    poItem.APDocumentIds = string.Join(", ", poItem.StockWithPOItems
                        .Where(x => !string.IsNullOrEmpty(x.APDocumentIds))
                        .SelectMany(x => GetIdsFromString(x.APDocumentIds))
                        .Distinct()
                        .OrderBy(id => id)
                        .Select(id => id.ToString()));

                    poItem.PrepaymentDocumentIds = string.Join(", ", poItem.StockWithPOItems
                        .Where(x => !string.IsNullOrEmpty(x.PrepaymentDocumentIds))
                        .SelectMany(x => GetIdsFromString(x.PrepaymentDocumentIds))
                        .Distinct()
                        .OrderBy(id => id)
                        .Select(id => id.ToString()));
                //}


                poItem.StockReceiptDetailIds = string.Join(", ", poItem.StockWithPOItems
                    .Where(x => !string.IsNullOrEmpty(x.StockReceiptDetailIds))
                    .SelectMany(x => GetIdsFromString(x.StockReceiptDetailIds))
                    .Distinct()
                    .OrderBy(id => id)
                    .Select(id => id.ToString()));

                // Create item description for the PO level
                var descriptions = poItem.StockWithPOItems
                    .Select(x => x.ItemDescription)
                    .Where(d => !string.IsNullOrEmpty(d))
                    .Distinct()
                    .ToList();

                poItem.ItemDescription = descriptions.Any()
                    ? $"PO {purchaseOrderId}: {string.Join("; ", descriptions)}"
                    : $"Purchase Order #{purchaseOrderId}";
            }
            else
            {
                // This is a non-PO group (PurchaseOrderId = 0)
                ProcessNonPOGroup(poGroup, poItem, isEditMode);
            }

            return poItem;
        }

        private static void ProcessNonPOGroup(
            IGrouping<dynamic, DataRow> poGroup,
            StockReceivingCostingInfo poItem,
            bool isEditMode)
        {
            // Group non-PO items by their details
            var nonPOGroups = poGroup
                .GroupBy(row => new
                {
                    PurchaseRequestBranchId=row.Field<int?>("PurchaseRequestBranchId"),
                    CostCenterId = row.Field<int>("CostCenterId"),
                    StockReceiptId = row.Field<int>("StockReceiptId"),
                    StockReceiptDetailId = row.Field<int>("StockReceiptDetailId"),
           
                    // Include existing document IDs for edit mode
                    ExistingLiquidationDocumentIds = isEditMode ?
                        row.Field<string>("LiquidationDocumentIds") ?? string.Empty : string.Empty,
                    ExistingAPDocumentIds = isEditMode ?
                        row.Field<string>("APDocumentIds") ?? string.Empty : string.Empty,
                    PrepaymentDocumentIds = row.Field<string>("PrepaymentDocumentIds") ?? string.Empty
                });

            foreach (var nonPOGroup in nonPOGroups)
            {
                var nonPOItem = CreateNonPOItem(nonPOGroup, isEditMode);
                poItem.StockWithoutPOItems.Add(nonPOItem);
            }

            // For non-PO parent, aggregate totals from StockWithoutPOItems
            poItem.TotalCost = poItem.StockWithoutPOItems.Sum(x => x.TotalCost);
            poItem.TotalCostTaxExcluded = poItem.StockWithoutPOItems.Sum(x => x.TotalCostTaxExcluded);
            poItem.TotalCostTaxIncluded = poItem.StockWithoutPOItems.Sum(x => x.TotalCostTaxIncluded);
            poItem.VAT_InputAmount = poItem.StockWithoutPOItems.Sum(x => x.VAT_InputAmount);
            poItem.Discount = poItem.StockWithoutPOItems.Sum(x => x.Discount);
            poItem.FreightIn = poItem.StockWithoutPOItems.Sum(x => x.FreightIn);
            poItem.Quantity = poItem.StockWithoutPOItems.Sum(x => x.Quantity);

            // Build combined description for non-PO parent
            var descriptions = poItem.StockWithoutPOItems
                .Select(x => x.ItemDescription)
                .Where(d => !string.IsNullOrEmpty(d))
                .ToList();

            poItem.ItemDescription = descriptions.Any()
                ? $"Non-PO Items: {string.Join("; ", descriptions)}"
                : "Non-PO Items";

            // Combine document IDs for non-PO items
            if (isEditMode)
            {
                poItem.LiquidationDocumentIds = string.Join(", ", poItem.StockWithoutPOItems
                    .Where(x => !string.IsNullOrEmpty(x.LiquidationDocumentIds))
                    .SelectMany(x => GetIdsFromString(x.LiquidationDocumentIds))
                    .Distinct()
                    .OrderBy(id => id)
                    .Select(id => id.ToString("00000000")));

                poItem.APDocumentIds = string.Join(", ", poItem.StockWithoutPOItems
                    .Where(x => !string.IsNullOrEmpty(x.APDocumentIds))
                    .SelectMany(x => GetIdsFromString(x.APDocumentIds))
                    .Distinct()
                    .OrderBy(id => id)
                    .Select(id => id.ToString("00000000")));

                poItem.PrepaymentDocumentIds = string.Join(", ", poItem.StockWithoutPOItems
                    .Where(x => !string.IsNullOrEmpty(x.PrepaymentDocumentIds))
                    .SelectMany(x => GetIdsFromString(x.PrepaymentDocumentIds))
                    .Distinct()
                    .OrderBy(id => id)
                    .Select(id => id.ToString("00000000")));
            }
        }

        private static StockReceivingCostingInfo CreateLineItem(
            IGrouping<dynamic, DataRow> lineGroup,
            int purchaseOrderId,
            int purchaseRequestBranchId,
            bool isEditMode)
        {
            var firstRow = lineGroup.First();

            var lineItem = new StockReceivingCostingInfo
            {
                PurchaseOrderId = purchaseOrderId,
                PurchaseRequestBranchId = purchaseRequestBranchId,
                CostCenterId = firstRow.Field<int>("CostCenterId"),
                //VoucherId = lineGroup.Key.VoucherId,
                PrepaymentDocumentIds = firstRow.Field<string>("PrepaymentDocumentIds"),
                StockReceiptId = lineGroup.Key.StockReceiptId,
                StockReceiptDetailId = firstRow.Field<int>("StockReceiptDetailId"),
                APDocumentIds = firstRow.Field<string>("APDocumentIds"),
                LiquidationDocumentIds = firstRow.Field<string>("LiquidationDocumentIds"),

                // For edit mode, preserve existing document IDs
                //LiquidationDocumentIds = isEditMode ? string.Join(", ", lineGroup
                //    .Where(x => !string.IsNullOrEmpty(x.Field<string>("LiquidationDocumentIds")))
                //    .SelectMany(x => GetIdsFromString(x.Field<string>("LiquidationDocumentIds")))
                //    .Distinct()
                //    .OrderBy(id => id)
                //    .Select(id => id.ToString("00000000"))) : null,
                //APDocumentIds = isEditMode ? string.Join(", ", lineGroup
                //    .Where(x => !string.IsNullOrEmpty(x.Field<string>("APDocumentIds")))
                //    .SelectMany(x => GetIdsFromString(x.Field<string>("APDocumentIds")))
                //    .Distinct()
                //    .OrderBy(id => id)
                //    .Select(id => id.ToString("00000000"))) : null,

                PurchaseOrderStockIdAndPrepaymentVoucherId = string.Join(", ", lineGroup.Select(x =>
                    $"{x.Field<int>("PurchaseOrderStockId"):00000000}:{x.Field<int>("VoucherId"):#########}")),

                StockReceiptDetailIds = string.Join(", ", lineGroup.Select(x =>
                    $"{x.Field<int>("StockReceiptDetailId"):00000000}")),

                LiquidationVoucherIds = GetLiquidationVoucherIds(lineGroup),              


                ItemDescription = CreateItemDescription(firstRow),

                // Line item totals
                TotalCost = lineGroup.Sum(x => x.Field<decimal>("TotalCost")),
                TotalCostTaxExcluded = lineGroup.Sum(x => x.Field<decimal>("TotalCostTaxExcluded")),
                TotalCostTaxIncluded = lineGroup.Sum(x => x.Field<decimal>("TotalCostTaxIncluded")),
                VAT_InputAmount = lineGroup.Sum(x => x.Field<decimal>("VAT_InputAmount")),
                Discount = lineGroup.Sum(x => x.Field<decimal>("Discount")),
                FreightIn = lineGroup.Sum(x => x.Field<decimal>("FreightIn")),
                Quantity = lineGroup.Sum(x => x.Field<decimal>("Quantity"))
            };

            return lineItem;
        }

        private static StockReceivingCostingInfo CreateNonPOItem(
            IGrouping<dynamic, DataRow> nonPOGroup,
            bool isEditMode)
        {
            var firstRow = nonPOGroup.First();

            var nonPOItem = new StockReceivingCostingInfo
            {
                PurchaseOrderId = 0,
                PurchaseRequestBranchId = nonPOGroup.Key.PurchaseRequestBranchId,
                CostCenterId = nonPOGroup.Key.CostCenterId,
                StockReceiptId = nonPOGroup.Key.StockReceiptId,
                StockReceiptDetailId = nonPOGroup.Key.StockReceiptDetailId,
                APDocumentIds = firstRow.Field<string>("APDocumentIds"),
                LiquidationDocumentIds = firstRow.Field<string>("LiquidationDocumentIds"),

                // Document IDs
                PrepaymentDocumentIds = nonPOGroup.Key.PrepaymentDocumentIds,
                // LiquidationDocumentIds = isEditMode ? nonPOGroup.Key.ExistingLiquidationDocumentIds : null,
                // APDocumentIds = isEditMode ? nonPOGroup.Key.ExistingAPDocumentIds : null,
                StockReceiptDetailIds = string.Join(", ", nonPOGroup.Select(x =>
                $"{x.Field<int>("StockReceiptDetailId"):00000000}")),

                LiquidationVoucherIds = GetLiquidationVoucherIds(nonPOGroup),

                // Build description
                ItemDescription = CreateItemDescription(firstRow),

                // Totals
                Quantity = nonPOGroup.Sum(x => x.Field<decimal>("Quantity")),
                TotalCost = nonPOGroup.Sum(x => x.Field<decimal>("TotalCost")),
                TotalCostTaxExcluded = nonPOGroup.Sum(x => x.Field<decimal>("TotalCostTaxExcluded")),
                TotalCostTaxIncluded = nonPOGroup.Sum(x => x.Field<decimal>("TotalCostTaxIncluded")),
                VAT_InputAmount = nonPOGroup.Sum(x => x.Field<decimal>("VAT_InputAmount")),
                Discount = nonPOGroup.Sum(x => x.Field<decimal>("Discount")),
                FreightIn = nonPOGroup.Sum(x => x.Field<decimal>("FreightIn")),

                // Initialize empty collections
                StockWithPOItems = new List<StockReceivingCostingInfo>(),
                StockWithoutPOItems = new List<StockReceivingCostingInfo>()
            };

            return nonPOItem;
        }

        private static string GetLiquidationVoucherIds(IGrouping<dynamic, DataRow> group)
        {
            if (!group.First().Table.Columns.Contains("LiquidationVoucherId"))
                return null;

            var validIds = group
                .Where(x => x.Field<int?>("LiquidationVoucherId").GetValueOrDefault() > 0)
                .Select(x => x.Field<int>("LiquidationVoucherId"))
                .Distinct()
                .ToList();

            return validIds.Any()
                ? string.Join(", ", validIds.Select(id => $"{id:00000000}"))
                : null;
        }

       

        private static string GetStockReceiptDetailIds(IGrouping<dynamic, DataRow> group)
        {
            if (!group.First().Table.Columns.Contains("StockReceiptDetailId"))
                return null;

            var validIds = group
                .Where(x => x.Field<int?>("StockReceiptDetailId").GetValueOrDefault() > 0)
                .Select(x => x.Field<int>("StockReceiptDetailId"))
                .Distinct()
                .ToList();

            return validIds.Any()
                ? string.Join(", ", validIds.Select(id => $"{id:00000000}"))
                : null;
        }

        private static string CreateItemDescription(DataRow row)
        {
            var parts = new List<string>();

            if (row.Table.Columns.Contains("PurchaseOrderStockId") &&
                row.Field<int?>("PurchaseOrderStockId").GetValueOrDefault() > 0)
                parts.Add($"PO Item ID#{row.Field<int>("PurchaseOrderStockId"):######}");

            if (row.Table.Columns.Contains("Quantity") && row.Table.Columns.Contains("UnitOfMeasure"))
            {
                var quantity = row.Field<decimal>("Quantity").ToString("###,### ");
                var uom = row.Field<string>("UnitOfMeasure")?.Trim() ?? string.Empty;
                parts.Add($"Desc: ({quantity}{uom})");
            }

            if (row.Table.Columns.Contains("Description"))
                parts.Add(row.Field<string>("Description")?.Trim() ?? string.Empty);

            if (row.Table.Columns.Contains("TotalCostTaxIncluded"))
                parts.Add($"Cost: {row.Field<decimal>("TotalCostTaxIncluded"):n2}");

            return string.Join(" ", parts.Where(p => !string.IsNullOrEmpty(p)));
        }

        private static IEnumerable<int> GetIdsFromString(string idString)
        {
            if (string.IsNullOrEmpty(idString))
                return Enumerable.Empty<int>();

            return idString
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id => id.Trim())
                .Where(id => !string.IsNullOrEmpty(id))
                .Select(id => int.TryParse(id, out int result) ? result : 0)
                .Where(id => id > 0);
        }


        public static string CombineIds(IEnumerable<string> idStrings)
        {
            var ids = idStrings
                .Where(s => !string.IsNullOrEmpty(s))
                .SelectMany(s => s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(id => id.Trim())
                .Where(id => !string.IsNullOrEmpty(id))
                .Distinct()
                .OrderBy(id => id)
                .ToList();

            return ids.Any() ? string.Join(", ", ids) : null;
        }

    }

    public static class StockReceivingCostingInfoExtensions
    {
        /// <summary>
        /// Gets all liquidation document IDs as a list
        /// </summary>
        public static List<int> GetLiquidationDocumentIdList(this StockReceivingCostingInfo info)
        {
            if (string.IsNullOrEmpty(info.LiquidationDocumentIds))
                return new List<int>();

            return info.LiquidationDocumentIds
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id => int.Parse(id.Trim()))
                .ToList();
        }

        /// <summary>
        /// Gets all AP document IDs as a list
        /// </summary>
        public static List<int> GetAPDocumentIdList(this StockReceivingCostingInfo info)
        {
            if (string.IsNullOrEmpty(info.APDocumentIds))
                return new List<int>();

            return info.APDocumentIds
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id => int.Parse(id.Trim()))
                .ToList();
        }

        /// <summary>
        /// Gets all prepayment document IDs as a list
        /// </summary>
        public static List<int> GetPrepaymentDocumentIdList(this StockReceivingCostingInfo info)
        {
            if (string.IsNullOrEmpty(info.PrepaymentDocumentIds))
                return new List<int>();

            return info.PrepaymentDocumentIds
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(id => int.Parse(id.Trim()))
                .ToList();
        }

        /// <summary>
        /// Adds a liquidation document ID to the collection
        /// </summary>
        public static void AddLiquidationDocumentId(this StockReceivingCostingInfo info, int documentId)
        {
            var ids = info.GetLiquidationDocumentIdList();
            if (!ids.Contains(documentId))
            {
                ids.Add(documentId);
                info.LiquidationDocumentIds = string.Join(", ", ids.Select(id => id.ToString("00000000")));
            }
        }

        /// <summary>
        /// Adds an AP document ID to the collection
        /// </summary>
        public static void AddAPDocumentId(this StockReceivingCostingInfo info, int documentId)
        {
            var ids = info.GetAPDocumentIdList();
            if (!ids.Contains(documentId))
            {
                ids.Add(documentId);
                info.APDocumentIds = string.Join(", ", ids.Select(id => id.ToString("00000000")));
            }
        }

        /// <summary>
        /// Adds a prepayment document ID to the collection
        /// </summary>
        public static void AddPrepaymentDocumentId(this StockReceivingCostingInfo info, int documentId)
        {
            var ids = info.GetPrepaymentDocumentIdList();
            if (!ids.Contains(documentId))
            {
                ids.Add(documentId);
                info.PrepaymentDocumentIds = string.Join(", ", ids.Select(id => id.ToString("00000000")));
            }
        }

        /// <summary>
        /// Checks if this is a PO item (has PurchaseOrderId > 0)
        /// </summary>
        public static bool IsPOItem(this StockReceivingCostingInfo info)
        {
            return info.PurchaseOrderId > 0;
        }

        /// <summary>
        /// Checks if this is a non-PO item
        /// </summary>
        public static bool IsNonPOItem(this StockReceivingCostingInfo info)
        {
            return info.PurchaseOrderId == 0;
        }

        /// <summary>
        /// Helper method to combine comma-separated IDs
        /// </summary>
    



    }    // Extension method for easier access to document IDs

}
