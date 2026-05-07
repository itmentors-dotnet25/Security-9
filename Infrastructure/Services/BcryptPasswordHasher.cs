using Application.Shared.Interfaces;

namespace Infrastructure.Services;

/// <summary>
/// Реализация хеширования паролей через BCrypt.
/// </summary>
public class BcryptPasswordHasher : IPasswordHasher
{
    // workFactor: 11 — баланс между безопасностью и производительностью
    private const int WorkFactor = 11;
    
    public string Hash(string password) => 
        BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
    
    public bool Verify(string password, string hash) => 
        BCrypt.Net.BCrypt.Verify(password, hash);
}
