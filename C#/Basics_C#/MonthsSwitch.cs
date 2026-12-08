using System;

class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Enter Month number: ");
        int month = int.Parse(Console.ReadLine());

        string months= month switch{
			1 => "January",
			2=> "February",
			3 => "March",
			4 => "April", 
			5 => "May",
			6 => "June",
			7 => "July",
			8 => "August",   
			9 => "September",
			10 => "October",
			11 => "November",
			12 => "December",
			_ => "Enter Valid Month Number"
		};
		Console.Write(months);
    }
}
