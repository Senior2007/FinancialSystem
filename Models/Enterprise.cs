namespace LR1.Models;

public class Enterprise
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public List<int> EmployeeClientIds { get; set; } = new();

    public Enterprise Clone()
    {
        return new Enterprise
        {
            Id = Id,
            Name = Name,
            EmployeeClientIds = new List<int>(EmployeeClientIds)
        };
    }
}
