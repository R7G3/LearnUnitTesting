# Блок 8. TDD: цикл red–green–refactor

## Задание

Здесь **нет готовых проектов** — ты создаёшь всё с нуля. Это «экзамен»
на всё предыдущее.

1. Придумай небольшую утилиту (например, валидатор email, парсер строки
   «имя=значение» или подсчёт гласных).
2. Разрабатывай её **по TDD**, ведя журнал шагов в комментариях:
   - **Red**: сначала пишешь падающий тест, описывающий требуемое
     поведение; запускаешь — он красный;
   - **Green**: минимальный код, чтобы тест стал зелёным;
   - **Refactor**: улучшаешь код, тесты остаются зелёными.
3. Сделай минимум 5 итераций цикла на разные поведение.

## Как создать проект и тесты с нуля (VS Code, Arch Linux)

Из корня репозитория (или в любой папке):

```bash
# 1. Создать исходный проект
dotnet new classlib -n EmailValidator -o src -f net8.0

# 2. Создать тестовый проект (шаблон nunit уже включает NUnit,
#    NUnit3TestAdapter и Microsoft.NET.Test.Sdk)
dotnet new nunit -n EmailValidator.Tests -o tests -f net8.0

# 3. Добавить оба проекта в решение репозитория (отдельный sln
#    не нужен — решение уже есть в корне)
dotnet sln add src/EmailValidator/EmailValidator.csproj
dotnet sln add tests/EmailValidator.Tests/EmailValidator.Tests.csproj

# 4. Связать тесты с исходным кодом
dotnet add tests/EmailValidator.Tests/EmailValidator.Tests.csproj \
    reference src/EmailValidator/EmailValidator.csproj

# 5. (если нужны моки) добавить Moq
dotnet add tests/EmailValidator.Tests/EmailValidator.Tests.csproj package Moq

# 6. Запуск
dotnet test
```

Замечания:
- `dotnet new nunit` уже содержит все нужные пакеты для NUnit. Если
  создаёшь тестовый проект вручную, добавь их так:
  `dotnet add package NUnit`, `dotnet add package NUnit3TestAdapter`,
  `dotnet add package Microsoft.NET.Test.Sdk`.
- В Arch Linux всё это работает из коробки после
  `sudo pacman -S dotnet-sdk`.

## Что прочитать в книге

Глава 1, разделы 1.6–1.7 (TDD и три ключевых навыка успешного TDD).
Во 2-м издании TDD только вводится — цикл red–green–refactor добирал
практикой.
