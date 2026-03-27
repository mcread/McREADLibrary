using DevExpress.XtraPrinting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace McREAD.Utilities
{
    public static class PrintableComponentLinkHelper
    {

        public static void SavePrintSettings(this PrintableComponentLink printLink)
        {
            var settings = new GridPrintSettings
            {
                Margins = printLink.Margins,
                PaperKind = printLink.PaperKind ,
                Landscape = printLink.Landscape,
                //PageHeader = printLink.PageHeaderFooter,
                //PageFooter = printLink.PageFooter
                // Add other settings
            };

            // Save to file (you could also use registry, database, etc.)
            //SaveSettingsToFile(settings);
        }



    }
}
