# Moscow Zoo ERP — консольное приложение

Домашнее задание: доменная модель с SOLID и DI-контейнером. Язык — C# / .NET 8.

## Как запустить
1. Установите [.NET 8 SDK](https://dotnet.microsoft.com/).
2. В терминале:
   ```bash
   dotnet build
   dotnet run --project src/Zoo.ConsoleApp/Zoo.ConsoleApp.csproj
   ```

## Структура решений
- `Zoo.Domain` — доменная модель (животные, вещи, ветеринарная клиника, зоопарк).
- `Zoo.Infrastructure` — DI-расширения и политики проверки здоровья.
- `Zoo.ConsoleApp` — консольный интерфейс.
- `Zoo.Tests` — модульные тесты (xUnit).

## Где применены принципы SOLID
- **S (Single Responsibility)**: каждое семейство типов несет свою ответственность — `Animal` про поведение животных, `VetClinic` про решение "годен/не годен", `Zoo` про учет и отчеты.
- **O (Open/Closed)**: легко добавлять новых животных/вещи без изменения существующего кода. Политики здоровья расширяются реализацией `IHealthCheckPolicy`.
- **L (Liskov Substitution)**: `Herbivore` и `Predator` подставимы вместо `Animal`. Все животные удовлетворяют контрактам `IAlive`/`IInventory`.
- **I (Interface Segregation)**: разделены маркерные интерфейсы `IAlive` и `IInventory` под независимые признаки.
- **D (Dependency Inversion)**: `Zoo` зависит от абстракции `IVetClinic`, а `VetClinic` — от `IHealthCheckPolicy`. Реализации подставляются через DI.

## DI-контейнер
Используется `Microsoft.Extensions.DependencyInjection`. Расширение `AddZoo(...)` регистрирует `IZoo`, `IVetClinic` и политику здоровья. Можно сменить политику, например:
```csharp
services.AddZoo(sp => new RandomHealthPolicy(0.8));
```

## Функциональность
- Прием новых животных с проверкой здоровья.
- Отчет по количеству животных и совокупному потреблению еды.
- Список травоядных с `Kindness > 5` — кандидаты в контактный зоопарк.
- Инвентаризация: вещи и животные имеют `Name` и `Number`.

## Тесты
Запустить: `dotnet test`. Покрывают:
- Прием/отклонение животных клиникой;
- Расчет суммарной еды;
- Отбор в контактный зоопарк;
- Разрешение зависимостей через DI.
