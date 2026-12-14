using System.CodeDom.Compiler;

namespace Interface
{
    public interface IPayment
    {
        void ProcessPayment(double amount);
        private static bool ValidatePaymentDetails(double amount)
        {
            return amount > 0;
        }
        void GeneratePaymentReceipt(double amount)
        {
            if (ValidatePaymentDetails(amount))
            {
                double tax = CalculateTax(amount);
                Console.WriteLine($"Receipt generated. Amount: {amount}, Tax (18%): {tax}, Total: {amount + tax}");
            }
            else
            {
                throw new ArgumentException("Invalid payment amount.");
            }
        }
        
        static double CalculateTax(double amount)
        {
           return amount * 0.18; 
        }
        
    }
    class CreditCardPayment : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing credit card payment of {amount}");
        }
        public void GeneratePaymentReceipt(double amount)
        {
            double tax = IPayment.CalculateTax(amount);
            Console.WriteLine($"Credit Card Receipt - Amount: {amount}, Tax: {tax}, Total: {amount + tax}");
        }
    }
    class UPIPayment : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing UPI payment of {amount}");
        }
        public void GeneratePaymentReceipt(double amount)
        {
            double tax = IPayment.CalculateTax(amount);
            Console.WriteLine($"UPI Receipt - Amount: {amount}, Tax: {tax}, Total: {amount + tax}");
        }
    }
    class NetBankingPayment : IPayment
    {
        public void ProcessPayment(double amount)
        {
            Console.WriteLine($"Processing net banking payment of {amount}");
        }
        public void GeneratePaymentReceipt(double amount)
        {
            double tax = IPayment.CalculateTax(amount);
            Console.WriteLine($"Net Banking Receipt - Amount: {amount}, Tax: {tax}, Total: {amount + tax}");
        }
    }
    internal class OnlinePaymentMethods
    {
        static void Main(string[] args)
        {
            
            IPayment creditCardPayment = new CreditCardPayment();
            double amount = 1000;
            creditCardPayment.ProcessPayment(amount);
            creditCardPayment.GeneratePaymentReceipt(amount );
            Console.WriteLine();

            IPayment upiPayment = new UPIPayment();
            upiPayment.ProcessPayment(amount);
            upiPayment.GeneratePaymentReceipt(amount);
            Console.WriteLine();

            IPayment netBankingPayment = new NetBankingPayment();
            netBankingPayment.ProcessPayment(amount);
            netBankingPayment.GeneratePaymentReceipt(amount);
        }
    }
}
