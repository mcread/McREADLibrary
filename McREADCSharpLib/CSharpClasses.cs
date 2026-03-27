//Test
using DevExpress.Utils;
using DevExpress.Utils.Gesture;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors ;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.BandedGrid;
//using CrystalDecisions.ReportSource;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Card;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Layout;
using DevExpress.XtraGrid.Views.WinExplorer;
using DevExpress.XtraLayout;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;
using DevExpress.XtraReports.UI;
using DevExpress.XtraRichEdit.API.Layout;
using DocumentFormat.OpenXml.Drawing.Charts;
using Microsoft.VisualBasic.FileIO;
using Microsoft.Win32;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing ;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

//using System.Web.UI.WebControls;

//using DevExpress.XtraPrinting;
//using Enterprise.Types.GeneratedTypes.XPO;
//using CrystalDecisions.CrystalReports.Engine;
//using DevExpress.LookAndFeel;
//using DevExpress.XtraGrid.Views.Grid;
//using System.Drawing.Printing;
using System.Windows.Forms ;
using System.Xml;
using System.Xml.Linq;

namespace McREAD.Utilities
{
    public static partial class CFunctions
    {
        //private McREAD_DataEngine.ColumnCollection _columns1;
        //public static System.Windows.Forms.DataGridTableStyle ReadTableStyle(string Name, ref McREAD_DataEngine.ColumnCollection Columns, ref DataGrid DataGrid1, string MappingName = "")
        //{

        //    // private McREAD_DataEngine.ColumnCollection _columns;

        //    // _columns = Columns;


        //    System.Windows.Forms.DataGridTableStyle ts = new DataGridTableStyle();
        //    try
        //    {
        //        McREAD_DataEngine.SQLEngine_McREAD de = new DataEngine.SQLEngine_McREAD();
        //        int nRows = 0;

        //        nRows = de.Fill_TableStyle(ref de.DataSet_McREAD2 as McREAD_DataEngine.DataSet_McREAD, Name);

        //        if (nRows == 0)
        //        {
        //            //SaveTableStyle(Columns, DataGrid1, Name);
        //            //nRows = de.Fill_TableStyle(ref de.DataSet_McREAD2, Name);
        //        }


        //        // DataRow dr;

        //        if (MappingName == "")
        //            ts.MappingName = Name;

        //        else
        //            ts.MappingName = MappingName;



        //        DataRow drTableStyle = de.DataSet_McREAD2.TableStyle.Rows[0];

        //        string cGridLineStyle = drTableStyle["GridLineStyle"].ToString();

        //        switch (cGridLineStyle)
        //        {
        //            case "N":

        //                ts.GridLineStyle = System.Windows.Forms.DataGridLineStyle.None;

        //                break;
        //            case "V":
        //                break;
        //            case "H":
        //                break;
        //            case "B":

        //                ts.GridLineStyle = System.Windows.Forms.DataGridLineStyle.Solid;
        //                break;
        //        }


        //        foreach (DataRow dr in de.DataSet_McREAD2.ColumnStyle.Rows)
        //            if (Convert.ToBoolean("ColumnIsHidden"))
        //            {
        //                System.Windows.Forms.DataGridTextBoxColumn cs = new DataGridTextBoxColumn();

        //                string cColumnType = Convert.ToString(dr["columnType"]);

        //                if (Convert.IsDBNull(dr["ColumnType"]))
        //                    switch (cColumnType)
        //                    {
        //                        case "M":
        //                            // cs = new McREAD.Utilities.MultiLineColumn();
        //                            break;
        //                        case "A":
        //                            // cs = new McREAD.Utilities.AutoWidthColumn();
        //                            break;
        //                        case "T":
        //                            cs = new System.Windows.Forms.DataGridTextBoxColumn();
        //                            break;
        //                    }


        //                cs.MappingName = Convert.ToString(dr["ColumnName"]);
        //                cs.HeaderText = Convert.ToString(dr["ColumnHeaderText"]);
        //                cs.ReadOnly = Convert.ToBoolean(dr["ColumnReadOnly"]);
        //                cs.Width = Convert.ToInt32(dr["ColumnWidth"]);
        //                string cColumnAlignment = dr["ColumnAlignment"].ToString();
        //                switch (cColumnAlignment)
        //                {
        //                    case "L":
        //                        cs.Alignment = System.Windows.Forms.HorizontalAlignment.Left;
        //                        break;
        //                    case "C":
        //                        cs.Alignment = System.Windows.Forms.HorizontalAlignment.Center;
        //                        break;
        //                    case "R":
        //                        cs.Alignment = System.Windows.Forms.HorizontalAlignment.Right;
        //                        break;
        //                }
        //                //cs.TextBox.Font= 
        //                ts.GridColumnStyles.Add(cs);
        //            }

        //    }
        //    //'DataGrid1.TableStyles.Add(ts)
        //    catch (System.Data.SqlClient.SqlException err)
        //    {
        //        MessageBox.Show(err.Message);
        //    }

        //    return ts;
        //}

        //public static System.Windows.Forms.DataGridTableStyle ReadTableStyle(string Name, ref McREAD_DataEngine.ColumnCollection Columns, ref DataGridView DataGrid1, Object TableAdapter = null, Object DataSource = null, string DataMember = "", System.Data.SqlClient.SqlConnection SqlConnection = null, string MappingName = "")
        //{

        //    // private McREAD_DataEngine.ColumnCollection _columns;

        //    // _columns = Columns;


        //    System.Windows.Forms.DataGridTableStyle ts = new DataGridTableStyle();
        //    try
        //    {
        //        McREAD_DataEngine.SQLEngine_McREAD de = new DataEngine.SQLEngine_McREAD();
        //        int nRows = 0;

        //        // nRows = de.Fill_TableStyle(ref de.DataSet_McREAD2, Name);
        //        DataGrid1.Columns.Clear();
        //        nRows = de.Fill_TableStyle(ref de.DataSet_McREAD2, Name);
        //        DataGrid1.AutoGenerateColumns = false;
        //        if (nRows == 0)
        //        {
        //            DataGrid1.DataSource = DataSource;
        //            if (DataMember.ToString() != "")
        //                DataGrid1.DataMember = DataMember;

        //            DataGrid1.AutoGenerateColumns = true;
        //            DataGrid1.Refresh();
        //            //SaveTableStyle(DataGrid1.Columns, DataGrid1, Name);
        //            nRows = de.Fill_TableStyle(ref de.DataSet_McREAD2, Name);
        //        }
        //        if (nRows == 0)
        //        {
        //            //SaveTableStyle(Columns, DataGrid1, Name);
        //            //nRows = de.Fill_TableStyle(ref de.DataSet_McREAD2, Name);
        //        }


        //        // DataRow dr;

        //        if (MappingName == "")
        //            ts.MappingName = Name;

        //        else
        //            ts.MappingName = MappingName;



        //        DataRow drTableStyle = de.DataSet_McREAD2.TableStyle.Rows[0];

        //        string cGridLineStyle = drTableStyle["GridLineStyle"].ToString();

        //        switch (cGridLineStyle)
        //        {
        //            case "N":

        //                ts.GridLineStyle = System.Windows.Forms.DataGridLineStyle.None;

        //                break;
        //            case "V":
        //                break;
        //            case "H":
        //                break;
        //            case "B":

        //                ts.GridLineStyle = System.Windows.Forms.DataGridLineStyle.Solid;
        //                break;
        //        }


        //        foreach (DataRow dr in de.DataSet_McREAD2.ColumnStyle.Rows)
        //            if (Convert.ToBoolean("ColumnIsHidden"))
        //            {
        //                System.Windows.Forms.DataGridTextBoxColumn cs = new DataGridTextBoxColumn();

        //                string cColumnType = Convert.ToString(dr["columnType"]);

        //                if (Convert.IsDBNull(dr["ColumnType"]))
        //                    switch (cColumnType)
        //                    {
        //                        case "M":
        //                            // cs = new McREAD.Utilities.MultiLineColumn();
        //                            break;
        //                        case "A":
        //                            // cs = new McREAD.Utilities.AutoWidthColumn();
        //                            break;
        //                        case "T":
        //                            cs = new System.Windows.Forms.DataGridTextBoxColumn();
        //                            break;
        //                    }


        //                cs.MappingName = Convert.ToString(dr["ColumnName"]);
        //                cs.HeaderText = Convert.ToString(dr["ColumnHeaderText"]);
        //                cs.ReadOnly = Convert.ToBoolean(dr["ColumnReadOnly"]);
        //                cs.Width = Convert.ToInt32(dr["ColumnWidth"]);
        //                string cColumnAlignment = dr["ColumnAlignment"].ToString();
        //                switch (cColumnAlignment)
        //                {
        //                    case "L":
        //                        cs.Alignment = System.Windows.Forms.HorizontalAlignment.Left;
        //                        break;
        //                    case "C":
        //                        cs.Alignment = System.Windows.Forms.HorizontalAlignment.Center;
        //                        break;
        //                    case "R":
        //                        cs.Alignment = System.Windows.Forms.HorizontalAlignment.Right;
        //                        break;
        //                }
        //                //cs.TextBox.Font= 
        //                ts.GridColumnStyles.Add(cs);
        //            }

        //    }
        //    //'DataGrid1.TableStyles.Add(ts)
        //    catch (System.Data.SqlClient.SqlException err)
        //    {
        //        MessageBox.Show(err.Message);
        //    }

        //    return ts;
        //}


        public static string UpdateNumberOccurence(this string stringDocumentOccurence, int? targetNumber, bool isRemove = false)
        {
            if (targetNumber != null)
            {
                if (stringDocumentOccurence == null)
                    stringDocumentOccurence = targetNumber.ToString();
                else
                {
                    bool isTargetExists = false;
                    int[] nums = Array.ConvertAll(stringDocumentOccurence.Split(','), int.Parse);
                    foreach (int n in nums)
                    {
                        if (n == targetNumber)
                        {
                            isTargetExists = true;
                            break;
                        }
                    }
                    if (!isTargetExists && !isRemove)
                        stringDocumentOccurence += "," + targetNumber;
                    else
                    {
                        if (isRemove)
                        {
                            int numIndex = Array.IndexOf(nums, targetNumber);
                            nums = nums.Where((val, idx) => idx != numIndex).ToArray();
                        }
                        //     else                            
                        //       nums = nums.Where(val => val != LiquidationDocumentId).ToArray();

                        if (nums.Length > 0)
                            stringDocumentOccurence = nums.Select(a => a.ToString()).Aggregate((i, j) => i + "," + j);
                        else
                            stringDocumentOccurence = null;
                    }
                }
            }

           
            return stringDocumentOccurence;
        }



        public static bool IsValidFilePath(string path)
        {
            // Check if the path is null, empty, or just whitespace
            if (string.IsNullOrWhiteSpace(path))
                return false;

            // Check if the path contains any invalid characters
            char[] invalidChars = Path.GetInvalidPathChars();
            if (path.IndexOfAny(invalidChars) != -1)
                return false;

            // Optionally, check the length (Windows paths can't exceed 260 characters)
            if (path.Length > 260)
                return false;

            return true;
        }

        public static void SetPDFFactoryFileName(string Filepath)
        {
            string strKey = "Software\\FinePrint Software\\pdfFactory4";
            if (Filepath == "")
                RegistryTools.DeleteRegistry(Registry.CurrentUser, strKey, "OutputFilePerm");
            else
                RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "OutputFilePerm", Filepath, RegistryValueKind.String);
        }

        public static void DelPDFFactoryFileName()
        {
            string strKey = "Software\\FinePrint Software\\pdfFactory4";
            RegistryTools.DeleteRegistry(Registry.CurrentUser, strKey, "OutputFilePerm");
        }

        public static void SetPDFFactoryDisplayMode(decimal ModeNumber)
        {
            string strKey = "Software\\FinePrint Software\\pdfFactory4\\FinePrinters\\pdfFactory Pro\\PrinterDriverData";
            RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "ShowDlg", ModeNumber, RegistryValueKind.DWord);

        }
        public static void SetPDFAction(decimal ModeNumber)
        {
            string strKey = "Software\\FinePrint Software\\pdfFactory4\\FinePrinters\\pdfFactory Pro\\PrinterDriverData";
            RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "PDFAction", ModeNumber, RegistryValueKind.DWord);

        }

        public static void SetPDFFactoryCollectJobs(decimal NumberOfJobs)
        {
            string strKey = "Software\\FinePrint Software\\pdfFactory4\\FinePrinters\\pdfFactory Pro";
            RegistryTools.WriteRegistry(Registry.CurrentUser, strKey, "CollectJobs", NumberOfJobs, RegistryValueKind.DWord);
        }

        //Public Shared Function SendPDF(ByVal EmailAddress As String, ByVal Subject As String, ByVal Message As String, ByVal Attachement As String) As Boolean
        //    'Dim strKey As String = "Software\FinePrint Software\pdfFactory3\FinePrinters\pdfFactory Pro"
        //    'WriteRegistry(Registry.CurrentUser, strKey, "EmailUseProfile", 0, RegistryValueKind.DWord)
        //    'WriteRegistry(Registry.CurrentUser, strKey, "EmailTo", EmailAddress, RegistryValueKind.String)
        //    'WriteRegistry(Registry.CurrentUser, strKey, "EmailMessage", Message, RegistryValueKind.String)
        //    'WriteRegistry(Registry.CurrentUser, strKey, "EmailViewMessage", 0, RegistryValueKind.DWord)
        //    'Dim MyMail As New McREAD.Utilities.WebAmil
        //    'MyMail.MailMsg.To.Add(New System.Net.Mail.MailAddress(EmailAddress))
        //    'MyMail.MailMsg.Sender = New System.Net.Mail.MailAddress("TMSPMS@gensantos.gov.ph", "TMSPMS Project")
        //    'MyMail.MailMsg.Attachments.Add(New System.Net.Mail.Attachment(Attachement))
        //    'MyMail.MailMsg.Subject = Subject
        //    'MyMail.SendMailToGMail()


        //End Function

        public static string ReadPDFFactoryJobDir()
        {
            string strKey = "Software\\FinePrint Software\\pdfFactory4";
            object objJobsDir = new object();
            RegistryTools.ReadRegistry(Registry.CurrentUser, strKey, "JobsDir", ref objJobsDir);
            return Convert.ToString(objJobsDir);
        }
        public static OpenFileDialog OpenFile(string dlgTitle, string dlgFilter, string dlgDefaultExtention = "*")
        {
            OpenFileDialog OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();

            OpenFileDialog1.Title = dlgTitle;

            OpenFileDialog1.Filter = dlgFilter;

            OpenFileDialog1.DefaultExt = dlgDefaultExtention;

            OpenFileDialog1.FilterIndex = 1;

            OpenFileDialog1.FileName = "";

            OpenFileDialog1.Multiselect = true;

            if (OpenFileDialog1.ShowDialog() == DialogResult.OK)
                return OpenFileDialog1;
            else
                return null;

        }

        public static TextFieldParser GetCSVFile()
        {
            OpenFileDialog CSVFileDialog = new OpenFileDialog();

            CSVFileDialog = OpenFile("Import from CSV file", "CSV Files|*.csv");

            if (CSVFileDialog != null)
            {
                if (CSVFileDialog.FileName != "")
                {
                    TextFieldParser MyReader = new Microsoft.VisualBasic.FileIO.TextFieldParser(CSVFileDialog.FileName);

                    MyReader.TextFieldType = Microsoft.VisualBasic.FileIO.FieldType.Delimited;

                    MyReader.SetDelimiters(",");

                    return MyReader;
                }
            }
            else
                return null;
            return null;
        }

        public static void SaveRibbonLayoutToXML(RibbonControl ribbon, Form form, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\";
            }


            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            ribbon.SaveLayoutToXml(targetDir + form.Name.ToString() + ribbon.Name.ToString() + ".xml");



        }



        public static void RestoreRibbonLayoutFromXML(string frmName, ref RibbonControl rbn, bool IsResetDefaults = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\ribbon\\" + frm.ToString() + rbn.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\" + frmName.ToString() + rbn.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\" + frmName.ToString() + rbn.Name.ToString() + ".xml";

            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\" + frmName.ToString() + rbn.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\" + frmName.ToString() + rbn.Name.ToString() + ".xml";
            }

            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                rbn.RestoreLayoutFromXml(filepath2);
            else
            {
                if (File.Exists(filepath1))
                    rbn.RestoreLayoutFromXml(filepath1);
            }
        }

        public static void SaveRibbonLayoutToXML(rfrmGridBaseForm gridBasedfrm, RibbonControl rbn, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\";
            }


            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            rbn.SaveLayoutToXml(targetDir + gridBasedfrm.Name.ToString() + rbn.Name.ToString() + ".xml");



        }

        public static void RestoreRibbonLayoutFromXML(rfrmGridBaseForm gridBasedForm, ref RibbonControl rbn, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\ribbon\\" + frm.ToString() + rbn.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\" + gridBasedForm.Name.ToString() + rbn.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\" + gridBasedForm.Name.ToString() + rbn.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\" + gridBasedForm.Name.ToString() + rbn.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\" + gridBasedForm.Name.ToString() + rbn.Name.ToString() + ".xml";
            }
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                rbn.RestoreLayoutFromXml(filepath2);
            else
            {
                if (File.Exists(filepath1))
                    rbn.RestoreLayoutFromXml(filepath1);
            }
        }

        public static void SaveRibbonLayoutToXML(RibbonForm ribbonForm, RibbonControl rbn, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\";

            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            string path = targetDir + ribbonForm.Name.ToString() + rbn.Name.ToString() + ".xml";
            rbn.SaveLayoutToXml(path);
        }

        public static void RestoreRibbonLayoutFromXML(RibbonForm ribbonForm, ref RibbonControl rbn, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            // string filepath1 = Environment.CurrentDirectory + "\\xml\\ribbon\\" + frm.Name.ToString() + rbn.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\" + ribbonForm.Name.ToString() + rbn.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\" + ribbonForm.Name.ToString() + rbn.Name.ToString() + ".xml";

            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\" + ribbonForm.Name.ToString() + rbn.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\" + ribbonForm.Name.ToString() + rbn.Name.ToString() + ".xml";
            }

            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                rbn.RestoreLayoutFromXml(filepath2);
            else
            {
                if (File.Exists(filepath1))
                    rbn.RestoreLayoutFromXml(filepath1);
            }
        }

        public static void SaveRibbonLayoutToXML(XtraForm xtraForm, RibbonControl rbn, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\";

            }



            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            rbn.SaveLayoutToXml(targetDir + xtraForm.Name.ToString() + rbn.Name.ToString() + ".xml");



        }
        public static void RestoreRibbonLayoutFromXML(XtraForm xtraForm, ref RibbonControl rbn, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\ribbon\\" + frm.Name.ToString() + rbn.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\" + xtraForm.Name.ToString() + rbn.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\ribbon\\" + xtraForm.Name.ToString() + rbn.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\" + xtraForm.Name.ToString() + rbn.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\ribbon\\" + xtraForm.Name.ToString() + rbn.Name.ToString() + ".xml";
            }
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                rbn.RestoreLayoutFromXml(filepath2);
            else
            if (File.Exists(filepath1))
                rbn.RestoreLayoutFromXml(filepath1);
        }

        public static void RestorePrintAppearanceLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraGrid.Views.Grid.GridView grd, bool IsResetDefaults = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\printappearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            }

            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                if (IsResetDefaults)
                {
                    File.Delete(filepath2);
                    grd.Appearance.Reset();
                }
                else
                    grd.Appearance.RestoreLayoutFromXml(filepath2);
            else
            {
                if (File.Exists(filepath1))
                {
                    if (IsResetDefaults)
                    {
                        File.Delete(filepath1);
                        grd.Appearance.Reset();
                    }
                    else
                        grd.Appearance.RestoreLayoutFromXml(filepath1);
                }
                else
                    if (IsResetDefaults)
                    grd.Appearance.Reset();
            }
        }

        public static void RestorePrintAppearanceLayoutFromXML(string name, DevExpress.XtraGrid.Views.Layout.LayoutView grd, bool IsResetDefaults = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
            }

            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                if (IsResetDefaults)
                {
                    File.Delete(filepath2);
                    grd.Appearance.Reset();
                }
                else
                    grd.Appearance.RestoreLayoutFromXml(filepath2);
            else
            {
                if (File.Exists(filepath1))
                {
                    if (IsResetDefaults)
                    {
                        File.Delete(filepath1);
                        grd.Appearance.Reset();
                    }
                    else
                        grd.Appearance.RestoreLayoutFromXml(filepath1);
                }
                else
                    if (IsResetDefaults)
                    grd.Appearance.Reset();

            }
        }

        //public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, AdvBandedGridView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    string targetDir = "";
        //    if (HomeFolder != string.Empty)
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //    else
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    if (IsSaveToCommon)
        //    {
        //        if (HomeFolder != string.Empty)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //        else
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    }

        //    if (!Directory.Exists(targetDir))
        //        Directory.CreateDirectory(targetDir);
        //    grd.FindFilterText = null;
        //    grd.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml", options);


        //    foreach (BandedGridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;


        //        if (column.OptionsColumn.Printable != DefaultBoolean.Default)
        //        {
        //            RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", column.OptionsColumn.Printable, RegistryValueKind.DWord);
        //        }
        //    }
        //}


        //public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, BandedGridView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    string targetDir = "";
        //    if (HomeFolder != string.Empty)
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //    else
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    if (IsSaveToCommon)
        //    {
        //        if (HomeFolder != string.Empty)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //        else
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    }

        //    if (!Directory.Exists(targetDir))
        //        Directory.CreateDirectory(targetDir);
        //    grd.FindFilterText = null;
        //    grd.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml", options);


        //    foreach (BandedGridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;


        //        if (column.OptionsColumn.Printable != DefaultBoolean.Default)
        //        {
        //            RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", column.OptionsColumn.Printable, RegistryValueKind.DWord);
        //        }
        //    }
        //}


        //public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, LayoutView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    string targetDir = "";
        //    if (HomeFolder != string.Empty)
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //    else
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    if (IsSaveToCommon)
        //    {
        //        if (HomeFolder != string.Empty)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //        else
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    }

        //    if (!Directory.Exists(targetDir))
        //        Directory.CreateDirectory(targetDir);
        //    grd.FindFilterText = null;
        //    grd.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml", options);


        //    foreach (BandedGridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;


        //        if (column.OptionsColumn.Printable != DefaultBoolean.Default)
        //        {
        //            RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", column.OptionsColumn.Printable, RegistryValueKind.DWord);
        //        }
        //    }
        //}


        //public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, CardView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    string targetDir = "";
        //    if (HomeFolder != string.Empty)
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //    else
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    if (IsSaveToCommon)
        //    {
        //        if (HomeFolder != string.Empty)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //        else
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    }

        //    if (!Directory.Exists(targetDir))
        //        Directory.CreateDirectory(targetDir);
        //    grd.FindFilterText = null;
        //    grd.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml", options);


        //    foreach (BandedGridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;


        //        if (column.OptionsColumn.Printable != DefaultBoolean.Default)
        //        {
        //            RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", column.OptionsColumn.Printable, RegistryValueKind.DWord);
        //        }
        //    }
        //}


        //public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, WinExplorerView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    string targetDir = "";
        //    if (HomeFolder != string.Empty)
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //    else
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    if (IsSaveToCommon)
        //    {
        //        if (HomeFolder != string.Empty)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //        else
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //    }

        //    if (!Directory.Exists(targetDir))
        //        Directory.CreateDirectory(targetDir);
        //    grd.FindFilterText = null;
        //    grd.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml", options);


        //    foreach (BandedGridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;


        //        if (column.OptionsColumn.Printable != DefaultBoolean.Default)
        //        {
        //            RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", column.OptionsColumn.Printable, RegistryValueKind.DWord);
        //        }
        //    }
        //}



        //public static void SaveAppearanceLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraGrid.Views.Grid.GridView grd)
        //   {
        //       string targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName +  "\\xml\\grid\\Appearance\\";
        //       if (!Directory.Exists(targetDir))
        //           Directory.CreateDirectory(targetDir);

        //       grd.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml");
        //   }    

        // public static void RestoreAppearanceLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraGrid.Views.Grid.GridView grd)
        // {
        //     string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\Appearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";

        //     string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName +  "\\xml\\grid\\Appearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //     if (File.Exists(filepath2))
        //         grd.RestoreLayoutFromXml(filepath2);
        //     else
        //         if (File.Exists(filepath1))
        //             grd.RestoreLayoutFromXml(filepath1);
        // }
        public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, BaseView grd, string HomeFolder = "", bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        {

            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = true;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;

            string fileName1;
            string fileName2;

            fileName1 = frm.Name.Contains(grd.Name) ? frm.Name : frm.Name + grd.Name;
            fileName2 = frm.Name.ToString() + grd.Name.ToString();

            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            if (RootFolder != string.Empty && FilePath == string.Empty)
            {
                //filepath1 = RootFolder + "\\" + "McREAD" + "\\" + (HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + this.Name.ToString() + ".xml";
                filepath2 = RootFolder + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            }

            if (RootFolder == string.Empty && FilePath != string.Empty)
            {
                //filepath1 = RootFolder + "\\" + "McREAD" + "\\" + (HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + this.Name.ToString() + ".xml";
                filepath2 = FilePath;
            }



            string newFile1 = filepath1.Replace(fileName2, fileName1);
            string newFile2 = filepath2.Replace(fileName2, fileName1);


            bool isF1 = filepath1.Contains("\\\\") ? (new FileInfo(filepath1)).Exists : File.Exists(filepath1);
            bool isF2 = filepath2.Contains("\\\\") ? (new FileInfo(filepath2)).Exists : File.Exists(filepath2);

            bool isF01 = newFile1.Contains("\\\\") ? (new FileInfo(newFile1)).Exists : File.Exists(newFile1);
            bool isF02 = newFile2.Contains("\\\\") ? (new FileInfo(newFile2)).Exists : File.Exists(newFile2);

            if ((isF2 || isF02) && !IsRestoreFromCommon)
            {
                try
                {
                    string XMLGridLayoutPath = isF02 ? newFile2 : filepath2;

                    //if (isResetDefaults)
                    //{
                    //    File.Delete(XMLGridLayoutPath);
                    //    grd.Appearance.Reset();
                    //}
                    //else
                    grd.RestoreLayoutFromXml(XMLGridLayoutPath, options);

                    if (isF2)
                    {
                        FileInfo f1 = new FileInfo(filepath2);
                        filepath2 = filepath2.Replace(fileName2, fileName1);
                        FileInfo f2 = new FileInfo(filepath2);
                        if (!f2.Exists)
                        {
                            f1.CopyTo(filepath2);
                            f1.Delete();
                        }
                    }
                }
                catch (Exception err)
                {

                }

            }
            else
            {
                if ((isF1 || isF01))
                {
                    string XMLGridLayoutPath = isF01 ? newFile1 : filepath1;

                    //if (isResetDefaults)
                    //{
                    //    File.Delete(XMLGridLayoutPath);
                    //    grd.Appearance.Reset();
                    //}
                    //else
                    grd.RestoreLayoutFromXml(XMLGridLayoutPath, options);

                    if (isF1)
                    {
                        FileInfo f1 = new FileInfo(filepath1);
                        filepath1 = filepath1.Replace(fileName2, fileName1);
                        if (!File.Exists(filepath1))
                        {
                            f1.CopyTo(filepath1);
                            f1.Delete();
                        }
                    }
                }
                //else
                //    retValue = false;
            }


            //if (File.Exists(filepath2) && !IsRestoreFromCommon)
            //    grd.RestoreLayoutFromXml(filepath2, options);
            //else
            //{
            //    if (File.Exists(filepath1))
            //        grd.RestoreLayoutFromXml(filepath1, options);
            //}
            object Printable = null;
            if (grd is GridView)
            {
                foreach (GridColumn column in ((GridView)grd).Columns)
                {
                    string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;
                    Printable = null;
                    RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
                    if (Printable != null)
                    {
                        if (!Convert.ToBoolean(Printable))
                            column.OptionsColumn.Printable = DefaultBoolean.False;
                        else
                            column.OptionsColumn.Printable = DefaultBoolean.Default;
                    }
                    else
                        column.OptionsColumn.Printable = DefaultBoolean.Default;

                    var getType = column.ColumnType;
                    if (column.DisplayFormat.FormatString == null || column.DisplayFormat.FormatString == "")
                    {
                        if (getType.ToString().Contains("Decimal"))
                        {
                            column.DisplayFormat.FormatString = "{0:n2}";
                            column.DisplayFormat.FormatType = FormatType.Custom;
                            column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                            column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

                        }
                        if (getType.ToString().Contains("Bool"))
                        {
                            column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                            column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                        }
                        if (getType.ToString().Contains("Int"))
                        {
                            column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                            column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                        }
                    }
                }
            }


        }


        public static void SetCaptionManager(this DevExpress.XtraEditors.XtraForm frm, string nameSpace, string HomeFolder = "", bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        {

            string fileName1;
            string fileName2;

            nameSpace = nameSpace.Replace(".","_");

            fileName1 = $"{frm.Name.ToString()}_{nameSpace}";
            fileName2 = $"{frm.Name.ToString()}_{nameSpace}";

            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            string commonFilePath = $"{Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)}\\McREAD\\{((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty))}\\{Application.ProductName}\\json\\{fileName1}.json";    
            string userFilePath = $"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\McREAD\\{((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty))}\\{ Application.ProductName}\\json\\{ fileName1}.json";
            
            if (RootFolder != string.Empty && FilePath == string.Empty)
            {
                //filepath1 = RootFolder + "\\" + "McREAD" + "\\" + (HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + this.Name.ToString() + ".xml";
                userFilePath = $"{RootFolder}\\McREAD\\{((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty))}\\{ Application.ProductName}\\json\\{fileName2}" ;
            }

            if (RootFolder == string.Empty && FilePath != string.Empty)
            {
                //filepath1 = RootFolder + "\\" + "McREAD" + "\\" + (HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + this.Name.ToString() + ".xml";
                userFilePath = FilePath;
            }

            ToolTip _tooltip = new ToolTip();
            CaptionManager.CommonFile = commonFilePath;
            CaptionManager.UserFile  = userFilePath;
            CaptionManager.LoadStore();
            CaptionManager.ApplyAndEnableEditing(frm, nameSpace, frm.Name, _tooltip);

        }



        //public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, AdvBandedGridView grd, string HomeFolder = "", bool IsRestoreFromCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    if (HomeFolder != string.Empty)
        //    {
        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    }
        //    if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        grd.RestoreLayoutFromXml(filepath2, options);
        //    else
        //    {
        //        if (File.Exists(filepath1))
        //            grd.RestoreLayoutFromXml(filepath1, options);
        //    }
        //    object Printable = null;

        //    foreach (GridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;
        //        Printable = null;
        //        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
        //        if (Printable != null)
        //        {
        //            if (!Convert.ToBoolean(Printable))
        //                column.OptionsColumn.Printable = DefaultBoolean.False;
        //            else
        //                column.OptionsColumn.Printable = DefaultBoolean.Default;
        //        }
        //        else
        //            column.OptionsColumn.Printable = DefaultBoolean.Default;
        //    }



        //}


        //public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, WinExplorerView grd, string HomeFolder = "", bool IsRestoreFromCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = false;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    if (HomeFolder != string.Empty)
        //    {
        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    }
        //    if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        grd.RestoreLayoutFromXml(filepath2, options);
        //    else
        //    {
        //        if (File.Exists(filepath1))
        //            grd.RestoreLayoutFromXml(filepath1, options);
        //    }
        //    object Printable = null;

        //    foreach (GridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;
        //        Printable = null;
        //        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
        //        if (Printable != null)
        //        {
        //            if (!Convert.ToBoolean(Printable))
        //                column.OptionsColumn.Printable = DefaultBoolean.False;
        //            else
        //                column.OptionsColumn.Printable = DefaultBoolean.Default;
        //        }
        //        else
        //            column.OptionsColumn.Printable = DefaultBoolean.Default;
        //    }



        //}



        //public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, BandedGridView grd, string HomeFolder = "", bool IsRestoreFromCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = false;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    if (HomeFolder != string.Empty)
        //    {
        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    }
        //    if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        grd.RestoreLayoutFromXml(filepath2, options);
        //    else
        //    {
        //        if (File.Exists(filepath1))
        //            grd.RestoreLayoutFromXml(filepath1, options);
        //    }
        //    object Printable = null;

        //    foreach (GridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;
        //        Printable = null;
        //        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
        //        if (Printable != null)
        //        {
        //            if (!Convert.ToBoolean(Printable))
        //                column.OptionsColumn.Printable = DefaultBoolean.False;
        //            else
        //                column.OptionsColumn.Printable = DefaultBoolean.Default;
        //        }
        //        else
        //            column.OptionsColumn.Printable = DefaultBoolean.Default;
        //    }



        //}

        //public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, CardView grd, string HomeFolder = "", bool IsRestoreFromCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = false;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    if (HomeFolder != string.Empty)
        //    {
        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    }
        //    if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        grd.RestoreLayoutFromXml(filepath2, options);
        //    else
        //    {
        //        if (File.Exists(filepath1))
        //            grd.RestoreLayoutFromXml(filepath1, options);
        //    }
        //    object Printable = null;

        //    foreach (GridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;
        //        Printable = null;
        //        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
        //        if (Printable != null)
        //        {
        //            if (!Convert.ToBoolean(Printable))
        //                column.OptionsColumn.Printable = DefaultBoolean.False;
        //            else
        //                column.OptionsColumn.Printable = DefaultBoolean.Default;
        //        }
        //        else
        //            column.OptionsColumn.Printable = DefaultBoolean.Default;
        //    }



        //}


        //public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, LayoutView grd, string HomeFolder = "", bool IsRestoreFromCommon = false)
        //{

        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = false;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    if (HomeFolder != string.Empty)
        //    {
        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
        //    }
        //    if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        grd.RestoreLayoutFromXml(filepath2, options);
        //    else
        //    {
        //        if (File.Exists(filepath1))
        //            grd.RestoreLayoutFromXml(filepath1, options);
        //    }
        //    object Printable = null;

        //    foreach (GridColumn column in grd.Columns)
        //    {
        //        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;
        //        Printable = null;
        //        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
        //        if (Printable != null)
        //        {
        //            if (!Convert.ToBoolean(Printable))
        //                column.OptionsColumn.Printable = DefaultBoolean.False;
        //            else
        //                column.OptionsColumn.Printable = DefaultBoolean.Default;
        //        }
        //        else
        //            column.OptionsColumn.Printable = DefaultBoolean.Default;
        //    }



        //}
        public static void DeleteLayoutFromXML(string frmName, DevExpress.XtraGrid.Views.Layout.LayoutView layoutView, string HomeFolder = "")
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frmName + layoutView.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frmName + layoutView.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frmName + layoutView.Name.ToString() + ".xml";

            if (HomeFolder != string.Empty)
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + frmName + layoutView.Name.ToString() + ".xml";

            if (File.Exists(filepath2))
                File.Delete(filepath2);

            //    grd.RestoreLayoutFromXml(filepath2);
            //else
            //    if (File.Exists(filepath1))
            //        grd.RestoreLayoutFromXml(filepath1);

        }

        //public static void SaveLayoutToXML(string name, DevExpress.XtraGrid.Views.Layout.LayoutView layoutView, string viewName = null, string HomeFolder = "", bool IsSavetoCommon = false)
        //{

        //    if (name != null)
        //    {
        //        DevExpress.Utils.OptionsLayoutGrid options = new OptionsLayoutGrid();
        //        options.StoreAppearance = true;
        //        options.StoreVisualOptions = true;
        //        options.StoreAllOptions = true;
        //        options.StoreFormatRules = true;
        //        options.Columns.StoreAllOptions = true;
        //        options.Columns.StoreAppearance = true;
        //        options.Columns.StoreLayout = true;

        //        string targetDir = "";
        //        if (HomeFolder != string.Empty)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //        else
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //        if (IsSavetoCommon)
        //        {

        //            if (HomeFolder != string.Empty)
        //                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
        //            else
        //                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

        //        }

        //        if (!Directory.Exists(targetDir))
        //            Directory.CreateDirectory(targetDir);
        //        layoutView.FindFilterText = null;
        //        if (viewName == null)
        //            layoutView.SaveLayoutToXml(targetDir + name.ToString() + layoutView.Name.ToString() + ".xml", options);
        //        else
        //            layoutView.SaveLayoutToXml(targetDir + name.ToString() + viewName.ToString() + ".xml", options);
        //    }
        //}
        /// <summary>
        /// Created : Jan 5, 2019
        /// </summary>
        /// <param name="name"></param>
        /// <param name="rpt"></param>
        public static bool RestoreReportLayout(string name, DevExpress.XtraReports.UI.XtraReport rpt, string HomeFolder = "", bool IsRestoreFromCommon = false, string NetworkFolder = "")
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            bool boolRetVal = false;

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            //string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            string filepath0 = $"{NetworkFolder}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
            string filepath00 = $"{NetworkFolder}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";

                if (NetworkFolder != string.Empty)
                {
                    //filepath1 = $"{NetworkFolder}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
                    filepath0 = $"{NetworkFolder}\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
                }
            }



           if (File.Exists(filepath2) && !IsRestoreFromCommon)
            {
                rpt.LoadLayout(filepath2);
                boolRetVal = true;
            }
            else
            {
                if (File.Exists(filepath1))
                {
                    rpt.LoadLayout(filepath1);
                    boolRetVal = true;
                }
                else
                {
                    if (File.Exists(filepath0))
                    {
                        rpt.LoadLayout(filepath0);
                        boolRetVal = true;
                    }
                    else
                    {
                        if (File.Exists(filepath00))
                        {
                            rpt.LoadLayout(filepath00);
                            boolRetVal = true;
                        }
                    }
                }
            }
            return boolRetVal;
        }
        /// <summary>
        /// Created : Jan 5, 2019
        /// </summary>
        /// <param name="name"></param>
        /// <param name="rpt"></param>

        public static bool RestoreReportLayout(Form parentForm, string name, DevExpress.XtraReports.UI.XtraReport rpt, string HomeFolder = "", bool IsRestoreFromCommon = false, string NetworkFolder = "")
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            bool boolRetVal = false;

            // Specify the common string to search for in file names
            string commonString = rpt.GetType().ToString();


            ArrayList directoryPaths = new System.Collections.ArrayList();

            if (HomeFolder != string.Empty)
            {
                directoryPaths.Add($"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\McREAD\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\report"); // + name.ToString() + rpt.GetType().ToString() + ".repx";
                directoryPaths.Add($"{Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)}\\McREAD\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\report");

                if (NetworkFolder != string.Empty)
                {
                    directoryPaths.Add($"{NetworkFolder}\\McREAD\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\report");
                }
            }
            else
            {
                directoryPaths.Add($"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\McREAD\\{Application.ProductName}\\xml\\report"); // + name.ToString() + rpt.GetType().ToString() + ".repx";
                directoryPaths.Add($"{Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)}\\McREAD\\{Application.ProductName}\\xml\\report");

                if (NetworkFolder != string.Empty)
                {
                    directoryPaths.Add($"{NetworkFolder}\\McREAD\\{Application.ProductName}\\xml\\report");
                }
            }


            foreach (string directoryPath in directoryPaths)
            {
                // Get all files in the directory
                var matchingFiles = Directory.GetFiles(directoryPath)
                     .Where(file => Path.GetFileName(file).Contains(commonString))
                     .ToArray();
                if (matchingFiles.Length > 0)
                {
                    // Call the library function to show the popup menu
                    //PopupMenuHelper.ShowPopupMenu(parentForm, matchingFiles, OnFileSelected);

                    // Call the library function to add the bar menu item
                    BarMenuHelper.AddBarMenuItem(parentForm, matchingFiles, OnFileSelected);

                    boolRetVal = true;
                    break;
                }
            }

            /*
            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            //string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            string filepath0 = $"{NetworkFolder}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
            string filepath00 = $"{NetworkFolder}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";

            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";

                if (NetworkFolder != string.Empty)
                {
                    //filepath1 = $"{NetworkFolder}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
                    filepath0 = $"{NetworkFolder}\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
                }
            }

            if (File.Exists(filepath2) && !IsRestoreFromCommon)
            {
                rpt.LoadLayout(filepath2);
                boolRetVal = true;
            }
            else
            {
                if (File.Exists(filepath1))
                {
                    rpt.LoadLayout(filepath1);
                    boolRetVal = true;
                }
                else
                {
                    if (File.Exists(filepath0))
                    {
                        rpt.LoadLayout(filepath0);
                        boolRetVal = true;
                    }
                    else
                    {
                        if (File.Exists(filepath00))
                        {
                            rpt.LoadLayout(filepath00);
                            boolRetVal = true;
                        }
                    }
                }
            }

            */
   
            return boolRetVal;
        }
        public static bool RestoreReportLayout(BarManager barManager, string name, DevExpress.XtraReports.UI.XtraReport rpt, string HomeFolder = "", bool IsRestoreFromCommon = false, string NetworkFolder = "")
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\
            //\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            bool boolRetVal = false;

            // Specify the common string to search for in file names
            string commonString = rpt.GetType().ToString();


            ArrayList directoryPaths = new System.Collections.ArrayList();

            if (HomeFolder != string.Empty)
            {
                directoryPaths.Add($"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\McREAD\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\report"); // + name.ToString() + rpt.GetType().ToString() + ".repx";
                directoryPaths.Add($"{Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)}\\McREAD\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\report");

                if (NetworkFolder != string.Empty)
                {
                    directoryPaths.Add($"{NetworkFolder}\\McREAD\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\report");
                }
            }
            else
            {
                directoryPaths.Add($"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\McREAD\\{Application.ProductName}\\xml\\report"); // + name.ToString() + rpt.GetType().ToString() + ".repx";
                directoryPaths.Add($"{Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)}\\McREAD\\{Application.ProductName}\\xml\\report");

                if (NetworkFolder != string.Empty)
                {
                    directoryPaths.Add($"{NetworkFolder}\\McREAD\\{Application.ProductName}\\xml\\report");
                }
            }


            foreach (string directoryPath in directoryPaths)
            {
                // Get all files in the directory
                var matchingFiles = Directory.GetFiles(directoryPath)
                     .Where(file => Path.GetFileName(file).Contains(commonString))
                     .ToArray();
                if (matchingFiles.Length > 0)
                {
                    // Call the library function to show the popup menu
                    //PopupMenuHelper.ShowPopupMenu(parentForm, matchingFiles, OnFileSelected);

                    // Call the library function to add the bar menu item
                    BarMenuHelper.AddBarMenuItem(barManager, matchingFiles, OnFileSelected);

                    //boolRetVal = true;
                    break;
                }
            }

            /*
            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            //string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            string filepath0 = $"{NetworkFolder}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
            string filepath00 = $"{NetworkFolder}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";

            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";

                if (NetworkFolder != string.Empty)
                {
                    //filepath1 = $"{NetworkFolder}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
                    filepath0 = $"{NetworkFolder}\\{HomeFolder.Trim()}\\{Application.ProductName}\\xml\\report\\{name.ToString()}{rpt.GetType().ToString()}.repx";
                }
            }

            if (File.Exists(filepath2) && !IsRestoreFromCommon)
            {
                rpt.LoadLayout(filepath2);
                boolRetVal = true;
            }
            else
            {
                if (File.Exists(filepath1))
                {
                    rpt.LoadLayout(filepath1);
                    boolRetVal = true;
                }
                else
                {
                    if (File.Exists(filepath0))
                    {
                        rpt.LoadLayout(filepath0);
                        boolRetVal = true;
                    }
                    else
                    {
                        if (File.Exists(filepath00))
                        {
                            rpt.LoadLayout(filepath00);
                            boolRetVal = true;
                        }
                    }
                }
            }

            */

            return boolRetVal;
        }


        private static void OnFileSelected(string filePath)
        {
            // Handle the selected file
            MessageBox.Show($"You selected: {filePath}", "File Selected");

            // Optional: Display file content if it's a .txt file
            if (Path.GetExtension(filePath).Equals(".txt", StringComparison.OrdinalIgnoreCase))
            {
                string content = File.ReadAllText(filePath);
                MessageBox.Show(content, "File Content");
            }
        }

        public static void DeleteReportLayout(string name, DevExpress.XtraReports.UI.XtraReport rpt)
        {
            string filepath1 = Environment.CurrentDirectory + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\" + name.ToString() + rpt.GetType().ToString() + ".repx";
            if (File.Exists(filepath2))
                File.Delete(filepath2);
            //  rpt.LoadLayout(filepath2);
            //else
            //    if (File.Exists(filepath1))
            //        rpt.LoadLayout(filepath1);
        }
        public static void SaveReportLayout(string name, DevExpress.XtraReports.UI.XtraReport rpt, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\report\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\report\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\report\\";

            }


            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            rpt.SaveLayout(targetDir + name.ToString() + rpt.GetType().ToString() + ".repx");
        }


        public static void AddTextWaterMark(this DevExpress.XtraReports.UI.XtraReport rpt, string text)
        {
            rpt.Watermark.Text = text;
            rpt.Watermark.Font = new Font("Arial", 40, FontStyle.Regular);
            rpt.Watermark.ForeColor = Color.Red;
            rpt.Watermark.TextTransparency = 10;
            rpt.Watermark.TextDirection = DirectionMode.ForwardDiagonal;
            

        }

        public static void SetPictureWatermark(this DevExpress.XtraReports.UI.XtraReport report, string imageName, string NetworkFolder="", bool isNew = true, string HomeFolder = "", bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        {

            try
            { 
            string targetDir2 = "";
            string targetDir1 = "";
            string targetDir0 = "";
            string targetDir00 = "";

            targetDir1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\images\\";

            targetDir2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\images\\";
            targetDir1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\images\\";
            targetDir0 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\images\\";
            if (!string.IsNullOrEmpty(NetworkFolder))
            targetDir00 = $"{NetworkFolder}\\" +((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\images\\";

            string imageSource00;
            string imageSource0; 
            string imageSource1;
            string imageSource2;
            if (imageName.Contains("."))
            {
                imageSource00 = targetDir00 + imageName;
                imageSource0 = targetDir0 + imageName;
                imageSource1 = targetDir1 + imageName;
                imageSource2 = targetDir2 + imageName;
            }
            else
            {
                imageSource00 = targetDir00 + imageName + ".jpg";
                imageSource0 = targetDir0 + imageName + ".jpg";
                imageSource1 = targetDir1 + imageName + ".jpg";
                imageSource2 = targetDir2 + imageName + ".jpg";
            }

            string imageSource = imageSource0;
      
            if (File.Exists(imageSource2))
                imageSource = imageSource2;
            else
            {
                if (File.Exists(imageSource1))
                {
                    imageSource = imageSource1;
                }
                else
                {
                    if (File.Exists(imageSource0))
                    {
                        imageSource = imageSource0;
                    }
                    else
                    {
                        if (File.Exists(imageSource00))
                        {
                            imageSource = imageSource00;
                            if (McREAD.Utilities.CFunctions.IsUserHasDirectoryAccessRights(targetDir0, System.Security.AccessControl.FileSystemRights.WriteData))
                            {
                                CopyFileFromNetwork(imageSource, targetDir0);
                                imageSource = imageSource0;
                            }
                            else
                            {
                                if (McREAD.Utilities.CFunctions.IsUserHasDirectoryAccessRights(targetDir1, System.Security.AccessControl.FileSystemRights.WriteData))
                                {
                                    CopyFileFromNetwork(imageSource, targetDir1);
                                    imageSource = imageSource1;
                                }
                            }
                        }
                    }
                    
                }
            }
            if (File.Exists(imageSource))
            {
                Watermark pictureWatermark = null;
                if (isNew)
                    pictureWatermark = new Watermark();
                else
                    pictureWatermark = report.Watermarks[0] as Watermark;


                pictureWatermark.ImageSource = ImageSource.FromFile(imageSource);
                pictureWatermark.ImageAlign = ContentAlignment.BottomCenter;
                pictureWatermark.ImageTiling = false;
                pictureWatermark.ImageViewMode = ImageViewMode.Stretch;
                pictureWatermark.ImageTransparency = 0;
                pictureWatermark.ShowBehind = true;
                pictureWatermark.ImagePosition = WatermarkPosition.Behind;

                if (isNew)
                    report.Watermarks.Add(pictureWatermark);

               
            }

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string GetPictureWatermarkPath(this DevExpress.XtraReports.UI.XtraReport report, string imageName, string NetworkFolder = "", bool isNew = true, string HomeFolder = "", bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        {

            try
            {
                string targetDir2 = "";
                string targetDir1 = "";
                string targetDir0 = "";
                string targetDir00 = "";

                targetDir1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\images\\";

                targetDir2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\images\\";
                targetDir1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\images\\";
                targetDir0 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\images\\";
                if (!string.IsNullOrEmpty(NetworkFolder))
                    targetDir00 = $"{NetworkFolder}\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\images\\";

                string imageSource00;
                string imageSource0;
                string imageSource1;
                string imageSource2;
                if (imageName.Contains("."))
                {
                    imageSource00 = targetDir00 + imageName;
                    imageSource0 = targetDir0 + imageName;
                    imageSource1 = targetDir1 + imageName;
                    imageSource2 = targetDir2 + imageName;
                }
                else
                {
                    imageSource00 = targetDir00 + imageName + ".jpg";
                    imageSource0 = targetDir0 + imageName + ".jpg";
                    imageSource1 = targetDir1 + imageName + ".jpg";
                    imageSource2 = targetDir2 + imageName + ".jpg";
                }

                string imageSource = imageSource0;

                if (File.Exists(imageSource2))
                    imageSource = imageSource2;
                else
                {
                    if (File.Exists(imageSource1))
                    {
                        imageSource = imageSource1;
                    }
                    else
                    {
                        if (File.Exists(imageSource0))
                        {
                            imageSource = imageSource0;
                        }
                        else
                        {
                            if (File.Exists(imageSource00))
                            {
                                imageSource = imageSource00;
                                if (McREAD.Utilities.CFunctions.IsUserHasDirectoryAccessRights(targetDir0, System.Security.AccessControl.FileSystemRights.WriteData))
                                {
                                    CopyFileFromNetwork(imageSource, targetDir0);
                                    imageSource = imageSource0;
                                }
                                else
                                {
                                    if (McREAD.Utilities.CFunctions.IsUserHasDirectoryAccessRights(targetDir1, System.Security.AccessControl.FileSystemRights.WriteData))
                                    {
                                        CopyFileFromNetwork(imageSource, targetDir1);
                                        imageSource = imageSource1;
                                    }
                                }
                            }
                        }

                    }
                }
                if (File.Exists(imageSource))
                {
                    //Watermark pictureWatermark = null;
                    //if (isNew)
                    //    pictureWatermark = new Watermark();
                    //else
                    //    pictureWatermark = report.Watermarks[0] as Watermark;


                    //pictureWatermark.ImageSource = ImageSource.FromFile(imageSource);
                    //pictureWatermark.ImageAlign = ContentAlignment.BottomCenter;
                    //pictureWatermark.ImageTiling = false;
                    //pictureWatermark.ImageViewMode = ImageViewMode.Stretch;
                    //pictureWatermark.ImageTransparency = 0;
                    //pictureWatermark.ShowBehind = true;
                    //pictureWatermark.ImagePosition = WatermarkPosition.Behind;

                    return imageSource;

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return null;
        }



        public static bool RestoreLayoutFromXML(string name, BaseView grd, string viewName = null, string HomeFolder = "", bool isResetDefaults = false, bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        {
            try
            {
                DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
                options.StoreAppearance = true;
                options.StoreVisualOptions = true;
                options.StoreAllOptions = true;
                options.StoreFormatRules = true;
                options.Columns.StoreAllOptions = false;
                options.Columns.StoreAppearance = true;
                options.Columns.StoreLayout = true;

                bool retValue = true;
                string filepath1 = "";
                string filepath2 = "";
                string fileName1;
                string fileName2;
                if (HomeFolder == null)
                    HomeFolder = "";
                if (viewName == null)
                {
                    // filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";
                    fileName1 = name.Contains(grd.Name) ? name : name + grd.Name;
                    fileName2 = name.ToString() + grd.Name.ToString();

                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";
                    if (RootFolder != string.Empty && FilePath == string.Empty)
                        filepath2 = RootFolder + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";
                    if (RootFolder == string.Empty && FilePath != string.Empty)
                        filepath2 = FilePath;
                }
                else
                {
                    // filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
                    fileName1 = name.Contains(viewName) ? name : name + viewName;
                    fileName2 = name.ToString() + viewName.ToString();

                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + (HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + (HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
                    if (RootFolder != string.Empty && FilePath == string.Empty)
                        filepath2 = RootFolder + "\\" + "McREAD" + "\\" + (HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
                    if (RootFolder == string.Empty && FilePath != string.Empty)
                        filepath2 = FilePath;
                }

                string newFile1 = filepath1.Replace(fileName2, fileName1);
                string newFile2 = filepath2.Replace(fileName2, fileName1);


                bool isF1 = File.Exists(filepath1);
                bool isF2 = File.Exists(filepath2);

                bool isF01 = File.Exists(newFile1);
                bool isF02 = File.Exists(newFile2);

                string XMLGridLayoutPath = "";
                if ((isF2 || isF02) && !IsRestoreFromCommon)
                {
                    try
                    {
                        XMLGridLayoutPath = isF02 ? newFile2 : filepath2;

                        if (isResetDefaults)
                        {
                            File.Delete(XMLGridLayoutPath);
                            grd.Appearance.Reset();
                        }
                        else
                            grd.RestoreLayoutFromXml(XMLGridLayoutPath, options);

                        if (isF2)
                        {
                            FileInfo f1 = new FileInfo(filepath2);
                            filepath2 = filepath2.Replace(fileName2, fileName1);
                            //FileInfo f2 = new FileInfo(filepath2);
                            if (!File.Exists(newFile2))
                            {
                                if (!File.Exists(filepath2))
                                {
                                    f1.CopyTo(filepath2);
                                    f1.Delete();
                                }
                            }
                        }
                    }
                    catch (Exception err)
                    {

                    }

                }
                else
                {
                    if ((isF1 || isF01))
                    {
                        XMLGridLayoutPath = isF01 ? newFile1 : filepath1;

                        if (isResetDefaults)
                        {
                            File.Delete(XMLGridLayoutPath);
                            grd.Appearance.Reset();
                        }
                        else
                            grd.RestoreLayoutFromXml(XMLGridLayoutPath, options);

                        if (isF1)
                        {
                            FileInfo f1 = new FileInfo(filepath1);
                            filepath1 = filepath1.Replace(fileName2, fileName1);
                            if (!File.Exists(filepath2))
                            {
                                if (!File.Exists(filepath1))
                                {
                                    f1.CopyTo(filepath1);
                                    f1.Delete();
                                }
                            }
                        }
                    }
                    else
                        retValue = false;
                }

                //if (File.Exists(filepath2) && !IsRestoreFromCommon)
                //{
                //    try
                //    {

                //        if (isResetDefaults)
                //        {
                //            File.Delete(filepath2);
                //            grd.Appearance.Reset();
                //        }
                //        else
                //            grd.RestoreLayoutFromXml(filepath2, options);
                //    }
                //    catch (Exception err)
                //    {

                //    }

                //}
                //else
                //{
                //    if (File.Exists(filepath1))
                //        if (isResetDefaults)
                //        {
                //            File.Delete(filepath1);
                //            grd.Appearance.Reset();
                //        }
                //        else
                //            grd.RestoreLayoutFromXml(filepath1, options);
                //    else
                //        retValue = false;
                //}

                object Printable = null;
                if (grd is GridView)
                {
                    foreach (GridColumn column in ((GridView)grd).Columns)
                    {

                        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + fileName1 + "\\" + column.Name;
                        Printable = null;
                        RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
                        if (Printable != null)
                        {
                            if (!Convert.ToBoolean(Printable))
                                column.OptionsColumn.Printable = DefaultBoolean.False;
                            else
                                column.OptionsColumn.Printable = DefaultBoolean.Default;
                        }
                        else
                            column.OptionsColumn.Printable = DefaultBoolean.Default;

                        var getType = column.ColumnType;
                        if (column.DisplayFormat.FormatString == null || column.DisplayFormat.FormatString == "")
                        {
                            if (getType.ToString().Contains("Decimal") || getType.ToString().Contains("Double"))
                            {
                                column.DisplayFormat.FormatString = "{0:n2}";
                                column.DisplayFormat.FormatType = FormatType.Custom;
                                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                                column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

                            }
                            if (getType.ToString().Contains("Bool"))
                            {
                                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                                column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                            }
                            if (getType.ToString().Contains("Int"))
                            {
                                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                                column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                            }
                            if (getType.ToString().Contains("Date"))
                            {
                                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                                column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                            }
                        }
             
                        

                    }

                    RestoreGridEditors(XMLGridLayoutPath, baseView:ref grd);

                }

         
                return retValue;
            }
            catch (Exception err)
            {

                //MessageBox.Show(err.Message);
                throw err;
            }
            return false;
        }
   

        //public static bool RestoreLayoutFromXML(string name, AdvBandedGridView grd, string viewName = null, string HomeFolder = "", bool isResetDefaults = false, bool IsRestoreFromCommon = false)
        //{
        //    try
        //    {
        //        DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //        options.StoreAppearance = true;
        //        options.StoreVisualOptions = true;
        //        options.StoreAllOptions = true;
        //        options.StoreFormatRules = true;
        //        options.Columns.StoreAllOptions = false;
        //        options.Columns.StoreAppearance = true;
        //        options.Columns.StoreLayout = true;

        //        bool retValue = true;
        //        string filepath1 = "";
        //        string filepath2 = "";
        //        if (viewName == null)
        //        {
        //            // filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";

        //            filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";
        //            filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";
        //            if (HomeFolder != string.Empty)
        //            {
        //                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";
        //                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";
        //            }
        //        }
        //        else
        //        {
        //            // filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";

        //            filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
        //            filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
        //            if (HomeFolder != string.Empty)
        //            {
        //                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
        //                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
        //            }
        //        }

        //        if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        {
        //            try
        //            {

        //                if (isResetDefaults)
        //                {
        //                    File.Delete(filepath2);
        //                    grd.Appearance.Reset();
        //                }
        //                else
        //                    grd.RestoreLayoutFromXml(filepath2, options);
        //            }
        //            catch (Exception err)
        //            {

        //            }

        //        }
        //        else
        //        {
        //            if (File.Exists(filepath1))
        //                if (isResetDefaults)
        //                {
        //                    File.Delete(filepath1);
        //                    grd.Appearance.Reset();
        //                }
        //                else
        //                    grd.RestoreLayoutFromXml(filepath1, options);
        //            else
        //                retValue = false;
        //        }

        //        object Printable = null;

        //        foreach (GridColumn column in grd.Columns)
        //        {
        //            string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + name + "\\" + grd.Name + "\\" + column.Name;
        //            Printable = null;
        //            RegistryTools.ReadRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", ref Printable);
        //            if (Printable != null)
        //            {
        //                if (!Convert.ToBoolean(Printable))
        //                    column.OptionsColumn.Printable = DefaultBoolean.False;
        //                else
        //                    column.OptionsColumn.Printable = DefaultBoolean.Default;
        //            }
        //            else
        //                column.OptionsColumn.Printable = DefaultBoolean.Default;
        //        }
        //        return retValue;
        //    }
        //    catch (Exception err)
        //    {

        //        MessageBox.Show(err.Message);
        //    }
        //    return false;
        //}



        //public static bool RestoreLayoutFromXML(string name, ref DevExpress.XtraGrid.Views.Layout.LayoutView layoutView, string viewName = null, string HomeFolder = "", bool IsRestoreFromCommon = false)
        //{
        //    bool retValue = true;
        //    string filepath1;
        //    string filepath2;
        //    if (viewName == null)
        //    {

        //        // filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + name.ToString() + layoutView.Name.ToString() + ".xml";

        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + layoutView.Name.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + layoutView.Name.ToString() + ".xml";
        //        if (HomeFolder != string.Empty)
        //        {
        //            filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + layoutView.Name.ToString() + ".xml";
        //            filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + layoutView.Name.ToString() + ".xml";

        //        }
        //    }
        //    else
        //    {
        //        //filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";

        //        filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";
        //        if (HomeFolder != string.Empty)
        //            filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + viewName.ToString() + ".xml";

        //    }
        //    if (File.Exists(filepath2) && !IsRestoreFromCommon)
        //        layoutView.RestoreLayoutFromXml(filepath2);
        //    else
        //    {
        //        if (File.Exists(filepath1))

        //            layoutView.RestoreLayoutFromXml(filepath1);
        //        else
        //            retValue = false;
        //    }
        //    return retValue;
        //}

        public static void SaveLayoutToXML(string name, DevExpress.XtraEditors.SplitContainerControl spltCtrl, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";

            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\";
            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            spltCtrl.SaveLayoutToXml(targetDir + name.ToString() + spltCtrl.Name.ToString() + ".xml");
        }

        public static void RestoreLayoutFromXML(string name, DevExpress.XtraEditors.SplitContainerControl spltCtrl, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            // string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + name.ToString() + spltCtrl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + spltCtrl.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + spltCtrl.Name.ToString() + ".xml";


            if (HomeFolder != null)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + spltCtrl.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + spltCtrl.Name.ToString() + ".xml";

            }
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                spltCtrl.RestoreLayoutFromXml(filepath2);
            else
            {
                if (File.Exists(filepath1))
                    spltCtrl.RestoreLayoutFromXml(filepath1);
            }
        }

        public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";
            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            if (dataLayoutControl.IsModified)
                dataLayoutControl.SaveLayoutToXml(targetDir + frm.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml");
        }

        public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, ref DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            // string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml";
            }
            dataLayoutControl.SetDefaultLayout();

            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                dataLayoutControl.RestoreLayoutFromXml(filepath2);
            else
            {
                if (File.Exists(filepath1))
                    dataLayoutControl.RestoreLayoutFromXml(filepath1);
            }
        }

        public static void RestoreLayoutFromXML(string frmName, ref DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frmName.ToString() + dataLayoutControl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frmName.ToString() + dataLayoutControl.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frmName.ToString() + dataLayoutControl.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frmName.ToString() + dataLayoutControl.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frmName.ToString() + dataLayoutControl.Name.ToString() + ".xml";
            }
            dataLayoutControl.SetDefaultLayout();
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                dataLayoutControl.RestoreLayoutFromXml(filepath2);
            else
                if (File.Exists(filepath1))
                dataLayoutControl.RestoreLayoutFromXml(filepath1);

        }
        public static void DeleteLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, ref DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl)
        {
            string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml";
            dataLayoutControl.SetDefaultLayout();
            if (File.Exists(filepath2))
                File.Delete(filepath2);
            //    dataLayoutControl.RestoreLayoutFromXml(filepath2);
            //else
            //    if (File.Exists(filepath1))
            //    dataLayoutControl.RestoreLayoutFromXml(filepath1);


        }

        public static void RestoreDefaultLayout(DevExpress.XtraEditors.XtraForm frm, ref DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl)
        {

            dataLayoutControl.RestoreDefaultLayout();
        }

        //public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "")
        //    {
        //        string targetDir = "";
        //        if (HomeFolder != string.Empty)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
        //        else
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\"; // + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
        //        //layoutControl.SetDefaultLayout();
        //        if (!Directory.Exists(targetDir))
        //            Directory.CreateDirectory(targetDir);
        //        if (layoutControl.IsModified)
        //            layoutControl.SaveLayoutToXml(targetDir + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml");
        //    }
        public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraEditors.SplitContainerControl splitContainerControl, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\"; // + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\"; // + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";

            }

            //layoutControl.SetDefaultLayout();
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            //  if (layoutControl.IsModified)
            splitContainerControl.SaveLayoutToXml(targetDir + frm.Name.ToString() + splitContainerControl.Name.ToString() + ".xml");
        }

        public static void RestoreLayoutFromXML(this DevExpress.XtraCharts.ChartControl chartControl, string frm, bool IsRestoreDefault = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath0=Environment.SpecialFolder.MyDocuments;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";

            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";
            }
            try
            {
                if (File.Exists(filepath2) && !IsRestoreDefault && !IsRestoreFromCommon)
                    chartControl.LoadFromFile(filepath2);
                else
                {
                    if (File.Exists(filepath1))
                        chartControl.LoadFromFile(filepath1);
                }
            }
            catch (Exception err)
            {
                throw err;
            }
        }

        public static void SaveLayoutToXML(this DevExpress.XtraCharts.ChartControl chartControl, string frm, bool IsRestoreDefault = false, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            //string filepath0=Environment.SpecialFolder.MyDocuments;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";


                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";
                if (HomeFolder != string.Empty)
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";

            }
            else
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";


                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";
                if (HomeFolder != string.Empty)
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + chartControl.Name.ToString() + ".xml";


            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);


            //  if (File.Exists(filepath2) && !IsRestoreDefault)
            chartControl.SaveToFile(filepath2);
            // layoutControl.SaveLayoutToXml(filepath2);
            //   else
            //     if (File.Exists(filepath1))
            //     layoutControl.SaveLayoutToXml(filepath1);
        }

        public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraPivotGrid.PivotGridControl pivotGridControl, string HomeFolder = "", bool IsSaveToCommon = false)
        {

            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = true;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;

            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";
            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);


            pivotGridControl.SaveLayoutToXml(targetDir + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml", options);
        }

        public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, ref DevExpress.XtraPivotGrid.PivotGridControl pivotGridControl, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = true;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;


            //string filepath1 = Environment.CurrentDirectory + "\\xml\\pivotgrid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";
            if (HomeFolder != String.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";
            }
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                pivotGridControl.RestoreLayoutFromXml(filepath2, options);
            else
            {
                if (File.Exists(filepath1))
                    pivotGridControl.RestoreLayoutFromXml(filepath1, options);
            }
        }


        public static void SaveLayoutToXML(string frmName, DevExpress.XtraPivotGrid.PivotGridControl pivotGridControl, string HomeFolder = "", bool IsSaveToCommon = false)
        {

            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = true;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;

            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\";
            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            pivotGridControl.SaveLayoutToXml(targetDir + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml", options);
        }

        public static void RestoreLayoutFromXML(string frmName, ref DevExpress.XtraPivotGrid.PivotGridControl pivotGridControl, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = true;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;


            //string filepath1 = Environment.CurrentDirectory + "\\xml\\pivotgrid\\" + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml";
            if (HomeFolder != String.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\pivotgrid\\" + frmName.ToString() + pivotGridControl.Name.ToString() + ".xml";
            }
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                pivotGridControl.RestoreLayoutFromXml(filepath2, options);
            else
            {
                if (File.Exists(filepath1))
                    pivotGridControl.RestoreLayoutFromXml(filepath1, options);
            }
        }


        public static void DeleteLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, ref DevExpress.XtraPivotGrid.PivotGridControl pivotGridControl)
        {
            string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + pivotGridControl.Name.ToString() + ".xml";
            if (File.Exists(filepath2))
                File.Delete(filepath2);
            //    pivotGridControl.RestoreLayoutFromXml(filepath2);
            //else
            //    if (File.Exists(filepath1))
            //        pivotGridControl.RestoreLayoutFromXml(filepath1);
        }

        public static void SaveXML(System.Xml.XmlDocument xDoc, string fileName, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\Settings\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\Settings\\";


            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\Settings\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\Settings\\";

            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            //  if (layoutControl.IsModified)
            xDoc.Save(targetDir + fileName + ".xml");

        }

        public static System.Xml.XmlDocument LoadXML(string fileName, string HomeFolder = "")
        {
            if (HomeFolder == null)
                HomeFolder = "root";
            System.Xml.XmlDocument xDoc = new System.Xml.XmlDocument();
            string filepath1 = Environment.CurrentDirectory + "\\" + fileName + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\Settings\\" + fileName + ".xml";
            if (HomeFolder != string.Empty)
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\Settings\\" + fileName + ".xml";

            if (File.Exists(filepath2))
                xDoc.Load(filepath2);
            else
                if (File.Exists(filepath1))
                xDoc.Load(filepath1);
            return xDoc;
        }


        public static System.Xml.XmlDocument LoadXML(string filePath)
        {

            System.Xml.XmlDocument xDoc = new System.Xml.XmlDocument();
            if (File.Exists(filePath))
            {
                xDoc.Load(filePath);
                return xDoc;
            }
            else
                return null;
        }

        //public static void RestoreLayoutFromXML(this DevExpress.XtraLayout.LayoutControl layoutControl, string name, string HomeFolder = "")
        //{
        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";

        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";
        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";
        //    if (HomeFolder != string.Empty)
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";
        //    layoutControl.SetDefaultLayout();
        //    if (File.Exists(filepath2))
        //        if (!layoutControl.RestoreLayoutExFromXml(filepath2))
        //            layoutControl.RestoreLayoutFromXml(filepath2);
        //        else
        //         if (File.Exists(filepath1))
        //            if (!layoutControl.RestoreLayoutExFromXml(filepath1))
        //                layoutControl.RestoreLayoutFromXml(filepath1);
        //}


        public static void RestoreLayoutFromXML(string name, ref DevExpress.XtraEditors.SplitContainerControl splitContainerControl, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + splitContainerControl.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + splitContainerControl.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + splitContainerControl.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + splitContainerControl.Name.ToString() + ".xml";
            }
            // splitContainerControl.SetDefaultLayout();
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                splitContainerControl.RestoreLayoutFromXml(filepath2);
            else
                if (File.Exists(filepath1))
                splitContainerControl.RestoreLayoutFromXml(filepath1);
        }

        //public void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl)
        //{
        //    string targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName +  "\\xml\\layout\\";
        //    if (!Directory.Exists(targetDir))
        //        Directory.CreateDirectory(targetDir);

        //    dataLayoutControl.SaveLayoutToXml(targetDir + frm.Name.ToString() + dataLayoutControl.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml");
        //}

        //public void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, ref DevExpress.XtraDataLayout.DataLayoutControl dataLayoutControl)
        //{
        //    string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml";

        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName +  "\\xml\\layout\\" + frm.Name.ToString() + dataLayoutControl.Name.ToString() + dataLayoutControl.Name.ToString() + ".xml";
        //    if (File.Exists(filepath2))
        //        dataLayoutControl.RestoreLayoutFromXml(filepath2);
        //    else
        //        if (File.Exists(filepath1))
        //            dataLayoutControl.RestoreLayoutFromXml(filepath1);
        //}
        public static System.Drawing.Image ConvertToImage(Byte[] imageObject)
        {
            if (imageObject != null)
            {
                MemoryStream ms = new MemoryStream();
                long upperBound = imageObject.LongLength;
                ms.Write(imageObject, 0, imageObject.Length);
                return System.Drawing.Image.FromStream(ms);
            }
            else
                return null;
        }

        public static Byte[] ConvertImageToByte(Image img)
        {
            byte[] buffer;
            MemoryStream ms = new MemoryStream();

            return null;
        }

        private static Random _colorRandom = new Random();
        private static List<Color> _usedColors = new List<Color>();

        public static Color GetRandomColor()
        {
            Color color;
            do
            {
                color = Color.FromArgb(_colorRandom.Next(50, 200),
                                      _colorRandom.Next(50, 200),
                                      _colorRandom.Next(50, 200));
            }
            while (_usedColors.Contains(color) && _usedColors.Count < 50); // Prevent duplicates

            _usedColors.Add(color);
            return color;
        }

        public static Bitmap CreateThumbnail(Bitmap original, int width, int height)
        {
            // Create a thumbnail with the specified size
            Bitmap thumbnail = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(thumbnail))
            {
                g.DrawImage(original, 0, 0, width, height);
            }
            return thumbnail;
        }


        public static byte[] ImageToByteArray(Image image)
        {
            // Convert image to byte array
            using (MemoryStream ms = new MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png); // You can choose a different image format if needed
                return ms.ToArray();
            }
        }



        public static Image ConvertIconToThumbnail(Icon icon, int thumbnailWidth, int thumbnailHeight)
        {
            // Convert the Icon to a Bitmap
            Bitmap iconBitmap = icon.ToBitmap();

            // Resize the Bitmap to create a thumbnail
            Image thumbnail = ResizeImage(iconBitmap, thumbnailWidth, thumbnailHeight);

            return thumbnail;
        }

        public static Image ResizeImage(Image image, int width, int height)
        {
            // Create a new Bitmap with the specified width and height
            Bitmap resizedImage = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(resizedImage))
            {
                // Set the interpolation mode for better quality
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

                // Draw the original image onto the new Bitmap with the specified size
                g.DrawImage(image, 0, 0, width, height);
            }

            return resizedImage;
        }




        public static Icon GetIconForContentType(string contentType, string fileExtension)
        {
            // Get a temporary file with the specified extension
            // string extension = GetFileExtensionForContentType(contentType);
            string tempFilePath = Path.Combine(Path.GetTempPath(), $"temp{Guid.NewGuid()}{fileExtension}");

            try
            {
                // Create a temporary file with the specified extension
                File.WriteAllText(tempFilePath, "");

                // Extract the associated icon for the temporary file
                Icon icon = Icon.ExtractAssociatedIcon(tempFilePath);

                return icon;
            }
            finally
            {
                // Delete the temporary file
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
        }


    
        public static string changeToWords(string numb, string pointString = "point ", string endStr = "")
        {
            var val = string.Empty;
            var wholeNo = numb;
            var points = string.Empty;
            var andStr = string.Empty;
            var pointStr = string.Empty;
            // var endStr = (string.Empty);
            try
            {
                var decimalPlace = numb.IndexOf(".");
                if (decimalPlace > 0)
                {
                    wholeNo = numb.Substring(0, decimalPlace);
                    points = numb.Substring(decimalPlace + 1);
                    if (Convert.ToInt32(points) > 0)
                    {
                        andStr = (pointString) + translateWholeNumber(points).Trim();
                    }
                }
                val = string.Format("{0} Pesos {1}{2}{3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, points == "00" ? string.Empty : endStr);
            }
            catch
            {
                ;
            }
            return val;
        }
        private static string translateWholeNumber(string number)
        {
            var word = string.Empty;
            try
            {
                var beginsZero = false;
                var isDone = false;
                var dblAmt = (Convert.ToDouble(number));

                if (dblAmt > 0)
                {
                    beginsZero = number.StartsWith("0");
                    int numDigits = 0;
                    if (!beginsZero)
                        numDigits = number.Length;
                    else
                    {
                        numDigits = number.Substring(1).Length;
                        number = number.Substring(1);
                    }
                    var pos = 0;
                    var place = string.Empty;
                    switch (numDigits)
                    {
                        case 1:
                            word = ones(number);
                            isDone = true;
                            break;
                        case 2:
                            word = tens(number);
                            isDone = true;
                            break;
                        case 3:
                            pos = (numDigits % 3) + 1;
                            place = " Hundred ";
                            break;
                        case 4:
                        case 5:
                        case 6:
                            pos = (numDigits % 4) + 1;
                            place = " Thousand ";
                            break;
                        case 7:
                        case 8:
                        case 9:
                            pos = (numDigits % 7) + 1;
                            place = " Million ";
                            break;
                        case 10:
                            pos = (numDigits % 10) + 1;
                            place = " Billion ";
                            break;
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {
                        word = translateWholeNumber(number.Substring(0, pos)) + place + translateWholeNumber(number.Substring(pos));
                        if (beginsZero)
                        {
                            word = " and " + word.Trim();
                        }
                    }
                    if (word.Trim().Equals(place.Trim()))
                    {
                        word = string.Empty;
                    }
                }
            }
            catch
            {
                ;
            }
            return word.Trim();
        }

        private static string tens(string digit)
        {
            var digt = Convert.ToInt32(digit);
            string name = null;
            switch (digt)
            {
                case 10:
                    name = "Ten";
                    break;
                case 11:
                    name = "Eleven";
                    break;
                case 12:
                    name = "Twelve";
                    break;
                case 13:
                    name = "Thirteen";
                    break;
                case 14:
                    name = "Fourteen";
                    break;
                case 15:
                    name = "Fifteen";
                    break;
                case 16:
                    name = "Sixteen";
                    break;
                case 17:
                    name = "Seventeen";
                    break;
                case 18:
                    name = "Eighteen";
                    break;
                case 19:
                    name = "Nineteen";
                    break;
                case 20:
                    name = "Twenty";
                    break;
                case 30:
                    name = "Thirty";
                    break;
                case 40:
                    name = "Forty";
                    break;
                case 50:
                    name = "Fifty";
                    break;
                case 60:
                    name = "Sixty";
                    break;
                case 70:
                    name = "Seventy";
                    break;
                case 80:
                    name = "Eighty";
                    break;
                case 90:
                    name = "Ninety";
                    break;
                default:
                    if (digt > 0)
                    {
                        name = tens(digit.Substring(0, 1) + "0") + " " + ones(digit.Substring(1));
                    }
                    break;
            }
            return name;
        }

        private static string ones(string digit)
        {
            var digt = Convert.ToInt32(digit);
            var name = string.Empty;
            switch (digt)
            {
                case 1:
                    name = "One";
                    break;
                case 2:
                    name = "Two";
                    break;
                case 3:
                    name = "Three";
                    break;
                case 4:
                    name = "Four";
                    break;
                case 5:
                    name = "Five";
                    break;
                case 6:
                    name = "Six";
                    break;
                case 7:
                    name = "Seven";
                    break;
                case 8:
                    name = "Eight";
                    break;
                case 9:
                    name = "Nine";
                    break;
            }
            return name;
        }

        public static void SaveValueToRegistry(string nameSpace, string propertyName, Object value, RegistryValueKind valueKind)
        {
            string strKey = "Software\\" + "McREAD" + "\\" + Application.ProductName + "\\" + nameSpace;
            Registry.SetValue(strKey, propertyName, value, valueKind);

        }
        public static Object ReadValueFromRegistry(string nameSpace, string propertyName, Object defaultValue)
        {
            string strKey = "Software\\" + "McREAD" + "\\" + Application.ProductName + "\\" + nameSpace;
            var value = Registry.GetValue(strKey, propertyName, defaultValue);
            return value;

        }

        #region "GridView"
      
        #region "Save"
        public static string SaveLayoutToXML(string name, BaseView grd, string viewName = null, string HomeFolder = "", bool IsSaveToCommon = false, string FolderPath = "")
        {
            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = true;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;
            options.Columns.RemoveOldColumns = true;

            string savePath = "";

            if (name != null)
            {
                string targetDir = "";

                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
                if (IsSaveToCommon)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
                if (!string.IsNullOrEmpty(FolderPath))
                    targetDir = FolderPath + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";

                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);
                if (grd is GridView)
                    ((GridView)grd).FindFilterText = null;

                string fileName;
                if (viewName == null)
                {
                    fileName = name.Contains(grd.Name) ? name : name + grd.Name;
                    string strPath = targetDir + fileName + ".xml";
                    grd.SaveLayoutToXml(strPath, options);
                    savePath = strPath;
                }
                else
                {
                    options.LayoutVersion = viewName;
                    fileName = name.Contains(viewName) ? name : name + viewName;
                    string strPath = targetDir + fileName + ".xml";
                    grd.SaveLayoutToXml(targetDir + fileName + ".xml", options);
                    savePath = strPath;
                }

                if (grd is GridView)
                    foreach (GridColumn column in ((GridView)grd).Columns)
                    {
                        string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + fileName + "\\" + column.Name;

                        if (column.OptionsColumn.Printable != DefaultBoolean.Default)
                        {
                            RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", column.OptionsColumn.Printable, RegistryValueKind.DWord);
                        }
                    }



            }

            return savePath;

        }

        public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraUserControl frm, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "", bool IsSaveToCommon = false, string RootFolder = "", string FilePath = "")
        {
            string targetDir = "";

            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
            if (IsSaveToCommon)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
            if (!string.IsNullOrEmpty(RootFolder) && string.IsNullOrEmpty(FilePath))
                targetDir = RootFolder + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";


            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            grd.FindFilterText = null;

            if (FilePath != string.Empty)
                grd.SaveLayoutToXml(FilePath);
            else
            {
                FilePath = targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml";
                grd.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml");
            }

            SaveGridEditors(FilePath, gridView: grd);

        }


        //public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraGrid.Views.Grid.GridView grd)
        //    {
        //        string targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName +  "\\xml\\grid\\";
        //        if (!Directory.Exists(targetDir))
        //            Directory.CreateDirectory(targetDir);
        //        grd.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml");
        //    }

        public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "", bool IsSaveToCommon = false, string RootFolder = "")
        {
            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = true;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;

            grd.OptionsLayout.Columns.StoreAllOptions = false;
            //grd.OptionsLayout.Columns.StoreFormat = true;      // Display formats
            grd.OptionsLayout.Columns.StoreAppearance = true;  // Appearance settings
            grd.OptionsLayout.Columns.StoreLayout = true;      // Width, visible state

            string targetDir = "";
            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
            if (IsSaveToCommon)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
            if (!string.IsNullOrEmpty(RootFolder))
                targetDir = RootFolder + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            grd.FindFilterText = null;

            string fileName = frm.Name.Contains(grd.Name) ? frm.Name : frm.Name + grd.Name;
            string strPath = targetDir + fileName + ".xml";
            grd.SaveLayoutToXml(strPath, options);

            foreach (GridColumn column in grd.Columns)
            {
                string strKey = "Software\\McREAD\\" + Application.ProductName + "\\" + frm.Name + "\\" + grd.Name + "\\" + column.Name;

                //string strKey = $"Software\\McREAD\\{Application.ProductName}\\{fileName}\\{column.Name}";


                if (column.OptionsColumn.Printable != DefaultBoolean.Default)
                {
                    RegistryTools.WriteRegistry(Microsoft.Win32.Registry.CurrentUser, strKey, "Printable", column.OptionsColumn.Printable, RegistryValueKind.DWord);
                }
            }

            SaveGridEditors(strPath, gridView: grd);

        }

        public static void SaveAppearanceLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";
            }


            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            grd.Appearance.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml");

            SaveGridEditors(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml", gridView: grd);

        }


        public static void SaveAppearanceLayoutToXML(DevExpress.XtraEditors.XtraUserControl frm, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";

            if (IsSaveToCommon)
            {

                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";

            }


            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            grd.Appearance.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml");
        }
  
        public static void SaveAppearanceLayoutToXML(string name, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";
            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\";
            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
       
            grd.Appearance.SaveLayoutToXml(targetDir + name.ToString() + grd.Name.ToString() + ".xml");

        }
        public static void SavePrintAppearanceLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\";

            }


            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            grd.AppearancePrint.SaveLayoutToXml(targetDir + frm.Name.ToString() + grd.Name.ToString() + ".xml");
        }
        public static void SavePrintAppearanceLayoutToXML(string name, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\";
            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            grd.AppearancePrint.SaveLayoutToXml(targetDir + name.ToString() + grd.Name.ToString() + ".xml");
        }

        public static void SaveGridEditors(string savePath, BaseView baseView)
        {

            // Create a custom XML to store editor info
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(savePath);

            foreach (GridColumn column in ((GridView)baseView).Columns)
            {
                if (column.ColumnEdit != null)
                {
                    XmlElement editorElement = xmlDoc.CreateElement("ColumnEditor");
                    editorElement.SetAttribute("FieldName", column.FieldName);
                    editorElement.SetAttribute("EditorType", column.ColumnEdit.GetType().FullName);
                    xmlDoc.DocumentElement.AppendChild(editorElement);
                }
            }

            xmlDoc.Save(savePath);

        }

        public static void SaveGridEditors(string savePath, GridView gridView)
        {

            // Create a custom XML to store editor info
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(savePath);

            foreach (GridColumn column in ((GridView)gridView).Columns)
            {
                if (column.ColumnEdit != null)
                {
                    XmlElement editorElement = xmlDoc.CreateElement("ColumnEditor");
                    editorElement.SetAttribute("FieldName", column.FieldName);
                    editorElement.SetAttribute("EditorType", column.ColumnEdit.GetType().FullName);
                    xmlDoc.DocumentElement.AppendChild(editorElement);
                }

                if (!string.IsNullOrEmpty(column.DisplayFormat?.FormatString))
                {
                    XmlElement formatElement = xmlDoc.CreateElement("Format");
                    formatElement.SetAttribute("Column", column.FieldName);
                    formatElement.SetAttribute("Value", column.DisplayFormat.FormatString);
                    formatElement.SetAttribute("Type", column.DisplayFormat.FormatType.ToString());
                    xmlDoc.DocumentElement.AppendChild(formatElement);
                }                
            }

            xmlDoc.Save(savePath);

        }

        #endregion "Save"

        #region "Restore"
        public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraUserControl frm, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "", bool IsRestoreFromCommon = false, string RootFolder = "", string FilePath = "")
        {
            DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
            options.StoreAppearance = true;
            options.StoreVisualOptions = true;
            options.StoreAllOptions = true;
            options.StoreFormatRules = true;
            options.Columns.StoreAllOptions = false;
            options.Columns.StoreAppearance = true;
            options.Columns.StoreLayout = true;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            string fileName1;
            string fileName2;

            fileName1 = frm.Name.Contains(grd.Name) ? frm.Name : frm.Name + grd.Name;
            fileName2 = frm.Name.ToString() + grd.Name.ToString();
            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";

            if (!string.IsNullOrEmpty(RootFolder) && string.IsNullOrEmpty(FilePath))
                filepath2 = RootFolder + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            //if (RootFolder == string.Empty && FilePath != string.Empty)
            if (string.IsNullOrEmpty(RootFolder) && !string.IsNullOrEmpty(FilePath))
                filepath2 = FilePath;


            string newFile1 = filepath1.Replace(fileName2, fileName1);
            string newFile2 = filepath2.Replace(fileName2, fileName1);


            bool isF1 = File.Exists(filepath1);
            bool isF2 = File.Exists(filepath2);

            bool isF01 = File.Exists(newFile1);
            bool isF02 = File.Exists(newFile2);

            string XMLGridLayoutPath = "";

            if ((isF2 || isF02) && !IsRestoreFromCommon)
            {
                try
                {
                    XMLGridLayoutPath = isF02 ? newFile2 : filepath2;

                    //if (isResetDefaults)
                    //{
                    //    File.Delete(XMLGridLayoutPath);
                    //    grd.Appearance.Reset();
                    //}
                    //else
                    grd.RestoreLayoutFromXml(XMLGridLayoutPath, options);

                    if (isF2)
                    {
                        FileInfo f1 = new FileInfo(filepath2);
                        filepath2 = filepath2.Replace(fileName2, fileName1);
                        //FileInfo f2 = new FileInfo(filepath2);
                        f1.CopyTo(filepath2);
                        f1.Delete();
                    }
                }
                catch (Exception err)
                {

                }

            }
            else
            {
                if ((isF1 || isF01))
                {
                    XMLGridLayoutPath = isF01 ? newFile1 : filepath1;

                    //if (isResetDefaults)
                    //{
                    //    File.Delete(XMLGridLayoutPath);
                    //    grd.Appearance.Reset();
                    //}
                    //else
                    grd.RestoreLayoutFromXml(XMLGridLayoutPath, options);

                    if (isF1)
                    {
                        FileInfo f1 = new FileInfo(filepath1);
                        filepath1 = filepath1.Replace(fileName2, fileName1);

                        f1.CopyTo(filepath1);
                        f1.Delete();

                    }

                }
                //else
                //    retValue = false;
            }

            RestoreGridEditors(XMLGridLayoutPath, gridView:ref grd);

            //if (File.Exists(filepath2))
            //    grd.RestoreLayoutFromXml(filepath2);
            //else
            //    if (File.Exists(filepath1))
            //    grd.RestoreLayoutFromXml(filepath1);


        }

        public static void RestorePrintAppearanceLayoutFromXML(string name, DevExpress.XtraGrid.Views.Grid.GridView grd, bool IsResetDefaults = false, string HomeFolder = null, bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
            if (HomeFolder != null)
            {
                if (HomeFolder != string.Empty)
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\printappearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
                }
            }
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                if (IsResetDefaults)
                {
                    File.Delete(filepath2);
                    grd.Appearance.Reset();
                }
                else
                    grd.Appearance.RestoreLayoutFromXml(filepath2);
            else
            {
                if (File.Exists(filepath1))
                {
                    if (IsResetDefaults)
                    {
                        File.Delete(filepath1);
                        grd.Appearance.Reset();
                    }
                    else
                        grd.Appearance.RestoreLayoutFromXml(filepath1);
                }
                else
                    if (IsResetDefaults)
                    grd.Appearance.Reset();
            }
        }


        public static void RestoreAppearanceLayoutFromXML(string name, DevExpress.XtraGrid.Views.Grid.GridView grd, bool IsResetDefaults = false, string HomeFolder = null, bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\appearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
            //if (HomeFolder != string.Empty)
            //    filepath1 = Environment.CurrentDirectory + "\\" + HomeFolder.Trim() + "\\xml\\grid\\appearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
            string filepath1 = "";
            string filepath2 = "";
            if (HomeFolder == null)
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
            else
            {
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + name.ToString() + grd.Name.ToString() + ".xml";

                if (HomeFolder != string.Empty)
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + name.ToString() + grd.Name.ToString() + ".xml";
                }
            }
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                if (IsResetDefaults)
                {
                    File.Delete(filepath2);
                    grd.Appearance.Reset();
                    grd.Columns.View.OptionsLayout.Reset();
                }
                else
                    grd.Appearance.RestoreLayoutFromXml(filepath2);
            else
            {
                if (File.Exists(filepath1))
                    if (IsResetDefaults)
                    {
                        File.Delete(filepath1);
                        grd.Appearance.Reset();
                    }
                    else
                        grd.Appearance.RestoreLayoutFromXml(filepath1);
                else
                {
                    if (IsResetDefaults)
                        grd.Appearance.Reset();
                }
            }

        }

        public static void RestoreAppearanceLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraGrid.Views.Grid.GridView grd, bool IsResetDefaults = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {

            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\appearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";
            }
            if (File.Exists(filepath2) && !IsRestoreFromCommon)
                if (IsResetDefaults)
                {
                    File.Delete(filepath2);
                    grd.Appearance.Reset();
                }
                else
                    grd.Appearance.RestoreLayoutFromXml(filepath2);
            else
                if (File.Exists(filepath1))
            {
                if (IsResetDefaults)
                {
                    File.Delete(filepath1);
                    grd.Appearance.Reset();
                }
                else
                    grd.Appearance.RestoreLayoutFromXml(filepath1);
            }
            else
                    if (IsResetDefaults)
                grd.Appearance.Reset();

        }


        //public static void RestoreAppearanceLayoutFromXML(string name, DevExpress.XtraGrid.Views.Grid.GridView grd, string viewName = null, bool IsResetDefaults = false, string HomeFolder = "")
        //       {

        //           //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\appearance\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";

        //           string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + name.ToString() + grd.Name.ToString() + ".xml";

        //           string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + name.ToString() + grd.Name.ToString() + ".xml";

        //           if (HomeFolder != string.Empty)
        //               filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\appearance\\" + name.ToString() + grd.Name.ToString() + ".xml";

        //           if (File.Exists(filepath2))
        //               if (IsResetDefaults)
        //               {
        //                   File.Delete(filepath2);
        //                   grd.Appearance.Reset();
        //               }
        //               else
        //                   grd.Appearance.RestoreLayoutFromXml(filepath2);
        //           else
        //               if (File.Exists(filepath1))
        //           {
        //               if (IsResetDefaults)
        //               {
        //                   File.Delete(filepath1);
        //                   grd.Appearance.Reset();
        //               }
        //               else
        //                   grd.Appearance.RestoreLayoutFromXml(filepath1);
        //           }
        //           else
        //                   if (IsResetDefaults)
        //               grd.Appearance.Reset();

        //       }      



        public static void RestoreGridEditors(string XMLGridLayoutPath, ref GridView gridView)
        {
            if (File.Exists(XMLGridLayoutPath))
            {
                // Load the custom XML for editor info
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(XMLGridLayoutPath);

                foreach (XmlElement editorElement in xmlDoc.GetElementsByTagName("ColumnEditor"))
                {
                    string fieldName = editorElement.GetAttribute("FieldName");
                    string editorTypeName = editorElement.GetAttribute("EditorType");

                    GridColumn column = ((GridView)gridView).Columns.ColumnByFieldName(fieldName);
                    if (column != null)
                    {
                        // Create an instance of the editor and assign it to the column
                        Type editorType = Type.GetType(editorTypeName);
                        if (editorType != null)
                        {
                            column.ColumnEdit = (RepositoryItem)Activator.CreateInstance(editorType);
                        }

                        var getType = column.ColumnType;
                        if (!string.IsNullOrEmpty(column.DisplayFormat.FormatString))
                        {
                            if (getType.ToString().Contains("Decimal"))
                            {
                                column.DisplayFormat.FormatString = "{0:n2}";
                                column.DisplayFormat.FormatType = FormatType.Custom;
                                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
                                column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;

                            }
                            if (getType.ToString().Contains("Bool"))
                            {
                                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                                column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                            }
                            if (getType.ToString().Contains("Int"))
                            {
                                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                                column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;

                            }
                            if (getType.ToString().Contains("Date"))
                            {
                                column.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                                column.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
                            }

                        }
                    }
                }

                foreach (XmlElement formatNode in xmlDoc.GetElementsByTagName("Format"))
                {
                    if (formatNode.Attributes["FieldName"] != null)
                    {
                        string columnName = formatNode.Attributes["FieldName"].Value;
                        string formatString = formatNode.Attributes["FormatString"].Value;
                        string formatTypeStr = formatNode.Attributes["FormatType"].Value;

                        var column = gridView.Columns[columnName];
                        if (column != null)
                        {
                            column.DisplayFormat.FormatString = formatString;
                            if (Enum.TryParse<FormatType>(formatTypeStr, out var formatType))
                            {
                                column.DisplayFormat.FormatType = formatType;
                            }
                        }
                    }
                }

            }
        }


        public static void RestoreGridEditors(string XMLGridLayoutPath, ref BaseView baseView)
        {
            if (File.Exists(XMLGridLayoutPath))
            {
                // Load the custom XML for editor info
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(XMLGridLayoutPath);

                foreach (XmlElement editorElement in xmlDoc.GetElementsByTagName("ColumnEditor"))
                {
                    string fieldName = editorElement.GetAttribute("FieldName");
                    string editorTypeName = editorElement.GetAttribute("EditorType");

                    GridColumn column = ((GridView)baseView).Columns.ColumnByFieldName(fieldName);
                    if (column != null)
                    {
                        // Create an instance of the editor and assign it to the column
                        Type editorType = Type.GetType(editorTypeName);
                        if (editorType != null)
                        {
                            column.ColumnEdit = (RepositoryItem)Activator.CreateInstance(editorType);
                        }
                    }
                }
                foreach (XmlElement formatNode in xmlDoc.GetElementsByTagName("Format"))
                {
                    if (formatNode.Attributes["FieldName"] != null)
                    {
                        string columnName = formatNode.Attributes["FieldName"].Value;
                        string formatString = formatNode.Attributes["FormatString"].Value;
                        string formatTypeStr = formatNode.Attributes["FormatType"].Value;

                        var column = ((GridView)baseView).Columns[columnName];
                        if (column != null)
                        {
                            column.DisplayFormat.FormatString = formatString;
                            if (Enum.TryParse<FormatType>(formatTypeStr, out var formatType))
                            {
                                column.DisplayFormat.FormatType = formatType;
                            }
                        }
                    }
                }
            }
        }



        #endregion "Restore"

        #region "Delete"

        public static bool DeleteLayoutFromXML(string name, DevExpress.XtraGrid.Views.Grid.GridView grd)
        {
            bool retValue = true;
            string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + name.ToString() + grd.Name.ToString() + ".xml";

            if (File.Exists(filepath2))
                File.Delete(filepath2);
            //    else
            //{
            //    if (File.Exists(filepath1))

            //        grd.RestoreLayoutFromXml(filepath1);
            //    else
            //        retValue = false;
            //}
            return retValue;
        }

        public static void DeleteLayoutFromXML(string formName, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "")
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + formName.ToString() + grd.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + formName.ToString() + grd.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + formName.ToString() + grd.Name.ToString() + ".xml";
            if (File.Exists(filepath2))
                try
                {
                    File.Delete(filepath2);
                }
                catch (Exception Err)
                {
                    MessageBox.Show(Err.Message);
                }
        }


        public static void DeleteLayoutFromXML(DevExpress.XtraEditors.XtraForm form, DevExpress.XtraGrid.Views.Grid.GridView grd, string HomeFolder = "")
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\" + frm.Name.ToString() + grd.Name.ToString() + ".xml";

            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + form.Name.ToString() + grd.Name.ToString() + ".xml";
            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\grid\\" + form.Name.ToString() + grd.Name.ToString() + ".xml";
            if (HomeFolder != string.Empty)
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\grid\\" + form.Name.ToString() + grd.Name.ToString() + ".xml";
            if (File.Exists(filepath2))
                File.Delete(filepath2);

        }




        #endregion "Delete"

        #endregion " GridView"

        #region "LayoutControl"

        #region "Save"
        public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraUserControl frm, DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";

            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";

            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            if (layoutControl.IsModified)
                layoutControl.SaveLayoutExToXml(targetDir + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml");
            // layoutControl.SaveLayoutToXml(targetDir + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml");
        }


        //public static void SaveLayoutToXML(string name, DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "", bool IsSaveToCommon = false)
        //{
        //    DevExpress.Utils.OptionsLayoutGrid options = new DevExpress.Utils.OptionsLayoutGrid();
        //    options.StoreAppearance = true;
        //    options.StoreVisualOptions = true;
        //    options.StoreAllOptions = true;
        //    options.StoreFormatRules = true;
        //    options.Columns.StoreAllOptions = true;
        //    options.Columns.StoreAppearance = true;
        //    options.Columns.StoreLayout = true;

        //    string targetDir = "";
        //    if (!IsSaveToCommon)
        //    {
        //        if (HomeFolder != string.Empty)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
        //        else
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";
        //    }
        //    else
        //    {
        //        if (HomeFolder != string.Empty)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
        //        else
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\";

        //    }

        //    if (!Directory.Exists(targetDir))
        //        Directory.CreateDirectory(targetDir);
        //    //  if (layoutControl.IsModified)
        //    //layoutControl.SaveLayoutToXml(targetDir + name.ToString() + layoutControl.Name.ToString() + ".xml");
        //    layoutControl.SaveLayoutExToXml(targetDir + name.ToString() + layoutControl.Name.ToString() + ".xml");

        //}

        public static string SaveLayoutToXML(string name, DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "", bool IsSaveToCommon = false, string FolderPath = "")
        {

            string savePath = "";

            if (name != null)
            {
                string targetDir = "";

                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\layout\\";
                if (IsSaveToCommon)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\layout\\";
                if (!string.IsNullOrEmpty(FolderPath))
                    targetDir = FolderPath + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\layout\\";

                if (!Directory.Exists(targetDir))
                    Directory.CreateDirectory(targetDir);

                //       grd.FindFilterText = null;

                string fileName;

                fileName = name.Contains(layoutControl.Name) ? name : name + layoutControl.Name;
                string strPath = targetDir + fileName + ".xml";
               // layoutControl.SaveLayoutToXml(strPath);
                layoutControl.SaveLayoutExToXml(strPath);
                savePath = strPath;

            }

            return savePath;

        }


        public static void SaveLayoutToXML(this DevExpress.XtraLayout.LayoutControl layoutControl, string frm, bool IsRestoreDefault = false, string HomeFolder = "", bool IsSaveToCommon = false)
        {

            //string filepath0=Environment.SpecialFolder.MyDocuments;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            // Get the current screen resolution
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            // Create a unique filename based on the screen resolution
           // string layoutFileName = $"{layoutDirectory}\\layout_{screenWidth}x{screenHeight}.xml";



            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath01 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";

            string filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";


            if (HomeFolder != string.Empty)
            {
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
                filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";
            }
            if (IsSaveToCommon)
            {
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
                filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";
                if (HomeFolder != string.Empty)
                {
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
                    filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";
                }
            }
            //  if (File.Exists(filepath2) && !IsRestoreDefault)
            layoutControl.SaveLayoutExToXml(filepath02);
            // layoutControl.SaveLayoutToXml(filepath2);
            //   else
            //     if (File.Exists(filepath1))
            //     layoutControl.SaveLayoutToXml(filepath1);
        }


        public static void SaveSplitContainerLayoutToXML(this Control containerControl, string frm, bool IsRestoreDefault = false, string HomeFolder = "", bool IsSaveToCommon = false)
        {

            //string filepath0=Environment.SpecialFolder.MyDocuments;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + "Split.xml";

            // Get the current screen resolution
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            // Create a unique filename based on the screen resolution
            // string layoutFileName = $"{layoutDirectory}\\layout_{screenWidth}x{screenHeight}Split.xml";



            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";

            string filepath01 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";

            string filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";


            if (HomeFolder != string.Empty)
            {
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";
                filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";
            }
            if (IsSaveToCommon)
            {
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";
                filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";
                if (HomeFolder != string.Empty)
                {
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";
                    filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";
                }
            }
            //  if (File.Exists(filepath2) && !IsRestoreDefault)
            SplitContainerLayoutHelper.SaveSplitContainersLayout(containerControl,filepath02);
            // layoutControl.SaveLayoutToXml(filepath2);
            //   else
            //     if (File.Exists(filepath1))
            //     layoutControl.SaveLayoutToXml(filepath1);
        }


        public static void SavePrintSettingsToXML(this Control containerControl, string frm, bool IsRestoreDefault = false, string HomeFolder = "", bool IsSaveToCommon = false)
        {

            //string filepath0=Environment.SpecialFolder.MyDocuments;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + "Split.xml";

            // Get the current screen resolution
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            // Create a unique filename based on the screen resolution
            // string layoutFileName = $"{layoutDirectory}\\layout_{screenWidth}x{screenHeight}Split.xml";



            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";

            string filepath01 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";

            string filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";


            if (HomeFolder != string.Empty)
            {
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";
                filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";
            }
            if (IsSaveToCommon)
            {
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";
                filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";
                if (HomeFolder != string.Empty)
                {
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";
                    filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";
                }
            }
            //  if (File.Exists(filepath2) && !IsRestoreDefault)
            SplitContainerLayoutHelper.SaveSplitContainersLayout(containerControl, filepath02);
            // layoutControl.SaveLayoutToXml(filepath2);
            //   else
            //     if (File.Exists(filepath1))
            //     layoutControl.SaveLayoutToXml(filepath1);
        }




        public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraForm frm, DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\"; // + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\"; // + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";

            }

            //layoutControl.SetDefaultLayout();
            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);
            if (layoutControl.IsModified)
                layoutControl.SaveLayoutExToXml(targetDir + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml");
            //layoutControl.SaveLayoutToXml(targetDir + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml");
        }


        //public static void SaveLayoutToXML(DevExpress.XtraEditors.XtraUserControl userControl, DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "", bool IsSaveToCommon = false, string RootFolder = "", string FilePath = "")
        //{
        //    string targetDir = "";

        //    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
        //    if (IsSaveToCommon)
        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
        //    if (!string.IsNullOrEmpty(RootFolder) && string.IsNullOrEmpty(FilePath))
        //        targetDir = RootFolder + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";


        //    if (!Directory.Exists(targetDir))
        //        Directory.CreateDirectory(targetDir);
        //    //  layoutControl.FindFilterText = null;

        //    if (FilePath != string.Empty)
        //        layoutControl.SaveLayoutToXml(FilePath);
        //    else
        //        layoutControl.SaveLayoutToXml(targetDir + userControl.Name.ToString() + layoutControl.Name.ToString() + ".xml");

        //}


        //public static string SaveLayoutToXML(string name, DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "", bool IsSaveToCommon = false, string FolderPath = "")
        //{           

        //    string savePath = "";

        //    if (name != null)
        //    {
        //        string targetDir = "";

        //        targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
        //        if (IsSaveToCommon)
        //            targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";
        //        if (!string.IsNullOrEmpty(FolderPath))
        //            targetDir = FolderPath + "\\" + "McREAD" + "\\" + ((HomeFolder != string.Empty ? HomeFolder.Trim() : string.Empty) + "\\") + Application.ProductName + "\\xml\\grid\\";

        //        if (!Directory.Exists(targetDir))
        //            Directory.CreateDirectory(targetDir);

        //        // layoutControl.FindFilterText = null;

        //        string fileName;

        //        fileName = name.Contains(layoutControl.Name) ? name : name + layoutControl.Name;
        //        string strPath = targetDir + fileName + ".xml";
        //        layoutControl.SaveLayoutToXml(strPath);
        //        savePath = strPath;


        //    }

        //    return savePath;

        //}

        public static void SaveAppearanceLayoutToXML(string name, DevExpress.XtraLayout.LayoutControl ctl, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\";

            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\";
            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            ctl.Appearance.SaveLayoutToXml(targetDir + name.ToString() + ".xml");

        }
        public static void SaveAppearanceLayoutToXML(this DevExpress.XtraLayout.LayoutControl ctl, string name, string HomeFolder = "", bool IsSaveToCommon = false)
        {
            string targetDir = "";
            if (HomeFolder != string.Empty)
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\";
            else
                targetDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\";
            if (IsSaveToCommon)
            {
                if (HomeFolder != string.Empty)
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\";
                else
                    targetDir = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\";

            }

            if (!Directory.Exists(targetDir))
                Directory.CreateDirectory(targetDir);

            ctl.Appearance.SaveLayoutToXml(targetDir + name.ToString() + ctl.Name.ToString() + ".xml");

        }



        #endregion "Save"

        #region "Restore"

        public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraUserControl frm, ref DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";

            try
            {
                string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
                string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
                if (HomeFolder != string.Empty)
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
                }
                bool IsRestored = true;
                bool IsFileExist = File.Exists(filepath2);

                if (IsFileExist && !IsRestoreFromCommon)
                {
                    if (!layoutControl.RestoreLayoutExFromXml(filepath2))
                    {
                        IsRestored = false;
                        //layoutControl.RestoreLayoutFromXml(filepath2);
                    }
                }

                if (!IsFileExist || !IsRestored || IsRestoreFromCommon)
                {
                    if (File.Exists(filepath1))
                        layoutControl.RestoreLayoutFromXml(filepath1);
                }
            }
            catch (Exception err)
            {
                throw err;
            }
        }
        public static void RestoreDefaultLayout(string name, ref DevExpress.XtraLayout.LayoutControl layoutControl)
        {
            layoutControl.RestoreDefaultLayout();
        }
        public static void RestoreDefaultLayout(this DevExpress.XtraLayout.LayoutControl layoutControl)
        {
            layoutControl.RestoreDefaultLayout();
        }

        public static void RestoreLayoutFromXML(string name, ref DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            try
            {
                //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";
                if (HomeFolder == null)
                    HomeFolder = "";

                string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";
                string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";
                if (HomeFolder != string.Empty)
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";
                }
                layoutControl.SetDefaultLayout();
                bool IsRestored = true;
                bool IsFileExist = File.Exists(filepath2);

                if (IsFileExist && !IsRestoreFromCommon)
                {
                    if (!layoutControl.RestoreLayoutExFromXml(filepath2))
                    {
                        IsRestored = false;
                        //layoutControl.RestoreLayoutFromXml(filepath2);
                    }
                }

                if (!IsFileExist || !IsRestored || IsRestoreFromCommon)
                {
                    if (File.Exists(filepath1))
                        layoutControl.RestoreLayoutFromXml(filepath1);
                }
            }
            catch (Exception err)
            { 
                throw err; 
            }

        }

        public static void RestoreLayoutFromXML(DevExpress.XtraEditors.XtraForm frm, ref DevExpress.XtraLayout.LayoutControl layoutControl, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";

            try
            {
                string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
                string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
                if (HomeFolder != string.Empty)
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.Name.ToString() + layoutControl.Name.ToString() + ".xml";
                }
                bool IsRestored = true;
                bool IsFileExist = File.Exists(filepath2);

                if (IsFileExist && !IsRestoreFromCommon)
                {
                    if (!layoutControl.RestoreLayoutExFromXml(filepath2))
                    {
                        IsRestored = false;
                        //layoutControl.RestoreLayoutFromXml(filepath2);
                    }
                }

                if (!IsFileExist || !IsRestored || IsRestoreFromCommon)
                {
                    if (File.Exists(filepath1))
                        layoutControl.RestoreLayoutFromXml(filepath1);
                }
            }
            catch (Exception err)
            { throw err; }
        }
        public static void RestoreLayoutFromXML(string frm, ref DevExpress.XtraLayout.LayoutControl layoutControl, bool IsRestoreDefault = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            try
            {
                string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
                string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
                if (HomeFolder != string.Empty)
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
                }
                bool IsRestored = true;
                bool IsFileExist = File.Exists(filepath2);

                if (IsFileExist && !IsRestoreFromCommon)
                {
                    if (!layoutControl.RestoreLayoutExFromXml(filepath2))
                    {
                        IsRestored = false;
                        //layoutControl.RestoreLayoutFromXml(filepath2);
                    }
                }

                if (!IsFileExist || !IsRestored || IsRestoreFromCommon)
                {
                    if (File.Exists(filepath1))
                        layoutControl.RestoreLayoutFromXml(filepath1);
                }
            }
            catch (Exception err)
            {
                throw err;
            }
        }
   
   
        public static void RestoreLayoutFromXML(this DevExpress.XtraLayout.LayoutControl layoutControl, string frm, bool IsRestoreDefault = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
          
            //string filepath0=Environment.SpecialFolder.MyDocuments;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            // Get the current screen resolution
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            // Create a unique filename based on the screen resolution
            // string layoutFileName = $"{layoutDirectory}\\layout_{screenWidth}x{screenHeight}.xml";

            string filepath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\Default\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";


            string filepath0 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\Default\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
           
            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath01 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";

            string filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";

            string filepath00 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\Default\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";


            if (HomeFolder != string.Empty)
            {
                filepath0 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\Default\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

                filepath00 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\Default\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";
                filepath01 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";
                filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + $"_{screenWidth}x{screenHeight}.xml";

            }
            try
            {
                bool IsRestored = true;
                bool IsFileExist = File.Exists(filepath2);
                bool IsFileExist02 = File.Exists(filepath02);
                bool IsFileExist00 = File.Exists(filepath00);

                if ((IsFileExist || IsFileExist02) && !IsRestoreDefault && !IsRestoreFromCommon)
                {
                    if (IsFileExist02)
                    {
                        if (!layoutControl.RestoreLayoutExFromXml(filepath02))
                        {
                            IsRestored = false;
                            //layoutControl.RestoreLayoutFromXml(filepath2);
                        }
                    }
                    if (IsFileExist && !IsFileExist02)
                    {
                        if (!layoutControl.RestoreLayoutExFromXml(filepath2))
                        {
                            IsRestored = false;
                            //layoutControl.RestoreLayoutFromXml(filepath2);
                        }
                    }
                    if (!IsFileExist && !IsFileExist02 && IsFileExist00)
                    {
                        if (!layoutControl.RestoreLayoutExFromXml(filepath00))
                        {
                            IsRestored = false;
                            //layoutControl.RestoreLayoutFromXml(filepath2);
                        }
                    }
                    if (!IsFileExist && !IsFileExist02 && !IsFileExist00)
                    {
                        if (!layoutControl.RestoreLayoutExFromXml(filepath0))
                        {
                            IsRestored = false;
                            //layoutControl.RestoreLayoutFromXml(filepath2);
                        }                       
                    }
                }               
                else
                {
                    if (IsRestoreFromCommon)
                    {
                        if (File.Exists(filepath01))
                            layoutControl.RestoreLayoutFromXml(filepath01);
                        else
                        {
                            if (File.Exists(filepath1))
                                layoutControl.RestoreLayoutFromXml(filepath1);
                            else
                            {
                                if (File.Exists(filepath0))
                                    layoutControl.RestoreLayoutFromXml(filepath0);
                            }

                        }

                    }

                }
                if ((!IsFileExist && !IsFileExist02) || !IsRestored && !IsRestoreDefault)
                {
                    //Restore according Screen resolution)
                    if (File.Exists(filepath00))
                        layoutControl.RestoreLayoutFromXml(filepath00);
                    else
                    {
                        if (File.Exists(filepath0))
                            layoutControl.RestoreLayoutFromXml(filepath0);
                        else
                        {
                            if (File.Exists(filepath))
                                layoutControl.RestoreLayoutFromXml(filepath);
                        }

                    }
                }
            }
            catch (Exception err)
            {
                throw err;
            }
        }



        public static void RestoreSplitContainerLayoutFromXML(this Control containerControl, string frm, bool IsRestoreDefault = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {

            //string filepath0=Environment.SpecialFolder.MyDocuments;
            //string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + frm.ToString() + layoutControl.Name.ToString() + ".xml";

            // Get the current screen resolution
            int screenWidth = Screen.PrimaryScreen.Bounds.Width;
            int screenHeight = Screen.PrimaryScreen.Bounds.Height;

            // Create a unique filename based on the screen resolution
            // string layoutFileName = $"{layoutDirectory}\\layout_{screenWidth}x{screenHeight}.xml";


            string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";

            string filepath01 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";

            string filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";



            if (HomeFolder != string.Empty)
            {
                filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";
                filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + "Split.xml";

                filepath01 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";
                filepath02 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\" + frm.ToString() + containerControl.Name.ToString() + $"_{screenWidth}x{screenHeight}Split.xml";

            }
            try
            {
                bool IsRestored = true;
                bool IsFileExist = File.Exists(filepath2);
                bool IsFileExist02 = File.Exists(filepath02);

                if ((IsFileExist || IsFileExist02) && !IsRestoreDefault && !IsRestoreFromCommon)
                {
                    if (IsFileExist02)
                    {
                        SplitContainerLayoutHelper.LoadSplitContainersLayout(ref containerControl, filepath02);
                        
                    }
                    if (IsFileExist && !IsFileExist02)
                    {
                        SplitContainerLayoutHelper.LoadSplitContainersLayout(ref containerControl, filepath2);
               
                    }
                }
                else
                {
                    if (IsRestoreFromCommon)
                    {
                        if (File.Exists(filepath01))
                            SplitContainerLayoutHelper.LoadSplitContainersLayout(ref containerControl, filepath01);


                        else
                        {
                            if (File.Exists(filepath1))
                                SplitContainerLayoutHelper.LoadSplitContainersLayout(ref containerControl, filepath1);


                        }

                    }

                }
                if ((!IsFileExist && !IsFileExist02) || !IsRestored && !IsRestoreDefault)
                {
                    //Restore according Screen resolution)
                    if (File.Exists(filepath01))
                        SplitContainerLayoutHelper.LoadSplitContainersLayout(ref containerControl, filepath01);

                    else
                    {
                        if (File.Exists(filepath1))
                            SplitContainerLayoutHelper.LoadSplitContainersLayout(ref containerControl, filepath1);
                    }
                }
            }
            catch (Exception err)
            {
                throw err;
            }
        }





        public static void RestoreAppearanceLayoutFromXML(string name, DevExpress.XtraLayout.LayoutControl ctl, bool IsResetDefaults = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            try
            {
                //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";
                string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";

                string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";

                if (HomeFolder != string.Empty)
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";
                }
                if (File.Exists(filepath2) && !IsRestoreFromCommon)
                    if (IsResetDefaults)
                    {
                        File.Delete(filepath2);
                        ctl.Appearance.Reset();
                    }
                    else

                        ctl.Appearance.RestoreLayoutFromXml(filepath2);
                else
                    if (File.Exists(filepath1))
                {
                    if (IsResetDefaults)
                    {
                        File.Delete(filepath1);
                        ctl.Appearance.Reset();
                    }
                    else
                        ctl.Appearance.RestoreLayoutFromXml(filepath1);
                }
                else
                        if (IsResetDefaults)
                    ctl.Appearance.Reset();
            }
            catch (Exception err)
            {
                throw err;
            }
        }


        public static void RestoreAppearanceLayoutFromXML(this DevExpress.XtraLayout.LayoutControl ctl, string name, bool IsResetDefaults = false, string HomeFolder = "", bool IsRestoreFromCommon = false)
        {
            try
            {
                //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";
                string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";

                string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";

                if (HomeFolder != string.Empty)
                {
                    filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";
                    filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";
                }
                if (File.Exists(filepath2) && !IsRestoreFromCommon)
                    if (IsResetDefaults)
                    {
                        File.Delete(filepath2);
                        ctl.Appearance.Reset();
                    }
                    else
                        ctl.Appearance.RestoreLayoutFromXml(filepath2);
                else
                {
                    if (File.Exists(filepath1))
                    {
                        if (IsResetDefaults)
                        {
                            File.Delete(filepath1);
                            ctl.Appearance.Reset();
                        }
                        else
                            ctl.Appearance.RestoreLayoutFromXml(filepath1);
                    }
                    else
                        if (IsResetDefaults)
                        ctl.Appearance.Reset();
                }
            }
            catch (Exception err)
            {
                throw err;
            }
        }

        //public static void RestoreAppearanceLayoutFromXML(this DevExpress.XtraLayout.LayoutControl ctl, string name, bool IsResetDefaults = false, string HomeFolder = "")
        //{
        //    //string filepath1 = Environment.CurrentDirectory + "\\xml\\grid\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";
        //    string filepath1 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";

        //    string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";

        //    if (HomeFolder != string.Empty)
        //        filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + HomeFolder.Trim() + "\\" + Application.ProductName + "\\xml\\layout\\appearance\\" + name.ToString() + ctl.Name.ToString() + ".xml";

        //    if (File.Exists(filepath2))
        //        if (IsResetDefaults)
        //        {
        //            File.Delete(filepath2);
        //            ctl.Appearance.Reset();
        //        }
        //        else

        //            ctl.Appearance.RestoreLayoutFromXml(filepath2);
        //    else
        //        if (File.Exists(filepath1))
        //    {
        //        if (IsResetDefaults)
        //        {
        //            File.Delete(filepath1);
        //            ctl.Appearance.Reset();
        //        }
        //        else
        //            ctl.Appearance.RestoreLayoutFromXml(filepath1);
        //    }
        //    else
        //            if (IsResetDefaults)
        //        ctl.Appearance.Reset();

        //}


        #endregion "Restore"

        #region "Delete"

        public static void DeleteLayoutFromXML(string name, DevExpress.XtraLayout.LayoutControl layoutControl)
        {
            string filepath1 = Environment.CurrentDirectory + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";

            string filepath2 = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\" + "McREAD" + "\\" + Application.ProductName + "\\xml\\layout\\" + name.ToString() + layoutControl.Name.ToString() + ".xml";
            layoutControl.SetDefaultLayout();
            if (File.Exists(filepath2))
                File.Delete(filepath2);
            //layoutControl.RestoreLayoutFromXml(filepath2);
            //else
            //    if (File.Exists(filepath1))
            //    layoutControl.RestoreLayoutFromXml(filepath1);
        }


        #endregion "Delete"

        #endregion "LayoutControl"
    }


}
