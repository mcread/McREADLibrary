using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace McREAD.Utilities.Helpers
{
  
    public enum NumericBase
    {
        Decimal,     // Base 10: 0-9
        Hexadecimal, // Base 16: 0-9, A-F (case-insensitive)
        AutoDetect   // Auto-detect based on content
    }

    public enum SelectionMode
    {
        Leftmost,
        Rightmost,
        Longest,
        Shortest,
        LargestValue,
        SmallestValue
    }

    public class UniversalSerialGenerator
    {
        public class SeedAnalysis
        {
            public string OriginalSeed { get; set; }
            public string NumericPart { get; set; }
            public string CleanNumericPart { get; set; } // Without 0x prefix
            public long NumericValue { get; set; }
            public string Prefix { get; set; }
            public string Suffix { get; set; }
            public bool HasNumericPart { get; set; }
            public bool LastCharIsNumeric { get; set; }
            public int NumericIndex { get; set; }
            public NumericBase DetectedBase { get; set; }
            public bool HasHexPrefix { get; set; }
            public List<NumberMatch> AllNumberMatches { get; set; }
        }

        public class NumberMatch
        {
            public string Value { get; set; }
            public int Index { get; set; }
            public int Length { get; set; }
            public NumericBase NumberBase { get; set; }
            public long NumericValue { get; set; }
            public bool HasPrefix { get; set; }
        }

        public static SeedAnalysis AnalyzeSeed(
            string seedString,
            SelectionMode mode = SelectionMode.Leftmost,
            NumericBase preferredBase = NumericBase.AutoDetect)
        {
            var analysis = new SeedAnalysis
            {
                OriginalSeed = seedString,
                AllNumberMatches = new List<NumberMatch>()
            };

            // Check last character
            analysis.LastCharIsNumeric = seedString.Length > 0 &&
                                       (char.IsDigit(seedString[seedString.Length - 1]) ||
                                        IsHexChar(seedString[seedString.Length - 1]));

            // Find all number sequences (decimal and hexadecimal)
            analysis.AllNumberMatches = FindAllNumbers(seedString, preferredBase);

            if (analysis.AllNumberMatches.Count == 0)
            {
                analysis.HasNumericPart = false;
                return analysis;
            }

            analysis.HasNumericPart = true;

            // Select number based on mode
            var selectedMatch = SelectNumberByMode(analysis.AllNumberMatches, mode);

            analysis.NumericPart = selectedMatch.Value;
            analysis.CleanNumericPart = selectedMatch.HasPrefix ?
                selectedMatch.Value.Substring(2) : selectedMatch.Value;
            analysis.NumericValue = selectedMatch.NumericValue;
            analysis.NumericIndex = selectedMatch.Index;
            analysis.DetectedBase = selectedMatch.NumberBase;
            analysis.HasHexPrefix = selectedMatch.HasPrefix;

            int startIdx = selectedMatch.Index;
            int endIdx = startIdx + selectedMatch.Length;

            analysis.Prefix = seedString.Substring(0, startIdx);
            analysis.Suffix = seedString.Substring(endIdx);

            return analysis;
        }

        private static List<NumberMatch> FindAllNumbers(string input, NumericBase preferredBase)
        {
            var matches = new List<NumberMatch>();

            // Pattern to find: 
            // 1. Hexadecimal with 0x/0X prefix: 0x[0-9A-Fa-f]+
            // 2. Decimal numbers: \d+
            // 3. Hexadecimal without prefix but with hex chars: [0-9A-Fa-f]+ (must contain A-F)

            int index = 0;
            while (index < input.Length)
            {
                // Check for hex with prefix
                if (index + 2 <= input.Length &&
                    (input[index] == '0' && (input[index + 1] == 'x' || input[index + 1] == 'X')))
                {
                    int start = index + 2;
                    int end = start;

                    // Find hex digits
                    while (end < input.Length && IsHexChar(input[end]))
                    {
                        end++;
                    }

                    if (end > start)  // Found valid hex number
                    {
                        string hexValue = input.Substring(start, end - start);
                        try
                        {
                            long value = Convert.ToInt64(hexValue, 16);
                            matches.Add(new NumberMatch
                            {
                                Value = input.Substring(index, end - index),
                                Index = index,
                                Length = end - index,
                                NumberBase = NumericBase.Hexadecimal,
                                NumericValue = value,
                                HasPrefix = true
                            });
                            index = end;
                            continue;
                        }
                        catch { /* Invalid hex, continue */ }
                    }
                }

                // Check for decimal or hex without prefix
                if (IsHexChar(input[index]) && char.IsLetterOrDigit(input[index]))
                {
                    int start = index;
                    int end = start;
                    bool hasHexChars = false;

                    while (end < input.Length && IsHexChar(input[end]))
                    {
                        if (IsHexLetter(input[end])) hasHexChars = true;
                        end++;
                    }

                    if (end > start)
                    {
                        string numberStr = input.Substring(start, end - start);

                        // Determine if it's hex or decimal
                        if (hasHexChars || preferredBase == NumericBase.Hexadecimal)
                        {
                            // Try to parse as hex
                            try
                            {
                                long value = Convert.ToInt64(numberStr, 20);
                                var numBase = NumericBase.Hexadecimal;
                                matches.Add(new NumberMatch
                                {
                                    Value = numberStr,
                                    Index = start,
                                    Length = end - start,
                                    NumberBase = numBase,
                                    NumericValue = value,
                                    HasPrefix = false
                                });
                            }
                            catch
                            {
                                // Try as decimal
                                if (long.TryParse(numberStr, out long decimalValue))
                                {
                                    var numBase = NumericBase.Decimal;
                                    matches.Add(new NumberMatch
                                    {
                                        Value = numberStr,
                                        Index = start,
                                        Length = end - start,
                                        NumberBase = numBase,
                                        NumericValue = decimalValue,
                                        HasPrefix = false
                                    });
                                }
                            }
                        }
                        else if (long.TryParse(numberStr, out long decimalValue))
                        {
                            // Pure decimal
                            matches.Add(new NumberMatch
                            {
                                Value = numberStr,
                                Index = start,
                                Length = end - start,
                                NumberBase = NumericBase.Decimal,
                                NumericValue = decimalValue,
                                HasPrefix = false
                            });
                        }

                        index = end;
                        continue;
                    }
                }

                index++;
            }

            return matches;
        }

        private static NumberMatch SelectNumberByMode(List<NumberMatch> matches, SelectionMode mode)
        {
            switch (mode)
            {
                case SelectionMode.Leftmost:
                    return matches.OrderBy(m => m.Index).First();
                case SelectionMode.Rightmost:
                    return matches.OrderByDescending(m => m.Index).First();
                case SelectionMode.Longest:
                    return matches.OrderByDescending(m => m.Length)
                                 .ThenBy(m => m.Index).First();
                case SelectionMode.Shortest:
                    return matches.OrderBy(m => m.Length)
                                 .ThenBy(m => m.Index).First();
                case SelectionMode.LargestValue:
                    return matches.OrderByDescending(m => m.NumericValue)
                                 .ThenBy(m => m.Index).First();
                case SelectionMode.SmallestValue:
                    return matches.OrderBy(m => m.NumericValue)
                                 .ThenBy(m => m.Index).First();
                default:
                    return matches.OrderBy(m => m.Index).First();
            }
        }

        public static List<string> GenerateSerials(
            SeedAnalysis analysis,
            int count = 10,
            int increment = 1,
            bool preserveCase = true,
            bool preserveOtherNumbers = true)
        {
            if (!analysis.HasNumericPart)
            {
                return new List<string> { "ERROR: No numeric part found" };
            }

            var serials = new List<string>();
            long baseNumber = analysis.NumericValue;
            int numberLength = analysis.CleanNumericPart.Length;

            for (int i = 0; i < count; i++)
            {
                long newNumber = baseNumber + (i * increment);

                // Format based on numeric base
                string formattedNumber;
                if (analysis.DetectedBase == NumericBase.Hexadecimal)
                {
                    formattedNumber = FormatHexNumber(newNumber, numberLength,
                        analysis.HasHexPrefix, preserveCase, analysis.CleanNumericPart);
                }
                else
                {
                    formattedNumber = newNumber.ToString().PadLeft(numberLength, '0');
                }

                // Add prefix if needed
                if (analysis.DetectedBase == NumericBase.Hexadecimal && analysis.HasHexPrefix)
                {
                    formattedNumber = "0x" + formattedNumber;
                }

                // Construct serial
                string serial;
                if (preserveOtherNumbers && analysis.AllNumberMatches.Count > 1)
                {
                    // Replace only the selected number
                    serial = analysis.OriginalSeed.Remove(analysis.NumericIndex, analysis.NumericPart.Length)
                                     .Insert(analysis.NumericIndex, formattedNumber);
                }
                else
                {
                    // Simple reconstruction
                    serial = analysis.Prefix + formattedNumber + analysis.Suffix;
                }

                serials.Add(serial);
            }

            return serials;
        }

        private static string FormatHexNumber(
            long number,
            int minLength,
            bool hadPrefix,
            bool preserveCase,
            string original)
        {
            string hex = number.ToString("X"); // Uppercase

            // Preserve original case preference
            if (preserveCase && !string.IsNullOrEmpty(original))
            {
                bool originalWasLower = original.Any(c => char.IsLetter(c) && char.IsLower(c));
                if (originalWasLower)
                {
                    hex = hex.ToLowerInvariant();
                }
            }

            // Maintain minimum length (padding with zeros)
            if (hex.Length < minLength)
            {
                hex = hex.PadLeft(minLength, '0');
            }

            return hex;
        }

        private static bool IsHexChar(char c)
        {
            return (c >= '0' && c <= '9') ||
                   (c >= 'A' && c <= 'F') ||
                   (c >= 'a' && c <= 'f');
        }

        private static bool IsHexLetter(char c)
        {
            return (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
        }

        public static NumericBase DetectBaseFromString(string numberStr)
        {
            if (numberStr.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                return NumericBase.Hexadecimal;

            if (numberStr.Any(c => (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f')))
                return NumericBase.Hexadecimal;

            return NumericBase.Decimal;
        }
    }


    public class EnhancedSerialGenerator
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
            var mainMatch = matches.Cast<Match>()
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



        public static void GenerateAndDisplay(string seedString, int count = 10)
        {
            Console.WriteLine($"\n{'='.Repeat(60)}");
            Console.WriteLine($"SEED STRING: {seedString}");
            Console.WriteLine($"{'='.Repeat(60)}");

            var analysis = AnalyzeSeed(seedString);

            Console.WriteLine($"Analysis Results:");
            Console.WriteLine($"  • Has numeric part: {analysis.HasNumericPart}");
            if (analysis.HasNumericPart)
            {
                Console.WriteLine($"  • Numeric part: {analysis.NumericPart} (value: {analysis.NumericValue})");
                Console.WriteLine($"  • Position: {analysis.Position}");
                Console.WriteLine($"  • Prefix: '{analysis.Prefix}'");
                Console.WriteLine($"  • Suffix: '{analysis.Suffix}'");
            }
            Console.WriteLine($"  • Last character is numeric: {analysis.LastCharIsNumeric}");

            if (analysis.HasNumericPart)
            {
                var serials = GenerateSerials(analysis, count);
                Console.WriteLine($"\nGenerated {serials.Count} serial numbers:");
                for (int i = 0; i < serials.Count; i++)
                {
                    Console.WriteLine($"  {i + 1,3}. {serials[i]}");
                }
            }
        }
    }

    // Extension method for string repetition
    public static class StringExtensions
    {
        public static string Repeat(this char c, int count)
        {
            return new string(c, count);
        }
    }

}
