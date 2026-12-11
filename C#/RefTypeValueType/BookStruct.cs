using System;
namespace RefTypeValueType
{
    struct Book
    {
        public int bookId;
        public string bookName;
        public string author;
        public double price;

        int[] bookArray;

        public Book()
        {
            bookArray = new int[3];

        }

        public void Display()
        {
            for (int i = 0; i < bookArray.Length; i++)
            {
                Console.WriteLine("Enter Book ID: ");
                bookId = int.Parse(Console.ReadLine());
                Console.WriteLine("Enter Book Name: ");
                bookName = Console.ReadLine();
                Console.WriteLine("Enter Author Name: ");
                author = Console.ReadLine();
                Console.WriteLine("Enter Price: ");
                price = double.Parse(Console.ReadLine());

                Console.WriteLine($"Book ID: {bookId} Book Name: {bookName} Author: {author} Price: {price}");
            }
        }
    }
    
}
