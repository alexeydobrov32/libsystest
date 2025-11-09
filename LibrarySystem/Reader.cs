using System;
using System.Collections.Generic;

public class Reader
{
    public int Key { get; set; }
    public string FIO { get; set; }
    public int Ticket { get; set; }
    public DateTime Birth { get; set; }
    public string Phone { get; set; }
    public string Education { get; set; }
    public int HallKey { get; set; }
    public List<string> BorrowedCodes { get; set; } = new();

    public override string ToString()
    {
        string books = BorrowedCodes.Count > 0 ? string.Join(", ", BorrowedCodes) : "—";
        return $"{Key}: {FIO}, квиток {Ticket}, зал {HallKey}, книги: {books}";
    }
}
