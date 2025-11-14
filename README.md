# RestMini API

Минималистичный REST?сервис на ASP.NET Core (.NET 10) для CRUD?операций по клиентам/заказам и построения агрегированных отчётов. Проект демонстрирует работу с ADO.NET, многоуровневую архитектуру (Controllers > Application Services > Repositories), простую API?авторизацию по ключу и покрытие unit?тестами бизнес?логики.

## Состав и структура

```
RestMini.sln
+- src/RestMini.Api             – веб-приложение (контроллеры, middleware, Swagger, DI)
+- src/RestMini.Application     – DTO, сервисы, валидация, API-key validator
+- src/RestMini.Domain          – сущности, enum'ы, фильтры, контракт репозиториев
+- src/RestMini.Infrastructure  – ADO.NET доступ к БД, SqlConnectionFactory
+- tests/RestMini.Tests         – xUnit тесты сервисов (mock репозитории)
L- docs/sql/schema.sql          – DDL/индексы/представления
```

Ключевые возможности:
- CRUD для `Clients` и `Orders` с фильтрацией, пагинацией и сортировками
- Агрегированные отчёты `/api/reports/orders/summary` (по клиентам/дням/месяцам)
- Простая авторизация: заголовок `X-Api-Key` (значения настраиваются в `appsettings`)
- Валидация входных моделей (DataAnnotations + единая обработка ошибок)
- Логирование (встроенное ILogger) и HealthCheck `/health`
- Swagger UI с описанием схемы и требованием API?ключа

## Настройка окружения

1. **Зависимости**: .NET SDK 10.0.100-preview или выше и SQL Server (LocalDB подойдёт).
2. **БД**: создайте пустую базу `RestMiniDb` и выполните `docs/sql/schema.sql` (SSMS/Azure Data Studio/sqlcmd).
3. **Конфигурация**: отредактируйте `src/RestMini.Api/appsettings*.json`:
   ```json
   {
     "Database": { "ConnectionString": "Server=(localdb)\\MSSQLLocalDB;Database=RestMiniDb;Trusted_Connection=True" },
     "ApiKey": { "HeaderName": "X-Api-Key", "Keys": [ "local-dev-key" ] }
   }
   ```
4. **Запуск**:
   ```bash
   dotnet run --project src/RestMini.Api
   ```
   Swagger будет доступен на `https://localhost:PORT/swagger`. Для всех запросов (кроме `/swagger` и `/health`) нужно добавить заголовок `X-Api-Key: <ваш ключ>`.

## Эндпоинты

| Метод | URL                              | Описание                                  |
| ----- | -------------------------------- | ----------------------------------------- |
| GET   | `/api/clients`                   | Список клиентов + фильтры/пагинация       |
| POST  | `/api/clients`                   | Создание клиента                          |
| GET   | `/api/clients/{id}`              | Просмотр клиента                          |
| PUT   | `/api/clients/{id}`              | Обновление клиента                        |
| DELETE| `/api/clients/{id}`              | Удаление (блок, если есть заказы)         |
| GET   | `/api/orders`                    | Список заказов (filter by client/status)  |
| POST  | `/api/orders`                    | Создание заказа                           |
| GET   | `/api/orders/{id}`               | Просмотр заказа                           |
| PUT   | `/api/orders/{id}`               | Обновление заказа                         |
| DELETE| `/api/orders/{id}`               | Удаление заказа                           |
| GET   | `/api/reports/orders/summary`    | Агрегаты (groupBy=`Client|Day|Month`)     |
| GET   | `/health`                        | Готовность сервиса                        |

Примеры запросов см. в `docs/requests.http` (формат VS Code REST Client / Rider HTTP files).

## Тесты

```bash
dotnet test
```
Макеты репозиториев собираются через Moq, проверяется бизнес-логика сервисов и обработка ошибок.

## Миграции/обновления БД

- `docs/sql/schema.sql` – создание схемы, индексов, представления для отчётов.
- Можно версионировать скрипты, добавляя новые `.sql` файлы в `docs/sql`. Пример: `V2__add_indexes.sql`.

## Дополнительно

- Файл `RestMini.Api/Program.cs` регистрирует DI (`AddApplicationLayer`, `AddInfrastructure`) и middleware (`ErrorHandlingMiddleware`, `ApiKeyMiddleware`).
- Конфигурации (`Database`, `ApiKey`) автоматически связываются через `IOptions<T>`.
- Swagger описывает схему и требует указать API?ключ (секция Authorize > ApiKey).
- Для деплоя достаточно выставить переменные окружения `ConnectionStrings__Default` или `ApiKey__Keys__0` и т.п.
