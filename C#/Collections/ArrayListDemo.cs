using System.Collections;

namespace Collections
{
    internal class ArrayListDemo
    {
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList();
            list.Add(1);
            list.Add("Hi");
            list.Add(3.14f);
            list.Add(false);
            list.Add(DateTime.Now);
            Console.WriteLine("Array List:");
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }

            //Add element
            list.Add(10.5);
            list.Add("Vincent");
            list.Add("Hello");
            //remove elment
            list.Remove("Hii");
            //remove at particular index
            list.Remove(2);
            //print all string present in the list
            Console.WriteLine("Modified Array List:");
            foreach (var item in list)
            {
                if (item is string)
                {
                    Console.WriteLine(item);
                }
            }

            int sum = 0;
            foreach(var item in list)
            {
                if(item is int)
                {
                    sum += (int)item;
                }
            }
            Console.WriteLine($"Sum: {sum}");

            Console.WriteLine("Modified Array List:");
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }

        }
    }
}
