using BookStore.DAL;
using BookStore.DAL.Models;

class Program
{
    static void Main()
    {
        using var db = new BookStoreContext();

        if (!db.Users.Any())
        {
            db.Users.Add(new User { Login = "admin", Password = "1234" });
            db.SaveChanges();
        }

        if (!Login(db))
        {
            Console.WriteLine("Wrong login!");
            return;
        }

        while (true)
        {
            Console.WriteLine("\n1.Add Book\n2.Show Books\n3.Sell Book\n4.Delete Book\n5.Search\n6.Top Books\n0.Exit");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddBook(db); break;
                case "2": ShowBooks(db); break;
                case "3": SellBook(db); break;
                case "4": DeleteBook(db); break;
                case "5": Search(db); break;
                case "6": TopBooks(db); break;
                case "0": return;
            }
        }
    }

    static bool Login(BookStoreContext db)
    {
        Console.Write("Login: ");
        var login = Console.ReadLine();

        Console.Write("Password: ");
        var pass = Console.ReadLine();

        return db.Users.Any(u => u.Login == login && u.Password == pass);
    }

    static void AddBook(BookStoreContext db)
    {
        Console.Write("Title: ");
        var title = Console.ReadLine();

        Console.Write("Author: ");
        var author = Console.ReadLine();

        var book = new Book
        {
            Title = title,
            AuthorFullName = author,
            Quantity = 10,
            SalePrice = 100
        };

        db.Books.Add(book);
        db.SaveChanges();
    }

    static void ShowBooks(BookStoreContext db)
    {
        var books = db.Books.ToList();

        foreach (var b in books)
        {
            Console.WriteLine($"{b.Id} | {b.Title} | {b.AuthorFullName} | Qty: {b.Quantity}");
        }
    }

    static void SellBook(BookStoreContext db)
    {
        Console.Write("ID: ");
        int id = int.Parse(Console.ReadLine());

        var book = db.Books.Find(id);

        if (book != null && book.Quantity > 0)
        {
            book.Quantity--;
            book.SoldCount++;
            db.SaveChanges();
        }
    }

    static void DeleteBook(BookStoreContext db)
    {
        Console.Write("ID: ");
        int id = int.Parse(Console.ReadLine());

        var book = db.Books.Find(id);

        if (book != null)
        {
            db.Books.Remove(book);
            db.SaveChanges();
        }
    }

    static void Search(BookStoreContext db)
    {
        Console.Write("Title: ");
        var title = Console.ReadLine();

        var result = db.Books
            .Where(b => b.Title.Contains(title))
            .ToList();

        foreach (var b in result)
        {
            Console.WriteLine(b.Title);
        }
    }

    static void TopBooks(BookStoreContext db)
    {
        var top = db.Books
            .OrderByDescending(b => b.SoldCount)
            .Take(5)
            .ToList();

        foreach (var b in top)
        {
            Console.WriteLine($"{b.Title} Sold: {b.SoldCount}");
        }
    }
}
