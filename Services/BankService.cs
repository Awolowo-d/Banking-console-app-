using System;
using System.Collections.Generic;
using BankingApp.Models;

namespace BankingApp.Services
{
    public class BankService
    {
        private List<BankAccount> accounts = new List<BankAccount>();

        public void CreateAccount(string holderName)
        {
            var account = new BankAccount(holderName);
            accounts.Add(account);
            Console.WriteLine($"Account created for {holderName}. Account ID: {account.AccountId}");
        }

        public void Deposit(int accountId, decimal amount)
        {
            var account = accounts.Find(a => a.AccountId == accountId);
            if (account != null)
            {
                account.Deposit(amount);
                Console.WriteLine($"Deposited {amount}. New Balance: {account.Balance}");
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }

        public void Withdraw(int accountId, decimal amount)
        {
            var account = accounts.Find(a => a.AccountId == accountId);
            if (account != null)
            {
                if (account.Withdraw(amount))
                    Console.WriteLine($"Withdrew {amount}. New Balance: {account.Balance}");
                else
                    Console.WriteLine("Insufficient funds.");
            }
            else
            {
                Console.WriteLine("Account not found.");
            }
        }

        public void CheckBalance(int accountId)
        {
            var account = accounts.Find(a => a.AccountId == accountId);
            if (account != null)
                Console.WriteLine($"Account Holder: {account.HolderName}, Balance: {account.Balance}");
            else
                Console.WriteLine("Account not found.");
        }
    }
}
