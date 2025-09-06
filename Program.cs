using System;
using BankingApp.Models;
using BankingApp.Services;

namespace BankingApp
{
    class Program
    {
        static void Main(string[] args)
        {
            BankService bankService = new BankService();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n--- Banking System ---");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. Exit");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Account Holder Name: ");
                        string name = Console.ReadLine();
                        bankService.CreateAccount(name);
                        break;

                    case "2":
                        Console.Write("Enter Account ID: ");
                        int depId = int.Parse(Console.ReadLine());
                        Console.Write("Enter Amount: ");
                        decimal depAmt = decimal.Parse(Console.ReadLine());
                        bankService.Deposit(depId, depAmt);
                        break;

                    case "3":
                        Console.Write("Enter Account ID: ");
                        int withId = int.Parse(Console.ReadLine());
                        Console.Write("Enter Amount: ");
                        decimal withAmt = decimal.Parse(Console.ReadLine());
                        bankService.Withdraw(withId, withAmt);
                        break;

                    case "4":
                        Console.Write("Enter Account ID: ");
                        int balId = int.Parse(Console.ReadLine());
                        bankService.CheckBalance(balId);
                        break;

                    case "5":
                        running = false;
                        Console.WriteLine("Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Try again.");
                        break;
                }
            }
        }
    }
}
