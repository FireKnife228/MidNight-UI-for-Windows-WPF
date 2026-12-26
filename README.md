# MidnightMenu — WPF-реплика интерфейса Midnight Cheat

[![.NET 8](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![WPF](https://img.shields.io/badge/UI-WPF-0C54C4)](https://learn.microsoft.com/dotnet/desktop/wpf/)
[![Platform](https://img.shields.io/badge/platform-Windows%20x64-0078D6?logo=windows&logoColor=white)](#быстрый-старт)
[![Build](https://img.shields.io/badge/build-PASSED-2EA043)](#проверка-и-тестирование)
[![UI only](https://img.shields.io/badge/game%20interaction-none-6E7781)](#ограничения-и-дисклеймер)

**MidnightMenu** — это нативная WPF-реконструкция интерфейса Midnight Cheat по 40 референс-скриншотам.
Проект воспроизводит визуальный стиль, вёрстку, анимации и локальное поведение элементов управления:
лаунчер, загрузчик, диалог успеха, прозрачный оверлей с 10 страницами настроек, интерактивное
ESP-превью с drag-and-drop и систему конфигов в JSON.

> **Это только UI-демо.** Приложение не читает память игры, не внедряется в процессы, не обходит
> античит и не взаимодействует с CS2 или любым другим запущенным процессом. Все функции, чекбоксы и
> слайдеры существуют только как локальные элементы интерфейса.

---

## Скриншоты

| Launcher | Loader | Success dialog |
|:---:|:---:|:---:|
| <img src="Validation/captures/launcher_connecting.png" width="220" alt="Midnight Launcher"> | <img src="Validation/captures/loader_normal.png" width="380" alt="Midnight Loader"> | <img src="Validation/captures/dialog.png" width="180" alt="Successfully dialog"> |

<table>
<tr>
<td align="center"><b>Aimbot — GLOBALS</b><br><img src="Validation/captures/overlay_aimbot_globals.png" width="420" alt="Aimbot Globals"></td>
<td align="center"><b>Players — ESP Preview</b><br><img src="Validation/captures/overlay_players_enemies.png" width="420" alt="Players Enemies"></td>
</tr>
<tr>
<td align="center"><b>Items — ITEMS</b><br><img src="Validation/captures/overlay_items.png" width="420" alt="Items"></td>
<td align="center"><b>Configs</b><br><img src="Validation/captures/overlay_configs.png" width="420" alt="Configs"></td>
</tr>
</table>

Больше скриншотов — в [`Validation/captures/`](Validation/captures) (27 состояний) и
[`Validation/compare/`](Validation/compare) (сравнение «референс / реплика»).

---

## Возможности

### Окна и поток

- **Launcher 350×512** — автоматические стадии `Connecting → Loading → Initializing → SigningIn`,
  экран входа и модальное окно настроек; закрытие по `X`.
- **Loader 875×550** — карточка выбора игры, статус, кнопка `START`, состояния загрузки.
- **SuccessDialog 259×152** — диалог «Successfully!» с `OK`, подтверждением по `Enter` и закрытием по `Esc`.
- **OverlayWindow 1920×1080** — прозрачное окно без рамки с панелью 900×649, красной полосой
  VAC-Live и настоящей прозрачностью фона (alpha = 0 вне панели).
- Переход `Unload` возвращает из оверлея к лоадеру.

### Страницы оверлея

| Пункт меню | Страница | Вкладки | Содержимое |
|---|---|---|---|
| Combat | **Aimbot** | GLOBALS, WEAPONS | Карточки Aimbot / Triggerbot / Recoil / Settings; пикер категорий и 34 единицы оружия, тултип «Weapon colors» |
| Visuals | **Players** | ENEMIES, TEAMMATES | Интерактивное ESP-превью 312×345, палитра DRAG & DROP, карточки настроек |
| Visuals | **Items** | ITEMS, PROJECTILE, C4 BOMB | ESP-превью предметов и снарядов; на вкладке C4 BOMB карточка превью скрыта |
| Visuals | **View** | VIEW & CAMERA, WORLD | Карточки настроек камеры и мира |
| Visuals | **Hud** | — | Main, Radar, Movement |
| Misc | **Main** | — | Main, Panic keys, кнопка Unload |
| Misc | **Movement** | — | Main, Additional |
| Cloud | **Inventory** | — | Тулбар (Add, Select all, Reload, поиск, сортировка) и 12 карточек предметов |
| Cloud | **Grenades** | DRAFTS, SUBSCRIPTIONS, SEARCH, SETTINGS | Черновики гранат, поиск/фильтры/сортировка, настройки слайдеров |
| Cloud | **Configs** | — | Список конфигов из папки `config`: Create, Reload, Load/Save, Duplicate, Delete |

Дополнительно в оверлее:

- живой **поиск** по страницам, настройкам, оружию, предметам и конфигам;
- модальное окно **Share code**;
- **flyout настроек** (язык, DPI-масштабы, горячие клавиши) с затемняющей подложкой;
- перетаскивание окна за пустую область сайдбара или шапки;
- все чекбоксы, слайдеры, диапазонные слайдеры, выпадающие списки, цветовые свотчи, бинды и
  кнопки меняют состояние модели (MVVM, `ICommand`, `ObservableObject`).

### Интерактивное ESP-превью (Players / Items)

- При запуске **все функции выключены**: превью показывает очищенное базовое изображение, все чипы
  палитры тёмные, все чекбоксы сняты.
- **Клик по чипу** палитры DRAG & DROP включает/выключает функцию на превью.
- **Перетаскивание чипа** на превью включает функцию и рисует её векторно поверх базового изображения:
  - Enemies: Name, Health, Flags, Ammo, Weapon, Box, Skeleton, Snap, Glow;
  - Teammates: Box, Health, Ammo, Name, Flags, Weapon, Skeleton, Snap, Glow;
  - Items: Icon, Box, Name, Distance, Ammo bar, Price, Glow;
  - Projectile: Name, Box, Distance, Icon, Timer, Trajectory, Glow.
- **Строки настроек** (например, `Skeleton`, `Glow`, `Chams`, `Offscreen`) тоже можно перетаскивать на
  превью — метка строки сопоставляется с функцией; клики по чекбоксам и кнопкам строки при этом
  работают как обычно.
- Нарисованный элемент можно **убрать**, перетащив его за пределы превью, или **двойным кликом**.
- Во время перетаскивания над превью показывается пунктирная акцентная рамка цели сброса.
- Состояние функций сохраняется при переключении вкладок и записывается в конфиг.

### Конфиги

- Конфиги хранятся в JSON-файлах в папке `config` рядом с исполняемым файлом
  (можно переопределить аргументом `--config-dir <путь>`).
- Снимок конфига содержит настройки всех страниц (чекбоксы, слайдеры, диапазоны, списки, цвета,
  бинды), активные функции ESP-превью, выбранное оружие и категорию, а также состояние flyout-настроек.
- **Create** — создать новый конфиг с собственным именем (проверка пустого имени, длины, допустимых
  символов и уникальности).
- **Load** — загрузить конфиг: состояние применяется ко всем страницам и превью, строка становится
  активной, а кнопка `Load` меняется на `Save`.
- **Save** — перезаписать активный конфиг текущими настройками.
- **Duplicate** (⋯) — создать копию «`<имя> copy`».
- **Delete** (корзина) — удалить с подтверждением.
- **Reload** — перечитать папку с диска; сортировка `Newest / Oldest / Name`.

> При запуске приложения конфиг **не загружается автоматически** — все функции выключены.
> Чтобы применить сохранённое состояние, откройте страницу **Configs** и нажмите **Load** у нужного
> конфига.

### Иконка приложения

Иконка `MidnightReplica/Assets/Icon.ico` собрана из логотипа MIDNIGHT (кадры 16, 24, 32, 48, 64, 128
и 256 px) и задана как для исполняемого файла, так и для всех окон приложения.

---

## Быстрый старт

### Готовый файл (без установки .NET)

1. Скачайте [`Done23/MidnightReplica.exe`](Done23/MidnightReplica.exe) (Windows x64, self-contained
   single-file, ~69 МБ).
2. Запустите файл. Без аргументов откроется цепочка **Midnight Launcher → Midnight Loader →
   Successfully! → оверлей**.
3. Для прямого запуска оверлея:

```powershell
MidnightReplica.exe --start overlay --page aimbot
```

Файл не подписан сертификатом, поэтому Windows SmartScreen может показать предупреждение.

### Сборка из исходников

Требования: Windows 10/11 x64, [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) и
Visual Studio 2022 с workload **«Разработка классических приложений .NET»** (или достаточно .NET SDK
для сборки из консоли).

**Visual Studio:** откройте [`sourse/MidnightReplica.sln`](sourse/MidnightReplica.sln), выберите
конфигурацию `Debug` и нажмите `F5`.

**Консоль:**

```powershell
dotnet build MidnightReplica\MidnightReplica.csproj
dotnet run --project MidnightReplica\MidnightReplica.csproj
```

**Пересборка однофайлового exe:**

```powershell
dotnet publish MidnightReplica\MidnightReplica.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false `
  -p:PublishReadyToRun=false -o Done23
```

---

## Использование

### Навигация по оверлею

- Левое меню переключает страницы: **Aimbot**, **Players**, **Items**, **View**, **Hud**, **Main**,
  **Movement**, **Inventory**, **Grenades**, **Configs**.
- Вкладки под шапкой переключают разделы текущей страницы.
- Иконка **лупы** открывает поиск, **Share** — окно кода, **шестерёнка** — flyout настроек.
- Кнопка **Unload** на странице Main возвращает к лоадеру.

### Как загрузить конфиг

1. Откройте страницу **Configs** в левом меню.
2. Найдите нужный конфиг в списке (кнопка **Reload** перечитывает папку `config`).
3. Нажмите **Load** в строке конфига — настройки применятся сразу, строка станет активной
   (имя подсветится акцентом, кнопка `Load` сменится на `Save`).
4. Если нужно сохранить изменения в активный конфиг — нажмите **Save**.
5. Для нового конфига нажмите **Create**, введите имя и подтвердите.

### Аргументы командной строки

| Аргументы | Результат |
|---|---|
| без аргументов | Обычный поток: Launcher → Loader → SuccessDialog → Overlay |
| `--start launcher [--stage connecting\|loading\|initializing\|signingin] [--progress NN]` | Прямой запуск лаунчера на выбранной стадии |
| `--start loader [--loading] [--spoiler] [--settings]` | Прямой запуск лоадера |
| `--start dialog` | Прямой запуск диалога успеха |
| `--start overlay [--page aimbot\|players\|items\|view\|hud\|main\|movement\|inventory\|grenades\|configs] [--tab N] [--category N] [--info] [--search [--query Q]] [--share] [--settings] [--config-dialog] [--config-dir PATH]` | Оверлей с заданным состоянием |
| `--capture PATH` | Через 750 мс сохранить окно в PNG и завершить процесс |

Примеры:

```powershell
# Оверлей на странице Players (ENEMIES)
MidnightReplica.exe --start overlay --page players --tab 0

# Оверлей на странице Configs с отдельной папкой конфигов
MidnightReplica.exe --start overlay --page configs --config-dir "D:\MyConfigs"

# Сохранить скриншот состояния и выйти
MidnightReplica.exe --start overlay --page items --tab 0 --capture shot.png
```

---

## Структура репозитория

```
MidnightMenu/
├── MidnightReplica/          Основной WPF-проект (C#, .NET 8, XAML)
│   ├── Assets/               Изображения и Icon.ico
│   ├── Core/                 Навигация, DragDrop, ConfigStore, SettingsManager, AssetLoader
│   ├── Models/               Модели опций, превью, конфигов
│   ├── Resources/            Цвета, стили, шаблоны, иконки
│   ├── ViewModels/           MVVM-модели страниц и компонентов
│   └── Views/                Окна и UserControl-компоненты
├── sourse/                   Чистый исходный код для Visual Studio
│   ├── MidnightReplica.sln   Решение
│   ├── MidnightReplica/      Проект без bin/obj/.vs
│   └── README.md             Инструкция по сборке в Visual Studio
├── Done23/
│   └── MidnightReplica.exe   Готовый однофайловый exe (Windows x64)
├── Documentation/            Подробная документация (на русском)
├── Validation/               Скрипты проверки, скриншоты и сравнения с референсами
│   ├── captures/             27 эталонных захватов реплики
│   ├── compare/              Стопки «референс / реплика» и замеры
│   ├── recapture.ps1         Пересъёмка всех 27 состояний
│   ├── compare.py            Генерация сравнений
│   ├── dragflow.ps1          UIA-тест перетаскивания окна и ESP-превью
│   ├── cfgflow.ps1           UIA-тест Create/Load/Save/Delete конфигов
│   ├── toggleflow.ps1        UIA-тест кнопок вкл/выкл и сохранения состояния
│   └── flowtest.ps1          UIA-тест перехода Launcher → Loader → Dialog → Overlay
└── References/               Исходные 40 референс-скриншотов, кропы и контактные листы
```

---

## Проверка и тестирование

```powershell
dotnet build MidnightReplica\MidnightReplica.csproj -v q -nologo
powershell -NoProfile -ExecutionPolicy Bypass -File Validation\recapture.ps1
python Validation\compare.py
powershell -NoProfile -ExecutionPolicy Bypass -File Validation\dragflow.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File Validation\cfgflow.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File Validation\toggleflow.ps1
powershell -NoProfile -ExecutionPolicy Bypass -File Validation\flowtest.ps1
```

| Проверка | Результат |
|---|---|
| Сборка `dotnet build` | **PASSED** — 0 предупреждений, 0 ошибок |
| `recapture.ps1` | **PASSED** — 27/27 захватов, `Failures: 0` |
| `compare.py` | **PASSED** — 27 стопок `cmp_*.png` + 2 широких сравнения + числовые замеры |
| `dragflow.ps1` | **PASSED** — 20/20 проверок (drag-and-drop строк/чипов, удаление, вкладки, перетаскивание окна) |
| `cfgflow.ps1` | **PASSED** — 28/28 проверок (Create, валидация имени, Save, Load, Delete) |
| `toggleflow.ps1` | **PASSED** — 23/23 проверки (реальные клики по чекбоксам и чипам, сохранение/загрузка, запуск со всеми выключенными функциями) |
| `flowtest.ps1` | **PASSED** — Launcher → Loader → Dialog → Overlay |
| Запуск `Done23\MidnightReplica.exe` | **PASSED** — код возврата 0, скриншот состояния записан |
| Проверка в игре / с процессом CS2 | **NOT AVAILABLE** — приложение не взаимодействует с игрой |

Подробные результаты, замеры геометрии и ограничения — в
[`Documentation/TEST_REPORT.md`](Documentation/TEST_REPORT.md).

---

## Документация

- [`Documentation/SCREENSHOT_ANALYSIS.md`](Documentation/SCREENSHOT_ANALYSIS.md) — разбор 40 референсов.
- [`Documentation/INTERFACE_MAP.md`](Documentation/INTERFACE_MAP.md) — карта окон, страниц и интерактивности.
- [`Documentation/DESIGN_SYSTEM.md`](Documentation/DESIGN_SYSTEM.md) — цвета, типографика, отступы, стили.
- [`Documentation/COMPONENT_CATALOG.md`](Documentation/COMPONENT_CATALOG.md) — каталог компонентов и ViewModel.
- [`Documentation/IMPLEMENTATION_PLAN.md`](Documentation/IMPLEMENTATION_PLAN.md) — этапы реализации и раунды правок.
- [`Documentation/TEST_REPORT.md`](Documentation/TEST_REPORT.md) — отчёт о тестировании и отклонениях.

---

## Ограничения и дисклеймер

- Проект является **исключительно визуальной реконструкцией интерфейса** и локальной демонстрацией
  UI-механик. Он не содержит и не реализует игровые читы, не читает память, не внедряется в процессы,
  не обходит античит-системы и не отправляет игровые данные.
- Проект не связан с Valve, Counter-Strike 2, Midnight Cheat или их правообладателями. Права на
  референс-изображения и упомянутые названия принадлежат их соответствующим владельцам.
- Готовый файл собран только для Windows x64 и не подписан; конфиги хранятся локально в JSON, без
  облачной синхронизации.
- Визуальные отличия от референсов (палитра DRAG & DROP, выключенное по умолчанию состояние функций,
  векторная отрисовка оверлеев ESP-превью) описаны в `Documentation/TEST_REPORT.md`.
- Файл лицензии в репозиторий не добавлен.
