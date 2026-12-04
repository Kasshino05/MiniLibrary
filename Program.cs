using System;
using System.Collections.Generic;

class Program
{
    static List<Book> books = new List<Book>();

    static void Main(string[] args)
    {
        Console.WriteLine("=== MiniLibrary ===");
        Console.WriteLine("Your little library management system!");
        Console.WriteLine();

        bool running = true;

        while (running)
        {
            ShowMenu();

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddBook();
                    break;

                case "2":
                    ShowBooks();
                    break;

                case "3":
                    SearchBooks();
                    break;

                case "4":
                    BorrowBook();
                    break;

                case "5":
                    ReturnBook();
                    break;

                case "6":
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid option!");
                    break;
            }
        }

        Console.WriteLine("Goodbye!");
    }

    static void ShowMenu()
    {
        Console.WriteLine("1. Add a book");
        Console.WriteLine("2. Show all books");
        Console.WriteLine("3. Search for a book");
        Console.WriteLine("4. Borrow a book");
        Console.WriteLine("5. Return a book");
        Console.WriteLine("6. Exit");
    }

    static void AddBook()
    {
        Console.Write("Enter book title: ");
        string title = Console.ReadLine() ?? "";

        Console.Write("Enter author: ");
        string author = Console.ReadLine() ?? "";

        Console.Write("Enter publication year: ");
        int publicationYear = Convert.ToInt32(Console.ReadLine());

        Book newBook = new Book();

        newBook.Title = title;
        newBook.Author = author;
        newBook.PublicationYear = publicationYear;
        newBook.IsAvailable = true;

        books.Add(newBook);

        Console.WriteLine("Book added successfully!");
    }

    static void ShowBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("No books in the library yet!");
            return;
        }
        foreach (Book book in books)
        {
            Console.WriteLine($"Title: {book.Title}");
            Console.WriteLine($"Author: {book.Author}");
            Console.WriteLine($"Publication year: {book.PublicationYear}");
            string status = book.IsAvailable ? "Available" : "Borrowed";
            Console.WriteLine($"Status: {status}");
            Console.WriteLine();
        }
    }

    static void SearchBooks()
    {
        Console.Write("Enter a title or author to search for: ");
        string search = Console.ReadLine() ?? "";

        bool found = false;
        foreach (Book book in books)
        {
            if (book.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            book.Author.Contains(search, StringComparison.OrdinalIgnoreCase))
            {
                found = true;

                Console.WriteLine($"Title: {book.Title}");
                Console.WriteLine($"Author: {book.Author}");
                Console.WriteLine($"Publication year: {book.PublicationYear}");
                Console.WriteLine();
            }
        }
        if (!found)
        {
            Console.WriteLine("No matching books found!");
        }
    }

    static void BorrowBook()
    {
        Console.Write("Enter the title of the book to borrow: ");
        string title = Console.ReadLine() ?? "";

        bool found = false;

        foreach (Book book in books)
        {
            if (book.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                found = true;
                if (book.IsAvailable)
                {
                    book.IsAvailable = false;
                    Console.WriteLine("Book borrowed successfully!");
                }
                else
                {
                    Console.WriteLine("Sorry, this book is already borrowed!");
                }
            }
        }

        if (!found)
        {
            Console.WriteLine("Book not found!");
        }
    }

    static void ReturnBook()
    {
        Console.Write("Enter the title of the book to return: ");
        string title = Console.ReadLine() ?? "";

        bool found = false;

        foreach (Book book in books)
        {
            if (book.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                found = true;

                if (!book.IsAvailable)
                {
                    book.IsAvailable = true;
                    Console.WriteLine("Book returned successfully!");
                }
                else
                {
                    Console.WriteLine("This book hasn't been borrowed!");
                }
            }
        }

        if (!found)
        {
            Console.WriteLine("Book not found!");
        }
    }
}