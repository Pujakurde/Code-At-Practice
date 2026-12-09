using System;
using System.Collections.Generic;
using System.Text;

namespace StringArray
{
    internal class ArrayInteger
    {
        public static void Main(string[] args)
        {
            int[] integerArray = new int[args.Length];
            for(int i = 0; i < integerArray.Length; i++)
            {
                integerArray[i] = int.Parse(args[i]);
            }
            while (true)
            {
                
                Console.WriteLine("Enter your Choice(1/2/3/4/5/6/7/8/9/10): ");
                int choice = int.Parse(Console.ReadLine());
                string s = choice switch
                {
                    1 => "1. Display the array elements",
                    2 => "2. Sum of the array elements",
                    3 => "3. Min and MAx of array elements",
                    4 => "4. Check array is perfect or not",
                    5 => "5. Check array is prime or not",
                    6 => "6. Second Smallest element in an array",
                    7 => "7. Second Largest element in an array",
                    8 => "8. Sort in ascending order",
                    9 => "9. Sort in descending order",
                    10 => "10. Reverse array element ",
                    _ => "11. Exit"
                };

            }
        }
    }
}
