using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public class TaxAccountService
    {
        private readonly Session _session;
        private Dictionary<int, TaxAccountInfo> _taxAccountCache;

        public TaxAccountService(Session session)
        {
            _session = session;
            LoadTaxAccounts();
        }

        private void LoadTaxAccounts()
        {
            // Load from database or configuration
            _taxAccountCache = new Dictionary<int, TaxAccountInfo>
        {
            { 20101, new TaxAccountInfo { IsTaxAccount = true, TaxType = "VAT", TaxRate = 0.12m } },
            { 20102, new TaxAccountInfo { IsTaxAccount = true, TaxType = "EWT", TaxRate = 0.01m } },
            // Add all your tax accounts
        };
        }

        public bool IsTaxAccount(int accountId)
        {
            return _taxAccountCache.ContainsKey(accountId) &&
                   _taxAccountCache[accountId].IsTaxAccount;
        }

        public string GetTaxCode(int accountId)
        {
            return _taxAccountCache.TryGetValue(accountId, out var info) ?
                   info.TaxType : "NON-VAT";
        }

        public decimal GetTaxRate(int accountId)
        {
            return _taxAccountCache.TryGetValue(accountId, out var info) ?
                   info.TaxRate : 0m;
        }

        private class TaxAccountInfo
        {
            public bool IsTaxAccount { get; set; }
            public string TaxType { get; set; }
            public decimal TaxRate { get; set; }
        }
    }


}
