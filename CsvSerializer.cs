using System.Globalization;
using System.Reflection;

public static class CsvSerializer
{
    public static string Serialize<T>(T obj)
    {
        var fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance);
        var values = fields.Select(f => f.GetValue(obj)?.ToString() ?? "");
        return string.Join(",", values);
    }

    public static T Deserialize<T>(string csv) where T : new()
    {
        var values = csv.Split(',');
        var fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance);

        if (values.Length != fields.Length)
        {
            throw new ArgumentException("Количество значений в CSV не соответствует количеству полей в классе");
        }

        var obj = new T();

        for (int i = 0; i < fields.Length; i++)
        {
            var field = fields[i];
            var value = values[i];

            if (string.IsNullOrEmpty(value))
            {
                continue;
            }

            // Преобразование строки в соответствующий тип поля
            object convertedValue = Convert.ChangeType(value, field.FieldType, CultureInfo.InvariantCulture);
            field.SetValue(obj, convertedValue);
        }

        return obj;
    }
}