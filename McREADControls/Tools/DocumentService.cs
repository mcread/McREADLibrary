using McREAD.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Controls.Tools
{
    public static class DocumentService
    {

        public static async Task GenerateDocumentActionAsync(DocumentData data, TaskCompletionSource<bool> previewShownTcs = null)
        {
            // 1. Resolve the client-specific DLL path (e.g., from config or client ID)
            string clientDllPath = GetClientDllPath(Enterprise.Controls.Globals.DefaultCompany.CompanyCode);

            // 2. Load the assembly dynamically
            Assembly clientAssembly = Assembly.LoadFrom(clientDllPath);

            // 3. Find the class implementing IReportGenerator for the report type
            Type generatorType = clientAssembly.GetTypes()
          .FirstOrDefault(t => typeof(IDocumentService).IsAssignableFrom(t)
                            && t.Name.Contains("Document"));
            if (generatorType == null)
                throw new InvalidOperationException("Report generator not found.");

            // 4. Instantiate and use the generator
            McREAD.Interfaces.IDocumentService generator = (McREAD.Interfaces.IDocumentService)Activator.CreateInstance(generatorType);

            await generator.PerformDocumentActionAsync(data, previewShownTcs: previewShownTcs);

        }


        private static string GetClientDllPath(string companyCode)
        {
            // Example: Load DLL path from a configuration file or database
            return $"McREADReports.dll";
        }



    }
}
