using System;
using System.Collections.Generic;
using System.Text;

namespace RefTypeValueType
{
    enum days
    {
        Monday=1,
        Tuesday=2,
        Wednesday = 3,
        Thursday=4,
        Friday=5,
        Saturday=6,
        Sunday=7,

        Invalid,
    }
    enum months
    {
        January = 1,
        February = 2,
        March = 3,
        April = 4,
        May = 5,
        June = 6,
        July = 7,
        August = 8,
        September = 9,
        October = 10,
        November = 11,
        December = 12
    }
    internal class Enumeration
    {
        static void Main1(string[] args)
        {
            days day = days.Monday;
            Console.WriteLine(day);
            Console.WriteLine((int)day);
            foreach (var item in Enum.GetNames(typeof(days)))
            {
                Console.WriteLine(item);
            }
            months month=months.January;
            Console.WriteLine(month);
            Console.WriteLine((int)month);
            foreach (var item in Enum.GetNames(typeof(months)))
            {
                Console.WriteLine(item);
            }


        }


    }
}
