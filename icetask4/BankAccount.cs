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
    public class BankAccount : IBankOperations
    {
        private double balance;
        private string pin;
        private List<Transaction> transactionHistory;

        public string AccountNumber { get; set; }
        public string AccountHolder { get; set; }

        
        public BankAccount(string accountNumber, string accountHolder, string initialPin)
        {
            AccountNumber = accountNumber;
            AccountHolder = accountHolder;
            pin = initialPin;
            balance = 0;
            transactionHistory = new List<Transaction>();
            AddTransaction("Account created", 0);
        }

        
        private void AddTransaction(string description, double amount)
        {
            Transaction transaction = new Transaction(description, amount, balance);
            transactionHistory.Add(transaction);
        }

        public bool Authenticate(string enteredPin)
        {
            return pin == enteredPin;
        }

        
        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be greater than 0");
            }

            balance += amount;
            AddTransaction("Deposit", amount);
            WriteLine($"Successfully deposited ${amount:F2}. New balance: ${balance:F2}");
        }

       
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be greater than 0");
            }

            if (amount > balance)
            {
                throw new InvalidOperationException("Insufficient funds");
            }

            balance -= amount;
            AddTransaction("Withdrawal", amount);
            WriteLine($"Successfully withdrew ${amount:F2}. New balance: ${balance:F2}");
        }

        
        public double CheckBalance()
        {
            WriteLine($"Current balance: ${balance:F2}");
            return balance;
        }

        
        public void Transfer(IBankOperations targetAccount, double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Transfer amount must be greater than 0");
            }

            if (amount > balance)
            {
                throw new InvalidOperationException("Insufficient funds for transfer");
            }

            
            balance -= amount;
            AddTransaction($"Transfer to {((BankAccount)targetAccount).AccountNumber}", amount);

            
            targetAccount.Deposit(amount);

            WriteLine($"Successfully transferred ${amount:F2} to account {((BankAccount)targetAccount).AccountNumber}");
        }

        
        public List<string> GetTransactionHistory()
        {
            List<string> historyStrings = new List<string>();
            foreach (Transaction transaction in transactionHistory)
            {
                historyStrings.Add(transaction.ToString());
            }
            return historyStrings;
        }

        
        public void ShowTransactionHistory()
        {
            WriteLine("\n=== Transaction History ===");
            if (transactionHistory.Count == 0)
            {
                WriteLine("No transactions yet.");
            }
            else
            {
                foreach (Transaction transaction in transactionHistory)
                {
                    WriteLine(transaction.ToString());
                }
            }
            WriteLine("===========================\n");
        }
    }
}