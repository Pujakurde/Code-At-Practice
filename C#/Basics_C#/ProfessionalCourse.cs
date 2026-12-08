/*
Marks in math >= 65
Marks in phy >= 55
Marks in chem >= 50

total >=100
*/

using System;
class Program{
	public static void Main(String[] args)
	{
		Console.WriteLine("Enter Marks of Maths: ");
		int mathMarks=int.Parse(Console.ReadLine());
		
		Console.WriteLine("Enter Marks of Physics: ");
		int phyMarks=int.Parse(Console.ReadLine());
		
		Console.WriteLine("Enter Marks of Chemistry: ");
		int chemMarks=int.Parse(Console.ReadLine());
		
		int total= chemMarks+phyMarks+mathMarks;
		
		mathMarks >= 65 && chemMarks >= 50 && phyMarks >=55 && total>=180 ? Console.WriteLine("Eligible") :Console.WriteLine("Not Eligible");
		/*if(mathMarks >= 65 && chemMarks >= 50 && phyMarks >=55 && total>=180){
			Console.WriteLine("Eligible");
		}
		else{
			Console.WriteLine("Not Eligible");
		}*/
	}
}