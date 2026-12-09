namespace StringArray
{
    internal class Program
    {
        public static void Main1(string[] args)
        {
            string[] s = new string[10] { "Puja", "Khushbu", "Dyna", "Rucha","Bhumi","Shruti","Divya","Diksha","Lisha","Riya" };
            //1.display 10 strings in the array using for loop
            for (int i = 0; i < s.Length; i++)
            {
                Console.Write(s[i]+" ");
            }

            Console.WriteLine(); 
            
            //2.display 10 strings in the array uppercase
            Console.WriteLine("Uppercase:");
            for (int i = 0; i < s.Length; i++)
            {
                Console.Write(s[i].ToUpper()+" ");
            }

            Console.WriteLine();

            //3.display 10 strings in the array lowercase
            Console.WriteLine("Lowercase:");
            for (int i = 0; i < s.Length; i++)
            {
                Console.Write(s[i].ToLower()+ " ");
            }
            Console.WriteLine();

            //4.ascending order
            Console.WriteLine("Ascending order");
            for (int i = 0; i < s.Length; i++)
            {
                Array.Sort(s);
                Console.Write(s[i]+ " ");
            }

            Console.WriteLine();
            // 5. Descending order 
            Console.WriteLine("\nDescending order:");
            Array.Reverse(s);
            for (int i = 0; i < s.Length; i++)
            {
                Console.Write(s[i] + " ");
            }
            Console.WriteLine();

            // 6. Reverse String
            Console.WriteLine("\nReverse String :");
            Array.Reverse(s);
            for (int i = 0; i < s.Length; i++)
            {
                Console.Write(s[i] + " ");
            }
            Console.WriteLine();

            // 7. Reverse each individual string
            Console.WriteLine("\nReverse each individual string:");
            for (int i = 0; i < s.Length; i++)
            {
                char[] charArray = s[i].ToCharArray();
                Array.Reverse(charArray);
                Console.Write(new string(charArray) + " ");
            }
            Console.WriteLine();

            //8.max length of the string
            //Console.WriteLine("Maximum Length : ");
            int maxLength = 0;
            for (int i = 0; i < s.Length; i++)
            {
                
                if (s[i].Length > s[maxLength].Length)
                {
                    maxLength = i;
                }
            }
            Console.WriteLine("Maximum Length: " + s[maxLength]);
            Console.WriteLine();

            //9.min length of the string
            int minLength = 0;
            for (int i = 0; i < s.Length; i++)
            {

                if (s[i].Length < s[minLength].Length)
                {
                    minLength = i;
                }
            }
            Console.WriteLine("Minimum Length: " + s[minLength]);

        }
    }
}
