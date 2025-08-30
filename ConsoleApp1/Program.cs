namespace ConsoleApp1
    using System;
using System.Collections.Generic;
using System.Linq;

// صنف الكتاب
public class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public string ISBN { get; set; }
    public bool IsAvailable { get; set; }

    public Book(string title, string author, string isbn)
    {
        Title = title;
        Author = author;
        ISBN = isbn;
        IsAvailable = true; // الكتاب متاح افتراضيًا
    }

    public void Borrow()
    {
        if (IsAvailable)
        {
            IsAvailable = false;
            Console.WriteLine($"تم استعارة الكتاب: {Title}");
        }
        else
        {
            Console.WriteLine($"الكتاب غير متاح للاستعارة: {Title}");
        }
    }

    public void Return()
    {
        IsAvailable = true;
        Console.WriteLine($"تم إرجاع الكتاب: {Title}");
    }

    public override string ToString()
    {
        string status = IsAvailable ? "متاح" : "مستعار";
        return $"{Title} - {Author} (رقم ISBN: {ISBN}) - الحالة: {status}";
    }
}

// صنف المكتبة
public class Library
{
    private List<Book> books = new List<Book>();

    public void AddBook(string title, string author, string isbn)
    {
        Book newBook = new Book(title, author, isbn);
        books.Add(newBook);
        Console.WriteLine($"تمت إضافة الكتاب: {title}");
    }

    public void SearchByTitle(string title)
    {
        var foundBooks = books.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();

        if (foundBooks.Any())
        {
            Console.WriteLine($"\nنتائج البحث عن '{title}':");
            foreach (var book in foundBooks)
            {
                Console.WriteLine(book);
            }
        }