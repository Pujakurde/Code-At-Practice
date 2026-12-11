using System;
using System.Collections.Generic;
using System.Text;

namespace RefTypeValueType
{
    internal class Calculator
    {
        static void calculate(ref int a,out int square,out int cube,out int sumOfDigits,out int countDigit)
        {
            square = a * a;
            cube = a * a * a;
            sumOfDigits = 0;
            countDigit = 0;
            for (int i = a; i > 0; i = i / 10)
            {
                sumOfDigits += i % 10;
                countDigit++;
            }

        }
        static void Main1(string[] args)
        {
            Console.WriteLine("Enter a number: ");
            int num = int.Parse(Console.ReadLine());
            calculate(ref num, out int square, out int cube, out int sumOfDigits, out int countDigit);
            Console.WriteLine($"Square: {square} Cube: {cube} Sum of Digits: {sumOfDigits} Count of Digits: {countDigit}");
        }
    }
}
