using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Globalization;

public class Library
{
    public List<Book> Books { get; private set; } = new();
    public List<Reader> Readers { get; private set; } = new();
    public List<Hall> Halls { get; private set; } = new();

    public void LoadData()
    {
        LoadBooks("books.txt");
        LoadHalls("halls.txt");
        LoadReaders("readers.txt");
        LinkReadersToHalls();
    }

    private void LoadBooks(string path)
    {
        foreach (var line in File.ReadAllLines(path))
        {
            var p = line.Split(';');
            Books.Add(new Book
            {
                Key = int.Parse(p[0]),
                Name = p[1],
                Author = p[2],
                Year = int.Parse(p[3]),
                Code = p[4],
                Count = int.Parse(p[5]),
                Rating = double.Parse(p[6], CultureInfo.InvariantCulture)
            });
        }
    }

    private void LoadHalls(string path)
    {
        foreach (var line in File.ReadAllLines(path))
        {
            var p = line.Split(';');
            Halls.Add(new Hall
            {
                Key = int.Parse(p[0]),
                Name = p[1],
                Spec = p[2],
                Places = int.Parse(p[3])
            });
        }
    }

    private void LoadReaders(string path)
    {
        foreach (var line in File.ReadAllLines(path))
        {
            var p = line.Split(';');
            Readers.Add(new Reader
            {
                Key = int.Parse(p[0]),
                FIO = p[1],
                Ticket = int.Parse(p[2]),
                Birth = DateTime.Parse(p[3]),
                Phone = p[4],
                Education = p[5],
                HallKey = int.Parse(p[6]),
                BorrowedCodes = p.Length > 7 && p[7] != "" ? p[7].Split(',').ToList() : new List<string>()
            });
        }
    }

    private void LinkReadersToHalls()
    {
        foreach (var reader in Readers)
        {
            var hall = Halls.FirstOrDefault(h => h.Key == reader.HallKey);
            hall?.Readers.Add(reader);
        }
    }

    // ===== Запити =====

    public void ShowBooksByReaders()
    {
        foreach (var reader in Readers)
        {
            string books = reader.BorrowedCodes.Count > 0 ? string.Join(", ", reader.BorrowedCodes) : "немає";
            Console.WriteLine($"{reader.FIO}: {books}");
        }
    }

    public void ShowFreePlaces()
    {
        foreach (var hall in Halls)
            Console.WriteLine(hall);
    }

    public void ShowBooksOfAuthorInHall(string author, int hallKey)
    {
        var readersInHall = Readers.Where(r => r.HallKey == hallKey);
        var codes = readersInHall.SelectMany(r => r.BorrowedCodes).Distinct();
        var count = Books.Count(b => b.Author == author && codes.Contains(b.Code));
        Console.WriteLine($"Кількість книг автора '{author}' у залі {hallKey}: {count}");
    }

    public void ShowReadersWithUniqueBooks()
    {
        var uniqueBooks = Books.Where(b => b.Count == 1).Select(b => b.Code);
        var readers = Readers.Where(r => r.BorrowedCodes.Any(c => uniqueBooks.Contains(c)));
        foreach (var r in readers)
            Console.WriteLine(r.FIO);
    }

    public void ShowTopRatedBooks()
    {
        double maxRating = Books.Max(b => b.Rating);
        foreach (var b in Books.Where(b => b.Rating == maxRating))
            Console.WriteLine(b);
    }

    // ===== Операції =====

    public void AddReader()
    {
        Console.Write("ПІБ: ");
        string fio = Console.ReadLine();
        Console.Write("Номер квитка: ");
        int ticket = int.Parse(Console.ReadLine());
        Console.Write("Дата народження (yyyy-MM-dd): ");
        DateTime birth = DateTime.Parse(Console.ReadLine());
        Console.Write("Телефон: ");
        string phone = Console.ReadLine();
        Console.Write("Освіта: ");
        string edu = Console.ReadLine();
        Console.Write("Номер залу: ");
        int hall = int.Parse(Console.ReadLine());

        var newReader = new Reader
        {
            Key = Readers.Count + 1,
            FIO = fio,
            Ticket = ticket,
            Birth = birth,
            Phone = phone,
            Education = edu,
            HallKey = hall
        };

        Readers.Add(newReader);
        Halls.First(h => h.Key == hall).Readers.Add(newReader);
        Console.WriteLine("✅ Читача додано!");
    }

    public void WriteOffBook(string code)
    {
        var book = Books.FirstOrDefault(b => b.Code == code);
        if (book != null)
        {
            Books.Remove(book);
            Console.WriteLine($"Книгу '{book.Name}' списано.");
        }
        else Console.WriteLine("Книгу не знайдено.");
    }

    public void AddBook()
    {
        Console.Write("Назва: ");
        string name = Console.ReadLine();
        Console.Write("Автор: ");
        string author = Console.ReadLine();
        Console.Write("Рік: ");
        int year = int.Parse(Console.ReadLine());
        Console.Write("Шифр: ");
        string code = Console.ReadLine();
        Console.Write("Кількість екземплярів: ");
        int count = int.Parse(Console.ReadLine());
        Console.Write("Рейтинг: ");
        double rating = double.Parse(Console.ReadLine());

        Books.Add(new Book
        {
            Key = Books.Count + 1,
            Name = name,
            Author = author,
            Year = year,
            Code = code,
            Count = count,
            Rating = rating
        });
        Console.WriteLine("✅ Книгу додано!");
    }

    public void CheckBookAvailability()
    {
        Console.Write("Введіть шифр книги для перевірки: ");
        string code = Console.ReadLine();

        var book = Books.FirstOrDefault(b => b.Code == code);
        if (book == null)
        {
            Console.WriteLine("Книгу не знайдено!");
            return;
        }

        // Рахуємо, скільки разів цей шифр зустрічається у читачів
        int borrowedCount = Readers.SelectMany(r => r.BorrowedCodes)
                                   .Count(c => c == code);

        int available = book.Count - borrowedCount;

        if (available > 0)
        {
            Console.WriteLine($"✅ Книгу '{book.Name}' можна видати. Доступно екземплярів: {available}");
        }
        else
        {
            Console.WriteLine($"⛔ Книгу '{book.Name}' видати не можна. Всі {book.Count} екземплярів на руках.");
        }
    }
}
