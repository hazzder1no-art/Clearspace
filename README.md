<div align="center">

# Clearspace

**See what takes up space on drive C: and choose what to clear.**  
**Узнайте, что занимает место на диске C, и выберите, что очистить.**

[![Download Clearspace.exe](https://img.shields.io/badge/Download-Clearspace.exe-85e6d0?style=for-the-badge)](https://github.com/hazzder1no-art/Clearspace/releases/latest/download/Clearspace.exe)
[![Latest release](https://img.shields.io/github/v/release/hazzder1no-art/Clearspace?style=for-the-badge&color=b39bff)](https://github.com/hazzder1no-art/Clearspace/releases/latest)

Windows x64 &nbsp; · &nbsp; .NET Framework 4.8 &nbsp; · &nbsp; English / Русский

[Changelog / Что нового](CHANGELOG.md) &nbsp; · &nbsp; [English](#english) &nbsp; · &nbsp; [Русский](#русский) &nbsp; · &nbsp; [Report an issue / Сообщить об ошибке](https://github.com/hazzder1no-art/Clearspace/issues)

</div>

## English

Clearspace checks known cache folders in your Windows profile and lists the largest first. Each row explains what the files do, where they live and what to expect after cleanup. Click a path to copy it or the folder icon to inspect it in Explorer.

![English interface showing Chrome and Steam selected for cleanup](docs/en.png)

*Example scan with sample data. Your results depend on the apps you use.*

The **Developer’s Telegram** button at the bottom opens [@AIGPTMarket](https://t.me/AIGPTMarket).

### Quick start

1. [Download Clearspace.exe](https://github.com/hazzder1no-art/Clearspace/releases/latest/download/Clearspace.exe) to a writable folder and run it. No installer is needed.
2. Close the apps you want to clean. Click **Scan** to refresh the list.
3. Select folders, review the total and click **Clean selected**. Confirm only when you are ready.

**Deletion bypasses the Recycle Bin.** Clearspace skips files it cannot access and checks for changes since the scan. Apps can rebuild caches, so the first launch may take longer. The size estimate can differ from the space actually recovered.

| Category | What Clearspace looks for |
| --- | --- |
| Browsers | Cached pages, images and scripts in Chrome, Edge, Firefox, Brave and Yandex Browser |
| Apps | Selected caches in Telegram Desktop, Spotify, Steam, Cursor, VS Code, Discord and Fluxer, plus pip and npm package caches |
| Graphics | DirectX, NVIDIA and AMD shader caches plus NVIDIA CUDA ComputeCache. Games may stutter while rebuilding them |
| System | Crash reports (`.dmp`) in the root of `CrashDumps` and top-level `.tmp` files in the user's local Temp folder created and last modified at least seven days ago |

**Telegram Desktop** — Quit Telegram from the system tray before cleaning. Save important media first. Some files may no longer be available to download. If Telegram is running, its cache is excluded from the review total.

<details>
<summary>Preview the cleanup panel with sample data</summary>

![Review panel showing how Telegram is skipped](docs/en-review.png)

</details>

### Language and updates

<details><summary>Preview the update panel (sample versions)</summary>

![Update panel](docs/en-update.png)

</details>

Clearspace starts in Russian on a Russian Windows interface and in English otherwise. Use the top-right menu to switch languages. Your choice is saved locally.

Release builds check GitHub at startup. **Update app** appears only for a newer stable release. If the API is unavailable, Clearspace can offer a link to the public release and retry the check once. For automatic installation, Clearspace verifies the download against the SHA-256 digest published by GitHub, keeps a backup of the previous executable and restarts. Scan results and folder paths stay on your computer. Cleanup works offline.

---

## Русский

Clearspace проверяет известные папки кэша в профиле Windows и показывает самые объёмные первыми. У каждой папки есть описание, размер и количество файлов. Нажмите на путь, чтобы скопировать его, или на значок папки, чтобы посмотреть содержимое в Проводнике.

![Русский интерфейс с выбранным кэшем Chrome и Steam](docs/ru.png)

*На скриншоте демонстрационные данные. Результат зависит от того, какими приложениями вы пользуетесь.*

Кнопка **«Телеграмм разработчика»** внизу окна открывает [@AIGPTMarket](https://t.me/AIGPTMarket).

### Как пользоваться

1. [Скачайте Clearspace.exe](https://github.com/hazzder1no-art/Clearspace/releases/latest/download/Clearspace.exe) в папку с правом записи и запустите. Установка не требуется.
2. Закройте программы, кэш которых хотите очистить. Нажмите **«Сканировать»**, чтобы обновить список.
3. Отметьте папки, проверьте общий объём и нажмите **«Очистить выбранное»**. Подтвердите удаление.

**Файлы удаляются без корзины.** Clearspace пропускает недоступные файлы и проверяет, не изменились ли они после сканирования. Программы могут заново создать кэш, поэтому первый запуск иногда занимает больше времени. Фактически освобождённое место может отличаться от оценки.

| Категория | Что проверяет Clearspace |
| --- | --- |
| Браузеры | Копии страниц, изображений и скриптов в Chrome, Edge, Firefox, Brave и Яндекс Браузере |
| Приложения | Отдельные папки кэша Telegram Desktop, Spotify, Steam, Cursor, VS Code, Discord и Fluxer, а также кэш пакетов pip и npm |
| Графика | Кэш шейдеров DirectX, NVIDIA и AMD, а также NVIDIA CUDA ComputeCache. Пока игры создают их заново, возможны задержки |
| Система | Отчёты о сбоях (`.dmp`) в корне `CrashDumps` и файлы `.tmp` в корне пользовательской папки Temp, созданные и изменённые не менее семи дней назад |

**Telegram Desktop** — Перед очисткой полностью закройте Telegram через трей. Заранее сохраните важные медиа. Некоторые файлы может быть невозможно скачать повторно. Если Telegram запущен, его кэш исключается из суммы в окне подтверждения.

<details>
<summary>Посмотреть окно подтверждения на демонстрационных данных</summary>

![Окно подтверждения с предупреждением о пропуске Telegram](docs/ru-review.png)

</details>

### Язык и обновления

<details><summary>Окно обновления с демонстрационными номерами версий</summary>

![Панель обновления](docs/ru-update.png)

</details>

Если интерфейс Windows на русском, Clearspace запустится на русском. Для других языков по умолчанию выбран английский. Язык можно поменять в правом верхнем углу. Программа запомнит выбор.

При запуске версия из релиза проверяет обновления на GitHub. Кнопка **«Обновить приложение»** появляется только при наличии новой стабильной версии. Если API недоступен, программа может предложить ссылку на релиз и повторить проверку один раз. При автоматической установке программа сверяет SHA-256 файла с данными GitHub, сохраняет резервную копию предыдущей версии и перезапускается. Пути к папкам и результаты сканирования остаются на компьютере. Очистка работает без интернета.

---

### Build from source · Сборка из исходников

Windows x64 · .NET Framework 4.8 · PowerShell

```powershell
./build.ps1 -Checks
./Checks.exe
./build.ps1
```

Run tests in a writable folder on drive C. Local builds skip update checks unless you pass `-Repo owner/repo -Version 1.1.9`. To publish a release, run **Actions → Release Clearspace → Run workflow** with a higher version number.

Запускайте тесты в доступной для записи папке на диске C. Для локальной сборки с обновлениями укажите `-Repo владелец/репозиторий -Version 1.1.9`. Для выпуска новой версии выберите **Actions → Release Clearspace → Run workflow** и укажите больший номер версии без префикса v.
