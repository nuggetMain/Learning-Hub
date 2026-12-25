# Разработка в VSCodium на Windows 11

1. Установить .NET 8 SDK.
2. Открыть корень репозитория.
3. Выполнить `dotnet restore Learning-Hub.sln`.
4. Выполнить `dotnet build Learning-Hub.sln`.
5. Запустить `dotnet run --project src/LearningHub/LearningHub.csproj`.

Перед коммитом проверить `git status` и убедиться, что локальная база, `bin/`, `obj/` и `publish/` не добавлены.

## Этапы

- Stage 1: Foundation — завершён.
- Stage 1.5: отдельные экраны в Views, общие стили, навигация и сохранение темы — текущий.
- Stage 2: учебные направления, модели курса и Markdown.
- Stage 3: календарь, доступность и генератор расписания.
- Stage 4: задания, заметки, ресурсы, таймер.
- Stage 5: статистика и уведомления.
- Stage 6: тесты, резервное копирование, публикация.
