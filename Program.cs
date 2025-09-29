using PersonalFinanceHelper.Core;
using PersonalFinanceHelper.Modules;
using System;
using System.Collections.Generic;

namespace PersonalFinanceHelper
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Personal Finance Helper";
            Console.WriteLine("=== Personal Finance Helper ===\n");

            // Инициализация менеджера и модулей
            FinanceManager manager = new FinanceManager();
            List<IFinanceModule> modules = new List<IFinanceModule>
            {
                new InputModule(),
                new ReportModule(),
                new AnalysisModule()
            };

            bool isRunning = true;

            while (isRunning)
            {
                try
                {
                    // Отображение меню
                    Console.WriteLine("\nГлавное меню:");
                    for (int i = 0; i < modules.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {modules[i].Name}");
                    }
                    Console.WriteLine($"{modules.Count + 1}. Выход");

                    Console.Write("\nВыберите действие: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out int choice))
                    {
                        if (choice >= 1 && choice <= modules.Count)
                        {
                            // Запуск выбранного модуля
                            var selectedModule = modules[choice - 1];
                            Console.Clear();
                            Console.WriteLine($"=== {selectedModule.Name} ===");
                            selectedModule.Execute(manager);
                        }
                        else if (choice == modules.Count + 1)
                        {
                            isRunning = false;
                            Console.WriteLine("\nДо свидания! Данные будут потеряны после закрытия программы.");
                        }
                        else
                        {
                            Console.WriteLine("Неверный выбор! Попробуйте снова.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Неверный ввод! Введите число.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Произошла ошибка: {ex.Message}");
                }
            }
        }
    }
}