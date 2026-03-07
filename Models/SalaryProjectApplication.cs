namespace LR1.Models;

public class SalaryProjectApplication
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    public int EnterpriseId { get; set; }

    public decimal SalaryAmount { get; set; }

    public SalaryApplicationStatus Status { get; set; } = SalaryApplicationStatus.Pending;

    public SalaryProjectApplication Clone()
    {
        return new SalaryProjectApplication
        {
            Id = Id,
            ClientId = ClientId,
            EnterpriseId = EnterpriseId,
            SalaryAmount = SalaryAmount,
            Status = Status
        };
    }
}
