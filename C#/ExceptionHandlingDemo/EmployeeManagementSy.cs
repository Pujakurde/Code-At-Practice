using System;
using System.Collections.Generic;
using System.Text;

namespace ExceptionHandlingDemo
{
    internal class EmployeeManagementSy
    {
        class InvalidAgeException : Exception
        {
            public InvalidAgeException(string message) : base(message)
            {
            }
        }
        class Employee
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int age { get; set; }
            public Employee(int id, string name, int age)
            {
                this.Id = id;
                this.Name = name;
                this.age = age;
            }
            public void DisplayDetails()
            {
                Console.WriteLine("Employee Details:  ");
                Console.WriteLine("Id: {0}", Id);
                Console.WriteLine("Name: {0}", Name);
                Console.WriteLine("Age: {0}", age);
            }
        }
        static void Main(string[] args)
        {
            try
            {
                

                Console.WriteLine("Enter Employee Id: ");
                int id = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Employee Name: ");
                string name = Console.ReadLine();
                Console.WriteLine("Enter Employee Age: ");
                int age = int.Parse(Console.ReadLine());
                if (age > 18 && age < 60)
                {
                    Employee emp = new Employee(id, name, age);
                    emp.DisplayDetails();
                }
                else
                {
                    throw new InvalidAgeException("Age should be between 18 and 60");
                }
            }
            catch (InvalidAgeException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally block executed");
            }
        }
}
}
