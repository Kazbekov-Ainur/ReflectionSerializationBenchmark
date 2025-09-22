using System.Globalization;
using System.Reflection;
using System.Text;

namespace ReflectionHomework
{
    /// <summary>
    /// Простой CSV-сериализатор/десериализатор с использованием Reflection.
    /// </summary>
    public static class CsvSerializer
    {
        /// <summary>
        /// Сериализует объект в строку CSV.
        /// </summary>
        /// <param name="obj">Объект для сериализации</param>
        /// <returns>Строка в формате CSV</returns>
        public static string Serialize(object obj)
        {
            if (obj == null) return string.Empty;

            var type = obj.GetType();
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                            .Where(f => !f.IsLiteral && !f.IsInitOnly)
                            .ToArray();

            var values = fields.Select(f =>
            {
                var value = f.GetValue(obj);
                return EscapeCsvValue(value?.ToString() ?? "");
            });

            return string.Join(",", values);
        }

        /// <summary>
        /// Десериализует строку CSV в объект указанного типа.
        /// </summary>
        /// <typeparam name="T">Тип объекта</typeparam>
        /// <param name="csv">Строка CSV</param>
        /// <returns>Экземпляр объекта</returns>
        public static T Deserialize<T>(string csv) where T : new()
        {
            if (string.IsNullOrWhiteSpace(csv))
                return new T();

            var parts = ParseCsvLine(csv);
            var obj = new T();
            var type = typeof(T);
            var fields = type.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
                            .Where(f => !f.IsLiteral && !f.IsInitOnly)
                            .ToArray();

            for (int i = 0; i < Math.Min(fields.Length, parts.Length); i++)
            {
                var field = fields[i];
                var value = parts[i];

                if (string.IsNullOrEmpty(value) && field.FieldType.IsValueType && Nullable.GetUnderlyingType(field.FieldType) == null)
                    continue;

                try
                {
                    object convertedValue = Convert.ChangeType(value, field.FieldType, CultureInfo.InvariantCulture);
                    field.SetValue(obj, convertedValue);
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException($"Не удалось преобразовать значение '{value}' к типу {field.FieldType.Name} для поля {field.Name}", ex);
                }
            }

            return obj;
        }

        /// <summary>
        /// Парсит строку CSV с учетом кавычек и экранирования.
        /// </summary>
        private static string[] ParseCsvLine(string line)
        {
            var result = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    result.Add(sb.ToString());
                    sb.Clear();
                }
                else
                {
                    sb.Append(c);
                }
            }

            result.Add(sb.ToString());
            return result.ToArray();
        }

        /// <summary>
        /// Экранирует значение для корректного сохранения в CSV.
        /// </summary>
        private static string EscapeCsvValue(string value)
        {
            if (string.IsNullOrEmpty(value))
                return "";

            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
    }
}