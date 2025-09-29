using PersonalFinanceHelper.Core;
using PersonalFinanceHelper.Models;
using System;

namespace PersonalFinanceHelper.Modules
{
    public class InputModule : IFinanceModule
    {
        public string Name => "Ввод новой операции";

        public void Execute(FinanceManager manager)
        {
            Console.WriteLine("\n--- Ввод новой финансовой операции ---");

            Console.Write("Введите описание: ");
            string description = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(description))
            {
                Console.WriteLine("Ошибка: описание не может быть пустым!");
                return;
            }

            decimal amount = 0;
            bool isAmountValid = false;
            while (!isAmountValid)
            {
                Console.Write("Введите сумму: ");
                string amountInput = Console.ReadLine();
                isAmountValid = decimal.TryParse(amountInput, out amount) && amount > 0;
                if (!isAmountValid)
                {
                    Console.WriteLine("Ошибка! Введите корректную положительную сумму.");
                }
            }

            string type = "";
            bool isTypeValid = false;
            while (!isTypeValid)
            {
                Console.Write("Введите тип (1 - Доход, 2 - Расход): ");
                string typeInput = Console.ReadLine();
                if (typeInput == "1")
                {
                    type = "Income";
                    isTypeValid = true;
                }
                else if (typeInput == "2")
                {
                    type = "Expense";
                    isTypeValid = true;
                }
                else
                {
                    Console.WriteLine("Ошибка! Введите 1 или 2.");
                }
            }

            Console.Write("Введите категорию: ");
            string category = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(category))
            {
                category = "Без категории";
            }

            var newRecord = new FinancialRecord
            {
                Date = DateTime.Now,
                Description = description,
                Amount = amount,
                Type = type,
                Category = category
            };

            manager.AddRecord(newRecord);
            Console.WriteLine("Операция успешно добавлена!");
        }
    }
}