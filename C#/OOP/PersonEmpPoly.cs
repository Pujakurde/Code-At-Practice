using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OOP
{
    internal class PersonEmpPoly
    {
        class Person
        {
            public string Name { get; set; }
            public int No { get; set; }

            public string Email { get; set; }   
            public Person(){}
            public Person(string Name, int No, string Email)
            {
                this.Name = Name;
                this.No = No;
                this.Email = Email;
            }
            public virtual void Display()
            {
                Console.WriteLine($"Name: {Name} No: {No} Email: {Email}");
            }
        }
        class Emp : Person
        { 
            public int Empid { get; set; }
            public double Salary { get; set; }

            public Emp() { }
            public Emp(string Name, int No, string Email, int Empid, double Salary) : base(Name, No, Email)
            {
                this.Empid  = Empid;
                this.Salary = Salary;
            }
            public override void Display()
            {
                base.Display();
                Console.WriteLine($"EmpId: {Empid} Salary: {Salary}");
            }
        }
        static void Main(string[] args)
        {
            Emp e = new Emp("Puja", 123, "puja@gmail.com", 456, 50000);
            e.Display();

            Person p=new Emp("Dnyaneshwari",555,"dnyaneshwari@gmail.com",789,60000);
            p.Display();
        }
    }
}
