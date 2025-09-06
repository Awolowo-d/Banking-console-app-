namespace BankingApp.Models
{
    public class BankAccount
    {
        private static int _counter = 1;
        public int AccountId { get; private set; }
        public string HolderName { get; set; }
        public decimal Balance { get; private set; }

        public BankAccount(string holderName)
        {
            AccountId = _counter++;
            HolderName = holderName;
            Balance = 0; // initial balance
        }

        public void Deposit(decimal amount)
        {
            Balance += amount;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
    }
}
