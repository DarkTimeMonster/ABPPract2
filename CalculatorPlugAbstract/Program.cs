using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using AbstractPluginsLib;

namespace CalculatorPlugAbstract
{
    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Загрузка плагинов...");
            var assembly = Assembly.Load("AbstractPluginsLib");
            var pluginTypes = assembly.GetTypes()
                .Where(t => typeof(MathOperationBase).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract);

            var plugins = new List<MathOperationBase>();
            foreach (var type in pluginTypes)
            {
                plugins.Add((MathOperationBase)Activator.CreateInstance(type)!);
            }

            Console.WriteLine($"Загружено плагинов: {plugins.Count}");
            List<string> history = new List<string>();

            while (true)
            {
                Console.WriteLine("\n=== Калькулятор на Абстрактных Классах ===");
                Console.WriteLine("Доступные операции:");
                for (int i = 0; i < plugins.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {plugins[i].Name} ({plugins[i].Symbol})");
                }
                Console.WriteLine("H. История");
                Console.WriteLine("Q. Выход");
                Console.Write("Выберите действие: ");
                
                string? choice = Console.ReadLine()?.ToUpper();
                if (choice == "Q" || string.IsNullOrEmpty(choice)) break;
                if (choice == "H")
                {
                    Console.WriteLine("\nИстория вычислений:");
                    foreach (var record in history) Console.WriteLine(record);
                    continue;
                }

                if (int.TryParse(choice, out int opIndex) && opIndex > 0 && opIndex <= plugins.Count)
                {
                    var plugin = plugins[opIndex - 1];
                    Console.Write("Введите первое число (a): ");
                    if (!double.TryParse(Console.ReadLine(), out double a)) continue;
                    Console.Write("Введите второе число (b): ");
                    if (!double.TryParse(Console.ReadLine(), out double b)) continue;

                    try
                    {
                        double result = plugin.Execute(a, b);
                        string record = $"{a} {plugin.Symbol} {b} = {result}";
                        Console.WriteLine($"Результат: {record}");
                        history.Add(record);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                }
                else
                {
                    Console.WriteLine("Неверный выбор.");
                }
            }
        }
    }
}
