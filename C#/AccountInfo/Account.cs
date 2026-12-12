using System;
using System.Collections.Generic;
using System.Text;

namespace AccountInfo
{
    class AccountIn
    {
        public string Accountno { get; set; }
        public double Balance { get; set; }

        public AccountIn(string accountno, double balance)
        {
            Accountno = accountno;
            Balance = balance;
        }


        public virtual void Display()
        {
            Console.WriteLine($"Account Number: {Accountno} Base Balance: {Balance}");
        }
    }
    internal class AccountI
    {
        static void Main10(string[] args)
        {
            AccountIn acc1 = new AccountIn("123456", 1000.0);

            acc1.Display();

        }
    }
}