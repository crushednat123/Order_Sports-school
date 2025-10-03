# Калькулятор НДС (C# / Avalonia)

Простое настольное приложение для начисления и выделения НДС со ставками 5%, 7%, 20%, 22%. Работает без командной строки, как обычное EXE.

## Сборка и запуск

- Готовый EXE (Windows x64): `bin/Release/net9.0/win-x64/publish/VatCalculator.exe`
- Требуется Windows 10/11 x64. Доп. установки .NET не нужно (self-contained).

## Функции
- Выбор операции:
  - Начислить НДС (к сумме) — вводите сумму без НДС
  - Выделить НДС (из суммы) — вводите сумму c НДС
- Ставки: 5%, 7%, 20%, 22%
- Округление до 2 знаков (AwayFromZero)

## Сборка вручную
```bash
# Установлен .NET SDK 9 (в проекте уже настроено)
dotnet restore
# Release build
dotnet build -c Release
# Публикация EXE для Windows x64 (single-file)
dotnet publish -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true \
  -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:DebugType=None -p:DebugSymbols=false
```

EXE появится в `bin/Release/net9.0/win-x64/publish/`.
