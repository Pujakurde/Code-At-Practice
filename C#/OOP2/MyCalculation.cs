using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    public sealed class MyCalculation
    {
        public int Multiply(int a, int b)
        {
            return a * b;

        }
        public int Power(int a, int b)
        {
            return (int)Math.Pow(a, b);
            
        }
    }
    //sealed cannot be inherited
    //public class MyMaths : MyCalculation
    //{
    //    public int Add(int a, int b)
    //    {
    //        return a + b;
    //    }
    //}
    internal class Maths
    {
        static void Main3(string[] args)
        {
            MyCalculation m = new MyCalculation();
            Console.WriteLine($"Multiplication:  {m.Multiply(5, 3)}");
            Console.WriteLine($"Power: :  {m.Power(2, 4)}");
        }
     
    }
}
