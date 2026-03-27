using DevExpress.Xpo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Enterprise.Types.Generated.XPO.HelperClasses
{
    public static class IDUpdateRetrieveExtensions
    {
        public static XPCustomObject UpdateIDWithValue(
       this XPCustomObject obj,
       string IDField,
       int? id,
       decimal value = 0,
       bool isRemove = false)
        {
            if (id == null) return obj;

            // Get current value using reflection
            var property = obj.GetType().GetProperty(IDField);
            if (property == null) return obj;

            var currentValue = property.GetValue(obj) as string;

            // Parse and update
            var iDPairs = IDUpdateRetrieveExtensions.ParseID_Data(currentValue);

            if (isRemove)
            {
                iDPairs.Remove(id.Value);
            }
            else
            {
                iDPairs[id.Value] = value;
            }

            // Set new value
            var newValue = IDUpdateRetrieveExtensions.RebuildLiquidationString(iDPairs);
            property.SetValue(obj, newValue);

            // Save
            obj.Session.Save(obj);
            obj.Reload();
            return obj;
        }

        public static Dictionary<int, decimal> GetIDPairs
            (this XPObject obj, string iDField)
        {
            var property = obj.GetType().GetProperty(iDField);
            if (property == null) return new Dictionary<int, decimal>();

            var currentValue = property.GetValue(obj) as string;
            return IDUpdateRetrieveExtensions.ParseID_Data(currentValue);
        }

        // Generic method to parse liquidation data from any object
        public static Dictionary<int, decimal> ParseID_Data(string iDData)
        {
            var result = new Dictionary<int, decimal>();

            if (string.IsNullOrEmpty(iDData))
                return result;

            var pairs = iDData.Split(',');

            foreach (var pair in pairs)
            {
                if (string.IsNullOrEmpty(pair)) continue;

                var parts = pair.Split(':');

                if (parts.Length == 2)
                {
                    // New format: "ID:Amount"
                    if (int.TryParse(parts[0], out int id) && decimal.TryParse(parts[1], out decimal amount))
                    {
                        result[id] = amount;
                    }
                }
                else if (parts.Length == 1)
                {
                    // Old format: Just ID
                    if (int.TryParse(parts[0], out int id))
                    {
                        result[id] = 0; // Default amount for old entries
                    }
                }
            }

            return result;
        }

        // Generic method to rebuild liquidation string
        public static string RebuildLiquidationString(Dictionary<int, decimal> pairs)
        {
            if (pairs == null || !pairs.Any())
                return null;

            return string.Join(",", pairs.Select(p => $"{p.Key}:{p.Value}"));
        }

        // Generic method to check if uses old format
        public static bool UsesOldFormat(string iD_Data)
        {
            return !string.IsNullOrEmpty(iD_Data) && !iD_Data.Contains(":");
        }

        // Generic method to migrate to new format
        public static string MigrateToNewFormat(string iD_Data, decimal defaultValue = 0)
        {
            if (string.IsNullOrEmpty(iD_Data))
                return iD_Data;

            if (!UsesOldFormat(iD_Data))
                return iD_Data; // Already in new format

            var ids = iD_Data.Split(',')
                .Where(id => !string.IsNullOrEmpty(id))
                .Select(id => int.Parse(id))
                .ToList();

            var pairs = ids.ToDictionary(id => id, id => defaultValue);

            return RebuildLiquidationString(pairs);
        }

        public static int[] GetIDsOnly(this XPCustomObject obj,string iDField)
        {
            var property = obj.GetType().GetProperty(iDField);
            if (property == null) return new int[0];

            var currentValue = property.GetValue(obj) as string;

            if (string.IsNullOrWhiteSpace(currentValue))
                return new int[0];

            return currentValue.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(part =>
                {
                    // Handle each part that might be in format "123:45.89" or just "123"
                    var idPart = part.Contains(':')
                        ? part.Split(':')[0].Trim()
                        : part.Trim();

                    if (int.TryParse(idPart, out int id))
                        return id;

                    // Log or handle parsing failure
                    return 0; // or throw exception based on your needs
                })
                .Where(id => id > 0) // Filter out failed parses
                .ToArray();
        }


        //public static int[] GetIDsOnly(this string value)
        //{
        //    if (string.IsNullOrWhiteSpace(value))
        //        return new int[0];

        //    return value.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
        //        .Select(part => part.Trim()) // Add this line to trim spaces
        //        .Select(part =>
        //        {
        //            // Handle each part that might be in format "123:45.89" or just "123"
        //            var idPart = part.Contains(':')
        //                ? part.Split(':')[0].Trim()
        //                : part;

        //            if (int.TryParse(idPart, out int id))
        //                return id;

        //            // Log or handle parsing failure
        //            return 0; // or throw exception based on your needs
        //        })
        //        .Where(id => id > 0)
        //        .ToArray();
        //}



    }
}
