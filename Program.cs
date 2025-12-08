using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.Unicode;
        {
            var lib = new Library();
            lib.LoadData();

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Відомості про книги");
                Console.WriteLine("2. Відомості про читачів");
                Console.WriteLine("3. Відомості про зали");
                Console.WriteLine("4. Книжки, видані кожному читачеві");
                Console.WriteLine("5. Вільні місця у залах");
                Console.WriteLine("6. Кількість книг автора у залі");
                Console.WriteLine("7. Читачі, які взяли книги в одному примірнику");
                Console.WriteLine("8. Книги з максимальним рейтингом");
                Console.WriteLine("9. Додати нового читача");
                Console.WriteLine("10. Списати книгу");
                Console.WriteLine("11. Додати книгу до фонду");
                Console.WriteLine("12. Чи можна видати книгу?");
                Console.WriteLine("0. Вихід");

                Console.Write("Оберіть дію: ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        lib.Books.ForEach(b => Console.WriteLine(b));
                        break;
                    case "2":
                        lib.Readers.ForEach(r => Console.WriteLine(r));
                        break;
                    case "3":
                        lib.Halls.ForEach(h => Console.WriteLine(h));
                        break;
                    case "4":
                        lib.ShowBooksByReaders();
                        break;
                    case "5":
                        lib.ShowFreePlaces();
                        break;
                    case "6":
                        Console.Write("Автор: ");
                        string a = Console.ReadLine();
                        Console.Write("Номер залу: ");
                        int hk = int.Parse(Console.ReadLine());
                        lib.ShowBooksOfAuthorInHall(a, hk);
                        break;
                    case "7":
                        lib.ShowReadersWithUniqueBooks();
                        break;
                    case "8":
                        lib.ShowTopRatedBooks();
                        break;
                    case "9":
                        lib.AddReader();
                        break;
                    case "10":
                        Console.Write("Шифр книги: ");
                        lib.WriteOffBook(Console.ReadLine());
                        break;
                    case "11":
                        lib.AddBook();
                        break;
                    case "12":
                        lib.CheckBookAvailability();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }
            }
        }
    }
}
