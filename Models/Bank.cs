namespace LR1.Models;

public class Bank
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public Bank Clone()
    {
        return new Bank
        {
            Id = Id,
            Name = Name
        };
    }
}
