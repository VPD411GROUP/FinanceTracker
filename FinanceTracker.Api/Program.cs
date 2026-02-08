using FinanceTracker.Infrastucture.Context;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Добавление БД
builder.Services.AddDbContext<FinanceDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"),
    optionsBuilder => optionsBuilder.MigrationsAssembly("FinanceTracker.Infrastructure")));

var app = builder.Build();

// Создание и добавление данных в БД
using var scope = app.Services.CreateScope(); // Создаём класс "поиска"
var context = scope.ServiceProvider.GetRequiredService<FinanceDbContext>(); // Создаём скоуп БД
context.Database.Migrate(); // Применяем миграции при каждом запуске

app.Run();
