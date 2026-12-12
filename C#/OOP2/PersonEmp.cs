using System;

namespace OOP
{
    public class Person
    {
        public string Name { get; set; } = string.Empty;
        public int No { get; set; }
        public string Email { get; set; } = string.Empty;

        public Person() { }

        public Person(string name, int no, string email)
        {
            Name = name;
            No = no;
            Email = email;
        }

        public virtual void Display()
        {
            Console.WriteLine($"Name: {Name} No: {No} Email: {Email}");
        }

        public override string ToString()
        {
            return $"Name: {Name} No: {No} Email: {Email}";
        }
    }

    public class Emp : Person
    {
        public int Empid { get; set; }
        public double Salary { get; set; }

        public Emp() { }

        public Emp(string name, int no, string email, int empid, double salary)
            : base(name, no, email)
        {
            Empid = empid;
            Salary = salary;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"EmpId: {Empid} Salary: {Salary}");
        }

        public override string ToString()
        {
            return $"{base.ToString()} EmpId: {Empid} Salary: {Salary}";
        }
    }

    internal class PersonEmpPoly
    {
        static void Main40(string[] args)
        {
            Emp e = new Emp("Puja", 123, "puja@gmail.com", 456, 50000);
            e.Display();
            Console.WriteLine(e); 

            

            Person p = new Emp("Dnyaneshwari", 555, "dnyaneshwari@gmail.com", 789, 60000);
            p.Display();
            Console.WriteLine(p);
        }
    }
}
