using MonthlyBudget.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MonthlyBudget.Domain.Entities
{
    public class MonthlyBudget
    {
        private decimal _savingsPercentage;
        public int Id { get; set; }
        public Month Month { get; set; }
        public int Year { get; set; }
        public decimal SavingsPercentage
        {

            get
            {
                return _savingsPercentage;
            }
            set
            {
                if (value < 0 || value > 100)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(SavingsPercentage), "Savings percentage must be between 0 and 100.");                      
                }
                _savingsPercentage = value;
            }
        }
        //new ensures that every newly created monthly budget starts with and empty collection instead
        // of null
        public List<Expense> Expenses { get; set; } = new List<Expense>();
        public List<Income> Incomes { get; set; } = new List<Income>();

        public decimal GetTotalIncome() 
        {
            return Incomes.Sum(income => income.Amount);
        }

        public decimal GetTotalExpenses()
        {
            return Expenses.Sum(expense => expense.Amount);
        }

        public decimal GetBalance()
        {
            return GetTotalIncome() - GetTotalExpenses();
        }

        public decimal GetSavingsAmount()
        {
            return GetTotalIncome() * (SavingsPercentage / 100m);
        }

        public decimal GetBalanceAfterSavings()
        {
            return GetBalance() - GetSavingsAmount();
        }
    
        
    }
}
