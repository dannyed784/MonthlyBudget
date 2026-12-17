using System;
using System.Collections.Generic;
using System.Text;

namespace MonthlyBudget.Domain.Entities
{
    public class ExpenseCategory
    {
        private string _name = string.Empty;
        public int Id { get; set; }
        public string Name 
            {
                get 
                {
                    return _name;
                }
                set
                {
                    if (string.IsNullOrWhiteSpace(value)) 
                    {
                        throw new ArgumentException(
                            "Category name cannot be empty.", nameof(Name));
                    }
                    _name = value;
                }
            }
        public List<Expense> Expenses { get; set; } = new List<Expense>();

        public ExpenseCategory(string name)
        {
            Name = name;
        }
    }
}
