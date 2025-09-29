using PersonalFinanceHelper.Core;
using PersonalFinanceHelper.Models;
using System;
using System.Collections.Generic;

namespace PersonalFinanceHelper.Modules
{
    public class ReportModule : IFinanceModule
    {
        public string Name => "Просмотр отчета по операциям";

        public void Execute(FinanceManager manager)
        {
            Console.WriteLine("\n--- Отчет по всем операциям ---");

            var records = manager.GetAllRecords();

            if (records.Count == 0)
            {
                Console.WriteLine("Операций не найдено.");
                return;
            }

            Console.WriteLine($"{"Дата",-12} {"Тип",-8} {"Категория",-15} {"Сумма",-10} {"Описание"}");
            Console.WriteLine(new string('-', 60));

            foreach (var record in records)
            {
                string typeSymbol = record.Type == "Income" ? "+" : "-";
                string formattedDate = record.Date.ToString("dd.MM.yyyy");

                Console.WriteLine($"{formattedDate,-12} {typeSymbol,-8} {record.Category,-15} {typeSymbol}{record.Amount,-9} {record.Description}");
            }

            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"Всего операций: {records.Count}");
        }
    }
}