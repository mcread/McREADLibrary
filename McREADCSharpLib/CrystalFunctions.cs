using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace McREAD.Utilities
{
    public static partial class MoreFunctions
    {

        public static ReportDocument LoadRPT(string reportPath, PrinterSettings printerSettings = null, PageSettings pageSettings = null, PaperSize paperSize = null, string PrinterName = null)
        {
            try
            {
                ReportDocument rpt = new ReportDocument();
                // string filepath = McREAD.Utilities.Functions.OpenFile("Open Crystal Report", "RPT Files|*.rpt", "rpt").FileName;
                // rpt.Load(filepath);
                if (reportPath != null)
                    rpt.Load(reportPath);
                else
                {
                    MessageBox.Show("Problem Loading " + reportPath);
                    return null;
                }

                rpt.PrintOptions.DissociatePageSizeAndPrinterPaperSize = false;

                //PrinterSettings printerSettings;
                if (printerSettings == null)
                    printerSettings = new PrinterSettings();


                while (true)
                {
                    printerSettings = new PrinterSettings();
                    if (PrinterName != null)
                    {
                        if (printerSettings.PrinterName.Contains(PrinterName))
                        {
                            if (!printerSettings.IsValid)
                            {
                                MessageBox.Show(PrinterName + " Printer Not Yet Ready or Not Set As Default Printer. Please Fix", "Printer Error");
                                printerSettings = null;
                            }
                            else
                                break;
                        }
                        else
                        {
                            // MessageBox.Show(PrinterName + " Printer Not Yet Ready or Not Set As Default Printer. Please Fix", "Printer Error");
                            printerSettings = null;

                        }

                    }
                    else
                        break;
                }

                if (pageSettings == null)
                    pageSettings = new PageSettings();

                rpt.PrintOptions.PaperOrientation = CrystalDecisions.Shared.PaperOrientation.Landscape;
                rpt.PrintOptions.PaperSize = CrystalDecisions.Shared.PaperSize.PaperLetterSmall;
                pageSettings.Landscape = true;

                if (paperSize != null)
                    pageSettings.PaperSize = paperSize;

                pageSettings.Margins.Bottom = 25;
                pageSettings.Margins.Top = 25;
                pageSettings.Margins.Left = 25;
                pageSettings.Margins.Right = 25;
                rpt.PrintOptions.CopyFrom(printerSettings, pageSettings);



                return rpt;

            }


            catch (Exception err)
            {

                MessageBox.Show(err.Message);
            }

            return null;

        }


    }
}
