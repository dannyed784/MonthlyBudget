using MonthlyBudget.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MonthlyBudget.Domain.Entities
{
    public class MonthlyBudget
    {
        public int Id { get; set; }
        public Month Month { get; set; }
    }
}
