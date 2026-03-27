using DevExpress.Xpo;
using Enterprise.Types.GeneratedTypes.XPO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.BIRCompliance
{
    public class BIRSLSPGenerator
    {
        public void GenerateMonthlySLSP(DateTime month, Branch branch)
        {
            var session = new Session();
            var logs = session.Query<BIRTransactionLog>()
                .Where(l => l.TransactionDate.Month == month.Month &&
                            l.TransactionDate.Year == month.Year &&
                            l.BranchId == branch.BranchId)
                .ToList();

            var slsp = new BIRSLSPReport
            {
                BranchId = branch.BranchId,
                CompanyTin = branch.Company.TIN,
                Period = month,
                TotalSales = logs.Where(l => l.TaxType == "VAT").Sum(l => l.TaxBaseAmount),
                TotalVAT = logs.Where(l => l.TaxType == "VAT").Sum(l => l.TaxAmount),
                TotalNonVAT = logs.Where(l => l.TaxType == "NON-VAT").Sum(l => l.TotalAmount)
            };

            // Save or export the SLSP report
            slsp.Save();
        }
    }
}
