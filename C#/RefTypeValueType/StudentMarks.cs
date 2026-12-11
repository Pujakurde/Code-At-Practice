using System;
using System.Collections.Generic;
using System.Text;

namespace RefTypeValueType
{
    internal class StudentMarks
    {
        String[] marks;
        public StudentMarks()
        {
            marks = new string[5];
        }
        public string this[int subject]
        {
            get
            {
                return marks[subject];
            }
            set
            {
                marks[subject] = value;
            }
        }
        static void Main(string[] args)
        {
            StudentMarks student = new StudentMarks();
            student[0] = "Maths: 90";
            student[1] = "Science: 85";
            student[2] = "English: 88";
            student[3] = "History: 92";
            student[4] = "Geography: 80";
            foreach(var item in student.marks)
            {
                Console.WriteLine(item);
            }
        }
         
    }
}
