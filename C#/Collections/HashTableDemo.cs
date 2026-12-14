using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Collections
{
    internal class HashTableDemo
    {
        static void Main(string[] args)
        {
            Hashtable ht = new Hashtable();
            ht.Add("Puja", 12345678);
            ht.Add("Nano", 1234567);
            ht.Add("Khushbu", 45678);
            ht.Add("Aarya",2345646);
            ht.Add("Rucha", 234567);

            foreach(DictionaryEntry item in ht)
            {
                Console.WriteLine($"Name: { item.Key} Number: {item.Value}");
            }

            Console.WriteLine("Enter the name to find name: ");
            string name = Console.ReadLine();

            if (ht.ContainsKey(name))
            {
                Console.WriteLine($"Name {name} found.");
            }
            else
            {
                Console.WriteLine("No similar records");
            }
            Console.WriteLine("Enter the number to find name: ");
            string num = Console.ReadLine();

            if (ht.ContainsValue(num))
            {
                Console.WriteLine($"Number {num} found.");
            }
            else
            {
                Console.WriteLine("No similar records.");
            }
            Console.WriteLine("Enter the name to remove name: ");
            string nameToRemove = Console.ReadLine();

            if (ht.ContainsKey(nameToRemove))
            {
                ht.Remove(nameToRemove);
                Console.WriteLine($"Name {nameToRemove} remove.");
            }
            else
            {
                Console.WriteLine("No similar records");
            }

        }
    }
}
