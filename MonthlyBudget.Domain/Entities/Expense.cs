using System;
using System.Collections.Generic;
using System.Text;

namespace MonthlyBudget.Domain.Entities
{
    public class Expense
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int MonthlyBudgetId { get; set; }
        public DateOnly ExpenseDate { get; set; }
        public int ExpenseCategoryId { get; set; }
        public ExpenseCategory ExpenseCategory { get; set; } = null!;
        public MonthlyBudget MonthlyBudget { get; set; } = null!;

    }
}
