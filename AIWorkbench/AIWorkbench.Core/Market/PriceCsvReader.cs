#region © 2026 Joe Arrowood (JoeWare)
//
// All rights reserved. Reproduction or transmission in whole or in part, in
// any form or by any means, electronic, mechanical, or otherwise, is prohibited
// without the prior written consent of the copyright owner.
//
#endregion

using System.Globalization;
using System.Text;

namespace AIWorkbench.Core.Market
{
    // ----------------------------------------------------
    /// <summary>
    ///     Reads daily stock prices from the CSV files that price websites
    ///     and brokers produce.
    /// </summary>

    public class PriceCsvReader : IPriceCsvReader
    {
        private static readonly string[] _dateFormats = ["yyyy-MM-dd", "M/d/yyyy", "yyyy/M/d", "yyyyMMdd"];
        private static readonly string[] _required = ["date", "open", "high", "low", "close", "volume"];

        // ------------------------------------------------
        /// <summary>
        ///     Reads the days, oldest first.
        /// </summary>

        public IReadOnlyList<PriceBar> Read(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);

            using var reader = new StreamReader(stream, Encoding.UTF8, true, 1024, true);

            var lineNumber = 0;
            var header = NextLine(reader, ref lineNumber);

            if(header == null)
            {
                throw new InvalidDataException("The file is empty.");
            }

            var columns = FindColumns(header);
            var widest = columns.Values.Max();
            var retVal = new List<PriceBar>();

            while(NextLine(reader, ref lineNumber) is { } line)
            {
                var fields = SplitLine(line);

                if(fields.Count <= widest)
                {
                    throw new InvalidDataException($"Line {lineNumber}: expected at least {widest + 1} columns but found {fields.Count}.");
                }

                retVal.Add(ReadBar(fields, columns, lineNumber));
            }

            retVal.Sort((a, b) => a.Date.CompareTo(b.Date));

            for(var i = 1; i < retVal.Count; i++)
            {
                if(retVal[i].Date == retVal[i - 1].Date)
                {
                    throw new InvalidDataException($"The date {retVal[i].Date:yyyy-MM-dd} appears more than once.");
                }
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Returns the next line that is not blank, or null at the end.
        /// </summary>

        private static string? NextLine(StreamReader reader, ref int lineNumber)
        {
            while(reader.ReadLine() is { } line)
            {
                lineNumber++;

                if(line.Trim().Length > 0)
                {
                    return line;
                }
            }

            return null;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Works out which column holds which value, from the header line.
        /// </summary>

        private static Dictionary<string, int> FindColumns(string header)
        {
            var retVal = new Dictionary<string, int>();
            var names = SplitLine(header);

            for(var i = 0; i < names.Count; i++)
            {
                var name = names[i].ToLowerInvariant();

                if(name == "close/last")
                {
                    name = "close";
                }

                retVal.TryAdd(name, i);
            }

            var missing = _required.Where(r => !retVal.ContainsKey(r)).ToList();

            if(missing.Count > 0)
            {
                throw new InvalidDataException($"The header is missing these columns: {string.Join(", ", missing)}.");
            }

            return _required.ToDictionary(r => r, r => retVal[r]);
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reads one day from a line's fields.
        /// </summary>

        private static PriceBar ReadBar(List<string> fields, Dictionary<string, int> columns, int lineNumber)
        {
            var dateText = fields[columns["date"]];

            if(!DateOnly.TryParseExact(dateText, _dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                throw new InvalidDataException($"Line {lineNumber}: '{dateText}' is not a date I can read.");
            }

            var open = ReadNumber(fields, columns, "open", lineNumber);
            var high = ReadNumber(fields, columns, "high", lineNumber);
            var low = ReadNumber(fields, columns, "low", lineNumber);
            var close = ReadNumber(fields, columns, "close", lineNumber);
            var volume = ReadNumber(fields, columns, "volume", lineNumber);

            try
            {
                return new PriceBar(date, open, high, low, close, volume);
            }
            catch(ArgumentException ex)
            {
                throw new InvalidDataException($"Line {lineNumber}: {ex.Message}", ex);
            }
        }

        // ------------------------------------------------
        /// <summary>
        ///     Reads a number, ignoring any dollar sign and thousands commas.
        /// </summary>

        private static double ReadNumber(List<string> fields, Dictionary<string, int> columns, string column, int lineNumber)
        {
            var text = fields[columns[column]];
            var cleaned = text.Replace("$", "").Replace(",", "").Trim();

            if(!double.TryParse(cleaned, NumberStyles.Float, CultureInfo.InvariantCulture, out var retVal))
            {
                throw new InvalidDataException($"Line {lineNumber}: '{text}' is not a number in the {column} column.");
            }

            return retVal;
        }

        // ------------------------------------------------
        /// <summary>
        ///     Splits a line at its commas. A comma inside double quotes does
        ///     not split, and two quotes in a row inside quotes mean one quote.
        /// </summary>

        private static List<string> SplitLine(string line)
        {
            var retVal = new List<string>();
            var current = new StringBuilder();
            var quoted = false;

            for(var i = 0; i < line.Length; i++)
            {
                var c = line[i];

                if(c == '"' && quoted && i + 1 < line.Length && line[i + 1] == '"')
                {
                    current.Append('"');

                    i++;
                }
                else if(c == '"')
                {
                    quoted = !quoted;
                }
                else if(c == ',' && !quoted)
                {
                    retVal.Add(current.ToString().Trim());

                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            retVal.Add(current.ToString().Trim());

            return retVal;
        }
    }
}
