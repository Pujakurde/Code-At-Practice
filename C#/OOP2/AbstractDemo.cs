using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    abstract class Account
    {
        public int Accountno { get; set; }
        public string Name { get; set; }
        public double Balance { get; set; }

        public Account(int accountno, string name, double balance)
        {
            Accountno = accountno;
            Name = name;
            Balance = balance;
        }

        abstract public double CalculateBalance();

        public void Display()
        {
            Console.WriteLine($"Account No: {Accountno} Name: {Name} Balance: {Balance}");
        }

    }

    class SavingsAcc : Account
    {
        public static double InterestRate { get; set;} = 5.0;
        public SavingsAcc(int accountno, string name, double balance) : base(accountno, name, balance) { }
    
        public override double CalculateBalance()
        {
            return Balance + (Balance * InterestRate/100);
        }
    }
    class RecurringAcc : Account
    {
        public double InstallmentAmount { get; set; }
        public int NoOfInstallments { get; set; }
        public static double InterestRate= 6.0;

        public RecurringAcc(int accountno, string name, double balance, double installmentAmount, int noOfInstallments)
            : base(accountno, name, balance)
        {
            InstallmentAmount = installmentAmount;
            NoOfInstallments = noOfInstallments;
        }

        public override double CalculateBalance()
        {
            double totalInstallments = InstallmentAmount * NoOfInstallments;
            double interest = totalInstallments * InterestRate / 100; 
            return totalInstallments + interest;
        }
        public override void Display()
        {
            
            Console.WriteLine($"Account No: {Accountno} Name: {Name} Installment Amount: {InstallmentAmount} No of Installments: {NoOfInstallments}");
        }
    }
    internal class AbstractDemo
    {
        static void Main(string[] args)
        {
            Account[] accounts = new Account[3];
            for(int i = 0; i < accounts.Length; i++)
            {
                Console.WriteLine($"Enter details for account {i + 1}:");
                Console.Write("Account No: ");
                int accountno = Convert.ToInt32(Console.ReadLine());
                Console.Write("Name: ");
                string name = Console.ReadLine();
                Console.Write("Balance: ");
                double balance = Convert.ToDouble(Console.ReadLine());
                if (i % 2 == 0)
                {
                    accounts[i] = new SavingsAcc(accountno, name, balance);
                }
                else
                {
                    Console.Write("Installment Amount: ");
                    double installmentAmount = Convert.ToDouble(Console.ReadLine());
                    Console.Write("No of Installments: ");
                    int noOfInstallments = Convert.ToInt32(Console.ReadLine());
                    accounts[i] = new RecurringAcc(accountno, name, balance, installmentAmount, noOfInstallments);
                }
            }
        }
    }
}
