using System.Collections.Generic;

public class Hall
{
    public int Key { get; set; }
    public string Name { get; set; }
    public string Spec { get; set; }
    public int Places { get; set; }

    public List<Reader> Readers { get; set; } = new();

    public int FreePlaces => Places - Readers.Count;

    public override string ToString()
    {
        return $"{Key}: {Name} ({Spec}), Місць: {Places}, Вільних: {FreePlaces}";
    }
}
