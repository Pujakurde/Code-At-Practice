using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    class MyClass
    {
        public virtual int Add(int num1,int num2)
        {
            Console.WriteLine("Addition of two numbers from MyClass");
            return num1 + num2;
        }
        public virtual int Sub(int num1,int num2)
        {
            Console.WriteLine("Subtraction of two numbers from MyClass");
            return num1 - num2;
        }

    }
    class MyClass1 : MyClass
    {
        public sealed override int Add(int num1, int num2)
        {
            Console.WriteLine("Addition of two numbers from MyDerivedClass");
            return num1 + num2;
        }
        public override int Sub(int num1, int num2)
        {
            Console.WriteLine("Subtraction of two numbers from MyDerivedClass");
            return num1 - num2;
        }
    }
    class MyClass2 : MyClass1
    {
        //public sealed override int Add(int num1, int num2)
        //{
        //    Console.WriteLine("Addition of two numbers.");
        //    return num1 + num2;
        //}
        public override int Sub(int num1, int num2)
        {
            Console.WriteLine("Subtraction of two numbers ");
            return num1 - num2;
        }
    }
    internal class Class1
    {
        static void Main20(string[] args)
        {
            MyClass2 c1 = new MyClass2();
            Console.WriteLine($"Addition: {c1.Add(5, 3)}");
            Console.WriteLine($"Subtraction: {c1.Sub(5, 3)}");
        }
    }
}
