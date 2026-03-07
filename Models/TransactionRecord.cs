namespace LR1.Models;

public class TransactionRecord
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public string From { get; set; } = string.Empty;

    public string To { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Description { get; set; } = string.Empty;

    public TransactionRecord Clone()
    {
        return new TransactionRecord
        {
            Id = Id,
            ClientId = ClientId,
            From = From,
            To = To,
            Amount = Amount,
            CreatedAt = CreatedAt,
            Description = Description
        };
    }
}
