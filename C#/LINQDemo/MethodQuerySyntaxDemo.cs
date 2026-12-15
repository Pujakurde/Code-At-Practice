namespace LINQDemo
{
    internal class MethodQuerySyntaxDemo
    {
        static void Main1(string[] args)
        {
            //method Syntax:
            Console.WriteLine("Method Syntax: ");
            int[] intnumbers = { 60, 80, 50, 90, 10, 30, 70, 40, 20, 100 };
            Console.WriteLine("Count: "+intnumbers.Count());
            Console.WriteLine();

            Console.WriteLine("Count where element is > 40: "+intnumbers.Where(a=>a>40).Count());
            Console.WriteLine();

            var nos=intnumbers.Where(a => a <10 && a<60).ToList();
            Console.WriteLine("Count where element is between 10 and 60: " + nos.Count());
            Console.WriteLine();

            var nos1 = intnumbers.OrderBy(b => b).ToList();
            Console.WriteLine("Ascending order: " + string.Join(", ", nos1));
            Console.WriteLine();

            var nos2 = intnumbers.OrderByDescending(b => b).ToList();
            Console.WriteLine("Descending order: " + string.Join(", ", nos2));
            Console.WriteLine();

            //query syntax
            Console.WriteLine("Query Syntax: ");
            var result = from n in intnumbers where n > 0 select n;
            Console.WriteLine("Count: "+result.Count());
            Console.WriteLine();

            var result1 = from n in intnumbers where n > 40 select n;
            Console.WriteLine("Count where element is > 40: " + result1.Count());
            Console.WriteLine();

            var result2 = from n in intnumbers where n > 10 && n<60 select n;
            Console.WriteLine("Count where element is between 10 and 60: " + result2.Count());
            Console.WriteLine();

            var result3 = from n in intnumbers where n > 0 orderby n select n;
            Console.WriteLine("Ascending order: " + string.Join(", ", result3));
            Console.WriteLine();
           // Console.WriteLine("Ascending order: " +  result3);//System.Linq.Enumerable+OrderedIterator`2[System.Int32,System.Int32]

            var result4 = from n in intnumbers where n > 0 orderby n descending select n;
            Console.WriteLine("Descending order: " + string.Join(", ", result4));
            Console.WriteLine();
        }
    }
}
