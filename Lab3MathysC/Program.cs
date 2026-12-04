using System;

namespace Lab3MathysC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Lab 3: Library Book Management Demo ===\n");

            // 1. Instantiate using the parameterless constructor and assign properties via setters
            Book book1 = new Book();
            book1.Title = "The Pragmatic Programmer";
            book1.Author = "Andrew Hunt & David Thomas";
            book1.PublicationYear = 1999;
            book1.Pages = 352;

            // Read properties via getters
            Console.WriteLine($"Created Book 1: {book1.Title} by {book1.Author} ({book1.PublicationYear})");
            book1.DisplayBookInfo();

            // Call methods on book1
            book1.BorrowBook();
            book1.DisplayBookInfo();
            book1.ReturnBook();

            Console.WriteLine();

            // 2. Instantiate using the parameterized constructor
            Book book2 = new Book("Clean Code", "Robert C. Martin", 2008, 464);
            book2.DisplayBookInfo();

            // Call methods on book2 (including an attempt to borrow an already borrowed book)
            book2.BorrowBook();
            book2.BorrowBook();
            book2.ReturnBook();
        }
    }
}
