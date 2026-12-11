# RecipientCorrectorService

Небольшой REST API-сервис для автоматической корректировки списка получателей электронной почты по заданным правилам.

## Запуск проекта

Для запуска понадобятся:

- Docker Desktop или Docker Engine;
- Docker Compose.

Склонируйте репозиторий и перейдите в его папку:

```bash
git clone https://github.com/ElectroZhuk/RecipientCorrectorService.git
cd RecipientCorrectorService
```

Запустите проект:

```bash
docker compose up --build
```

После запуска API будет доступно по адресу:

[**http://localhost:8080**](http://localhost:8080)

Swagger UI:

[**http://localhost:8080/swagger**](http://localhost:8080/swagger)

Для остановки:

```bash
docker compose down
```

## Технологии

- C# и .NET 8
- ASP.NET Core Minimal API
- Entity Framework Core
- PostgreSQL
- FluentValidation
- xUnit, Moq, FluentAssertions, Testcontainers

## Архитектура

Проект разделён на четыре слоя:

- **Api** — обработка HTTP-запросов.
- **Application** — прикладная логика.
- **Domain** — основные сущности и бизнес-правила.
- **Infrastructure** — работа с базой данных.
