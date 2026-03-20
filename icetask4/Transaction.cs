using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;  
using System.Threading.Tasks;
using BankingSystem;
using static BankingSystem.Program;
using static System.Console;

namespace BankingSystem
{
    public class Transaction
    {
        public DateTime Timestamp { get; set; }
        public string Description { get; set; }
        public double Amount { get; set; }
        public double BalanceAfter { get; set; }

        public Transaction(string description, double amount, double balanceAfter)
        {
            Timestamp = DateTime.Now;
            Description = description;
            Amount = amount;
            BalanceAfter = balanceAfter;
        }

        public override string ToString()
        {
            return $"{Timestamp:yyyy-MM-dd HH:mm:ss}: {Description} - Amount: ${Amount:F2} - Balance: ${BalanceAfter:F2}";
        }
    }
}