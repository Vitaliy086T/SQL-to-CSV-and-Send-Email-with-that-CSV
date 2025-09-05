using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;

namespace SqlToCsvEmailSender.Utilities
{
    public static class CsvConverter
    {
        public static string ConvertToCsv<T>(IEnumerable<T> data)
        {
            var result = new StringBuilder();

            if (!data.Any())
                return string.Empty;

            var first = data.First();

            // Handle dynamic
            if (first is IDictionary<string, object> dict)
            {
                var headers = dict.Keys.ToList();
                result.AppendLine(string.Join(",", headers.Select(EscapeCsvField)));

                foreach (IDictionary<string, object> row in data)
                {
                    var values = headers.Select(h => EscapeCsvField(row[h]?.ToString() ?? ""));
                    result.AppendLine(string.Join(",", values));
                }
            }
            else
            {
                var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var header = string.Join(",", properties.Select(p => EscapeCsvField(p.Name)));
                result.AppendLine(header);

                foreach (var item in data)
                {
                    var row = string.Join(",", properties.Select(p =>
                        EscapeCsvField(p.GetValue(item)?.ToString() ?? "")));
                    result.AppendLine(row);
                }
            }

            return result.ToString();
        }

        private static string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "\"\"";

            bool mustQuote = field.Contains(",") || field.Contains("\"") || field.Contains("\n") || field.Contains("\r");
            if (mustQuote)
            {
                field = field.Replace("\"", "\"\"");
                return $"\"{field}\"";
            }

            return field;
        }

        public static byte[] ConvertToCsvBytes<T>(IEnumerable<T> data)
        {
            var csvContent = ConvertToCsv(data);
            return Encoding.UTF8.GetBytes(csvContent);
        }
    }
}