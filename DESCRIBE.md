# Архитектура и реализация системы аутентификации

## Содержание

1. [Настройка проекта и чистая архитектура](#1-настройка-проекта-и-чистая-архитектура)
2. [Регистрация и хранение паролей](#2-регистрация-и-хранение-паролей)
3. [Basic Authentication](#3-basic-authentication)
4. [JWT Authentication](#4-jwt-authentication)
5. [Google OAuth 2.0](#5-google-oauth-20)

---

## 1. Настройка проекта и чистая архитектура

### Структура слоёв

```
src/
├── Domain/              # Бизнес-сущности и правила
├── Application/         # Use cases и DTO
├── Infrastructure/      # Реализации (EF Core, хеширование)
└── Web/                 # Точка входа и контроллеры
```

### Зависимости между слоями

```mermaid
graph TD
    Web --> Infrastructure
    Web --> Application
    Web --> Domain
    Infrastructure --> Application
    Infrastructure --> Domain
    Application --> Domain
```

### NuGet пакеты по слоям

**Application (Application.csproj)**

```
FluentValidation                             12.1.1  - Валидация данных
MediatR                                      14.0.0  - CQRS/Mediator паттерн
AutoMapper                                   16.1.1  - Маппинг DTO ↔ Entity
Microsoft.Extensions.Logging.Abstractions    10.0.3  - Абстракция логирования
```

**Infrastructure (Infrastructure.csproj)**

```
Microsoft.EntityFrameworkCore                 8.0.10  - ORM
Microsoft.EntityFrameworkCore.Design          8.0.10  - Инструменты EF
Npgsql.EntityFrameworkCore.PostgreSQL        8.0.10  - PostgreSQL провайдер
Microsoft.Extensions.Configuration.Abstractions 8.0.0 - Конфигурация
Microsoft.Extensions.Options.ConfigurationExtensions 8.0.0 - Опции
BCrypt.Net-Next                              4.0.3   - Хеширование паролей
Microsoft.Extensions.Logging.Abstractions    10.0.3  - Абстракция логирования
```

**Web (Web.csproj)**

```
Microsoft.AspNetCore.OpenApi                  8.0.21  - OpenAPI
Swashbuckle.AspNetCore                        6.9.0   - Swagger UI
Microsoft.AspNetCore.Authentication.JwtBearer 8.0.10  - JWT аутентификация
Microsoft.AspNetCore.Authentication.Google    8.0.10  - Google OAuth
FluentValidation                             12.1.1  - Валидация
FluentValidation.DependencyInjectionExtensions 12.1.1 - DI для FluentValidation
Serilog.AspNetCore                            8.0.3   - Логирование (Serilog)
Serilog.Sinks.Console                         6.0.0   - Вывод в консоль
Serilog.Sinks.File                            6.0.0   - Вывод в файл
MediatR                                      14.0.0  - CQRS/Mediator
```

### Структура инфраструктуры БД

```
Infrastructure/Persistence/Database/
├── Context/
│   ├── SecurityDbContext.cs
│   └── SecurityDbContextFactory.cs
├── Configurations/
│   ├── UserConfiguration.cs
│   └── RoleConfiguration.cs
├── Migrations/
└── Seeders/
```

### Команды для работы с миграциями

```bash
# Создание миграции
dotnet ef migrations add InitialCreate \
    --project Infrastructure/Infrastructure.csproj \
    --startup-project Web/Web.csproj \
    --output-dir Persistence/Database/Migrations

# Применение миграции
dotnet ef database update \
    --project Infrastructure/Infrastructure.csproj \
    --startup-project Web/Web.csproj

# Откат последней миграции
dotnet ef database update 0 \
    --project Infrastructure/Infrastructure.csproj \
    --startup-project Web/Web.csproj

# Удаление файлов миграции (для перегенерации)
rm Infrastructure/Persistence/Database/Migrations/20260503150130_InitialCreate.*
rm Infrastructure/Persistence/Database/Migrations/SecurityDbContextModelSnapshot.*
```

---

## 2. Регистрация и хранение паролей

### Структура файлов

```
src/
├── Application/Shared/
│   ├── DTOs/Auth/
│   │   ├── RegisterUserDto.cs
│   │   └── LoginUserDto.cs
│   ├── Interfaces/
│   │   ├── IUserRepository.cs
│   │   └── IPasswordHasher.cs
│   ├── Validators/Auth/
│   │   ├── RegisterUserValidator.cs
│   │   └── LoginUserValidator.cs
│   └── Pipeline/
│       └── ValidationBehavior.cs
│
├── Infrastructure/
│   ├── Services/
│   │   └── BcryptPasswordHasher.cs
│   └── Persistence/Database/Repositories/
│       └── UserRepository.cs
│
└── Web/Controllers/
    └── AuthController.cs
```

### Шаг 1: Слой Application

**Реализованные компоненты:**

- **DTO** (`Shared/DTOs/`) — чистые контракты без бизнес-логики
- **Commands** (`Features/Commands/{Feature}/`) — вертикальная организация по фичам
- **Validators** (`Shared/Validators/`) — централизованная валидация через FluentValidation
- **Interfaces** — контракты для инфраструктуры
- **Pipeline поведение** — автоматическая валидация команд до выполнения хендлера
- **DependencyInjection** — регистрация сервисов слоя

### Шаг 2: Слой Infrastructure

**Реализованные компоненты:**

- **UserRepository** — репозиторий с EF Core (Tech-First подход)
- **BcryptPasswordHasher** — абстракция хеширования (легко заменить на Argon2/PBKDF2)
- **DependencyInjection** — `AddInfrastructure()` с централизованной регистрацией

### Шаг 3: Слой Web

- Тонкий контроллер
- Глобальный обработчик ошибок
- Сборка всех зависимостей в `Program.cs`

---

## 3. Basic Authentication

### Шаг 1: BasicAuthenticationHandler

Создан кастомный обработчик Basic-аутентификации.

### Шаг 2: Регистрация схемы

Добавлен сервис аутентификации в `Web/DependencyInjection.cs`.

### Шаг 3: Endpoints

| Endpoint                | Метод  | Описание             |
|-------------------------|--------|----------------------|
| `/api/auth/login-basic` | POST   | Basic-логин          |
| `/api/users/me`         | GET    | Текущий пользователь |

---

## 4. JWT Authentication

### Шаг 1: Базовая структура

- Добавлена секция `Jwt` в `appsettings.json`
- Созданы: команда, результат, DTO для входа с выдачей токена
- Создан валидатор команды

### Шаг 2: Установка пакета

```xml
<!-- Infrastructure/Infrastructure.csproj -->
<ItemGroup>
    <PackageReference Include="System.IdentityModel.Tokens.Jwt" Version="8.18.0" />
</ItemGroup>
```

### Шаг 3: Сервис JWT

- Создан `JwtService`
- Создан `JwtOptions`
- Обновлены зависимости в DI

---

## 5. Google OAuth 2.0

### Шаг 1: Конфигурация

- Создан `appsettings.Secrets.json`
- Подключение в `Program.cs`

### Шаг 2: Endpoints

| Endpoint                  | Метод  | Описание                  |
|---------------------------|--------|---------------------------|
| `/api/auth/login-google`  | GET    | Перенаправление на Google |
| `/api/auth/oauth-success` | GET    | Callback после OAuth      |

### Шаг 3: Регистрация в DI

Настроены в `Web/DependencyInjection.cs`:

- `AddCookie()` — временная корреляция OAuth-потока
- `AddGoogle()` — с параметрами ClientId/ClientSecret
- Обработчик `OnTicketReceived` — сердце интеграции
- Обработчик ошибок `OnRemoteFailure`
