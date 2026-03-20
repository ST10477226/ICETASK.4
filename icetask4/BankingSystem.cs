using System.Collections.Generic;
using System;

namespace BankingSystem
{
    public interface IBankOperations
    {
        void Deposit(double amount);
        void Withdraw(double amount);
        double CheckBalance();
        void Transfer(IBankOperations targetAccount, double amount);
        List<string> GetTransactionHistory();
        bool Authenticate(string pin);
    }
}