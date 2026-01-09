namespace TaskManager.Domain.Security;

public interface IPasswordHasher
{
    string Hash(string password);
}
