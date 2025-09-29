using PersonalFinanceHelper.Core;
using System;
using System.Collections.Generic;

namespace PersonalFinanceHelper.Modules
{
    public class AnalysisModule : IFinanceModule
    {
        public string Name => "Анализ финансов";

        public void Execute(FinanceManager manager)
        {
            Console.WriteLine("\n--- Анализ финансов ---");

            decimal balance = manager.CalculateBalance();
            Console.WriteLine($"Общий баланс: {balance} руб.");

            var categorySummary = manager.GetCategorySummary();

            if (categorySummary.Count == 0)
            {
                Console.WriteLine("Нет данных для анализа.");
                return;
            }

            Console.WriteLine("\nСтатистика по категориям:");
            Console.WriteLine($"{"Категория",-20} {"Сумма",-10}");
            Console.WriteLine(new string('-', 35));

            foreach (var category in categorySummary)
            {
                string amountDisplay = category.Value.ToString("+0.00;-0.00");
                string symbol = category.Value >= 0 ? "[+]" : "[-]";
                Console.WriteLine($"{symbol} {category.Key,-18} {amountDisplay,-10} руб.");
            }
        }
    }
}