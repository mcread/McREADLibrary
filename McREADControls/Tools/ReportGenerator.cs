using DevExpress.XtraReports.ReportGeneration;
using Enterprise.Types.GeneratedTypes.XPO;
using McREAD.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Controls.Tools
{
    public static class ReportGeneratorFactory
    {
        public static McREAD.Interfaces.IReportService GetGenerator(ReportData data)
        {

            //Company company = Company.GetByCompanyId(data.DocumentType.CompanyId);

            //return company.CompanyCode switch
            //{
            //    "Microtrade" => data.DocumentType.DocCode switch
            //    {
            //        "CheckVoucher" => new ClientACheckVoucherGenerator(),
            //        "PurchaseOrder" => new ClientAPurchaseOrderGenerator(),
            //        _ => throw new NotSupportedException()
            //    },
            //    "ClientB" => data.ReportType switch
            //    {
            //        "CheckVoucher" => new ClientBCustomCheckVoucherGenerator(),
            //        // Client B might have different logic
            //        _ => throw new NotSupportedException()
            //    },
            //    _ => throw new NotSupportedException()
            //};

            return null;
        }
    }
}
