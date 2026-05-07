using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Application.Shared.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Web.Authentication.Basic;

/// <summary>
/// Обработчик аутентификации по схеме Basic Auth.
/// </summary>
public class BasicAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    IUserRepository userRepository,
    IPasswordHasher passwordHasher)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        // 1. Проверяем наличие заголовка Authorization
        if (!Request.Headers.TryGetValue("Authorization", out var authHeader))
            return AuthenticateResult.NoResult();

        // 2. Проверяем, что это Basic Auth
        var header = authHeader.ToString();
        if (!header.StartsWith("Basic ", StringComparison.OrdinalIgnoreCase))
            return AuthenticateResult.NoResult();

        try
        {
            // 3. Декодируем base64(username:password)
            var token = header["Basic ".Length..].Trim();
            var credentials = Encoding.UTF8.GetString(Convert.FromBase64String(token));
            var parts = credentials.Split(':', 2);
            
            if (parts.Length != 2)
                return AuthenticateResult.Fail("Invalid Basic Auth header format");

            var identifier = parts[0]; // Имя пользователя или пароль
            var password = parts[1];

            // 4. Проверяем пользователя через репозиторий
            // 🔹 Поиск: сначала по username, если не найдено — по email
            var user = await userRepository.GetByUsernameAsync(identifier) 
                    ?? await userRepository.GetByEmailAsync(identifier);
            if (user == null || !passwordHasher.Verify(password, user.PasswordHash))
                return AuthenticateResult.Fail("Invalid credentials");

            // 5. Создаём ClaimsPrincipal с ролями
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role.Name),
                new Claim(ClaimTypes.Email, user.Email)
            };
            
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);

            return AuthenticateResult.Success(ticket);
        }
        catch (FormatException)
        {
            return AuthenticateResult.Fail("Invalid Base64 encoding in Authorization header");
        }
        catch (Exception ex)
        {
            return AuthenticateResult.Fail(ex);
        }
    }
}
