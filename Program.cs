using NoteManager.Repositories;
using NoteManager.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем контроллеры
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Разрешаем enum в виде строки "High", а не 1
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// Настройка Swagger для проверки API через браузер
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Настройка пути к JSON файлу 
var dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "notes.json");

// Регистрация зависимостей
builder.Services.AddSingleton<INoteRepository>(
    new JsonNoteRepository(dataPath));
builder.Services.AddScoped<INoteService, NoteService>();

var app = builder.Build();

// Подключаем Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Включаем статические файлы для веб-интерфейса
app.UseDefaultFiles();
app.UseStaticFiles();

// Перенаправление HTTP на HTTPS
app.UseHttpsRedirection();

app.MapControllers();

app.Run();