using System;

namespace DelegatesDemo
{
    public delegate void MyDel(string s);
    internal class DelSingleClass
    {


    }
    internal class DelMultiClass
    {
        public static void Upper(string s)
        {
            
            Console.WriteLine("Upper case: " + s.ToUpper());
        }

        public void Lower(string s)
        {
            Console.WriteLine("Lower case: " + s.ToLower());
        }

        public void Print(string s)
        {
            Console.WriteLine("Printing...: " + s);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
          
            MyDel d = DelMultiClass.Upper;
            d("Hello World");

            //Invoke() method
            d.Invoke("Hello Again");


            DelMultiClass n = new DelMultiClass();
            MyDel d2 = new MyDel(n.Lower);
            d2 += n.Print;
            d2("Multicast Test");
        }
    }
}
