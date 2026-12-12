using System;
using System.Collections.Generic;
using System.Text;

namespace OOP2
{
    public partial class MyBook
    {
        public int BookId { get; set; }
        public string NameBook { get; set; }="";
        public float Price { get; set; }
        public string Author { get; set; } = "";

        public MyBook() { }
        public MyBook(int bookId, string nameBook, float price, string author)
        {
            BookId = bookId;
            NameBook = nameBook;
            Price = price;
            Author = author;
        }



    }
}
