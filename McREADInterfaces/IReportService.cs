using McREAD.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Interfaces
{
    // Shared interface in a common library (e.g., IReportContracts.dll)
    public interface IReportService
    {
        byte[] GenerateReport(ReportData reportData);
        
    //    void PrintReport(ReportData data);
    //    void EmailReport(ReportData data, string email);
    //    byte[] GenerateReportAsync(ReportData reportData, Action<byte[]> callback);
    }
}
