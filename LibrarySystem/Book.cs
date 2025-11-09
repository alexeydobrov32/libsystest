public class Book
{
    public int Key { get; set; }
    public string Name { get; set; }
    public string Author { get; set; }
    public int Year { get; set; }
    public string Code { get; set; }
    public int Count { get; set; }
    public double Rating { get; set; }

    public override string ToString()
    {
        return $"{Key}: {Name} ({Author}, {Year}) [{Code}] — Кількість: {Count}, Рейтинг: {Rating}";
    }
}
