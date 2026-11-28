using System.Security.Cryptography;

namespace ATM_Banking_System
{
    internal class Program
    {
        struct Trans
        {
            private DateTime dt;
            private string type;
            private double amount;
            private double resultingBalance;

            public double ResultingBalance { get => resultingBalance; set => resultingBalance = value; }
            public double Amount { get => amount; set => amount = value; }
            public string Type { get => type; set => type = value; }
            public DateTime Dt { get => dt; set => dt = value; }
        }
        struct User
        {
            private double balance;
            private int accountNumber;
            private int pin;
            private string name;
            public List<Trans> history;
            public User()
            {
                Balance = 0;
                accountNumber = -1;
                pin = -1;
                name = "UnKnown";
                history = new List<Trans> { };
            }

            public double Balance { get => balance; set => balance = value; }
            public int AccountNumber { get => accountNumber; set => accountNumber = value; }
            public int Pin { get => pin; set => pin = value; }
            public string Name { get => name; set => name = value; }
        }
        static Trans trans = new Trans();
        static User user = new User();
        static int Start()
        {
            Console.WriteLine("\n\t\t\t\t--------------- ATM Banking System 🏦 ---------------");
            Console.WriteLine("1. Create Account\n2. Login\n0. Exit");
            Console.Write("\nEnter : ");
            bool check = int.TryParse(Console.ReadLine(), out int input);
            return input;
        }
        static int LoginUI()
        {
            Console.WriteLine("\n\t\t\t\t--------------- ATM Banking System 🏦 ---------------");
            Console.WriteLine($"\nHello {user.Name} 👋");
            Console.Write("1. Check Balance\n2. Deposit Money\n3. Withdraw Money\n");
            Console.WriteLine("4. View Transaction History\n0. Exit");
            Console.Write("\nEnter : ");
            bool check = int.TryParse(Console.ReadLine(), out int input);
            return input;
        }
        static void CreateAccount()
        {
            int accountNumber = RandomNumberGenerator.GetInt32(1000);
            Console.Write("\nEnter Your Name : ");
            string name = Console.ReadLine();
            Console.Write("Enter PIN : ");
            bool check = int.TryParse(Console.ReadLine(), out int pin);
            Console.WriteLine("\nAccount Created Successfully ✅");
            Console.WriteLine($"Your Account Number => {accountNumber}");
            user.AccountNumber = accountNumber;
            user.Name = name;
            user.Pin = pin;
        }
        static bool LogIn()
        {
            Console.Write("Enter Account Number : ");
            bool check = int.TryParse(Console.ReadLine(), out int accNumber);
            Console.Write("Enter Your PIN : ");
            bool check1 = int.TryParse(Console.ReadLine(), out int pin);
            if (accNumber == user.AccountNumber && pin == user.Pin) return true;
            else
            {
                Console.WriteLine("\nPassword OR Account Number is Wrong!");
                Console.WriteLine("If You Not Have an Account, Create One First");
                return false;
            }
        }
        static void CheckBalance()
        {
            Console.WriteLine($"Balance : {user.Balance}");
        }
        static void Deposit()
        {
            DateTime date = DateTime.Now;
            Console.Write("The Amount : ");
            bool check = double.TryParse(Console.ReadLine(), out double amount);
            if (amount > 0) user.Balance += amount;
            trans.Dt = date;
            trans.Type = "Deposite";
            trans.Amount = amount;
            trans.ResultingBalance = user.Balance;
            user.history.Add(trans);
            Console.WriteLine("Deposite Done Successfully");
        }
        static void Withdraw()
        {
            DateTime date = DateTime.Now;
            Console.Write("The Amount : ");
            bool check = double.TryParse(Console.ReadLine(), out double amount);
            if (amount > 0 && amount <= user.Balance) user.Balance -= amount;
            trans.Dt = date;
            trans.Type = "Withdraw";
            trans.Amount = amount;
            trans.ResultingBalance = user.Balance;
            user.history.Add(trans);
            Console.WriteLine("Withdraw Done Successfully");
        }
        static void ViewHistory()
        {
            Console.WriteLine("Date\t\t\t\tTransaction Type\t\tAmount\t\tResulting Balance");
            for (int i = 0; i < user.history.Count; i++)
            {
                Console.Write($"{user.history[i].Dt}\t\t{user.history[i].Type}\t\t\t");
                Console.WriteLine($"{user.history[i].Amount}\t\t{user.history[i].ResultingBalance}");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            do
            {
                int choise = Start();
                if (choise == 1) { CreateAccount(); }
                else if (choise == 2) {
                    if (LogIn())
                    {
                        Console.Clear();
                        do
                        {
                            choise = LoginUI();
                            if (choise == 1) { CheckBalance(); }
                            else if (choise == 2) { Deposit(); }
                            else if (choise == 3) { Withdraw(); }
                            else if (choise == 4) { ViewHistory(); }
                            else break;
                        } while (true);
                    }
                }
                else break;
            } while (true);
        }
    }
}