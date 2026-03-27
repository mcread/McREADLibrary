using DevExpress.Xpo.DB;
using DocumentFormat.OpenXml.Presentation;
using McREAD.GlobalClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Utilities.Helpers
{

    public static class VoucherHelper
    {
        public static bool ValidatecVoucherDetails(List<IVoucherDetail> voucherDetails)
        {
            var validationResult = ValidatecVoucherDetailsWithDetails(voucherDetails);
            return validationResult.isValid;
        }

        public static   (bool isValid, decimal totalDebit, decimal totalCredit, List<string> messages, List<IVoucherDetail> processedVoucherDetails)
            ValidatecVoucherDetailsWithDetails(List<IVoucherDetail> voucherDetails)
        {
            var messages = new List<string>();

            if (voucherDetails == null || !voucherDetails.Any())
            {
                messages.Add("Voucher details list is null or empty");
                return (false, 0, 0, messages, null);
            }

            var processingResult = voucherDetails.ProcessWithDuplicateChecking();

            // Check for duplicate entries based on key properties
            var duplicateResults = CheckForValueDuplicates(voucherDetails);
            if (duplicateResults.hasDuplicates)
            {
                // Step 2: Process and mark duplicates
                processingResult = voucherDetails.ProcessWithDuplicateChecking(voucherDetails);
                if (!processingResult.isValid)
                {
                    messages.AddRange(duplicateResults.messages);
                }
            }

            // Calculate totals
            decimal totalDebit = voucherDetails.Sum(vd => vd.Debit);
            decimal totalCredit = voucherDetails.Sum(vd => vd.Credit);

            // Validate totals
            if (totalDebit == 0 && totalCredit == 0)
                messages.Add("Both debit and credit totals are zero");

            if (totalDebit != totalCredit)
                messages.Add($"Debit and credit totals don't match. Debit: {totalDebit}, Credit: {totalCredit}");

            bool isValid = !messages.Any() && totalDebit == totalCredit && totalDebit != 0 && (processingResult.isValid || processingResult.processedDetails == null);

            return (isValid, totalDebit, totalCredit, messages, processingResult.processedDetails);
        }

        public static (bool hasDuplicates, List<string> messages) CheckForValueDuplicates(List<IVoucherDetail> voucherDetails)
        {
            var messages = new List<string>();
            bool hasDuplicates = false;

            // Method 1: Check for exact duplicates across all meaningful properties (excluding keys)
            var exactDuplicates = voucherDetails
                .GroupBy(vd => new
                {
                    vd.AccountId,
                    vd.TransactionDate,
                    vd.PreviousCredit,
                    vd.PreviousDebit,
                    vd.Debit,
                    vd.Credit,
                    vd.CustomerId,
                    vd.ProviderId,
                    vd.PersonnelId,
                    vd.ContactId,
                    vd.MemberId,
                    vd.ClientId,
                    vd.BranchId,
                    vd.SubsidiaryAccountId,
                    vd.AccountsPayableNonTradeId,
                    vd.AccountsReceivableNonTradeId,
                    vd.AccountsPayableId,
                    vd.AccountsReceivableId,
                    vd.PurchaseRequestId,
                    vd.DepartmentId,
                    vd.DivisionId,
                    vd.SectionId,
                    vd.Remarks,
                    vd.AdditionalInfo,
                    vd.IsCancelled
                })
                .Where(g => g.Count() > 1)
                .ToList();

            foreach (var duplicateGroup in exactDuplicates)
            {
                var key = duplicateGroup.Key;
                var duplicateCount = duplicateGroup.Count();
                var exampleEntry = duplicateGroup.First();

                messages.Add($"Exact duplicate found: Account {key.AccountId}, " +
                            $"Debit {key.Debit}, Credit {key.Credit}, " +
                            $"Date {key.TransactionDate:yyyy-MM-dd}, " +
                            $"Remarks: {key.Remarks} " +
                            $"(found {duplicateCount} identical entries)");

                hasDuplicates = true;
            }

            // Method 2: Check for potential duplicates (same account, same amounts, same date)
            var potentialDuplicates = voucherDetails
                .GroupBy(vd => new
                {
                    vd.AccountId,
                    vd.TransactionDate,
                    vd.PreviousCredit,
                    vd.PreviousDebit,
                    vd.Debit,
                    vd.Credit,
                    vd.CustomerId,
                    vd.ProviderId,
                    vd.PersonnelId,
                    vd.ContactId,
                    vd.MemberId,
                    vd.ClientId,
                    vd.BranchId,
                    vd.SubsidiaryAccountId,
                    vd.AccountsPayableNonTradeId,
                    vd.AccountsReceivableNonTradeId,
                    vd.AccountsPayableId,
                    vd.AccountsReceivableId,
                    vd.PurchaseRequestId,
                    vd.DepartmentId,
                    vd.DivisionId,
                    vd.SectionId,
                    vd.Remarks,
                    vd.AdditionalInfo,
                    vd.IsCancelled
                })
                .Where(g => g.Count() > 1)
                .ToList();

            foreach (var duplicateGroup in potentialDuplicates)
            {
                var key = duplicateGroup.Key;
                var duplicateCount = duplicateGroup.Count();

                // Only report if not already reported as exact duplicate
                if (!exactDuplicates.Any(ed => ed.Key.AccountId == key.AccountId &&
                                              ed.Key.Debit == key.Debit &&
                                              ed.Key.Credit == key.Credit &&
                                              ed.Key.TransactionDate == key.TransactionDate))
                {
                    messages.Add($"Potential duplicate: Account {key.AccountId}, " +
                                $"Amount: Debit {key.Debit}, Credit {key.Credit}, " +
                                $"Date {key.TransactionDate:yyyy-MM-dd} " +
                                $"(found {duplicateCount} entries with same account, amounts, and date)");

                    hasDuplicates = true;
                }
            }

            // Method 3: Check for entries with same AccountId but both debit and credit are non-zero
            var invalidEntries = voucherDetails
                .Where(vd => vd.Debit != 0 && vd.Credit != 0)
                .Select(vd => new { vd.VoucherDetailId, vd.AccountId, vd.Debit, vd.Credit })
                .ToList();

            if (invalidEntries.Any())
            {
                foreach (var invalid in invalidEntries)
                {
                    messages.Add($"Invalid entry: Entry {invalid.VoucherDetailId} for Account {invalid.AccountId} " +
                                $"has both debit ({invalid.Debit}) and credit ({invalid.Credit}) non-zero");
                }
                hasDuplicates = true;
            }

            // Method 4: Check for zero-value entries (both debit and credit are zero)
            var zeroEntries = voucherDetails
                .Where(vd => vd.Debit == 0 && vd.Credit == 0)
                .Select(vd => new { vd.VoucherDetailId, vd.AccountId })
                .ToList();

            if (zeroEntries.Any())
            {
                messages.Add($"Zero-value entries found: {string.Join(", ", zeroEntries.Select(z => $"Entry {z.VoucherDetailId} (Account {z.AccountId})"))}");
                // Note: This might not be a duplicate, but it's a data quality issue
            }

            return (hasDuplicates, messages);
        }

        // Method to get all duplicate entries grouped by their duplicate sets
        public static List<List<cVoucherDetail>> GetAllDuplicateGroups(List<cVoucherDetail> voucherDetails)
        {
            return voucherDetails
                .GroupBy(vd => new
                {
                    vd.AccountId,
                    vd.TransactionDate,
                    vd.Debit,
                    vd.Credit,
                    vd.CustomerId,
                    vd.ProviderId,
                    vd.PersonnelId,
                    vd.ContactId,
                    vd.MemberId,
                    vd.ClientId,
                    vd.BranchId,
                    vd.SubsidiaryAccountId,
                    vd.AccountsPayableNonTradeId,
                    vd.AccountsReceivableNonTradeId,
                    vd.AccountsPayableId,
                    vd.AccountsReceivableId,
                    vd.PurchaseRequestId,
                    vd.DepartmentId,
                    vd.DivisionId,
                    vd.SectionId,
                    vd.Remarks,
                    vd.AdditionalInfo
                })
                .Where(g => g.Count() > 1)
                .Select(g => g.ToList())
                .ToList();
        }

        // Method to check for duplicates with custom property selection
        public static (bool hasDuplicates, List<string> messages) CheckForCustomDuplicates(
            List<cVoucherDetail> voucherDetails,
            params Func<cVoucherDetail, object>[] propertySelectors)
        {
            var messages = new List<string>();
            bool hasDuplicates = false;

            if (propertySelectors == null || propertySelectors.Length == 0)
            {
                // Default to checking core accounting properties
                propertySelectors = new Func<cVoucherDetail, object>[]
                {
                vd => vd.AccountId,
                vd => vd.Debit,
                vd => vd.Credit,
                vd => vd.TransactionDate
                };
            }

            var duplicateGroups = voucherDetails
                .GroupBy(vd => propertySelectors.Select(selector => selector(vd)).ToArray())
                .Where(g => g.Count() > 1)
                .ToList();

            foreach (var group in duplicateGroups)
            {
                var firstEntry = group.First();
                messages.Add($"Custom duplicate detected: {group.Count()} entries with same values " +
                            $"(Account: {firstEntry.AccountId}, Debit: {firstEntry.Debit}, " +
                            $"Credit: {firstEntry.Credit}, Date: {firstEntry.TransactionDate:yyyy-MM-dd})");
                hasDuplicates = true;
            }

            return (hasDuplicates, messages);
        }
    }




    // Extension methods for fluent syntax
    public static class VoucherDetailExtensions
    {
        public static bool IsBalanced(this List<IVoucherDetail> voucherDetails)
        {
            return VoucherHelper.ValidatecVoucherDetails(voucherDetails);
        }

        public static (bool isValid, decimal totalDebit, decimal totalCredit, List<string> messages, List<IVoucherDetail> processedDetails)
            ValidateWithDetails(this List<IVoucherDetail> voucherDetails)
        {
            return VoucherHelper.ValidatecVoucherDetailsWithDetails(voucherDetails);
        }

        public static bool HasValueDuplicates(this List<IVoucherDetail> voucherDetails)
        {
            var result = VoucherHelper.CheckForValueDuplicates(voucherDetails);
            return result.hasDuplicates;
        }

        public static List<List<cVoucherDetail>> GetDuplicateGroups(this List<cVoucherDetail> voucherDetails)
        {
            return VoucherHelper.GetAllDuplicateGroups(voucherDetails);
        }

        public static bool ContainsDuplicate(this List<cVoucherDetail> list, cVoucherDetail newItem)
        {
            if (list == null || newItem == null)
                return false;

            return list.Any(existing => existing.IsDuplicateOf(newItem));
        }

        public static bool TryAddWithoutDuplicates(this List<cVoucherDetail> list, cVoucherDetail newItem)
        {
            if (list == null || newItem == null)
                return false;

            if (list.ContainsDuplicate(newItem))
                return false;

            list.Add(newItem);
            return true;
        }

        //public static AddResult TryAddWithValidation(this List<cVoucherDetail> list, cVoucherDetail newItem)
        //{
        //    if (list == null)
        //        return new AddResult(false, "List is null");

        //    if (newItem == null)
        //        return new AddResult(false, "Item is null");

        //    // Check for duplicates
        //    if (list.ContainsDuplicate(newItem))
        //        return new AddResult(false, "Duplicate entry found");

        //    // Validate the individual item
        //    if (newItem.Debit != 0 && newItem.Credit != 0)
        //        return new AddResult(false, "Both debit and credit cannot be non-zero");

        //    if (newItem.Debit == 0 && newItem.Credit == 0)
        //        return new AddResult(false, "Both debit and credit cannot be zero");

        //    list.Add(newItem);
        //    return new AddResult(true, "Item added successfully");
        //}


    }
    //public record AddResult(bool Success, string Message);

    /*
    public static class VoucherHelper
    {
        public static bool ValidatecVoucherDetails(List<ccVoucherDetail> voucherDetails)
        {
            if (voucherDetails == null || !voucherDetails.Any())
                return false;

            decimal totalDebit = voucherDetails.Sum(vd => vd.Debit);
            decimal totalCredit = voucherDetails.Sum(vd => vd.Credit);

            // Check if totals are equal and both are not zero
            return totalDebit == totalCredit && totalDebit != 0 && totalCredit != 0;
        }

        // Alternative method that returns more detailed information
        public static (bool isValid, decimal totalDebit, decimal totalCredit, string message)
            ValidatecVoucherDetailsWithDetails(List<ccVoucherDetail> voucherDetails)
        {
            if (voucherDetails == null || !voucherDetails.Any())
                return (false, 0, 0, "Voucher details list is null or empty");

            decimal totalDebit = voucherDetails.Sum(vd => vd.Debit);
            decimal totalCredit = voucherDetails.Sum(vd => vd.Credit);

            if (totalDebit == 0 && totalCredit == 0)
                return (false, totalDebit, totalCredit, "Both debit and credit totals are zero");

            if (totalDebit != totalCredit)
                return (false, totalDebit, totalCredit, $"Debit and credit totals don't match. Debit: {totalDebit}, Credit: {totalCredit}");

            return (true, totalDebit, totalCredit, "Voucher details are valid");
        }
    }
*/



    public static class VoucherDuplicateProcessor
    {
        // Main method to validate and mark duplicates for cancellation
        public static (bool isValid, List<IVoucherDetail> processedDetails, List<string> messages)
            ProcessVoucherWithDuplicates(
                List<IVoucherDetail> newVoucherDetails,
                List<IVoucherDetail> existingVoucherDetails = null)
        {
            var messages = new List<string>();

            if (newVoucherDetails == null || !newVoucherDetails.Any())
            {
                messages.Add("New voucher details list is null or empty");
                return (false, newVoucherDetails, messages);
            }

            if (existingVoucherDetails == null)
                existingVoucherDetails = new List<IVoucherDetail>();

            // Reset flags for reprocessing
            foreach (var detail in newVoucherDetails)
            {
                detail.IsToBeCancelled = false;
            }

            // Step 1: Find and mark duplicates
            var duplicateResult = FindAndMarkDuplicates(newVoucherDetails, existingVoucherDetails);
            messages.AddRange(duplicateResult.messages);

            // Step 2: Validate balance excluding entries marked for cancellation
            var validationResult = ValidateBalanceExcludingCancellations(newVoucherDetails);

            if (!validationResult.isValid)
            {
                messages.AddRange(validationResult.messages);
            }

            bool overallValid = validationResult.isValid;

            return (overallValid, newVoucherDetails, messages);
        }

        // Method to process the cancellation of marked entries
        public static (List<cVoucherDetail> reversalEntries, List<string> messages)
            ProcessCancellationsAndCreateReversals(
                List<cVoucherDetail> voucherDetails,
                int newVoucherId)
        {
            var messages = new List<string>();
            var reversalEntries = new List<cVoucherDetail>();

            // Find entries marked for cancellation
            var entriesToCancel = voucherDetails
                .Where(vd => vd.IsToBeCancelled && !vd.IsCancelled)
                .ToList();

            if (!entriesToCancel.Any())
            {
                messages.Add("No entries marked for cancellation");
                return (reversalEntries, messages);
            }

            foreach (var entry in entriesToCancel)
            {
                // Step 1: Mark the original entry as cancelled
                entry.IsCancelled = true;
                entry.IsToBeCancelled = false; // Reset this flag

                // Step 2: Create reversal entry
                var reversalEntry = CreateReversalEntry(entry, newVoucherId);
                reversalEntries.Add(reversalEntry);

                messages.Add($"Created reversal entry for Account {entry.AccountId}: " +
                            $"Original Debit {entry.Debit}/Credit {entry.Credit} -> " +
                            $"Reversal Debit {reversalEntry.Debit}/Credit {reversalEntry.Credit}");
            }

            return (reversalEntries, messages);
        }

        // Method to find and mark duplicates
        private static (List<IVoucherDetail> duplicates, List<string> messages)
            FindAndMarkDuplicates(
                List<IVoucherDetail> newDetails,
                List<IVoucherDetail> existingDetails)
        {
            var messages = new List<string>();
            var duplicates = new List<IVoucherDetail>();

            if (!existingDetails.Any())
            {
                messages.Add("No existing entries provided for duplicate checking");
                return (duplicates, messages);
            }

            // Get existing non-cancelled entries
            var validExisting = existingDetails
                .Where(ed => !ed.IsCancelled)
                .ToList();

            if (!validExisting.Any())
            {
                messages.Add("No valid (non-cancelled) existing entries found");
                return (duplicates, messages);
            }

            // Create lookup of existing entries by comparison key
            var existingLookup = validExisting
                .ToLookup(ed => CreateComparisonKey(ed));

            foreach (var newDetail in newDetails)
            {
                if (newDetail.IsCancelled && newDetail.VoucherDetailId > 0)
                    continue; // Skip already cancelled

                var key = CreateComparisonKey(newDetail);

                if (existingLookup.Contains(key))
                {
                    if (newDetail.VoucherDetailId > 0)
                    {
                        // This matches an existing non-cancelled entry
                        newDetail.IsToBeCancelled = true;
                        newDetail.Remarks = $"Reversal of duplicate entry from VDetail#: {newDetail.VoucherDetailId} Re: VoucherID#: {newDetail.VoucherId}";

                        duplicates.Add(newDetail);

                        var matchingExisting = existingLookup[key].First();
                        messages.Add($"Marked duplicate for cancellation: " +
                                    $"Account {newDetail.AccountId}, " +
                                    $"Amounts: D{newDetail.Debit}/C{newDetail.Credit}, " +
                                    $"Date: {newDetail.TransactionDate:yyyy-MM-dd}, " +
                                    $"Matches existing VoucherDetailId: {matchingExisting.VoucherDetailId}");
                    }
                }
            }

            return (duplicates, messages);
        }


        // Method to find duplicates and keep only one from each group
        private static (List<cVoucherDetail> duplicates, List<string> messages)
            FindAndMarkDuplicatesKeepOne(
                List<cVoucherDetail> newDetails,
                List<cVoucherDetail> existingDetails)
        {
            var messages = new List<string>();
            var duplicates = new List<cVoucherDetail>();

            // Get existing non-cancelled entries
            var validExisting = existingDetails
                .Where(ed => !ed.IsCancelled)
                .ToList();

            // Create lookup of existing entries by comparison key
            var existingLookup = validExisting
                .ToLookup(ed => CreateComparisonKey(ed));

            // Group new entries by comparison key to find duplicates within new batch
            var newEntriesByKey = newDetails
                .Where(nd => !nd.IsCancelled)
                .GroupBy(nd => CreateComparisonKey(nd))
                .ToList();

            // Process each group
            foreach (var group in newEntriesByKey)
            {
                var entriesInGroup = group.ToList();

                // If there are duplicates within new batch
                if (entriesInGroup.Count > 1)
                {
                    // Keep the first entry, mark the rest as IsToBeCancelled
                    var entryToKeep = entriesInGroup.First();

                    foreach (var duplicate in entriesInGroup.Skip(1))
                    {
                        duplicate.IsToBeCancelled = true;
                        duplicates.Add(duplicate);

                        messages.Add($"Marked internal duplicate for cancellation: " +
                                    $"Account {duplicate.AccountId}, " +
                                    $"Amounts: D{duplicate.Debit}/C{duplicate.Credit}, " +
                                    $"Keeping VoucherDetailId: {entryToKeep.VoucherDetailId}");
                    }
                }

                // Check against existing entries
                if (existingLookup.Contains(group.Key))
                {
                    var matchingExisting = existingLookup[group.Key].First();

                    // All entries in this group (including the one we kept) are duplicates
                    // of existing entries, so mark them all as IsToBeCancelled
                    foreach (var entry in entriesInGroup)
                    {
                        // If not already marked as internal duplicate
                        if (!entry.IsToBeCancelled)
                        {
                            entry.IsToBeCancelled = true;
                            duplicates.Add(entry);

                            messages.Add($"Marked database duplicate for cancellation: " +
                                        $"Account {entry.AccountId}, " +
                                        $"Matches existing VoucherDetailId: {matchingExisting.VoucherDetailId}");
                        }
                    }
                }
            }

            return (duplicates, messages);
        }



        // Create reversal entry (swap debit/credit)
        private static cVoucherDetail CreateReversalEntry(cVoucherDetail original, int newVoucherId)
        {
            return new cVoucherDetail
            {
                VoucherId = newVoucherId,
                AccountId = original.AccountId,
                TransactionDate = DateTime.Now, // Or use original.TransactionDate
                Debit = original.Credit,        // Swap: debit becomes credit
                Credit = original.Debit,        // Swap: credit becomes debit
                PreviousDebit = original.PreviousDebit,
                PreviousCredit = original.PreviousCredit,
                CustomerId = original.CustomerId,
                ProviderId = original.ProviderId,
                PersonnelId = original.PersonnelId,
                ContactId = original.ContactId,
                MemberId = original.MemberId,
                ClientId = original.ClientId,
                BranchId = original.BranchId,
                SubsidiaryAccountId = original.SubsidiaryAccountId,
                AccountsPayableNonTradeId = original.AccountsPayableNonTradeId,
                AccountsReceivableNonTradeId = original.AccountsReceivableNonTradeId,
                AccountsPayableId = original.AccountsPayableId,
                AccountsReceivableId = original.AccountsReceivableId,
                PurchaseRequestId = original.PurchaseRequestId,
                DepartmentId = original.DepartmentId,
                DivisionId = original.DivisionId,
                SectionId = original.SectionId,
                IsCancelled = false,
                IsToBeCancelled = false,
                Remarks = $"Reversal of duplicate entry from VoucherDetailId: {original.VoucherDetailId}",
                AccountsPayableConfigId = original.AccountsPayableConfigId,
                AccountsReceivableConfigId = original.AccountsReceivableConfigId,
                LedgerId = original.LedgerId,
                CostCenterId = original.CostCenterId,
                AdditionalInfo = original.AdditionalInfo
            };
        }

        // Validate balance excluding entries marked for cancellation
        private static (bool isValid, List<string> messages)
            ValidateBalanceExcludingCancellations(List<IVoucherDetail> voucherDetails)
        {
            var messages = new List<string>();

            // Get entries that will actually be saved (not marked for cancellation)
            var entriesToSave = voucherDetails
                .Where(vd => !((cVoucherDetail)vd).IsToBeCancelled && !((cVoucherDetail)vd).IsCancelled)
                .ToList();

            if (!entriesToSave.Any())
            {
                messages.Add("No entries to save after removing duplicates marked for cancellation");
                return (false, messages);
            }

            decimal totalDebit = entriesToSave.Sum(vd => vd.Debit);
            decimal totalCredit = entriesToSave.Sum(vd => vd.Credit);

            if (totalDebit == 0 && totalCredit == 0)
            {
                messages.Add("Both debit and credit totals are zero after removing duplicates");
                return (false, messages);
            }

            if (totalDebit != totalCredit)
            {
                messages.Add($"Debit and credit totals don't match after removing duplicates. " +
                            $"Debit: {totalDebit}, Credit: {totalCredit}");
                return (false, messages);
            }

            return (true, messages);
        }

        // Create comparison key based on business values
        private static string CreateComparisonKey(IVoucherDetail detail)
        {
            return $"{detail.AccountId}|" +
                   $"{detail.Debit}|" +
                   $"{detail.Credit}|" +
                   $"{detail.TransactionDate:yyyy-MM-dd}|" +
                   $"{detail.CustomerId}|" +
                   $"{detail.ProviderId}|" +
                   $"{detail.PersonnelId}|" +
                   $"{detail.ContactId}|" +
                   $"{detail.MemberId}|" +
                   $"{detail.ClientId}|" +
                   $"{detail.BranchId}|" +
                   $"{detail.SubsidiaryAccountId}|" +
                   $"{detail.AccountsPayableNonTradeId}|" +
                   $"{detail.AccountsReceivableNonTradeId}|" +
                   $"{detail.AccountsPayableId}|" +
                   $"{detail.AccountsReceivableId}|" +
                   $"{detail.PurchaseRequestId}|" +
                   $"{detail.DepartmentId}|" +
                   $"{detail.DivisionId}|" +
                   $"{detail.SectionId}|" +
                   $"{detail.Remarks ?? ""}|" +
                   $"{detail.AccountsPayableConfigId}|" +
                   $"{detail.AccountsReceivableConfigId}|" +
                   $"{detail.LedgerId}|" +
                   $"{detail.CostCenterId}|" +
                   $"{detail.AdditionalInfo ?? ""}";
        }

        // Helper method to get summary of processing
        public static string GetProcessingSummary(List<IVoucherDetail> voucherDetails)
        {
            int totalEntries = voucherDetails.Count;
            int toBeCancelled = voucherDetails.Count(vd => ((cVoucherDetail)vd).IsToBeCancelled);
            int alreadyCancelled = voucherDetails.Count(vd => vd.IsCancelled);
            int validEntries = voucherDetails.Count(vd => !((cVoucherDetail)vd).IsToBeCancelled && !vd.IsCancelled);

            var validEntriesList = voucherDetails
                .Where(vd => !((cVoucherDetail)vd).IsToBeCancelled && !vd.IsCancelled)
                .ToList();

            decimal totalDebit = validEntriesList.Sum(vd => vd.Debit);
            decimal totalCredit = validEntriesList.Sum(vd => vd.Credit);

            return $"Processing Summary:\n" +
                   $"Total Entries: {totalEntries}\n" +
                   $"Marked for Cancellation: {toBeCancelled}\n" +
                   $"Already Cancelled: {alreadyCancelled}\n" +
                   $"Valid Entries to Save: {validEntries}\n" +
                   $"Total Debit: {totalDebit}\n" +
                   $"Total Credit: {totalCredit}\n" +
                   $"Balance Status: {(totalDebit == totalCredit ? "BALANCED" : "NOT BALANCED")}";
        }
    }

    // Extension methods for fluent usage
    public static class VoucherProcessingExtensions
    {
        public static (bool isValid, List<IVoucherDetail> processedDetails, List<string> messages)
            ProcessWithDuplicateChecking(
                this List<IVoucherDetail> newDetails,
                List<IVoucherDetail> existingDetails = null)
        {
            return VoucherDuplicateProcessor.ProcessVoucherWithDuplicates(newDetails, existingDetails);
        }

        public static (List<cVoucherDetail> reversalEntries, List<string> messages)
            ProcessCancellations(
                this List<cVoucherDetail> voucherDetails,
                int newVoucherId)
        {
            return VoucherDuplicateProcessor.ProcessCancellationsAndCreateReversals(voucherDetails, newVoucherId);
        }

        public static List<cVoucherDetail> GetEntriesToSave(this List<cVoucherDetail> voucherDetails)
        {
            return voucherDetails
                .Where(vd => !vd.IsToBeCancelled && !vd.IsCancelled)
                .ToList();
        }

        public static List<cVoucherDetail> GetEntriesToCancel(this List<cVoucherDetail> voucherDetails)
        {
            return voucherDetails
                .Where(vd => vd.IsToBeCancelled && !vd.IsCancelled)
                .ToList();
        }
    }

}
