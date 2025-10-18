using System;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book();
            book.Title = "Война и мир";
            book.Author = "Толстой";
            book.Year = 1980;
            book.IsAvailable = true;
            book.PrintIfo();
            Book book1 = new Book();
            book1.IsAvailable = false;
            book1.PrintIfo();
        }
    }
}