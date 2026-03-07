namespace LR1.Models;

public class Deposit
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int BankId { get; set; }

    public decimal Balance { get; set; }

    public decimal InterestRate { get; set; }

    public bool IsBlocked { get; set; }

    public Deposit Clone()
    {
        return new Deposit
        {
            Id = Id,
            ClientId = ClientId,
            BankId = BankId,
            Balance = Balance,
            InterestRate = InterestRate,
            IsBlocked = IsBlocked
        };
    }
}
