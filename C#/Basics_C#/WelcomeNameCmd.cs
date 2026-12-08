using System;

class Program
{
    public static void Main(string[] args)
    {
        if (args.Length > 0)
        {
            var name = args[0];
            Console.WriteLine($"Welcome {name}");
        }
        else
        {
            Console.WriteLine("Please provide your name as a command-line argument.");
        }
    }
}
