# Сборка SyntxStylizer в VS Code (Windows)

## 1. Что установить

1. **.NET 8 SDK** — скачайте с https://dotnet.microsoft.com/download/dotnet/8.0 (раздел SDK, x64). Установите, перезапустите компьютер или хотя бы VS Code.
2. **Visual Studio Code** — https://code.visualstudio.com
3. Расширение **C# Dev Kit** (или **C#**) в VS Code. Откройте Extensions (Ctrl+Shift+X), найдите «C# Dev Kit» и нажмите Install.

Проверка SDK: откройте терминал (Ctrl+` ) и выполните:

```
dotnet --version
```

Должна появиться версия 8.x.x. Если команда не найдена, установите SDK заново и перезапустите VS Code.

## 2. Открыть проект

1. Распакуйте папку `SyntxStylizer` со всеми файлами (`.cs` и `SyntxStylizer.csproj`).
2. В VS Code: **File → Open Folder…** и выберите папку `SyntxStylizer`.
3. VS Code может предложить восстановить зависимости или подтвердить доверие к папке — ответьте «Yes, I trust the authors» / «Да».

## 3. Запуск программы для проверки

В терминале VS Code (Terminal → New Terminal):

```
dotnet run
```

Откроется окно программы. Нажмите «Настройка подключения», заполните данные и проверьте подключение.

## 4. Сборка exe-файла

В терминале выполните:

```
dotnet build -c Release
```

Готовые файлы появятся здесь:

```
SyntxStylizer\bin\Release\net8.0-windows\SyntxStylizer.exe
```

Рядом с exe-файлом лежат библиотеки `SyntxStylizer.dll`, `SyntxStylizer.runtimeconfig.json` и `SyntxStylizer.deps.json` — их нужно копировать вместе с exe, не только сам exe.

Для запуска этой сборки на другом компьютере там должен быть установлен **.NET 8 Desktop Runtime** (https://dotnet.microsoft.com/download/dotnet/8.0, раздел Runtime → Desktop Runtime).

### Вариант: один самодостаточный exe

Если нужен один файл, который запускается без установки .NET:

```
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Результат: `SyntxStylizer\bin\Release\net8.0-windows\win-x64\publish\SyntxStylizer.exe`. Размер будет около 150–160 МБ.

После успешной сборки на рабочем столе автоматически создаётся ярлык `SyntxStylizer.lnk` для запуска программы. Иконка программы (`app.ico`) внедряется в exe при сборке.

## 5. Где хранятся настройки

Файл `settings.json` создаётся рядом с exe при первом сохранении настроек. Аналогично файл `styles.json` с названиями и промтами кнопок стилей создаётся рядом с exe при первом изменении кнопки. При запуске через `dotnet run` он лежит в `SyntxStylizer\bin\Debug\net8.0-windows\`.

Внимание: API-ключ хранится в `settings.json` в открытом виде. Не передавайте этот файл посторонним и не выкладывайте его в открытые репозитории.

## 6. Частые проблемы

- **«dotnet не является внутренней или внешней командой»** — SDK не установлен или VS Code открыт до установки. Перезапустите VS Code.
- **Ошибка «The framework 'Microsoft.WindowsDesktop.App' was not found»** — не установлен .NET 8 Desktop Runtime. Установите его.
- **Ошибка подключения с HTTP 401 или 403** — неверный API-ключ или нет доступа к модели.
- **HTTP 404** — проверьте Endpoint path (для Chad API это `/chat/completions`) и Base URL.
- **Программа не открывается, а в VS Code красные строки** — откройте вкладку Problems (Ctrl+Shift+M) и пришлите текст первой ошибки.
