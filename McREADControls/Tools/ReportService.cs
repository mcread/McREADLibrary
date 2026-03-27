using DevExpress.XtraReports.ReportGeneration;
using McREAD.Interfaces;
//using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;


namespace Enterprise.Controls.Tools
{
    public static class ReportService
    {
        public static async void GenerateAccountingReports(ReportData data)
        {
            // 1. Resolve the client-specific DLL path (e.g., from config or client ID)
            string clientDllPath = GetClientDllPath(Enterprise.Controls.Globals.DefaultCompany.CompanyCode);

            // 2. Load the assembly dynamically
            Assembly clientAssembly = Assembly.LoadFrom(clientDllPath);

            // 3. Find the class implementing IReportGenerator for the report type
            Type generatorType = clientAssembly.GetTypes()
          .FirstOrDefault(t => typeof(IAccountingReports).IsAssignableFrom(t)
                            && t.Name.Contains("Accounting"));
            if (generatorType == null)
                throw new InvalidOperationException("Report generator not found.");

            // 4. Instantiate and use the generator
            McREAD.Interfaces.IAccountingReports generator = (McREAD.Interfaces.IAccountingReports)Activator.CreateInstance(generatorType);

            await Task.Run(() => generator.GenerateReportDocument(data));

        }

        public static async Task GenerateAccountingReportsAsync(ReportData data, TaskCompletionSource<bool> previewShownTcs = null)
        {
            // 1. Resolve the client-specific DLL path (e.g., from config or client ID)
            string clientDllPath = GetClientDllPath(Enterprise.Controls.Globals.DefaultCompany.CompanyCode);

            // 2. Load the assembly dynamically
            Assembly clientAssembly = Assembly.LoadFrom(clientDllPath);

            // 3. Find the class implementing IReportGenerator for the report type
            Type generatorType = clientAssembly.GetTypes()
          .FirstOrDefault(t => typeof(IAccountingReports).IsAssignableFrom(t)
                            && t.Name.Contains("Accounting"));
            if (generatorType == null)
                throw new InvalidOperationException("Report generator not found.");

            // 4. Instantiate and use the generator
            McREAD.Interfaces.IAccountingReports generator = (McREAD.Interfaces.IAccountingReports)Activator.CreateInstance(generatorType);

            await generator.GenerateReportDocumentAsync(data, previewShownTcs: previewShownTcs);

        }



        public static void GenerateInventoryReports(ReportData data)
        {
            // 1. Resolve the client-specific DLL path (e.g., from config or client ID)
            string clientDllPath = GetClientDllPath(Enterprise.Controls.Globals.DefaultCompany.CompanyCode);

            // 2. Load the assembly dynamically
            Assembly clientAssembly = Assembly.LoadFrom(clientDllPath);

            // 3. Find the class implementing IReportGenerator for the report type
            Type generatorType = clientAssembly.GetTypes()
           .FirstOrDefault(t => typeof(IInventoryReports).IsAssignableFrom(t)
                             && t.Name.Contains("Inventory"));
            if (generatorType == null)
                throw new InvalidOperationException("Report generator not found.");

            // 4. Instantiate and use the generator
            McREAD.Interfaces.IInventoryReports generator = (McREAD.Interfaces.IInventoryReports)Activator.CreateInstance(generatorType);
            generator.GenerateReportDocument(data);

        }

        public static async Task GenerateInventoryReportsAsync(ReportData data, TaskCompletionSource<bool> previewShownTcs = null)
        {
            // 1. Resolve the client-specific DLL path (e.g., from config or client ID)
            string clientDllPath = GetClientDllPath(Enterprise.Controls.Globals.DefaultCompany.CompanyCode);

            // 2. Load the assembly dynamically
            Assembly clientAssembly = Assembly.LoadFrom(clientDllPath);

            // 3. Find the class implementing IReportGenerator for the report type
            Type generatorType = clientAssembly.GetTypes()
           .FirstOrDefault(t => typeof(IInventoryReports).IsAssignableFrom(t)
                             && t.Name.Contains("Inventory"));
            if (generatorType == null)
                throw new InvalidOperationException("Report generator not found.");

            // 4. Instantiate and use the generator
            McREAD.Interfaces.IInventoryReports generator = (McREAD.Interfaces.IInventoryReports)Activator.CreateInstance(generatorType);
            await generator.GenerateReportDocumentAsync(data, previewShownTcs: previewShownTcs);

        }



        private static string GetClientDllPath(string companyCode)
        {
            // Example: Load DLL path from a configuration file or database
            return $"McREADReports.dll";
        }

        private static IAccountingReports LoadReportTemplate(string dllPath, string className)
        {
            if (!File.Exists(dllPath))
            {
                Console.WriteLine($"Error: {dllPath} not found!");
                return null;
            }

            Assembly assembly = Assembly.LoadFrom(dllPath);
            Type type = assembly.GetType(className);

            if (type == null || !typeof(IAccountingReports).IsAssignableFrom(type))
            {
                Console.WriteLine($"Error: {className} not found or does not implement IReportTemplate!");
                return null;
            }

            return (IAccountingReports)Activator.CreateInstance(type);
        }
 
    
    }

}
