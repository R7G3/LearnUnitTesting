# Блок 9. Рефакторинг «трудного» кода для тестопригодности → тесты

## Задание

В `src/OrderProcessor.cs` — «трудный» код:
- зависимость `EmailService` создаётся внутри класса;
- цена «достаётся из базы» статическим вызовом;
- скидка зависит от `DateTime.Now`;
- сбор — случайный (`Random`).

Здесь **нет тестового проекта** — создай его сам.

### Этап 1. Рефакторинг (поведение не меняется!)

1. Вынеси зависимости через конструктор: `IEmailService`, провайдер
   времени (`IClock`), провайдер случайных чисел, источник цен.
2. Сделай `OrderProcessor` публичным или оставь `internal` — но тогда
   см. про `InternalsVisibleTo` ниже.

### Этап 2. Создание тестового проекта

```bash
cd 09-legacy-refactor
dotnet new nunit -n LegacyRefactor.Tests -o tests
dotnet sln add tests/LegacyRefactor.Tests/LegacyRefactor.Tests.csproj
dotnet add tests/LegacyRefactor.Tests/LegacyRefactor.Tests.csproj \
    reference src/LegacyRefactor/LegacyRefactor.csproj
dotnet add tests/LegacyRefactor.Tests/LegacyRefactor.Tests.csproj package Moq
dotnet test
```

`dotnet new nunit` уже включает NUnit + NUnit3TestAdapter +
Microsoft.NET.Test.Sdk — отдельно их добавлять не нужно.

### Этап 3. Тесты

Покрыть тестами все ветки логики, используя stub/fake/mock по ситуации
(фиксированное время, известные цены, проверяемый «сбор»).

## InternalsVisibleTo — когда и как

Если класс остаётся `internal` (типичная ситуация в легаси-коде, который
нельзя переписывать), тестовый проект не видит его напрямую. Вариант —
атрибут `InternalsVisibleTo` в **исходном** проекте:

```xml
<!-- src/LegacyRefactor/LegacyRefactor.csproj -->
<ItemGroup>
  <InternalsVisibleTo Include="LegacyRefactor.Tests" />
</ItemGroup>
```

или в коде (например, в `AssemblyInfo.cs`):

```csharp
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("LegacyRefactor.Tests")]
```

**Важная оговорка** (из книги): обычно тесты пишут через **публичный**
интерфейс, и `InternalsVisibleTo` — вынужденная мера для легаси-кода,
который нельзя менять. После рефакторинга лучше сделать нужное публичным
и attribute убрать.

## Что прочитать в книге

Глава 10 (работа с legacy-кодом: код, который трудно тестировать, и его
рефакторинг).
