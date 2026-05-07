namespace Infrastructure.Options;

/// <summary>
/// Строго типизированная модель конфигурации JWT.
/// Привязывается к секции "Jwt" в appsettings.json.
/// </summary>
public class JwtOptions
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiresInMinutes { get; set; }
}
