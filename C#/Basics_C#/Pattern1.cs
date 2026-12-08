using System;

class Program
{
    public static void Main(string[] args)
    {
	/*
		Pattern1: 
		 *  *  *  *  *
		 *  *  *  *
		 *  *  *
		 *  *
		 *
	
        for(int i=5;i>=1;i--){
			for(int j=1;j<=i;j++){
				Console.Write(" * ");
			}
			Console.WriteLine();
		}
	*/
		int n=5;
		for(int i=1;i<=n;i++)
		{
			for(int j=1;j<i;j++){
				Console.Write(" ");
			}

			for(int j=1;j<=n-i+1;j++){
				Console.Write("* ");
			}
			
			Console.WriteLine();
		}
    }
}
