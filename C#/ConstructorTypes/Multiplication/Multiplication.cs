using System;

namespace Multipli
{
    internal class Multiplication
    {
        private int a, b, c;
        public Multiplication()
        {
            a = 1;
            b = 1;
            c = 1;
        }

        public Multiplication(int num1, int num2, int num3)
        {
            this.a = num1;
            this.b = num2;
            this.c = num3;
        }
        //Positional Parameters
        public void Multiply(int a = 100, int b = 10, int c = 1)
        {
            Console.WriteLine(a * b * c);
        }
        public void Multiply(int a=10)
        {
            Console.WriteLine(a * b * c);
        }

        static void Main1(string[] args)
        {
            Multiplication m1 = new Multiplication(10, 20, 30);
            Console.WriteLine("Multiplication: ");
            m1.Multiply(10, 20, 30);


            Multiplication m2 = new Multiplication(10, 20, 30);
            Console.WriteLine("Multiplication  Named Parameters: ");
            m2.Multiply(a: 10, c: 30);

            Multiplication m3 = new Multiplication();
            Console.WriteLine("Multiplication : ");
            m3.Multiply(6,5);
        }

    }
}
