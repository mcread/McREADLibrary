using DevExpress.DXperience.Demos;
using Enterprise.Controls.Liquidation;
using Enterprise.Types.Generated.XPO.HelperClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Controls.Liquidation
{
    public static class LiquidationRecordMerger
    {
        /// <summary>
        /// Merges LiquidationRecords by a composite key, preserving or combining properties appropriately
        /// </summary>
        public static List<LiquidationRecord> MergeByKeys(
            this IEnumerable<LiquidationRecord> liquidations,
            params Func<LiquidationRecord, object>[] keySelectors)
        {
            if (keySelectors == null || keySelectors.Length == 0)
                throw new ArgumentException("At least one key selector must be provided");

            return liquidations
                .GroupBy(l => new CompositeKey(l, keySelectors))
                .Select(group => MergeGroup(group.ToList(), new MergeOptions()))
                .ToList();
        }

        /// <summary>
        /// Merges LiquidationRecords by a composite key with custom options
        /// </summary>
        public static List<LiquidationRecord> MergeByKeys(
            this IEnumerable<LiquidationRecord> liquidations,
            MergeOptions options,
            params Func<LiquidationRecord, object>[] keySelectors)
        {
            if (keySelectors == null || keySelectors.Length == 0)
                throw new ArgumentException("At least one key selector must be provided");

            options = options ?? new MergeOptions();

            return liquidations
                .GroupBy(l => new CompositeKey(l, keySelectors))
                .Select(group => MergeGroup(group.ToList(), options))
                .ToList();
        }

        /// <summary>
        /// Merges LiquidationRecords using a custom key selector that returns an anonymous type
        /// </summary>
        public static List<LiquidationRecord> MergeByKey<TKey>(
            this IEnumerable<LiquidationRecord> liquidations,
            Func<LiquidationRecord, TKey> keySelector,
            MergeOptions options = null)
        {
            options = options ?? new MergeOptions();

            return liquidations
                .GroupBy(keySelector)
                .Select(group => MergeGroup(group.ToList(), options))
                .ToList();
        }

        /// <summary>
        /// Composite key class for handling multiple key selectors
        /// </summary>
        private class CompositeKey
        {
            private readonly object[] _keyValues;

            public CompositeKey(LiquidationRecord record, Func<LiquidationRecord, object>[] keySelectors)
            {
                _keyValues = keySelectors.Select(s => s(record)).ToArray();
            }

            public override bool Equals(object obj)
            {
                var other = obj as CompositeKey; 
                if (other == null)                 
                    return false;

                if (_keyValues.Length != other._keyValues.Length)
                    return false;

                for (int i = 0; i < _keyValues.Length; i++)
                {
                    if (!Equals(_keyValues[i], other._keyValues[i]))
                        return false;
                }

                return true;
            }

            public override int GetHashCode()
            {
                unchecked
                {
                    int hash = 17;
                    foreach (var value in _keyValues)
                    {
                        hash = hash * 23 + (value?.GetHashCode() ?? 0);
                    }
                    return hash;
                }
            }
        }

        /// <summary>
        /// Merges a group of LiquidationRecords into a single record
        /// </summary>
        public static LiquidationRecord MergeGroup(
            List<LiquidationRecord> group,
            MergeOptions options)
        {
            if (!group.Any())
                return null;

            var first = group.First();
            var merged = new LiquidationRecord();

            // Properties that should be the same across the group (take from first)
            merged.PurchaseOrderId = first.PurchaseOrderId;
            merged.PurchaseOrderStockId = first.PurchaseOrderStockId;
            merged.StockReceiptId = first.StockReceiptId;
            merged.MotherVoucherId = first.MotherVoucherId;
            merged.NetAmountAccountId = first.NetAmountAccountId;
            merged.VatAmountAccountId = first.VatAmountAccountId;
            merged.DiscountAmountAccountId = first.DiscountAmountAccountId;
            merged.PODocumentId = first.PODocumentId;
            merged.StockReceiptDocumentId = first.StockReceiptDocumentId;

            // Handle StockReceiptDetailId based on options
            if (options.PreserveAllDetailIds)
            {
                // Can't preserve multiple ints, so we'll store in a custom field or throw
                merged.StockReceiptDetailId = 0; // Indicates multiple
            }
            else
            {
                merged.StockReceiptDetailId = first.StockReceiptDetailId;
            }

            // Aggregate numeric properties
            merged.NetAmount = group.Sum(x => x.NetAmount);
            merged.VatAmount = group.Sum(x => x.VatAmount);
            merged.DiscountAmount = group.Sum(x => x.DiscountAmount);

            // Handle complex objects with merging
            merged.RRLineInfo = MergeRRLineInfo(group.Select(x => x.RRLineInfo).ToList(), options);
            merged.LinkedPrepayment = MergePrepaymentState(group.Select(x => x.LinkedPrepayment).ToList(), options);

            // Document info objects - check if they're the same across group
            merged.RRDocInfo = AllSame(group.Select(x => x.RRDocInfo)) ? first.RRDocInfo : null;
            merged.PODocInfo = AllSame(group.Select(x => x.PODocInfo)) ? first.PODocInfo : null;
            merged.PPDocInfo = AllSame(group.Select(x => x.PPDocInfo)) ? first.PPDocInfo : null;

            // Reference objects
            merged.PPCheck = AllSame(group.Select(x => x.PPCheck)) ? first.PPCheck : null;
            merged.RRDoc = AllSame(group.Select(x => x.RRDoc)) ? first.RRDoc : null;
            merged.RRDetail = options.PreserveAllDetailIds ? null : first.RRDetail; // Can only keep one
            merged.PPHeader = AllSame(group.Select(x => x.PPHeader)) ? first.PPHeader : null;

            // Create merged explanation
            merged.Explanation = MergeExplanations(group, options);

            // Set creation date
            merged.CreatedAt = options.UseLatestDate
                ? group.Max(x => x.CreatedAt)
                : DateTime.Now;

            return merged;
        }


        /// <summary>
        /// Merges a group of LiquidationRecords into a single record
        /// </summary>
  

        /// <summary>
        /// Merges multiple StockReceivingCostingInfo objects
        /// </summary>
        public static StockReceivingCostingInfo MergeRRLineInfo(
            List<StockReceivingCostingInfo> items,
            MergeOptions options)
        {
            if (!items.Any() || items.All(i => i == null))
                return null;

            // Remove nulls
            items = items.Where(i => i != null).ToList();

            if (!items.Any())
                return null;

            var first = items.First();
            var merged = new StockReceivingCostingInfo();

            // Properties that should be the same across the group (take from first if they're all same)
            merged.PurchaseOrderId = AllSame(items.Select(x => x.PurchaseOrderId)) ? first.PurchaseOrderId : 0;
            merged.PurchaseOrderStockId = AllSame(items.Select(x => x.PurchaseOrderStockId)) ? first.PurchaseOrderStockId : 0;
            merged.StockReceiptId = AllSame(items.Select(x => x.StockReceiptId)) ? first.StockReceiptId : 0;
            merged.PurchaseRequestBranchId = AllSame(items.Select(x => x.PurchaseRequestBranchId)) ? first.PurchaseRequestBranchId : 0;
            merged.CostCenterId = AllSame(items.Select(x => x.CostCenterId)) ? first.CostCenterId : 0;
            merged.VoucherId = AllSame(items.Select(x => x.VoucherId)) ? first.VoucherId : 0;
            merged.TransactionId = AllSame(items.Select(x => x.TransactionId)) ? first.TransactionId : 0;
            merged.SalesHeaderId = AllSame(items.Select(x => x.SalesHeaderId)) ? first.SalesHeaderId : 0;
            merged.SalesReturnId = AllSame(items.Select(x => x.SalesReturnId)) ? first.SalesReturnId : 0;
            merged.DeliveryId = AllSame(items.Select(x => x.DeliveryId)) ? first.DeliveryId : 0;

            // Properties to aggregate (sum)
            merged.TotalCost = items.Sum(x => x.TotalCost);
            merged.TotalCostTaxExcluded = items.Sum(x => x.TotalCostTaxExcluded);
            merged.TotalCostTaxIncluded = items.Sum(x => x.TotalCostTaxIncluded);
            merged.TotalPriceTaxExcluded = items.Sum(x => x.TotalPriceTaxExcluded);
            merged.TotalPriceTaxIncluded = items.Sum(x => x.TotalPriceTaxIncluded);
            merged.VAT_InputAmount = items.Sum(x => x.VAT_InputAmount);
            merged.VAT_OutputAmount = items.Sum(x => x.VAT_OutputAmount);
            merged.Discount = items.Sum(x => x.Discount);
            merged.FreightIn = items.Sum(x => x.FreightIn);
            merged.FreightOut = items.Sum(x => x.FreightOut);
            merged.Quantity = items.Sum(x => x.Quantity);
            merged.TotalPrice = items.Sum(x => x.TotalPrice);

            // Properties to combine (comma-separated strings)
            merged.StockReceiptDetailIds = CombineIds(items.Select(x => x.StockReceiptDetailIds));
            merged.PrepaymentDocumentIds = CombineIds(items.Select(x => x.PrepaymentDocumentIds));
            merged.LiquidationDocumentIds = CombineIds(items.Select(x => x.LiquidationDocumentIds));
            merged.APDocumentIds = CombineIds(items.Select(x => x.APDocumentIds));
            merged.LiquidationVoucherIds = CombineIds(items.Select(x => x.LiquidationVoucherIds));
            merged.CreditMemoVoucherIds = CombineIds(items.Select(x => x.CreditMemoVoucherIds));
            merged.AdjustmentVoucherIds = CombineIds(items.Select(x => x.AdjustmentVoucherIds));

            // Special formatted strings
            merged.PurchaseOrderStockIdAndPrepaymentVoucherId = CombineFormattedStrings(
                items.Select(x => x.PurchaseOrderStockIdAndPrepaymentVoucherId));
            merged.SalesDetailIds = CombineFormattedStrings(items.Select(x => x.SalesDetailIds));
            merged.SalesReturnDetailIds = CombineFormattedStrings(items.Select(x => x.SalesReturnDetailIds));
            merged.PurchaseReturnDetailIds = CombineFormattedStrings(items.Select(x => x.PurchaseReturnDetailIds));

            // Handle description
            merged.ItemDescription = MergeDescriptions(items, options);

            // Handle collections
            merged.StockWithPOItems = items
                .SelectMany(x => x.StockWithPOItems ?? new List<StockReceivingCostingInfo>())
                .ToList();

            merged.StockWithoutPOItems = items
                .SelectMany(x => x.StockWithoutPOItems ?? new List<StockReceivingCostingInfo>())
                .ToList();

            return merged;
        }

        /// <summary>
        /// Merges multiple PrepaymentState objects
        /// </summary>
        public static PrepaymentState MergePrepaymentState(
            List<PrepaymentState> prepayments,
            MergeOptions options = null )
        {
            options = options ?? new MergeOptions();

            if (!prepayments.Any() || prepayments.All(p => p == null))
                return null;

            // Remove nulls
            prepayments = prepayments.Where(p => p != null).ToList();

            if (!prepayments.Any())
                return null;

            var first = prepayments.First();

            // If all prepayments are the same, return the first
            if (AllSame(prepayments.Select(p => p.PrepaymentVoucher?.VoucherId)))
                return first;

            // Different prepayments - need to create a merged representation
            var merged = new PrepaymentState
            {
                // Can only keep one prepayment voucher - keep the first
                PrepaymentVoucher = first.PrepaymentVoucher,
                PrepaymentCheck = first.PrepaymentCheck,

                // Aggregate amounts
                TotalPrepayment = prepayments.Sum(p => p.TotalPrepayment),
                AlreadyApplied = prepayments.Sum(p => p.AlreadyApplied),

                // Combine flags (OR operation)
                IsToBeCancelled = prepayments.Any(p => p.IsToBeCancelled),
                IsToBeValidated = prepayments.Any(p => p.IsToBeValidated),

                // Combine liquidation lists
                Liquidations = prepayments
                    .SelectMany(p => p.Liquidations ?? new List<LiquidationState>())
                    .ToList(),

                // Combine RR detail IDs
                LinkedRRDetailIds = new HashSet<int>(
                    prepayments.SelectMany(p => p.LinkedRRDetailIds ?? new HashSet<int>())
                )
            };

            return merged;
        }

        /// <summary>
        /// Helper method to combine comma-separated IDs
        /// </summary>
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

        /// <summary>
        /// Helper method to combine formatted strings (like "00000000:#########")
        /// </summary>
        public static string CombineFormattedStrings(IEnumerable<string> formattedStrings)
        {
            var items = formattedStrings
                .Where(s => !string.IsNullOrEmpty(s))
                .SelectMany(s => s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(item => item.Trim())
                .Where(item => !string.IsNullOrEmpty(item))
                .Distinct()
                .OrderBy(item => item)
                .ToList();

            return items.Any() ? string.Join(", ", items) : null;
        }

        /// <summary>
        /// Helper method to merge descriptions
        /// </summary>
        public static string MergeDescriptions(
            List<StockReceivingCostingInfo> items,
            MergeOptions options)
        {
            if (!options.CombineDescriptions)
                return items.First().ItemDescription;

            var descriptions = items
                .Select(x => x.ItemDescription)
                .Where(d => !string.IsNullOrEmpty(d))
                .Distinct()
                .ToList();

            if (!descriptions.Any())
                return string.Empty;

            if (descriptions.Count == 1)
                return descriptions.First();

            return $"Multiple items: {string.Join("; ", descriptions)}";
        }

        /// <summary>
        /// Creates a merged explanation from multiple records
        /// </summary>
        public static string MergeExplanations(List<LiquidationRecord> group, MergeOptions options)
        {
            if (options.CustomExplanation != null)
                return options.CustomExplanation(group);

            var explanations = group
                .Select(x => x.Explanation)
                .Where(e => !string.IsNullOrEmpty(e))
                .Distinct()
                .ToList();

            if (!explanations.Any())
                return string.Empty;

            if (explanations.Count == 1)
                return explanations.First();

            return $"Merged {group.Count} items: {string.Join("; ", explanations)}";
        }

        /// <summary>
        /// Helper method to check if all items in a sequence are equal
        /// </summary>
        private static bool AllSame<T>(IEnumerable<T> items)
        {
            var list = items.ToList();
            if (!list.Any()) return true;

            var first = list.First();
            return list.Skip(1).All(item => Equals(item, first));
        }
    }

    /// <summary>
    /// Predefined grouping keys for common scenarios
    /// </summary>
    public static class LiquidationGroupKeys
    {
        public static Func<LiquidationRecord, object> ByBranch =
            x => x.RRLineInfo?.PurchaseRequestBranchId ?? 0;

        public static Func<LiquidationRecord, object> ByPrepayment =
            x => x.MotherVoucherId ?? 0;

        public static Func<LiquidationRecord, object> ByPurchaseOrder =
            x => x.PurchaseOrderId;

        public static Func<LiquidationRecord, object> ByStockReceipt =
            x => x.StockReceiptId;

        //public static Func<LiquidationRecord, object> ByVendor =
        //    x => x.RRDocInfo?.ProviderId ?? 0;

        public static Func<LiquidationRecord, object> ByDate =
            x => x.CreatedAt.Date;

        // Composite keys
        public static Func<LiquidationRecord, object> ByBranchAndDate =
            x => new { Branch = x.RRLineInfo?.PurchaseRequestBranchId ?? 0, Date = x.CreatedAt.Date };

        public static Func<LiquidationRecord, object> ByPrepaymentAndBranch =
            x => new { Prepayment = x.MotherVoucherId ?? 0, Branch = x.RRLineInfo?.PurchaseRequestBranchId ?? 0 };
    }

    /// <summary>
    /// Extension methods for common grouping scenarios
    /// </summary>
    public static class LiquidationRecordGroupingExtensions
    {
        /// <summary>
        /// Merge by multiple keys
        /// </summary>
        public static List<LiquidationRecord> MergeBy(
            this IEnumerable<LiquidationRecord> liquidations,
            params Func<LiquidationRecord, object>[] keySelectors)
        {
            return liquidations.MergeByKeys(keySelectors);
        }

        /// <summary>
        /// Merge by branch
        /// </summary>
        public static List<LiquidationRecord> MergeByBranch(
            this IEnumerable<LiquidationRecord> liquidations,
            MergeOptions options = null)
        {
            return liquidations.MergeByKey(LiquidationGroupKeys.ByBranch, options);
        }

        /// <summary>
        /// Merge by prepayment
        /// </summary>
        public static List<LiquidationRecord> MergeByPrepayment(
            this IEnumerable<LiquidationRecord> liquidations,
            MergeOptions options = null)
        {
            return liquidations.MergeByKey(LiquidationGroupKeys.ByPrepayment, options);
        }

        /// <summary>
        /// Merge by purchase order
        /// </summary>
        public static List<LiquidationRecord> MergeByPurchaseOrder(
            this IEnumerable<LiquidationRecord> liquidations,
            MergeOptions options = null)
        {
            return liquidations.MergeByKey(LiquidationGroupKeys.ByPurchaseOrder, options);
        }

        /// <summary>
        /// Merge by stock receipt
        /// </summary>
        public static List<LiquidationRecord> MergeByReceipt(
            this IEnumerable<LiquidationRecord> liquidations,
            MergeOptions options = null)
        {
            return liquidations.MergeByKey(LiquidationGroupKeys.ByStockReceipt, options);
        }

        /// <summary>
        /// Merge by branch and date
        /// </summary>
        public static List<LiquidationRecord> MergeByBranchAndDate(
            this IEnumerable<LiquidationRecord> liquidations,
            MergeOptions options = null)
        {
            return liquidations.MergeByKey(LiquidationGroupKeys.ByBranchAndDate, options);
        }

        /// <summary>
        /// Merge by prepayment and branch
        /// </summary>
        public static List<LiquidationRecord> MergeByPrepaymentAndBranch(
            this IEnumerable<LiquidationRecord> liquidations,
            MergeOptions options = null)
        {
            return liquidations.MergeByKey(LiquidationGroupKeys.ByPrepaymentAndBranch, options);
        }
    }


    /// <summary>
    /// Options for controlling merge behavior
    /// </summary>
    public class MergeOptions
    {
        /// <summary>
        /// Whether to preserve all StockReceiptDetailIds (since it's an int, this is usually false)
        /// </summary>
        public bool PreserveAllDetailIds { get; set; } = false;

        /// <summary>
        /// Whether to use the latest creation date instead of current date
        /// </summary>
        public bool UseLatestDate { get; set; } = false;

        /// <summary>
        /// Whether to combine descriptions from all items
        /// </summary>
        public bool CombineDescriptions { get; set; } = true;

        /// <summary>
        /// Custom function to generate merged explanation
        /// </summary>
        public Func<List<LiquidationRecord>, string> CustomExplanation { get; set; }

        /// <summary>
        /// Properties to exclude from merging (keep from first item)
        /// </summary>
        public HashSet<string> PropertiesToKeepFromFirst { get; set; } = new HashSet<string>();
    }



}
