using System;
using System.Collections.Generic;
using System.Linq;


namespace McREAD.Utilities
{
  //  public class PrintItem
  //  {
  //      private bool _IsCompressed = false;
  //      private bool _IsCenter = false;
  //      private bool _IsBold = false;
  //      private string _Text2Print = string.Empty;

  //      public int LineNumber { get; set; }


  //      public int ColumnNumber { get; set; }


  //      public int Width { get; set; }


  //      public string Text2Print
  //      {
  //          get
  //          {
  //              return _Text2Print;
  //          }
  //          set
  //          {
  //              _Text2Print = value;
  //          }
  //      }


  //      public bool IsBold
  //      {
  //          get
  //          {
  //              return _IsBold;
  //          }
  //          set
  //          {
  //              _IsBold = value;
  //          }
  //      }


  //      public bool IsCenter
  //      {
  //          get
  //          {
  //              return _IsCenter;
  //          }
  //          set
  //          {
  //              _IsCenter = value;
  //          }
  //      }



  //      public bool IsCompressed
  //      {
  //          get
  //          {
  //              return _IsCompressed;
  //          }
  //          set
  //          {
  //              _IsCompressed = value;
  //          }
  //      }

  //      public string BoldON()
  //      {
  //          var str = Convert.ToChar(27) + "E";
  //          if (IsBold)
  //          {
  //              return str;
  //          }
  //          return string.Empty;
  //      }

  //      public string BoldOFF()
  //      {
  //          var str = Convert.ToChar(27) + "F";
  //          if (IsBold)
  //          {
  //              return str;
  //          }
  //          return string.Empty;
  //      }

  //      public int Justification { get;
  //          set; }

  //      public Boolean IsDoubleWidth { get;
  //          set; }


  //      public string TurnDoubleWidthPrintingON()
  //      {
  //          var str = Convert.ToChar(14);
  //          if (IsDoubleWidth)
  //          {
  //              return str.ToString();
  //          }
  //          else
  //          {
  //              return string.Empty;
  //          }
  //      }

  //      public string TurnDoubleWidthPrintingOFF()
  //      {
  //          var str = Convert.ToChar(20);
  //          return str.ToString();
  //      }

  //      public string CompressedON()
  //      {
  //          var str = LPrinter.SelectCondensedPrinting();
  //          if (IsCompressed)
  //          {
  //              return str;
  //          }
  //          return string.Empty;
  //      }

  //      public string CompressedOFF()
  //      {
  //          var str = LPrinter.CancelCondensedPrinting();
  //          if (IsCompressed)
  //          {
  //              return Convert.ToString(str);
  //          }
  //          return string.Empty;
  //      }

  //      public string PadCol(int width)
  //      {
  //          if (width > 0)
  //          {
  //              return new string(' ', width);
  //          }
  //          else
  //          {
  //              return string.Empty;
  //          }
  //      }

  //      public string PrinterOutput()
  //      {
  //          return CompressedON() + BoldON() + TurnDoubleWidthPrintingON() +PadCol(this.ColumnNumber)  +FormatText() + BoldOFF() +CompressedOFF();
  //      }


  //      public string Justify()
  //      {
  //          var str = string.Empty;
  //          return str;
  //      }
  //      public static string AdvanceLine(int nLines=1)
  //      {
  //          var str = string.Empty;
  //          for (var i = 0; i < nLines; i++)
  //          {
  //              str +=PrintItem.CR() + PrintItem.LF();
  //          }
  //          return str;
  //      }

  //      public static string CR()
  //      {
  //          return Convert.ToChar(13).ToString();
  //      }

  //      public static string LF()
  //      {
  //          return Convert.ToChar(10).ToString();
  //      }

  //      private string PadRight()
  //      {
  //          var str = this.Text2Print;
  //          if (this.Width > 0)
  //          {
  //              if (this.Text2Print.Length <= this.Width)
  //              {
  //                  str = this.Text2Print.PadRight(this.Width - this.Text2Print.Length);
  //              }
  //          }
  //          return str;
  //      }

  //      private string PadLeft()
  //      {
  //          var str = this.Text2Print;
  //          if (this.Width > 0)
  //          {
  //              if (this.Text2Print.Length <= this.Width)
  //              {
  //                  str = this.Text2Print.PadLeft( this.Width - this.Text2Print.Length);
  //              }
  //          }
  //          return str;
  //      }

  //      private string FormatText()
  //      {
  //          var str = this.Text2Print;
  //          var numspaces = (this.Width - this.Text2Print.Length);
  //          if (this.Justification == 1)
  //          {
  //              if (this.Width > 0)
  //              {
  //                  if (this.Text2Print.Length <= this.Width)
  //                  {
  //                      numspaces = numspaces / 2;
  //                      if (IsDoubleWidth && this.Text2Print.Length <= (this.Width / 2))
  //                      {
  //                          numspaces = ((this.Width / 2) - (this.Text2Print.Length)) / 2;
  //                      }
  //                      else
  //                      {
  //                          this.IsDoubleWidth = false;
  //                      }
  //                      str = this.PadCol(numspaces) + this.Text2Print;
  //                  }
  //              }
  //          }
  //          else
  //          {
  //              if (this.Justification == 2)
  //              {
  //                  if (this.Width > 0)
  //                  {
  //                      if (this.Text2Print.Length <= this.Width)
  //                      {
  //                          if (IsDoubleWidth && this.Text2Print.Length <= (this.Width / 2))
  //                          {
  //                              numspaces = ((this.Width / 2) - this.Text2Print.Length);
  //                          }
  //                          else
  //                          {
  //                              this.IsDoubleWidth = false;
  //                          }
  //                          str = this.PadCol(numspaces) + this.Text2Print;
  //                      }
  //                  }
  //              }
  //              else
  //              {
  //                  str = this.Text2Print;
  //                  if (this.Width > 0)
  //                  {
  //                      if (this.Text2Print.Length <= this.Width)
  //                      {
  //                          if (IsDoubleWidth && this.Text2Print.Length <= (this.Width / 2))
  //                          {
  //                              numspaces = ((this.Width / 2) - this.Text2Print.Length);
  //                          }
  //                          else
  //                          {
  //                              this.IsDoubleWidth = false;
  //                          }
  //                      }
  //                  }
  //              }
  //          }
  //          return str;
  //      }

  //      public static string PrintGuide(int pageLength)
  //      {
  //          var rawPrintDummy = string.Empty;
  //          for (var j = 0; j < 3; j++)
  //          {
  //              for (var i = 0; i < Convert.ToInt32(pageLength - 2); i++)
  //              {
  //                  rawPrintDummy += Convert.ToString(i);
  //                  if (i == 0)
  //                  {
  //                      for (var l = 0; l < 7; l++)
  //                      {
  //                          for (var k = 0; k <= 9; k++)
  //                          {
  //                              if (k == 0 && l == 0)
  //                              {
  //                              }
  //                              else
  //                              {
  //                                  rawPrintDummy += Convert.ToString(k);
  //                              }
  //                          }
  //                      }
  //                  }
  //                  else
  //                  {
  //                      for (var l = 0; l < 8; l++)
  //                      {
  //                          for (var k = 0; k <= 9; k++)
  //                          {
  //                              if (k == 0 && l == 0)
  //                              {
  //                              }
  //                              else
  //                              {
  //                                  if (k == 0)
  //                                  {
  //                                      rawPrintDummy += "|";
  //                                  }
  //                                  else
  //                                  {
  //                                      if (i > 9 && k == 1 && l == 0)
  //                                      {
  //                                      }
  //                                      else
  //                                      {
  //                                          rawPrintDummy += " ";
  //                                      }
  //                                  }
  //                              }
  //                          }
  //                      }
  //                  }



  //                  rawPrintDummy += "\r\n";
  //              }
  //              rawPrintDummy += LPrinter.PerformFormFeed();
  //          }
  //          return rawPrintDummy;
  //      }
  //}
    public class PrintItem
    {
        private int _LeftMargin;
        private int _RightMargin;
        private int _FillCharWidth;
        private bool _IsCompressed = false;
        private bool _IsCenter = false;
        private bool _IsBold = false;
        private bool _IsFillToRightMargin = false;
        private string _Text2Print = string.Empty;
        private char _FillChar = ' ';


        public int LeftMargin
        {
            get { return _LeftMargin; }
            set
            {
                _LeftMargin = value;
            }
        }


        public int RightMargin
        {
            get { return _RightMargin; }
            set
            {
                _RightMargin = value;
            }
        }

        public int LineNumber { get; set; }

        public int LineNumber2 { get; set; }

        private int _columnNumber;
        public int? _previousColumnNumber;
        public int ColumnNumber
        {
            get
            {
                if (_previousColumnNumber != null)
                {
                    return Convert.ToInt32(_columnNumber) - Convert.ToInt32(_previousColumnNumber);
                }
                else
                    return _columnNumber;
            }

            set
            {
                _previousColumnNumber = _columnNumber;
                _columnNumber = value;
            }
        }
        private int _columnNumber2;
        public int? _previousColumnNumber2;
        public int ColumnNumber2
        {
            get
            {
                if (_previousColumnNumber2 != null)
                {
                    return Convert.ToInt32(_columnNumber2) - Convert.ToInt32(_previousColumnNumber2);
                }
                else
                    return _columnNumber;
            }

            set
            {
                _previousColumnNumber2 = _columnNumber2;
                _columnNumber2 = value;
            }
        }


        public int Width { get; set; }


        public string Text2Print
        {
            get
            {
                return _Text2Print;
            }
            set
            {
                _Text2Print = value;
            }
        }

        public char FillChar
        {
            get
            {
                return _FillChar;
            }
            set
            {
                _FillChar = value;
            }
        }

        public int FillCharWidth
        {
            get { return _FillCharWidth; }
            set
            {
                _FillCharWidth = value;
            }
        }


        public bool IsFillToRightMargin
        {
            get
            {
                return _IsFillToRightMargin;
            }
            set
            {
                _IsFillToRightMargin = value;
            }
        }

        public bool IsBold
        {
            get
            {
                return _IsBold;
            }
            set
            {
                _IsBold = value;
            }
        }


        public bool IsCenter
        {
            get
            {
                return _IsCenter;
            }
            set
            {
                _IsCenter = value;
            }
        }

        public bool IsCompressed
        {
            get
            {
                return _IsCompressed;
            }
            set
            {
                _IsCompressed = value;
            }
        }

        public string BoldON()
        {
            var str = Convert.ToChar(27) + "E";
            if (IsBold)
            {
                return str;
            }
            return string.Empty;
        }

        public string BoldOFF()
        {
            var str = Convert.ToChar(27) + "F";
            if (IsBold)
            {
                return str;
            }
            return string.Empty;
        }

        public int Justification
        {
            get;
            set;
        }

        public Boolean IsDoubleWidth
        {
            get;
            set;
        }


        public string TurnDoubleWidthPrintingON()
        {
            var str = Convert.ToChar(14);
            if (IsDoubleWidth)
            {
                return str.ToString();
            }
            else
            {
                return string.Empty;
            }
        }

        public string TurnDoubleWidthPrintingOFF()
        {
            var str = Convert.ToChar(20);
            return str.ToString();
        }

        public string CompressedON()
        {
            var str = LPrinter.SelectCondensedPrinting();
            if (IsCompressed)
            {
                return str;
            }
            return string.Empty;
        }

        public string CompressedOFF()
        {
            var str = LPrinter.CancelCondensedPrinting();
            if (IsCompressed)
            {
                return Convert.ToString(str);
            }
            return string.Empty;
        }

        public string PadCol(int width, char fillChar = ' ')
        {
            if (width > 0)
            {
                return new string(fillChar, width);
            }
            else
            {
                return string.Empty;
            }
        }

        public int LinesAdded;
        public int LinesCreated
        {
            get;
            set;
        }
   
        public string PrinterOutput(int nWidth=0,int nCopies=1, int nIndent=0, string cStringInLine=null)
        {

            string formattedText = FormatText(out LinesAdded,nWidth, nCopies);
            LinesCreated = LinesAdded;
            if (this.IsDoubleWidth)
                return CompressedON() + BoldON() + TurnDoubleWidthPrintingON() + PadCol(this.ColumnNumber / 2) + formattedText + BoldOFF() + CompressedOFF();
            else
                return CompressedON() + BoldON() + TurnDoubleWidthPrintingON() + PadCol(this.ColumnNumber) + formattedText + BoldOFF() + CompressedOFF();
            ColumnNumber =Convert.ToInt32( this.ColumnNumber + formattedText.Length);
        }


        public string Justify()
        {
            var str = string.Empty;
            return str;
        }
        public static string AdvanceLine(int nLines = 1)
        {
            var str = string.Empty;
            for (var i = 0; i < nLines; i++)
            {
                str +=  PrintItem.CR() + PrintItem.LF();
            }
            
            return str;
        }

        public static string CR()
        {
            return Convert.ToChar(13).ToString();
        }

        public static string LF()
        {
            return Convert.ToChar(10).ToString();
        }

        private string PadRight()
        {
            var str = this.Text2Print;
            if (this.Width > 0)
            {
                if (this.Text2Print.Length <= this.Width)
                {
                    str = this.Text2Print.PadRight(this.Width - this.Text2Print.Length);
                }
            }
            return str;
        }

        private string PadLeft()
        {
            var str = this.Text2Print;
            if (this.Width > 0)
            {
                if (this.Text2Print.Length <= this.Width)
                {
                    str = this.Text2Print.PadLeft(this.Width - this.Text2Print.Length);
                }
            }
            return str;
        }


        private string FormatText(out int nLinesAdded, int LineWidth = 0, int nCopies = 1)
        {
            nLinesAdded = 1;
            var str = this.Text2Print;
            var numspaces = (this.Width - this.Text2Print.Length);
            int numFillChars = 0;
            if (this.Justification == 1)
            {
                if (this.Width > 0)
                {
                    if (this.Text2Print.Length <= this.Width + this.FillCharWidth)
                    {
                        numspaces = numspaces / 2;
                        if (IsDoubleWidth && this.Text2Print.Length <= (this.Width / 2))
                        {
                            numspaces = ((this.Width / 2) - (this.Text2Print.Length)) / 2;
                            numFillChars = Math.Min(numspaces, this.FillCharWidth);

                        }
                        else
                        {
                            this.IsDoubleWidth = false;
                            if (this.LineNumber2 == 0)
                            {
                                numspaces = (this.Width - this.Text2Print.Length) / 2;
                                numFillChars = Math.Min(numspaces, this.FillCharWidth);
                            }
                            else
                            {
                                numspaces = (this.FillCharWidth) / 2;
                                numFillChars = Math.Min(numspaces, this.FillCharWidth);


                            }
                        }
                        numspaces = numspaces - numFillChars;

                        str = this.PadCol(numspaces) + this.PadCol(numFillChars, FillChar) + this.Text2Print + this.PadCol(numFillChars, FillChar);

                    }
                }
            }
            else if (this.Justification == 2)
            {
                if (this.Width > 0)
                {
                    if (this.Text2Print.Length <= this.Width)
                    {
                        if (IsDoubleWidth && this.Text2Print.Length <= (this.Width / 2))
                        {
                            numspaces = ((this.Width / 2) - this.Text2Print.Length);
                            numFillChars = Math.Min(numspaces, this.FillCharWidth);
                        }
                        else
                        {
                            this.IsDoubleWidth = false;
                            numspaces = this.Width - this.Text2Print.Length;
                            numFillChars = Math.Min(numspaces, this.FillCharWidth);
                        }

                        numspaces = numspaces - numFillChars;

                        str = this.PadCol(numspaces) + this.PadCol(numFillChars, this.FillChar) + this.Text2Print;
                    }
                }
            }
            else
            {
                str = this.Text2Print;
                if (this.Width > 0)
                {
                    if (this.Text2Print.Length <= this.Width)
                    {
                        if (IsDoubleWidth && this.Text2Print.Length <= (this.Width / 2))
                        {
                            numspaces = ((this.Width / 2) - this.Text2Print.Length);
                            numFillChars = Math.Min(numspaces, this.FillCharWidth);
                        }
                        else
                        {
                            this.IsDoubleWidth = false;
                            numFillChars = Math.Min(numspaces, this.FillCharWidth);
                        }
                    }

                    numspaces = numspaces - numFillChars;

                    int strLength = str.Length;
                    str = this.Text2Print + this.PadCol(this.FillCharWidth, FillChar);
                    int strPadded = str.Length;
                }
            }

            var numBlindSpaces = this.RightMargin - this.Width;
            int lastFillCharPosition = 0;
            int nFillCharsToRemove = 0;

            int nAdvanceLine = 0;
            if (this.LineNumber2 != 0)
                if (this.LineNumber2 > this.LineNumber)
                    nAdvanceLine = this.LineNumber2 - this.LineNumber;

            if (this.Width > 0)
                if (this.RightMargin > this.Width)
                {
                    if (str.Length > this.Width)
                    {
                        int minstr = Math.Min(this.RightMargin - this.ColumnNumber, this.Width);
                        string str1 = str.Substring(0, minstr);
                        int str1Length = str1.Length;
                        int lastSpaceCharPosition = str1.LastIndexOf(' ');
                        lastFillCharPosition = str1.LastIndexOf(this.FillChar);

                        if (LineNumber2 != 0 && lastFillCharPosition != -1)
                        {
                            if (this.Justification == 0)
                                lastSpaceCharPosition = -1;
                        }
                        else
                            nFillCharsToRemove = str1.Length - lastSpaceCharPosition - 1;
                        if (!this.IsFillToRightMargin)
                        {
                            if (lastSpaceCharPosition > 0)
                            {
                                string str2 = str.Substring(0, lastSpaceCharPosition);

                                if (nAdvanceLine == 0)
                                    nAdvanceLine = 1;
                                string str3 = str.Substring(lastSpaceCharPosition + 1);
                                if (str3.Length > this.Width)
                                {
                                    //lastSpaceCharPosition = str1.LastIndexOf(' ');
                                    //lastFillCharPosition = str1.LastIndexOf(this.FillChar);

                                    string str4 = str3.Substring(this.Width);
                                    str3 = str3.Substring(0, this.Width);
                                    if (LineWidth != 0 && nCopies > 1)
                                    {
                                        str4 = str4.PadRight(LineWidth - this.ColumnNumber2);
                                        str3 = str3.PadRight(LineWidth - this.ColumnNumber2);
                                        str2 = str2.PadRight(LineWidth - this.ColumnNumber);

                                        for (int i = 0; i < nCopies - 1; i++)
                                        {
                                            str2 += PadCol(this.ColumnNumber) + str2.PadRight(LineWidth - this.ColumnNumber);
                                            str3 += PadCol(this.ColumnNumber2) + str3.PadRight(LineWidth - this.ColumnNumber2);
                                            str4 += PadCol(this.ColumnNumber2) + str4.PadRight(LineWidth - this.ColumnNumber2);

                                        }

                                    }


                                    // str3 = str.Substring(lastSpaceCharPosition + 1, str3.Length - nFillCharsToRemove);
                                    str = str2 + PrintItem.AdvanceLine(nAdvanceLine) + PadCol(this.ColumnNumber2) + str3;
                                    str += PrintItem.AdvanceLine(nAdvanceLine) + PadCol(this.ColumnNumber2) + str4;
                                    nLinesAdded = 3;
                                }
                                else
                                {
                                    str3 = str.Substring(lastSpaceCharPosition + 1, str3.Length);//FillCharsToRemove);
                                    if (LineWidth != 0 && nCopies > 1)
                                    {
                                        str3 = str3.PadRight(LineWidth - this.ColumnNumber2);
                                        str2 = str2.PadRight(LineWidth - this.ColumnNumber);

                                        for (int i = 0; i < nCopies - 1; i++)
                                        {
                                            str2 += PadCol(this.ColumnNumber) + str2.PadRight(LineWidth - this.ColumnNumber);
                                            str3 += PadCol(this.ColumnNumber2) + str3.PadRight(LineWidth - this.ColumnNumber2);
                                        }

                                    }
                                    str = str2 + PrintItem.AdvanceLine(nAdvanceLine) + PadCol(this.ColumnNumber2) + str3;
                                    nLinesAdded = 2;
                                }
                            }
                        }
                        else
                        {
                            if (lastFillCharPosition != -1)
                            {
                                if (this.IsFillToRightMargin && this.LineNumber2 == 0)
                                {
                                    string str2 = str.Substring(0);
                                    int v1 = str2.Length;
                                    str = str2;
                                }
                                else
                                {

                                    string str2 = str.Substring(0, lastFillCharPosition + 1);
                                    int v1 = str2.Length;
                                    string str3 = str.Substring(lastFillCharPosition + 1);
                                    int v2 = str3.Length;

                                    if (nAdvanceLine == 0)
                                        nAdvanceLine = 1;
                                    if (LineWidth != 0 && nCopies > 1)
                                    {
                                        str3 = str3.PadRight(LineWidth - this.ColumnNumber2);
                                        str2 = str2.PadRight(LineWidth - this.ColumnNumber);

                                        for (int i = 0; i < nCopies - 1; i++)
                                        {
                                            str2 += PadCol(this.ColumnNumber) + str2.PadRight(LineWidth - this.ColumnNumber);
                                            str3 += PadCol(this.ColumnNumber2) + str3.PadRight(LineWidth - this.ColumnNumber2);
                                        }

                                    }
                                    str = str2 + PrintItem.AdvanceLine(nAdvanceLine) + PadCol(this.ColumnNumber2) + str3;
                                }
                            }
                            else
                            {
                                if (lastSpaceCharPosition != -1)
                                {
                                    string str2 = str.Substring(0, lastSpaceCharPosition);
                                    string str3 = str.Substring(lastSpaceCharPosition + 1);
                                    str3 = str.Substring(lastSpaceCharPosition + 1, str3.Length - nFillCharsToRemove);
                                    int v1 = str2.Length;
                                    int v2 = str3.Length;

                                    if (nAdvanceLine == 0)
                                        nAdvanceLine = 1;
                                    if (this.ColumnNumber2 == 0)
                                        this.ColumnNumber2 = this.ColumnNumber;
                                    if (LineWidth != 0 && nCopies > 1)
                                    {
                                        //nCopies--;
                                        //str4 = str4.PadRight(LineWidth);
                                        str3 = str3.PadRight(LineWidth - this.ColumnNumber2);
                                        str2 = str2.PadRight(LineWidth - this.ColumnNumber);

                                        for (int i = 0; i < nCopies - 1; i++)
                                        {
                                            str2 += PadCol(this.ColumnNumber) + str2.PadRight(LineWidth - this.ColumnNumber);
                                            str3 += PadCol(this.ColumnNumber2) + str3.PadRight(LineWidth - this.ColumnNumber2);
                                        }

                                    }
                                    str = str2 + PrintItem.AdvanceLine(nAdvanceLine) + PadCol(this.ColumnNumber2) + str3;
                                }
                            }

                        }
                    }
                }
                else
                {
                    if (str.Length > this.RightMargin)
                    {

                        int nLength = this.RightMargin - this.ColumnNumber;
                        string str1 = "";
                        if (nLength > 0)
                            str1 = str.Substring(0, this.RightMargin - this.ColumnNumber);
                        else
                            str1 = str;// str.Substring(0, this.RightMargin - this.ColumnNumber);

                        int lastSpaceCharPosition = 0;
                        if (this.Width < str1.Length)
                            lastSpaceCharPosition = str1.LastIndexOf(' ');
                        lastFillCharPosition = str1.LastIndexOf(this.FillChar);

                        if (LineNumber2 != 0 && lastFillCharPosition != -1)
                            lastSpaceCharPosition = -1;
                        else
                            nFillCharsToRemove = str1.Length - lastSpaceCharPosition - 1;

                        if (!this.IsFillToRightMargin)
                        {
                            if (lastSpaceCharPosition > 0)
                            {
                                string str2 = str.Substring(0, lastSpaceCharPosition + 1);
                                int v1 = str2.Length;

                                if (nAdvanceLine == 0)
                                    nAdvanceLine = 1;

                                str = str2 + PrintItem.AdvanceLine(nAdvanceLine) + PadCol(this.ColumnNumber) + str.Substring(lastSpaceCharPosition + 1);
                            }
                        }
                        else
                        {

                            if (lastFillCharPosition != -1)
                            {
                                string str2 = str.Substring(0, lastFillCharPosition + 1);

                                if (nAdvanceLine == 0)
                                    nAdvanceLine = 1;

                                str = str2 + PrintItem.AdvanceLine(nAdvanceLine) + PadCol(this.ColumnNumber) + str.Substring(lastFillCharPosition + 1);

                            }
                            else
                            {
                                string str2 = str;
                                string str3 = "";
                                if (lastSpaceCharPosition > 0)
                                {
                                    str2 = str.Substring(0, lastSpaceCharPosition);
                                    int v1 = str2.Length;
                                    str3 = str.Substring(lastSpaceCharPosition + 1);
                                    str3 = str.Substring(lastSpaceCharPosition + 1, str3.Length - nFillCharsToRemove);
                                    int v2 = str3.Length;
                                }
                                if (nAdvanceLine == 0)
                                    nAdvanceLine = 1;
                                if (LineWidth != 0 && nCopies > 1)
                                {
                                    // nCopies--;
                                    // str4 = str4.PadRight(LineWidth);
                                    str3 = str3.PadRight(LineWidth);
                                    str2 = str2.PadRight(LineWidth);

                                    for (int i = 0; i < nCopies - 1; i++)
                                    {
                                        str2 += PadCol(this.ColumnNumber) + str2.PadRight(LineWidth - (str2.Length + this.ColumnNumber));
                                        str3 += PadCol(this.ColumnNumber2) + str3.PadRight(LineWidth - (str3.Length + this.ColumnNumber2));
                                    }

                                }
                                str = str2 + PrintItem.AdvanceLine(nAdvanceLine) + PadCol(this.ColumnNumber) + str3;
                            }
                        }
                    }
                }
            // System.Windows.Forms.MessageBox.Show(str);
            if (LineWidth != 0 && nCopies > 1 && LinesAdded==1)
            {
                try
                {
                    //nCopies--;
                    //str4 = str4.PadRight(LineWidth);
                    //str3 = str3.PadRight(LineWidth);
                    str = str.PadRight(LineWidth - this.ColumnNumber);

                    for (int i = 0; i < nCopies - 1; i++)
                    {
                        str += PadCol(this.ColumnNumber) + str.PadRight(LineWidth-this.ColumnNumber); // - (str.Length + this.ColumnNumber));
                        //str3 += PadCol(this.ColumnNumber2) + str3.PadRight(LineWidth - (str3.Length + this.ColumnNumber2));
                    }
                }
                catch (Exception err)
                {
                    System.Windows.Forms.MessageBox.Show(err.Message);
                }
            }
            return str;
        }


        public static string PrintGuide(int pageLength, bool IsCompressed=false)
        {
            var rawPrintDummy = string.Empty;
            for (var page = 0; page < 3; page++)
            {
                for (var lineNumber = 0; lineNumber < Convert.ToInt32(pageLength - 1); lineNumber++)
                {
                    rawPrintDummy += Convert.ToString(lineNumber);
                    if (lineNumber == 0)
                    {
                        for (var columnGroup = 0; columnGroup < 7; columnGroup++)
                        {
                            for (var columnNumber = 0; columnNumber <= 9; columnNumber++)
                            {
                                if (columnNumber == 0 && columnGroup == 0)
                                {
                                }
                                else
                                {
                                    rawPrintDummy += Convert.ToString(columnNumber);
                                }
                            }
                        }
                    }
                    else
                    {
                        for (var l = 0; l < 8; l++)
                        {
                            for (var k = 0; k <= 9; k++)
                            {
                                if (k == 0 && l == 0)
                                {
                                }
                                else
                                {
                                    if (k == 0)
                                    {
                                        rawPrintDummy += "|";
                                    }
                                    else
                                    {
                                        if (lineNumber > 9 && k == 1 && l == 0)
                                        {
                                        }
                                        else
                                        {
                                            rawPrintDummy += " ";
                                        }
                                    }
                                }
                            }
                        }
                    }



                    rawPrintDummy += "\r\n";
                }
                rawPrintDummy += LPrinter.PerformFormFeed();
            }
            return rawPrintDummy;
        }

    }

}
