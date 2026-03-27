using DevExpress.XtraCharts;
using McREAD.Utilities.GlobalClasses;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace McREAD.Utilities.Helpers
{
    public static class SettingsHelper
    {
       private static string targetDir = string.Empty; // Set this to your target directory if needed

        public static string HomeFolder = string.Empty; // Set this to your home folder if needed

        public static string ProductName = string.Empty; // Set this to your product name if needed

        private static string settingsPath =  string.Empty;

        

               

        public static void SaveSettings(SearchLookupSettings settings, bool IsSaveToCommon = false)
        {
            try
            {
        
                if (IsSaveToCommon)
                {
                    if (HomeFolder != string.Empty)
                        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + ProductName + "\\xml\\";
                    else
                        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ProductName + "\\xml\\";
                }
                else
                {
                    if (HomeFolder != string.Empty)
                        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
                    else
                        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";
                }

               settingsPath = targetDir + $"SearchLookupSettings.xml";


                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);

                var serializer = new XmlSerializer(typeof(SearchLookupSettings));

                using (var writer = new StreamWriter(settingsPath))
                {
                    serializer.Serialize(writer, settings);
                }
            }
            catch (Exception ex)
            {
                // Handle or log the error
                throw ex;
            }
        }

        public static SearchLookupSettings LoadSettings(bool IsRestoreFromCommon = false)
        {
            if (IsRestoreFromCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + ProductName + "\\xml\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ProductName + "\\xml\\";
            }
            else
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";
            }

            settingsPath = targetDir + $"SearchLookupSettings.xml";


            if (!File.Exists(settingsPath))
                return new SearchLookupSettings();

            try
            {
                var serializer = new XmlSerializer(typeof(SearchLookupSettings));

                using (var reader = new StreamReader(settingsPath))
                {
                    return (SearchLookupSettings)serializer.Deserialize(reader);
                }
            }
            catch (Exception ex)
            {
                throw ex;
               // return new SearchLookupSettings();
            }
        }
    }
}
