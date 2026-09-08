# AspNetCore.WebAPI

Бекенд-частина — простий **ASP.NET Core Web API** для управління студентами (CRUD).

Проєкт створений як навчальний приклад роботи з ASP.NET Core, Entity Framework Core, OpenAPI та Scalar.

## ✨ Можливості

- Повний CRUD для сутності `Student`
- Entity Framework Core + SQL Server
- Автоматичне створення БД та початкове наповнення даними
- OpenAPI-документація
- Сучасний інтерфейс документації через **Scalar**
- Dependency Injection

## 🛠️ Технології

- **.NET 10**
- **ASP.NET Core Web API**
- **Entity Framework Core**
- **SQL Server**
- **Scalar.AspNetCore**
- **Microsoft.AspNetCore.OpenApi**

## 📁 Структура проєкту

```
AspNetCore.WebAPI/
├── Controllers/
│   └── StudentsController.cs      # CRUD-ендпоінти
├── Models/
│   └── Student.cs                 # Модель студента
├── Contexts/
│   └── StudentContextcs.cs        # DbContext + seed-дані
├── Program.cs
├── appsettings.json
└── AspNetCore.WebAPI.csproj
```

## 🚀 Запуск

### 1. Клонування

```bash
git clone https://github.com/sunmeat/aspnetcore_webapi.git
cd aspnetcore_webapi
```

### 2. Налаштування рядка підключення

Відкрий `AspNetCore.WebAPI/appsettings.json` і за потреби зміни рядок підключення:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=StudentsWebAPI;Integrated Security=SSPI;TrustServerCertificate=true"
}
```

### 3. Запуск

```bash
cd AspNetCore.WebAPI
dotnet run
```

Після запуску API буде доступне за адресою (зазвичай):

- `https://localhost:7xxx` або `http://localhost:5xxx`

### 4. Документація API (Scalar)

У режимі Development відкрий у браузері:

```
/scalar/v1
```

Там буде зручна інтерактивна документація всіх ендпоінтів.

## 📡 Ендпоінти

| Метод    | URL                  | Опис                     |
|----------|----------------------|--------------------------|
| `GET`    | `/api/Students`      | Отримати всіх студентів  |
| `GET`    | `/api/Students/{id}` | Отримати студента за Id  |
| `POST`   | `/api/Students`      | Додати нового студента   |
| `PUT`    | `/api/Students`      | Оновити студента         |
| `DELETE` | `/api/Students/{id}` | Видалити студента        |

### Модель `Student`

```csharp
public class Student
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public int Age { get; set; }
    public double GPA { get; set; }
}
```

## 🌱 Початкові дані

При першому запуску база даних автоматично створюється і наповнюється 20 студентами (українські імена).

## 📜 Ліцензія

MIT License
