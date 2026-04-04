# Аутентификация и авторизация в ASP.NET Core

## Общее описание

Разработайте REST API на ASP.NET Core с тремя независимыми схемами аутентификации:

- **Basic Authentication** — заголовок `Authorization: Basic <base64(username:password)>`
- **JWT Bearer** — токен после логина по логину и паролю
- **OAuth 2.0** — вход через внешнего провайдера (Google)

Пользователи и роли (`Admin`, `User`) хранятся в БД (Entity Framework Core). Эндпоинты защищены по-разному в зависимости от схемы и роли.

---

## Цели задания

1. Освоить три механизма аутентификации в .NET.
2. Настроить ролевую авторизацию.
3. Подключить внешний вход через OAuth 2.0 (Google).
4. Связать всё с БД через EF Core.

---

## Технические требования

### Модели данных (Domain)

```csharp
public class User
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; } // для Basic и JWT
    public string? ExternalId { get; set; }   // для OAuth (Google ID), у «локальных» пользователей — null
    public DateTime CreatedAt { get; set; }
    public ICollection<Role> Roles { get; set; }
}

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } // "Admin", "User"
    public ICollection<User> Users { get; set; }
}
```

### Endpoints и права доступа

| Endpoint | Метод | Доступ | Описание |
|----------|-------|--------|----------|
| `/api/auth/register` | POST | анонимный | Регистрация: тело `{ username, email, password }`, роль по умолчанию `User`. При дубликате username/email — **409 Conflict** |
| `/api/auth/login-basic` | POST | анонимный | Проверка **только заголовка** `Authorization: Basic ...`. Тело запроса не используется; при успехе — сообщение об успешной проверке |
| `/api/auth/login-jwt` | POST | анонимный | Тело `{ username, password }`, ответ с JWT (`access_token` и т.д.) |
| `/api/auth/login-google` | GET | анонимный | Редирект на страницу входа Google (`Challenge` со схемой Google) |
| `/api/auth/oauth-success` | GET | анонимный | Вспомогательный эндпоинт после OAuth: отдаёт JWT клиенту (например JSON с `access_token` после редиректа с `?token=...`) |
| `/api/users/me` | GET | **только Basic** | Профиль текущего пользователя (`[Authorize(AuthenticationSchemes = "Basic")]`) |
| `/api/users` | GET | **только Admin, только JWT** | Список пользователей (`JwtBearer` + `Roles = "Admin"`) |

---

## Пошаговые задачи

### Задача 1. Настройка проекта и чистой архитектуры

- Добавьте project: `Domain`, `Application`, `Infrastructure`, `Web`.
- Подключите EF Core, напишите скрипты миграции для `User` и `Role`

### Задача 2. Регистрация и хранение паролей

- Реализуйте `IUserRepository` с методами: `GetByUsername`, `GetByEmail`, `GetByExternalId`, `Add`, `Update`.
- Пароль при регистрации хешируйте (**BCrypt** или **PBKDF2**), в БД храните только хеш.
- `POST /api/auth/register` принимает `{ username, email, password }`, назначает роль `User`.
- Повторная регистрация с тем же username или email — **409 Conflict**.

### Задача 3. Basic Authentication

- Реализуйте `BasicAuthenticationHandler` : `AuthenticationHandler<AuthenticationSchemeOptions>`.
- В `HandleAuthenticateAsync`: прочитать `Authorization: Basic ...`, декодировать base64, разделить `username:password`, проверить пользователя и пароль через репозиторий и верификацию хеша.
- При успехе выдать `ClaimsPrincipal` с claims ролей.
- Зарегистрируйте схему с именем `"Basic"` в `AddAuthentication().AddScheme<...>("Basic", ...)`.
- `GET /api/users/me` защитите **`[Authorize(AuthenticationSchemes = "Basic")]`** — этот маршрут должен принимать только Basic, не JWT.

### Задача 4. JWT Authentication

- Реализуйте `IJwtService` с методом `GenerateToken(User user, IList<string> roles)`.
- Настройте JWT: **HS256**, срок жизни (например 1 час), секрет и issuer/audience в **`appsettings.json`**.
- `POST /api/auth/login-jwt` проверяет учётные данные и возвращает JWT.
- Подключите **`AddJwtBearer`**; для атрибутов используйте схему **`JwtBearerDefaults.AuthenticationScheme`** (в ASP.NET Core это по сути **Bearer**).
- `GET /api/users` — только роль **Admin** и только JWT:  
  `[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]`.

### Задача 5. OAuth 2.0 — вход через Google

Цель: после входа через Google пользователь оказывается в вашей системе (запись в БД), а клиент получает **тот же JWT**, что и после `login-jwt`, чтобы дальше вызывать защищённые эндпоинты с заголовком `Authorization: Bearer <token>`.

#### 5.1. Учётные данные Google

- Получите `ClientId` и `ClientSecret` у меня в ЛС.
- **Client ID** и **Client Secret** нельзя коммитить в git. Нужно:
  - файл **`appsettings.Secrets.json`** в проекте `Web` с ключами `Authentication:Google:ClientId` и `Authentication:Google:ClientSecret`;
  - `appsettings.Secrets.json` уже добавлен в **`.gitignore`**;

#### 5.2. Google Cloud Console

Я уже все настроил для использования, у меня необходимо получить `ClientId` и `ClientSecret`.
В Oauth2 аутентификации используется URL-адрес редиректа, куда Google редиректит ответ. Я его указывал в сервисе константой `https://localhost:5204/signin-google`, поэтому разворачивайте приложение на порту 5204, иначе будет ошибка `redirect_uri_mismatch`.

#### 5.3. Настройка в ASP.NET Core

- Пакет **`Microsoft.AspNetCore.Authentication.Google`**.
- Минимальный набор в пайплайне:
  - **`AddCookie()`** — для служебной корреляции OAuth.
  - **`AddGoogle(options => { ... })`**:
    - `options.ClientId` / `options.ClientSecret` из конфигурации;
    - **`options.CallbackPath`** — не указывать, используется по умолчанию `/signin-google`
    - **`options.SignInScheme = CookieAuthenticationDefaults.AuthenticationScheme`** — куда middleware временно «подпишет» результат до вашей обработки.
- Эндпоинт **`GET /api/auth/login-google`** должен вернуть **`Challenge`** со схемой **`GoogleDefaults.AuthenticationScheme`**, чтобы браузер ушёл на Google.
- Обработка успешного ответа Google:
  - В пайплайн `AddGoogle` добавить событие **`OnTicketReceived`**: там уже есть claims (в т.ч. идентификатор Google и email). В этой точке нужно:
    1. Найти пользователя по **Google ID** (`ExternalId`) или по **email** (и при необходимости привязать `ExternalId`);
    2. Если пользователя нет — создать с ролью **User** (для пароля можно сохранить случайный хеш — вход будет через Google/JWT);
    3. Сгенерировать **JWT** тем же `IJwtService`, что и для `login-jwt`;
    4. Отдать токен клиенту: например **`context.HandleResponse()`** и **`Redirect`** на ваш эндпоинт вида `/api/auth/oauth-success?token=...`

### Задача 6. Ролевая авторизация и тестирование

- Убедитесь, что пользователь с ролью **User** получает **403** на админские маршруты.
- Для проверки списка пользователей: войдите под админом через `login-jwt`, передайте `Authorization: Bearer <token>` на `GET /api/users`.

---

## Полезные ссылки

- [Authentication in ASP.NET Core](https://learn.microsoft.com/aspnet/core/security/authentication/)
- [Google external login setup](https://learn.microsoft.com/aspnet/core/security/authentication/social/google-logins)
- [Google OAuth 2.0](https://developers.google.com/identity/protocols/oauth2)
- [EF Core with PostgreSQL](https://www.npgsql.org/efcore/)

---

## Как сдавать работу

1. Реализуйте задачи по порядку, фиксируя осмысленные коммиты.
2. Убедитесь, что секреты Google и пароли БД не попадают в git.
3. Сдайте репозиторий или откройте Pull Request по требованиям курса.

Удачи.
