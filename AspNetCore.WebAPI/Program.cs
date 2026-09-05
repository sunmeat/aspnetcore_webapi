using Microsoft.EntityFrameworkCore; // робота з entity framework core, було підключено командою dotnet add package Microsoft.EntityFrameworkCore.SqlServer
using Scalar.AspNetCore; // підтримка scalar для openapi, було підключено командою dotnet add package Scalar.AspNetCore

var builder = WebApplication.CreateBuilder(args); // створюємо builder для налаштування додатку

// отримуємо рядок підключення з конфігурації (файл appsettings.json)
string? connection = builder.Configuration.GetConnectionString("DefaultConnection");

// додаємо контекст бази даних як сервіс
builder.Services.AddDbContext<StudentContext>(options => options.UseSqlServer(connection));

builder.Services.AddControllers(); // підтримка контролерів

// сервіc для генерації OpenAPI, було підключено командою dotnet add package AspNetCore.OpenApi
builder.Services.AddOpenApi(); // якщо не підключити цей сервіс, то документація не працюватиме, скаже щось типу Document 'v1' could not be loaded 
// цей рядок реєструє необхідні сервіси в контейнері залежностей (Dependency Injection).
// без цього ASP.NET Core просто не знає, як генерувати OpenAPI-документ (JSON зі специфікацією API).
// це "під капотом" вмикає генерацію опису ендпоінтів, схем, параметрів тощо.
// якщо прибрати — документ не генерується взагалі, і Scalar нічого не покаже.

var app = builder.Build();

// налаштування конвеєра запитів
if (app.Environment.IsDevelopment())
{ // умова тут потрібна в принципі, щоб не запускати скалар в продакшені

    app.MapOpenApi(); // маршрут для документації, відрізняється від builder.Services.AddOpenApi() тим, що цей рядок додає маршрут у конвеєр обробки запитів 
    // цей рядок додає HTTP-ендпоінт (маршрут), за яким можна отримати згенерований OpenAPI-документ у форматі JSON.
    // за замовчуванням — шлях / openapi / v1.json (де "v1" — ім'я документа за дефолтом).
    // Scalar саме туди звертається, щоб завантажити та відобразити документацію.
    // без цього ендпоінта документ генерується, але недоступний через HTTP — Scalar отримує 404 і показує помилку "Document 'v1' could not be loaded".

    // AddOpenApi — реєструє сервіси для генерації документа.
    // MapOpenApi — експозить (відкриває) цей документ за URL.

    app.MapScalarApiReference(options =>
    {
        options.Title = "API студентів"; // назва API в документації Scalar, відображається у верхній частині сторінки
        options.WithTheme(ScalarTheme.DeepSpace); // тема оформлення
    });
}

app.UseHttpsRedirection(); // перенаправлення на https
app.MapControllers(); // маршрутизація контролерів
app.Run();