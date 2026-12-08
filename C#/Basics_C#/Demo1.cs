using System;
class Program{
	public static void Main(String[] args)
	{
		Console.WriteLine("Enter 2 No: ");
		int no1=int.Parse(Console.ReadLine());
		int no2=int.Parse(Console.ReadLine());
		Console.WriteLine(no1+no2);
		Console.WriteLine($"{no1}+{no2}={no1+no2}");
	}
}