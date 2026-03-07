namespace LR1.Models;

public class User
{
    public int Id { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Login { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public UserRole Role { get; set; }

    public RegistrationStatus RegistrationStatus { get; set; } = RegistrationStatus.Approved;

    public User Clone()
    {
        return new User
        {
            Id = Id,
            FullName = FullName,
            Login = Login,
            Password = Password,
            Role = Role,
            RegistrationStatus = RegistrationStatus
        };
    }
}
