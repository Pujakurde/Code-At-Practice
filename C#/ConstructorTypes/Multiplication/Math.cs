using System;

namespace MethodOverloadingDemo
{
    internal class Calculator
    {
        public int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        public int Add(int num1, int num2, int num3)
        {
            return num1 + num2 + num3;
        }

        public float Add(float num1, float num2)
        {
            return num1 + num2;
        }

        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            Console.WriteLine("Addition of 2 int numbers: " + calc.Add(10, 20));
            Console.WriteLine("Addition of 3 int numbers: " + calc.Add(10, 20, 30));
            Console.WriteLine("Addition of 2 float numbers: " + calc.Add(10.6f, 20.7f));
        }
    }
}
