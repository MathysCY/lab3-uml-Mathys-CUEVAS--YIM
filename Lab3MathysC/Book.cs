using System;

namespace Lab3MathysC
{
    /// <summary>
    /// Represents a library book with metadata, availability tracking, and borrow/return actions.
    /// </summary>
    public class Book
    {
        // Private backing fields
        private string _title = "";
        private string _author = "";
        private int _publicationYear;
        private int _pages;
        private bool _isAvailable = true;

        // Public properties with explicit getters and setters
        public string Title
        {
            get => _title;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _title = value.Trim();
                }
            }
        }

        public string Author
        {
            get => _author;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _author = value.Trim();
                }
            }
        }

        public int PublicationYear
        {
            get => _publicationYear;
            set
            {
                if (value > 0 && value <= DateTime.Now.Year)
                {
                    _publicationYear = value;
                }
            }
        }

        public int Pages
        {
            get => _pages;
            set
            {
                if (value > 0)
                {
                    _pages = value;
                }
            }
        }

        public bool IsAvailable
        {
            get => _isAvailable;
            set => _isAvailable = value;
        }

        // Parameterless constructor
        public Book()
        {
        }

        // Parameterized constructor
        public Book(string title, string author, int publicationYear, int pages, bool isAvailable = true)
        {
            Title = title;
            Author = author;
            PublicationYear = publicationYear;
            Pages = pages;
            IsAvailable = isAvailable;
        }

        // Helper method to compute the age of the book in years
        private int CalculateBookAge()
        {
            if (_publicationYear <= 0)
            {
                return 0;
            }

            return DateTime.Now.Year - _publicationYear;
        }

        // Marks the book as borrowed if it is currently available
        public void BorrowBook()
        {
            if (_isAvailable)
            {
                _isAvailable = false;
                Console.WriteLine($"\"{Title}\" has been borrowed.");
            }
            else
            {
                Console.WriteLine($"\"{Title}\" is currently not available.");
            }
        }

        // Marks the book as returned if it is currently borrowed
        public void ReturnBook()
        {
            if (!_isAvailable)
            {
                _isAvailable = true;
                Console.WriteLine($"\"{Title}\" has been returned.");
            }
            else
            {
                Console.WriteLine($"\"{Title}\" is already available.");
            }
        }

        // Displays formatted details about the book
        public void DisplayBookInfo()
        {
            string status = IsAvailable ? "Available" : "Borrowed";
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"Title           : {Title}");
            Console.WriteLine($"Author          : {Author}");
            Console.WriteLine($"Publication Year: {PublicationYear} ({CalculateBookAge()} years old)");
            Console.WriteLine($"Pages           : {Pages}");
            Console.WriteLine($"Status          : {status}");
            Console.WriteLine("----------------------------------------");
        }
    }
}
