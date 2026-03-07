namespace LR1.Models;

public class Account
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int BankId { get; set; }

    public decimal Balance { get; set; }

    public bool IsBlocked { get; set; }

    public Account Clone()
    {
        return new Account
        {
            Id = Id,
            ClientId = ClientId,
            BankId = BankId,
            Balance = Balance,
            IsBlocked = IsBlocked
        };
    }
}
