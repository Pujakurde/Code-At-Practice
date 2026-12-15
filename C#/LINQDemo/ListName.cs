using System;
using System.Collections.Generic;
using System.Text;

namespace LINQDemo
{
    internal class ListName
    {
        static void Main2(string[] args)
        {
            List<string> list = new List<string>();
            list.Add("Orange");
            list.Add("Cherry");
            list.Add("Banana");
            list.Add("Strawberry");
            list.Add("Mango");
            list.Add("Fig");
            Console.WriteLine("Count of elements: " +list.Count());

            Console.WriteLine("----------------Method Syntax----------------");
            var res = list.Where(n => n.Length > 3);
            Console.WriteLine("Count of elements having length > 3: " + res.Count());
            Console.WriteLine();

            var res1 = list.Where(n => n.Length >4 && n.Length < 7);
            Console.WriteLine("Count of elements having length between 4 and 7: " + res1.Count());
            Console.WriteLine();

            var res10 = list.OrderBy(b => b).ToList();
            Console.WriteLine("Ascending order: " + string.Join(", ", res10));
            Console.WriteLine();

            var res20 = list.OrderByDescending(b => b).ToList();
            Console.WriteLine("Descending order: " + string.Join(", ", res20));
            Console.WriteLine();

            var res30 = list.Where(n => n.Length > 5);
            Console.WriteLine("Elements having length > 5: " + string.Join(", ", res30));
            Console.WriteLine();

            var res40 = list.Where(n => n.ToLower().StartsWith("m"));
            Console.WriteLine("Elements starting from the m: " + string.Join(", ", res40));
            Console.WriteLine();

            var res50 = list.Where(n => n.ToLower().EndsWith("rry"));
            Console.WriteLine("Elements ending with rry: " + string.Join(", ", res50));
            Console.WriteLine();

            Console.WriteLine("------------------Query Syntax------------ ");

            Console.WriteLine();
            var resa=from n in list where n.Length > 3 select n;
            Console.WriteLine("Count of elements having length > 3: " + resa.Count());
            Console.WriteLine();

            var resb = from n in list where n.Length > 4 && n.Length<7 select n;
            Console.WriteLine("Count of elements having length between 4 and 7: " + resb.Count());
            Console.WriteLine();

            var result3 = from n in list orderby n select n;
            Console.WriteLine("Ascending order: " + string.Join(", ", result3));
            Console.WriteLine();
            
            var result4 = from n in list orderby n descending select n;
            Console.WriteLine("Descending order: " + string.Join(", ", result4));
            Console.WriteLine();

            var result5 =  from n in list where n.Length > 5 select n;
            Console.WriteLine("Elements having length > 5: " + string.Join(", ", result5));
            Console.WriteLine();

            var result6 =from n in list where n.ToLower().StartsWith("m") select n;
            Console.WriteLine("Elements starting from the m: "+ string.Join(", ", result6));
            Console.WriteLine();

            var result7 = from n in list where n.ToLower().EndsWith("rry") select n;
            Console.WriteLine("Elements ending with rry: " + string.Join(", ", result7));
            Console.WriteLine();
        }
    }
}
