using System;
using System.Collections.Generic;
using System.Text;

namespace MonthlyBudget.Domain.Entities
{
    public class Income
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public int MonthlyBudgetId { get; set; }
        public DateOnly IncomeDate { get; set; }
        public MonthlyBudget MonthlyBudget { get; set; } = null!;

    }
}
