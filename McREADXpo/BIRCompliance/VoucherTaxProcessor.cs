using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public class VoucherTaxProcessor
    {
        private readonly TaxAccountService _taxService;
        private readonly Session _session;

        public VoucherTaxProcessor(Session session)
        {
            _session = session;
            _taxService = new TaxAccountService(session);
        }

        public void ProcessVoucherTax(VoucherHeader voucher)
        {
            var birLog = new BIRTransactionLog(_session)
            {
                VoucherId = voucher.VoucherId,
                TransactionDate = DateTime.Now,
                TotalAmount = voucher.TotalAmount,
                TIN = GetTINForVoucher(voucher),
                DocumentReference = voucher.DocReference,
                RecordedBy = GetCurrentUserId(),
                BranchId = voucher.HostBranchId ?? 0,
                MachineId = Environment.MachineName
            };

            decimal taxBase = 0m;
            decimal taxAmount = 0m;

            foreach (var detail in voucher.Details)
            {
                if (_taxService.IsTaxAccount(detail.AccountId))
                {
                    taxAmount += detail.Debit - detail.Credit;
                }
                else
                {
                    taxBase += detail.Debit - detail.Credit;
                }

                if (_taxService.IsTaxAccount(detail.AccountId) ||
                    IsTaxRelevantAccount(detail.AccountId))
                {
                    birLog.DetailLogs.Add(new BIRTransactionDetailLog(_session)
                    {
                        AccountId = detail.AccountId,
                        AccountCode = GetAccountCode(detail.AccountId),
                        AccountName = GetAccountName(detail.AccountId),
                        Amount = detail.Debit - detail.Credit,
                        TaxCode = _taxService.GetTaxCode(detail.AccountId),
                        Reference = detail.Remarks
                    });
                }
            }

            birLog.TaxBaseAmount = taxBase;
            birLog.TaxAmount = taxAmount;
            birLog.TaxType = DetermineOverallTaxType(voucher.Details);

            birLog.Save();
        }

        private string DetermineOverallTaxType(XPCollection<VoucherDetail> details)
        {
            // Implement logic to determine if transaction is VAT, Non-VAT, etc.
            return details.Any(d => _taxService.IsTaxAccount(d.AccountId)) ? "VAT" : "NON-VAT";
        }
    }
}
