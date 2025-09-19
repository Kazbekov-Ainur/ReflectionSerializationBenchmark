using System.Diagnostics;
using Newtonsoft.Json;

class Program
{
    static void Main(string[] args)
    {
        // Тестирование сериализации
        TestSerialization();

        // Тестирование десериализации
        TestDeserialization();

        // Сравнение с JSON сериализацией
        CompareWithJson();

        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }

    static void TestSerialization()
    {
        Console.WriteLine("=== ТЕСТ СЕРИАЛИЗАЦИИ ===");

        var obj = F.Get();
        int iterations = 100000;

        // Замер времени сериализации
        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            CsvSerializer.Serialize(obj);
        }
        stopwatch.Stop();

        string csv = CsvSerializer.Serialize(obj);
        Console.WriteLine($"Сериализованная строка: {csv}");
        Console.WriteLine($"Время на сериализацию ({iterations} итераций): {stopwatch.ElapsedMilliseconds} мс");
    }

    static void TestDeserialization()
    {
        Console.WriteLine("\n=== ТЕСТ ДЕСЕРИАЛИЗАЦИИ ===");

        string csv = "1,2,3,4,5";
        int iterations = 100000;

        // Замер времени десериализации
        var stopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            CsvSerializer.Deserialize<F>(csv);
        }
        stopwatch.Stop();

        var obj = CsvSerializer.Deserialize<F>(csv);
        Console.WriteLine($"Десериализованный объект: i1={obj.i1}, i2={obj.i2}, i3={obj.i3}, i4={obj.i4}, i5={obj.i5}");
        Console.WriteLine($"Время на десериализацию ({iterations} итераций): {stopwatch.ElapsedMilliseconds} мс");
    }

    static void CompareWithJson()
    {
        Console.WriteLine("\n=== СРАВНЕНИЕ С JSON СЕРИАЛИЗАЦИЕЙ ===");

        var obj = F.Get();
        int iterations = 100000;

        // Замер времени CSV сериализации
        var csvStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            CsvSerializer.Serialize(obj);
        }
        csvStopwatch.Stop();

        // Замер времени JSON сериализации
        var jsonStopwatch = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            JsonConvert.SerializeObject(obj);
        }
        jsonStopwatch.Stop();

        Console.WriteLine($"CSV сериализация ({iterations} итераций): {csvStopwatch.ElapsedMilliseconds} мс");
        Console.WriteLine($"JSON сериализация ({iterations} итераций): {jsonStopwatch.ElapsedMilliseconds} мс");
        Console.WriteLine($"Разница: {jsonStopwatch.ElapsedMilliseconds - csvStopwatch.ElapsedMilliseconds} мс");
    }
}

public class F
{
    public int i1, i2, i3, i4, i5;

    public static F Get() => new F() { i1 = 1, i2 = 2, i3 = 3, i4 = 4, i5 = 5 };
}