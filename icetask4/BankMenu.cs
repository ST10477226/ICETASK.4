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
    public class BankMenu
    {
        private BankAccount currentAccount;

        public BankMenu(BankAccount account)
        {
            currentAccount = account;
        }

        public void DisplayMainMenu()
        {
            bool exit = false;

            while (!exit)
            {
                WriteLine("\n=== Banking Menu ===");
                WriteLine("1. Deposit");
                WriteLine("2. Withdraw");
                WriteLine("3. Check Balance");
                WriteLine("4. Transfer to Another Account");
                WriteLine("5. View Transaction History");
                WriteLine("6. Exit");
                Write("Enter your choice (1-6): ");

                string choice = ReadLine();
                WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            HandleDeposit();
                            break;

                        case "2":
                            HandleWithdraw();
                            break;

                        case "3":
                            currentAccount.CheckBalance();
                            break;

                        case "4":
                            HandleTransfer();
                            break;

                        case "5":
                            currentAccount.ShowTransactionHistory();
                            break;

                        case "6":
                            exit = true;
                            WriteLine("Thank you for using the banking system. Goodbye!");
                            break;

                        default:
                            WriteLine("Invalid choice. Please enter a number between 1 and 6.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    WriteLine("Error: Please enter a valid number.");
                }
                catch (ArgumentException ex)
                {
                    WriteLine($"Error: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    WriteLine($"Error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    WriteLine($"Unexpected error: {ex.Message}");
                }
            }
        }

        private void HandleDeposit()
        {
            Write("Enter deposit amount: $");
            double amount = Convert.ToDouble(ReadLine());
            currentAccount.Deposit(amount);
        }

        private void HandleWithdraw()
        {
            Write("Enter withdrawal amount: $");
            double amount = Convert.ToDouble(ReadLine());
            currentAccount.Withdraw(amount);
        }

        private void HandleTransfer()
        {
            WriteLine("Select account to transfer to:");
            WriteLine("1. Account 2 (ACC002 - Jane Smith)");
            WriteLine("2. Account 1 (ACC001 - John Doe)");
            Write("Enter choice: ");

            string transferChoice = ReadLine();
            BankAccount targetAccount = null;

   
            WriteLine("Note: Transfer functionality requires account reference from main program");
            WriteLine("Please use the main program's transfer method instead.");
        }
    }
}