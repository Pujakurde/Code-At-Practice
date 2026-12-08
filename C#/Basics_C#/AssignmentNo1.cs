using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Enter first number: ");
        int no1 = int.Parse(Console.ReadLine());

        Console.Write("Enter second number: ");
        int no2 = int.Parse(Console.ReadLine());

        Console.WriteLine($"Addition: {no1} + {no2} = {no1 + no2}");
        Console.WriteLine($"Subtraction: {no1} - {no2} = {no1 - no2}");
        Console.WriteLine($"Multiplication: {no1} * {no2} = {no1 * no2}");
        Console.WriteLine($"Division: {no1} / {no2} = {no1 / no2}");
        Console.WriteLine($"Modulus: {no1} % {no2} = {no1 % no2}");
    }
}
