using System;

namespace AccountInfo
{
    class Account
    {
        public string Accountno { get; set; }
        public double Balance { get; set; }
        public static float interestRate;

        static Account()
        {
            interestRate = 0.05f;
        }

        public Account(string accountno, double balance)
        {
            Accountno = accountno;
            Balance = balance;
        }

        public static void UpdateInterestRate(float newRate)
        {
            interestRate = newRate;
        }

        public double CalculateInterest()
        {
            return Balance * interestRate;
        }

        public virtual void Display()
        {
            double interest = CalculateInterest();
            double totalBalance = Balance + interest;

            Console.WriteLine($"Account Number: {Accountno} Base Balance: {Balance} \nInterest Rate: {interestRate * 100}%  Interest Calculated: {interest} \nBalance with Interest: {totalBalance}");
            
        }
    }

    internal class AccountInfo
    {
        static void Main70(string[] args)
        {
            Account acc1 = new Account("123456", 1000.0);

            Console.WriteLine("Account Details Before Interest Rate Update:");
            acc1.Display();

            
            Account.UpdateInterestRate(0.06f);
            Console.WriteLine();

            Console.WriteLine("After Updating Interest Rate:");
            acc1.Display();
        }
    }
}
