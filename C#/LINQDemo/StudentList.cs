using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;

namespace LINQDemo
{
    class Student
    {
        public int No { get; set; }
        public string Name { get; set; }
        public string Language { get; set; }
        public int Age { get; set; }
        public string City { get; set; }
        public Student() { }

        public Student(int no, string name, string language,int age,string city)
        {
            No = no;
            Name = name;
            Language= language;
            Age = age;
            City = city;
        }
        public override string ToString()
        {
            return $"No: {No}, Name: {Name},Language: {Language}, Age: {Age} ,City {City}";
        }
    }
    internal class StudentList
    {
        static void Main(string[] args)
        {
            List<Student> stds= new List<Student>
            {
                new Student{No=123,Name="Arun",Language="C#",Age=23,City="Pune"},
                new Student{No=124,Name="Alshay",Language="C#",Age=20,City="Pune"},
                new Student{No=125,Name="Rama",Language="C#",Age=22,City="Nashik"},
                new Student{No=126,Name="Riya",Language="C#",Age=25,City="Nagar"},
                new Student{No=127,Name="Amar",Language="java",Age=20,City="Pune"},
                new Student{No=128,Name="Vidya",Language="Vb",Age=22,City="Nashik"},
                new Student{No=129,Name="Prajakta",Language="java",Age=25,City="Nagar"},
                
                
            };

            Console.WriteLine("Query Syntax: ");
            var res = from s in stds.ToList() where s.City.ToLower().StartsWith("Pune") select s;
            Console.WriteLine("City Starting with Pune: "+string.Join(", ",res));
            Console.WriteLine();

            Console.WriteLine("Method Syntax: ");
            var res10 = stds.Where(n => n.City.ToLower().StartsWith("Pune"));
            Console.WriteLine("City Starting with Pune: " + string.Join(", ", res10));
            Console.WriteLine();


            Console.WriteLine("Query Syntax: ");
            var res1 = (from s in stds select s.Age).Average();
            Console.WriteLine("Average age of student : " + string.Join(", ", res1));
            Console.WriteLine();

            Console.WriteLine("Method Syntax: ");
            var res20 = stds.Select(s => s.Age).Average();
            Console.WriteLine("Average age of student : " + string.Join(", ", res20));
            Console.WriteLine();


            Console.WriteLine("Query Syntax: ");
            var res2= (from s in stds select s.Age).Average();
            Console.WriteLine("Average age of student : " + string.Join(", ", res2));
            Console.WriteLine();

            Console.WriteLine("Method Syntax: ");
            var res30 = stds.Select(s => s.Age).Average();
            Console.WriteLine("Average age of student : " + string.Join(", ", res30));
            Console.WriteLine();

        }
    }
}
