using System;

namespace RefTypeValueType
{
    internal class BoxingUnboxing
    {
        static void Main4(string[] args)
        {
            int num = 10;
            object obj = num;   // Wrapping the number inside an object (Boxing)
            int b = (int)obj; // Pulling the number back out of the object (Unboxing)
            Console.WriteLine(obj);

            int d = (int)obj;//unboxing
            Console.WriteLine(d);

            
            // Console.WriteLine(obj + 5); // Won't compile because C# sees 'obj' as a generic object, not a number
            Console.WriteLine("Math with b: " + (b + 5)); // Works fine since 'b' is a normal int (prints 15)

            
            b = 99; // Updating 'b' won't affect obj because they hold separate copies
            Console.WriteLine("Value of obj: " + obj); // Still 10
            Console.WriteLine("Value of b: " + b);     // Now 99

            
            obj = null; // Allowed because objects can be empty (null)
            // b = null; // Won't compile because a standard int must always hold a number
            Console.WriteLine("obj is now null: " + (obj == null)); // Prints True
        }
    }
}
