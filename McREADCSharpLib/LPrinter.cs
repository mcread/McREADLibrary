using System;
using System.Drawing.Printing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;

namespace McREAD.Utilities
{
    public class LPrinter
    {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public class DOCINFOA
        {
            [MarshalAs(UnmanagedType.LPStr)]
            public string pDocName;
            [MarshalAs(UnmanagedType.LPStr)]
            public string pOutputFile;
            [MarshalAs(UnmanagedType.LPStr)]
            public string pDataType;
        }
        [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool OpenPrinter([MarshalAs(UnmanagedType.LPStr)] string szPrinter, out IntPtr hPrinter, IntPtr pd);

        [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool ClosePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartDocPrinter(IntPtr hPrinter, Int32 level, [In,
        MarshalAs(UnmanagedType.LPStruct)] DOCINFOA di);

        [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndDocPrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool StartPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool EndPagePrinter(IntPtr hPrinter);

        [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

        private IntPtr HandlePrinter;
        private PrinterSettings ps;

        public LPrinter()
        {
            HandlePrinter = IntPtr.Zero;
            ps = new PrinterSettings();
        }

        public string PrinterName
        {
            get
            {
                return ps.PrinterName;
            }
            set
            {
                ps.PrinterName = value;
            }
        }

        public bool ChoosePrinter()
        {
            var pd = new PrintDialog();
            pd.PrinterSettings = ps;
            if (pd.ShowDialog() == DialogResult.OK)
            {
                ps = pd.PrinterSettings;
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool Open(string DocName, string printerName)
        {
            if (HandlePrinter != IntPtr.Zero)
            {
                return false;
            }
           // var printerName = global::CheckPrinter.Properties.Settings.Default.DotMatrixPrinterName;
            var risp = OpenPrinter(printerName, out HandlePrinter, IntPtr.Zero);
            if (risp == false)
            {
                return false;
            }
            var MyDocInfo = new DOCINFOA();
            MyDocInfo.pDocName = DocName;
            MyDocInfo.pOutputFile = null;
            MyDocInfo.pDataType = "RAW";

            if (StartDocPrinter(HandlePrinter, 1, MyDocInfo))
            {
                StartPagePrinter(HandlePrinter);
                return true;
            }
            else
            {

                // Get the last error and display it.
                int error = Marshal.GetLastWin32Error();

                MessageBox.Show("Printer Error: " + error);
                return false;
            }
        }

        public bool Close()
        {
            if (HandlePrinter == IntPtr.Zero)
            {
                return false;
            }
            if (!EndPagePrinter(HandlePrinter))
            {
                return false;
            }
            if (!EndDocPrinter(HandlePrinter))
            {
                return false;
            }
            if (!ClosePrinter(HandlePrinter))
            {
                return false;
            }
            HandlePrinter = IntPtr.Zero;
            return true;
        }

        public  bool Print(string outputstring)
        {
            if (HandlePrinter == IntPtr.Zero)
            {
                return false;
            }
            var buf = Marshal.StringToCoTaskMemAnsi(outputstring);

            var done = 0;
            var ok = WritePrinter(HandlePrinter, buf, outputstring.Length, out done);

            Marshal.FreeCoTaskMem(buf);

            if (!ok)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public static string SetPageLength(int nLines, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 67, (byte)nLines });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }

            return str;
        }
        public static string SetDraftPrinting(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 120, 0 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string SetNLQPrinting(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 120, 1 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string TurnUnderLineON(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 45, 1 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string TurnUnderLineOFF(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 45, 0 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public  static string SelectCondensedPrinting(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 15 });
          if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }    
            return str;
        }
        public static string CancelCondensedPrinting(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 18 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }
        public static string SelectDoubleWidthPrinting(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 14 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string CancelDoubleWidthPrinting(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 20 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string SetFontSansSerif(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 107, 1 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string Set10CPI(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 80 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }
        public static string Set12CPI(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 77 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }
        public static string Set15CPI(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 103 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }
        public static string InitializePrinter(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, (byte)'@' });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string CarriageReturn(LPrinter lPrinter = null)
        {
            var str = Convert.ToChar(13).ToString();
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string LineFeed(LPrinter lPrinter = null)
        {
            var str = Convert.ToChar(10).ToString();
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }


        public static string SelectDoubleStrike(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 71 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }
        public  static string CancelDoubleStrike(LPrinter lPrinter = null )
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 72 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }
        public static string Set8LPI(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 48 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }
        public static string Set6LPI(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 50 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }
        public static string SetNth216LinesPerInch(int nth216, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 51, (byte)nth216 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }


        public static string SetNth72LinesPerInch(int n72thInch, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 65, (byte)n72thInch });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public  static string SetBottomMargin(int nUnits, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 78, (byte)nUnits });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string SetTopMargin(int nLines)
        {
            return string.Empty;
        }

        public static string SetLeftMargin(int nUnits, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 108, (byte)nUnits });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public  static string SetRighttMargin(int nUnits, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 81, (byte)nUnits });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string PerformFormFeed(LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 12 });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public static string SetRelativeHorizontalPosition(int nl, int nh, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 92, (byte)nl, (byte)nh });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }


        public  static string SetAbsoluteHorizontalPosition(int nl, int nh, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 36, (byte)nl, (byte)nh });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public  static string AdvanceVerticalPrintPosition(int n216thInch, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 74, (byte)n216thInch });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        public  static string SetJustification(int nJustifyNumber, LPrinter lPrinter = null)
        {
            var str = System.Text.ASCIIEncoding.ASCII.GetString(new byte[] { 27, 97, (byte)nJustifyNumber });
            if (lPrinter != null)
            {
                var success = lPrinter.Print(str);
            }
            return str;
        }

        //public void SendRowToPrinter(ref DataGridView dg, string zPrinterName = null, int StartLineNumber = 0, int StartRow = 0, int nStartColumn = 0, int nEndColumn = 0)
        //{
        //    string str = "";
        //    int i = 0;
        //    DataGridViewRow dr;
        //    string strPrintfile = McREAD.Utilities.MoreFunctions.SaveFile("Save File As", "PRNSPL", "Text Files|*.TXT", "TXT").FileName;


        //    System.Text.ASCIIEncoding ASCIIEncoding = new System.Text.ASCIIEncoding();
        //    FileStream fs = new FileStream(strPrintfile, FileMode.Create, FileAccess.ReadWrite, FileShare.ReadWrite);

        //    nStartColumn = Math.Max(nStartColumn, 0);
        //    nEndColumn = Math.Max(nEndColumn, 0);

        //    for (int i = 0; i < StartLineNumber; i++)
        //    {
        //        // str += string.Char(10) + Chr(13);

        //    }

        //    // DataGridViewColumn col;
        //    foreach (DataGridViewColumn col in dg.Columns)
        //    {
        //        if (nEndColumn == 0)
        //            nEndColumn = dg.Columns.Count - 1;
        //        if (i > nStartColumn)
        //            str += " ";
        //        if (col.HeaderText != null)
        //            str += Convert.ToString(col.HeaderText);
        //    }


        //    //   str += Chr(10) + Chr(13);



        //    foreach (DataGridViewRow dr in dg.Rows)
        //    {
        //        if (dr != null)
        //            if (nEndColumn == 0)
        //                nEndColumn = dr.Cells.Count - 1;
        //        if (dg.Rows.IndexOf(dr) >= StartRow)
        //            for (int i = nStartColumn, i nEndColumn, i++)
        //            {
        //                if (i > nStartColumn)
        //                    str += " ";
        //                if (dr.Cells(i).Value != null)
        //                    str += dr.Cells(i).Value.ToString();

        //            }

        //        //str += Chr(10) + Chr(13)


        //    }

        //    //'MessageBox.Show(str)
        //    fs.Write(ASCIIEncoding.GetBytes(str), 0, ASCIIEncoding.GetByteCount(str));
        //    fs.Close();

        //    RAWPrintString(str, zPrinterName);

        //    fs = null;
        //    str = null;
        //    i = 0;
        //    dr = null;
        //    nStartColumn = 0;
        //    nEndColumn = 0;

        //}
    }
}


