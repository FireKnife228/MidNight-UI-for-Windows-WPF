# MidnightReplica — исходный код

Откройте `MidnightReplica.sln` в Visual Studio 2022 (нужен .NET 8 SDK и workload «.NET Desktop Development» / «Разработка классических приложений .NET»).

- Проект: `MidnightReplica\MidnightReplica.csproj` (WPF, `net8.0-windows`).
- Сборка из консоли: `dotnet build MidnightReplica\MidnightReplica.csproj`.
- Запуск: F5 в Visual Studio или `MidnightReplica\bin\Debug\net8.0-windows\MidnightReplica.exe`.
- Без аргументов запускается цепочка Launcher → Loader → оверлей. Для прямого запуска оверлея: `MidnightReplica.exe --start overlay --page aimbot`.
- Сохранённые конфиги по умолчанию хранятся в папке `config` рядом с исполняемым файлом.
