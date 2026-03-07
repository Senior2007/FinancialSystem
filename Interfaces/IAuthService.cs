using LR1.Models;

namespace LR1.Interfaces;

public interface IAuthService
{
    User RegisterClient(string fullName, string login, string password);

    User Authenticate(string login, string password);
}
