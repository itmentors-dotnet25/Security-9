using Application;
using Infrastructure;
using Serilog;
using Web;
using Web.Middleware;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Загружаем секретный файл, если он существует
builder.Configuration.AddJsonFile(
    "appsettings.Secrets.json", 
    optional: true,  // Не падать, если файла нет (например, на CI/CD)
    reloadOnChange: true // Перезагружать при изменении (удобно при разработке)
);

// === Логирование ===
builder.Host.UseSerilog((context, services, configuration) =>
    configuration
        .ReadFrom.Configuration(context.Configuration)  // Читает секцию "Serilog" из appsettings*.json
        .ReadFrom.Services(services)
        .MinimumLevel.Override("Application", Serilog.Events.LogEventLevel.Debug)
);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// === Подключение слоёв ===
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddWeb(builder.Configuration);

// === Аутентификация / Авторизация (заглушка для Задачи 3) ===
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

var app = builder.Build();

// 🔹 1. Обработка исключений - ДОЛЖНА БЫТЬ ОДНОЙ ИЗ ПЕРВЫХ
// Ловит ошибки из всех последующих звеньев пайплайна
app.UseExceptionHandler(); 

// 🔹 2. Корреляция запросов (для логов)
app.UseMiddleware<CorrelationIdMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseSerilogRequestLogging();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
