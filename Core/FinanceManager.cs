using PersonalFinanceHelper.Models;
using System.Collections.Generic;
using System.Linq;

namespace PersonalFinanceHelper.Core
{
    public class FinanceManager
    {
        private List<FinancialRecord> _records = new List<FinancialRecord>();

        public void AddRecord(FinancialRecord record)
        {
            _records.Add(record);
        }

        public List<FinancialRecord> GetAllRecords()
        {
            return new List<FinancialRecord>(_records);
        }

        public decimal CalculateBalance()
        {
            decimal totalIncome = _records.Where(r => r.Type == "Income").Sum(r => r.Amount);
            decimal totalExpense = _records.Where(r => r.Type == "Expense").Sum(r => r.Amount);
            return totalIncome - totalExpense;
        }

        public Dictionary<string, decimal> GetCategorySummary()
        {
            var summary = new Dictionary<string, decimal>();
            foreach (var record in _records)
            {
                decimal amount = record.Type == "Expense" ? -record.Amount : record.Amount;

                if (summary.ContainsKey(record.Category))
                {
                    summary[record.Category] += amount;
                }
                else
                {
                    summary[record.Category] = amount;
                }
            }
            return summary;
        }
    }
}