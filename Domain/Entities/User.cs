using Domain.Exceptions;

namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? ExternalId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Foreign Key
    public int RoleId { get; set; }
    
    // Навигационное свойство
    public Role Role { get; set; } = null!;
    
    // 🔹 Доменный метод: можно добавить бизнес-логику, которая бросает исключения
    public void UpdateEmail(string newEmail)
    {
        if (string.IsNullOrWhiteSpace(newEmail))
            throw new ArgumentException("Email cannot be empty", nameof(newEmail));
            
        // Здесь можно добавить проверку формата, если это инвариант домена
        Email = newEmail;
    }
}
