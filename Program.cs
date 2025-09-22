using System.Diagnostics;
using Newtonsoft.Json;

namespace ReflectionHomework
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Рефлексия и её применение ===\n");

            const int iterations = 100000;
            var obj = F.Get();

            // Замер времени сериализации Reflection CSV
            var swReflectionSerialize = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                CsvSerializer.Serialize(obj);
            }
            swReflectionSerialize.Stop();

            // Замер времени десериализации Reflection CSV
            string csvString = CsvSerializer.Serialize(obj);
            var swReflectionDeserialize = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                CsvSerializer.Deserialize<F>(csvString);
            }
            swReflectionDeserialize.Stop();

            // Замер времени сериализации Newtonsoft.Json
            var swJsonSerialize = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                JsonConvert.SerializeObject(obj);
            }
            swJsonSerialize.Stop();

            // Замер времени десериализации Newtonsoft.Json
            string jsonString = JsonConvert.SerializeObject(obj);
            var swJsonDeserialize = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                JsonConvert.DeserializeObject<F>(jsonString);
            }
            swJsonDeserialize.Stop();

            // Замер времени ВЫВОДА В КОНСОЛЬ
            var swConsole = Stopwatch.StartNew();
            for (int i = 0; i < iterations; i++)
            {
                Console.Write("\r");
            }
            swConsole.Stop();

            Console.WriteLine("\n=== ОТЧЕТ ПО ЗАДАНИЮ ===\n");

            Console.WriteLine("Сериализуемый класс: class F { int i1, i2, i3, i4, i5;}\n");

            Console.WriteLine("код сериализации-десериализации: Реализован в классе CsvSerializer с использованием Reflection\n");

            Console.WriteLine($"количество замеров: {iterations} итераций\n");

            Console.WriteLine("мой рефлекшен:");
            Console.WriteLine($"Время на сериализацию = {swReflectionSerialize.ElapsedMilliseconds} мс");
            Console.WriteLine($"Время на десериализацию = {swReflectionDeserialize.ElapsedMilliseconds} мс\n");

            Console.WriteLine("стандартный механизм (NewtonsoftJson):");
            Console.WriteLine($"Время на сериализацию = {swJsonSerialize.ElapsedMilliseconds} мс");
            Console.WriteLine($"Время на десериализацию = {swJsonDeserialize.ElapsedMilliseconds} мс\n");

            Console.WriteLine($"Дополнительно: Время на вывод в консоль ({iterations} итераций) = {swConsole.ElapsedMilliseconds} мс\n");

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

public class F
{
    public int i1, i2, i3, i4, i5;

    public static F Get() => new F() { i1 = 1, i2 = 2, i3 = 3, i4 = 4, i5 = 5 };
}