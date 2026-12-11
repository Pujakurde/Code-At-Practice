using System.ComponentModel.DataAnnotations;

namespace OOP
{
    internal class Inheritance
    {
        class Person
        {
            public int age { get; set; }
            public string name { get; set; }
            public Person(int age, string name)
            {
                this.age = age;
                this.name = name;
            }
            public void display()
            {
                Console.WriteLine($"Name: {name}, Age: {age}");
            }
        }
        class Employee : Person
        {
            public int empId { get; set; }
            public string empName { get; set; }
            public Employee(int age, string name, int empId, string empName) : base(age, name)
            {
                this.empId = empId;
                this.empName = empName;
            }
            public void displayEmployee()
            {
                Console.WriteLine($"Employee ID: {empId}, Employee Name: {empName}");
            }
        }

        static void Main1(string[] args)
        {
            Employee e1=new Employee(30, "John", 101, "Software Engineer");
            e1.display();
            e1.displayEmployee();
        }
    }
}
