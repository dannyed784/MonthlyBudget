using System;
using System.Collections.Generic;
using System.Text;

namespace MonthlyBudget.Domain.Entities
{
    public class Expense
    {
        private string _name = string.Empty;
        private DateOnly _expenseDate;
        private decimal _amount { get; set; }
        private int _expenseCategoryId;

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
                            "Expense name cannot be empty",
                            nameof(Name)
                        );
                }
                _name = value;
            }
        }
        public decimal Amount 
        {
            get
            {
                return _amount;
            }
            set
            {
                if(value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(Amount), "Expense amount must be grater than zero.");
                }
                _amount = value;
            }
        }
        public DateOnly ExpenseDate 
        {
            get
            {
                return _expenseDate;
            }
            set
            {
                if(value == default)
                {
                    throw new ArgumentException(
                        "Expense date must be provided.",
                        nameof(ExpenseDate));
                }
                _expenseDate = value;
            }           
        }
        public int MonthlyBudgetId { get; set; }
        public int ExpenseCategoryId 
        {
            get
            {
                return _expenseCategoryId;
            }
            set
            {
                if(value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(ExpenseCategoryId), "Expense category ID must be greater than zero");
                }
                _expenseCategoryId = value;
            }
        }
        public ExpenseCategory ExpenseCategory { get; set; } = null!;
        public MonthlyBudget MonthlyBudget { get; set; } = null!;

        public Expense(string name, decimal amount, DateOnly expenseDate, int expenseCategoryId)
        {
            Name = name;
            Amount = amount;
            ExpenseDate = expenseDate;
            ExpenseCategoryId = expenseCategoryId;
        }

    }
}
