# Менеджер личных заметок

Приложение на C# для управления личными заметками пользователя.

## Возможности
- Создание заметок с заголовком, содержимым и приоритетом
- Просмотр списка всех заметок
- Удаление заметок
- Хранение данных в JSON-файле
- Работа через REST API
- Веб-интерфейс на HTML + JavaScript

## Стек технологий
- C#
- ASP.NET Core Web API
- System.Text.Json
- Swagger (Swashbuckle)
- HTML + JavaScript (fetch API)

## Архитектура
- Models — модели предметной области
- Repositories — слой доступа к данным (JSON)
- Services — слой бизнес-логики
- Controllers — REST API контроллеры
- wwwroot — веб-интерфейс

## Паттерны проектирования
- Repository (JsonNoteRepository)
- Service Layer (NoteService)
- Dependency Injection / Singleton

## Запуск приложения
1.Открыть `NoteManager.sln` в Visual Studio.
2.Нажать `F5` или кнопку **Запуск**.
Зажать “ctrl” и перейти по https://localhost:7097, которая появится в командной строке.
