using System;
using System.Collections.Generic;
using System.Text;

namespace OOP
{
    internal class StudentHasAddress1
    {
        class Address
        {
            public string city { get; set; }
            public string state { get; set; }
            public Address() { }
            public Address(string city, string state)
            {
                this.city = city;
                this.state = state;
            }
            public void displayAddress()
            {
                Console.WriteLine($"City: {city} State: {state}");
            }

        }
        class Student
        {
            public int rollNo { get; set; }
            public string Studentname { get; set; }
            public Address address { get; set; }

            public Student() { }
            public Student(int rollNo ,string Studentname, Address address)
            {
                this.rollNo = rollNo;
                this.Studentname = Studentname;
                this.address = address;
            }
            public void displayStudent()
            {
                //address.displayAddress();
                Console.WriteLine($"Roll No: {rollNo} Student Name: {Studentname} City: {address.city} State: {address.state}");
            }

        }
        static void Main(string[] args)
        {
            Student s1=new Student() {rollNo=1,Studentname="Puja",address=new Address() { city = "Pune", state = "Maharashtra" }};
            s1.displayStudent();
        
        }
    }
}
