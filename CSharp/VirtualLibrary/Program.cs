
using System;
using System.Collections.Generic;

class Book
{
    public string Title { get; set; }
    public string Author { get; set; }
    public bool IsAvailable { get; set; }

    public Book(string title, string author)
    {
        Title = title;
        Author = author;
        IsAvailable = true;
    }

    public void DisplayInfo()
    {
        string status = IsAvailable ? "Available" : "Borrowed";

        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Author: {Author}");
        Console.WriteLine($"Status: {status}");
    }

    public bool Borrow()
    {
        if (IsAvailable)
        {
            IsAvailable = false;
            return true;
        }

        return false;
    }

    public void ReturnBook()
    {
        IsAvailable = true;
    }
}


class Member
{
    public string Name { get; set; }
    public int MemberId { get; set; }
    public List<Book> BorrowedBooks { get; set; }

    public Member(string name, int memberId)
    {
        Name = name;
        MemberId = memberId;
        BorrowedBooks = new List<Book>();
    }

    public bool BorrowBook(Book book)
    {
        if (book.Borrow())
        {
            BorrowedBooks.Add(book);

            Console.WriteLine($"{Name} borrowed '{book.Title}'.");
            return true;
        }
        else
        {
            Console.WriteLine($"'{book.Title}' is not available.");
            return false;
        }
    }

    public bool ReturnBook(Book book)
    {
        if (BorrowedBooks.Contains(book))
        {
            book.ReturnBook();
            BorrowedBooks.Remove(book);

            Console.WriteLine($"{Name} returned '{book.Title}'.");
            return true;
        }
        else
        {
            Console.WriteLine($"{Name} has not borrowed this book.");
            return false;
        }
    }
}


class Loan
{
    public Book Book { get; set; }
    public Member Member { get; set; }
    public bool IsReturned { get; set; }

    public Loan(Book book, Member member)
    {
        Book = book;
        Member = member;
        IsReturned = false;
    }

    public bool CompleteReturn()
    {
        if (!IsReturned)
        {
            if (Member.ReturnBook(Book))
            {
                IsReturned = true;
                return true;
            }
        }
        else
        {
            Console.WriteLine("This book has already been returned.");
        }

        return false;
    }

    public void DisplayLoanInfo()
    {
        string status = IsReturned ? "Returned" : "Active";

        Console.WriteLine($"Member: {Member.Name}");
        Console.WriteLine($"Book: {Book.Title}");
        Console.WriteLine($"Loan Status: {status}");
    }
}


class Program
{
    static void Main()
    {
        Book book1 = new Book(
            "the fault in our stars",
            "John Green"
        );

        Book book2 = new Book(
            "thinking fast and slow",
            "Daniel Kahneman"
        );

        Book book3 = new Book(
            "the stranger",
            "Albert Camus"
        );

        Member member1 = new Member("abdou chebil", 111);
        Member member2 = new Member("soundous benabbes", 112);

        if (member1.BorrowBook(book1))
        {
            Loan loan1 = new Loan(book1, member1);

            Console.WriteLine("\n--- Loan Information ---");
            loan1.DisplayLoanInfo();

            Console.WriteLine("\n--- Returning Book ---");
            loan1.CompleteReturn();

            Console.WriteLine("\n--- Updated Loan Information ---");
            loan1.DisplayLoanInfo();

            Console.WriteLine("\n--- Updated Book Information ---");
            book1.DisplayInfo();
        }
    }
}
