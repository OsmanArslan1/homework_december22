using System;

namespace SafeBankAccount
{
    class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message)
        {
        }
    }

    class Account
    {
        public string Owner { get; private set; }
        public decimal Balance { get; private set; }
        public DateTime OpenedOn { get; private set; }

        private string history = "";

        private void SaveTransaction(string type, decimal amount)
        {
            string date = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
            history = history + date + " | " + type + " | " + amount + "\n";
        }

        public Account(string owner)
        {
            Owner = owner;
            Balance = 0;
            OpenedOn = DateTime.Now;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException("amount", "Amount must be greater than 0.");
            }

            Balance = Balance + amount;
            SaveTransaction("Deposit", amount);
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException("amount", "Amount must be greater than 0.");
            }

            if (amount > Balance)
            {
                throw new InsufficientBalanceException("Insufficient balance. Current balance: " + Balance);
            }

            Balance = Balance - amount;
            SaveTransaction("Withdraw", amount);
        }

        public void PrintStatement()
        {
            Console.WriteLine();
            Console.WriteLine("--- Account Statement ---");
            Console.WriteLine("Owner: " + Owner);

            if (history == "")
            {
                Console.WriteLine("No transactions yet.");
            }
            else
            {
                Console.Write(history);
            }

            Console.WriteLine("Balance: " + Balance);

            TimeSpan openTime = DateTime.Now - OpenedOn;
            Console.WriteLine("Account has been open for " + openTime.Days + " days.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Account owner name: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                name = "Guest";
            }

            Account account = new Account(name);
            bool running = true;

            while (running)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Deposit");
                Console.WriteLine("2 - Withdraw");
                Console.WriteLine("3 - Statement");
                Console.WriteLine("0 - Exit");
                Console.Write("Your choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DoTransaction(account, true);
                        break;
                    case "2":
                        DoTransaction(account, false);
                        break;
                    case "3":
                        account.PrintStatement();
                        break;
                    case "0":
                    case null:
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
        static void DoTransaction(Account account, bool isDeposit)
        {
            try
            {
                Console.Write("Amount: ");
                string input = Console.ReadLine();
                decimal amount = ReadAmount(input);

                if (isDeposit)
                {
                    account.Deposit(amount);
                }
                else
                {
                    account.Withdraw(amount);
                }

                Console.WriteLine("Success. Balance: " + account.Balance);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("Error: Amount must be greater than 0.");
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: Amount is too large.");
            }
            finally
            {
                Console.WriteLine("Transaction finished");
            }
        }
        static decimal ReadAmount(string input)
        {
            if (input == null)
            {
                throw new FormatException();
            }

            string separator = 1.5m.ToString().Substring(1, 1);
            string text = input.Replace(",", separator).Replace(".", separator);
            return decimal.Parse(text);
        }
    }
}