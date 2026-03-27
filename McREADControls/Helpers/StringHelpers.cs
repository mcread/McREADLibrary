using DevExpress.XtraRichEdit.API.Native;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Text.RegularExpressions;
using static DevExpress.XtraTests.SendInputHelper;


namespace Enterprise.Controls.Helpers
{


    public class SeedAnalysis
    {
        public string OriginalSeed { get; set; }
        public string NumericPart { get; set; }
        public int NumericValue { get; set; }
        public string Prefix { get; set; }
        public string Suffix { get; set; }
        public bool HasNumericPart { get; set; }
        public bool LastCharIsNumeric { get; set; }
        public NumericPosition Position { get; set; }
    }

    public enum NumericPosition
    {
        Start,
        Middle,
        End,
        WholeString,
        None
    }

    public static class StringHelpers
    {

        public static SeedAnalysis AnalyzeSeed(string seedString)
        {
            var analysis = new SeedAnalysis
            {
                OriginalSeed = seedString,
                LastCharIsNumeric = !string.IsNullOrEmpty(seedString) &&
                                   char.IsDigit(seedString.Last())
            };

            // Find all numeric sequences
            var matches = Regex.Matches(seedString, @"\d+");

            if (matches.Count == 0)
            {
                analysis.HasNumericPart = false;
                analysis.Position = NumericPosition.None;
                return analysis;
            }

            analysis.HasNumericPart = true;

            // Find the main numeric part (longest sequence)
            var mainMatch = matches.Cast<System.Text.RegularExpressions.Match>()
                .OrderByDescending(m => m.Length)
                .ThenByDescending(m => m.Index)
                .First();

            analysis.NumericPart = mainMatch.Value;
            analysis.NumericValue = int.Parse(analysis.NumericPart);

            int startIdx = mainMatch.Index;
            int endIdx = startIdx + mainMatch.Length;

            analysis.Prefix = seedString.Substring(0, startIdx);
            analysis.Suffix = seedString.Substring(endIdx);

            // Determine position
            if (startIdx == 0 && endIdx == seedString.Length)
                analysis.Position = NumericPosition.WholeString;
            else if (startIdx == 0)
                analysis.Position = NumericPosition.Start;
            else if (endIdx == seedString.Length)
                analysis.Position = NumericPosition.End;
            else
                analysis.Position = NumericPosition.Middle;

            return analysis;
        }

        public static List<string> GenerateSerials(SeedAnalysis analysis, int count = 1, int increment = 1)
        {
            if (!analysis.HasNumericPart)
            {
                return new List<string> { "ERROR: No numeric part found" };
            }

            var serials = new List<string>();
            int baseNumber = analysis.NumericValue;
            int numberLength = analysis.NumericPart.Length;

            for (int i = 0; i < count; i++)
            {
                int newNumber = baseNumber + (i * increment);
                string formattedNumber = newNumber.ToString().PadLeft(numberLength, '0');
                serials.Add($"{analysis.Prefix}{formattedNumber}{analysis.Suffix}");
            }

            return serials;
        }

        public static string GetStringPart(this string sourceText)
        {
            string retVal = string.Empty;
            if (sourceText != string.Empty)
            {
                char[] source = sourceText.ToCharArray();
                int pos = 0;
                for (int i = source.Length - 1; i >= 0; i--)
                {
                    char chr = source[i];
                    if (!Char.IsNumber(chr))
                    {
                        pos = i;
                        break;
                    }
                }
                if (pos > 0)
                    retVal = sourceText.Substring(0, pos + 1);
            }

            return retVal;
        }

        public static System.Text.RegularExpressions.Match GetLastDigits(this string sourceText)
        {
           return Regex.Match(sourceText, @"(\d+)(?!.*\d)"); // Gets last digits           
        }

        public static List<string> GetSerials(this string sourceText, int serialCount)
        {
            List<string> serials = new List<string>();

            var match = Regex.Match(sourceText, @"(\d+)(?!.*\d)"); // Gets last digits

            if (match.Success)
            {
                int startNum = int.Parse(match.Value);
                int digitLength = match.Value.Length; // To preserve leading zeros

                for (int i = 0; i < serialCount; i++)
                {
                    string newNum = (startNum + i).ToString().PadLeft(digitLength, '0');
                    string newSerial = sourceText.Substring(0, match.Index) + newNum;
                    serials.Add(newSerial);
                }
            }

            return serials;
        }


        public static BigInteger GetNumberPart(this string sourceText)
        {

          

            string retVal = string.Empty;
            if (sourceText != string.Empty)
            {
                char[] source = sourceText.ToCharArray();
                int pos = 0;
                bool IsCharPresent = false;
                for (int i = source.Length - 1; i >= 0; i--)
                {
                    char chr = source[i];
                    if (!Char.IsNumber(chr))
                    {
                        IsCharPresent = true;
                        pos = i;
                        break;
                    }
                }

                retVal = sourceText.Substring(pos + (IsCharPresent ? 1 : 0));
            }
            if (retVal == string.Empty)
                return 0;
            else
            {
                try
                {
                    return BigInteger.Parse(retVal);
                }
                catch (Exception err)
                {
                    return 0;
                }
            }         

        }

        public static string GetWordAfter(this string textSource, string preceedingWord, string endingSepratoreText=null)
        {       
            int start, end;
            string theWord;
            start = textSource.IndexOf(preceedingWord) + preceedingWord.Length;
            if (endingSepratoreText != null)
            {
                end = textSource.IndexOf(endingSepratoreText, start);
                if (end > 0)
                    theWord = textSource.Substring(start, end - start);
                else
                    theWord = textSource.Substring(start);

            }
            else
            {
                theWord = textSource.Substring(start);
            }
            return theWord;         
        }
    }
}
