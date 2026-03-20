using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankingSystem;
using static System.Console;

namespace BankingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            
            BankAccount account1 = new BankAccount("ACC001", "John Doe", "1234");
            BankAccount account2 = new BankAccount("ACC002", "Jane Smith", "5678");

            BankAccount currentAccount = null;

            WriteLine("=== Welcome to Simple Banking System ===\n");

           
            currentAccount = SelectAccount(account1, account2);

            if (currentAccount == null)
            {
                WriteLine("Invalid account selection. Exiting...");
                return;
            }

           
            if (!AuthenticateUser(currentAccount))
            {
                WriteLine("Invalid PIN. Exiting...");
                return;
            }

            WriteLine($"\nWelcome {currentAccount.AccountHolder}!\n");

            
            BankMenu menu = new BankMenu(currentAccount);

            RunMainMenu(currentAccount, account1, account2);
        }

        static BankAccount SelectAccount(BankAccount acc1, BankAccount acc2)
        {
            WriteLine("Select Account:");
            WriteLine("1. Account 1 (ACC001 - John Doe)");
            WriteLine("2. Account 2 (ACC002 - Jane Smith)");
            Write("Enter choice (1-2): ");

            string choice = ReadLine();

            if (choice == "1")
                return acc1;
            else if (choice == "2")
                return acc2;
            else
                return null;
        }

        static bool AuthenticateUser(BankAccount account)
        {
            Write($"\nEnter PIN for account {account.AccountNumber}: ");
            string enteredPin = ReadLine();

            try
            {
                return account.Authenticate(enteredPin);
            }
            catch (Exception ex)
            {
                WriteLine($"Authentication error: {ex.Message}");
                return false;
            }
        }

        static void RunMainMenu(BankAccount currentAccount, BankAccount account1, BankAccount account2)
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
                            Write("Enter deposit amount: $");
                            double depositAmount = Convert.ToDouble(ReadLine());
                            currentAccount.Deposit(depositAmount);
                            break;

                        case "2":
                            Write("Enter withdrawal amount: $");
                            double withdrawAmount = Convert.ToDouble(ReadLine());
                            currentAccount.Withdraw(withdrawAmount);
                            break;

                        case "3":
                            currentAccount.CheckBalance();
                            break;

                        case "4":
                            HandleTransfer(currentAccount, account1, account2);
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

        static void HandleTransfer(BankAccount currentAccount, BankAccount account1, BankAccount account2)
        {
            WriteLine("Select account to transfer to:");
            WriteLine("1. Account 2 (ACC002 - Jane Smith)");
            WriteLine("2. Account 1 (ACC001 - John Doe)");
            Write("Enter choice: ");

            string transferChoice = ReadLine();
            BankAccount targetAccount = null;

            if (transferChoice == "1")
            {
                targetAccount = account2;
            }
            else if (transferChoice == "2")
            {
                targetAccount = account1;
            }
            else
            {
                WriteLine("Invalid target account");
                return;
            }

            Write("Enter transfer amount: $");
            double transferAmount = Convert.ToDouble(ReadLine());
            currentAccount.Transfer(targetAccount, transferAmount);
        }
    }
}