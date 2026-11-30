// // Created in the project with default settings.
// var builder = WebApplication.CreateBuilder(args);
// var app = builder.Build();

// app.MapGet("/", () => "Hello World!");

// app.Run();


var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// 1. Включаем поиск index.html по умолчанию и раздачу файлов из папки wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

// 2. Пример API на C#: отдаем данные в формате JSON по адресу /api/hello
app.MapGet("/api/hello", (string? name, float cripta) =>
{
    var userName = string.IsNullOrWhiteSpace(name) ? "Гость" : name;
    Console.WriteLine($"SUCCES");
    return Results.Ok(new
    {
        message = $"Привет, {userName}! Это ответ с сервера C#.",
        serverTime = DateTime.Now.ToString("HH:mm:ss")
    });
});

app.Run();
