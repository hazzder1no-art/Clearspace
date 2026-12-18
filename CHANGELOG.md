# Clearspace v1.1.9

## English · Expanded GPU cache scan

**Graphics** now checks six more folders on drive C during every scan. Each cache has its own size, file count and checkbox.

- **NVIDIA DirectX** — both `DXCache` and `PerDriverVersion\DXCache` under `%USERPROFILE%\AppData\LocalLow\NVIDIA`.
- **NVIDIA CUDA** — `%APPDATA%\NVIDIA\ComputeCache`.
- **AMD** — `DxCache`, `GLCache` and `VkCache` under `%LOCALAPPDATA%\AMD`.

Close games and GPU applications first. Games may stutter while rebuilding shaders, and CUDA workloads may start more slowly. Available space varies by machine.

## Русский · Расширенное сканирование графического кэша

При каждом сканировании диска C Clearspace проверяет ещё шесть папок. Во вкладке **«Графика»** у каждой есть свой размер, количество файлов и флажок для выбора.

- **NVIDIA DirectX** — папки `DXCache` и `PerDriverVersion\DXCache` в `%USERPROFILE%\AppData\LocalLow\NVIDIA`.
- **NVIDIA CUDA** — `%APPDATA%\NVIDIA\ComputeCache`.
- **AMD** — папки `DxCache`, `GLCache` и `VkCache` в `%LOCALAPPDATA%\AMD`.

Перед очисткой закройте игры и приложения, использующие видеокарту. При повторной сборке шейдеров игры могут временно подтормаживать, а задачи CUDA — запускаться дольше. Объём кэша зависит от компьютера.

---

# Clearspace v1.1.8

## English · Developer’s Telegram

The new **Developer’s Telegram** button at the bottom of the window opens [@AIGPTMarket](https://t.me/AIGPTMarket). The label follows the app language. If Windows cannot open the link, Clearspace displays the address so you can open it in a browser.

## Русский · Связь с разработчиком

Внизу окна появилась кнопка **«Телеграмм разработчика»**. Она открывает [@AIGPTMarket](https://t.me/AIGPTMarket). Подпись меняется вместе с языком приложения. Если Windows не сможет открыть ссылку, Clearspace покажет адрес для перехода через браузер.

---

# Clearspace v1.1.7

## English · A new update panel

- Compare the installed and available versions side by side. The dark panel shows the GitHub repository and download size when available.
- Choose **Download and install** or **Later**. Press **Esc** to dismiss the panel without changing your folder selection.
- Download status, installation errors and manual download instructions now appear in the same panel. SHA-256 verification is unchanged.

**Upgrading from v1.1.6 or earlier?** Your current version displays the old dialog during this upgrade. The new panel will appear the next time an update is available.

## Русский · Новое окно обновления

- На тёмной панели рядом показаны установленная и новая версии. Также видны репозиторий GitHub и размер загрузки, если он известен.
- Выберите **«Скачать и установить»** или **«Позже»**. Клавиша **Esc** закрывает окно и сохраняет выбор папок.
- Статус установки, сообщения об ошибках и инструкции для ручного скачивания теперь появляются в этой же панели. Проверка SHA-256 сохранена.

**Если у вас v1.1.6 или более ранняя версия**, при переходе на v1.1.7 вы ещё увидите старое окно. Новая панель появится при следующем доступном обновлении.

---

# Clearspace v1.1.6

## English · Review before cleanup

This release includes all changes since v1.1.4, including the features developed in v1.1.5.

### Added
- Separate entries for Telegram Desktop files and media, Spotify’s browser cache, cached code in Cursor and VS Code, and old Yandex Browser cache folders.
- Support for the Steam web cache under `htmlcache\Default`.
- Optional cleanup of Windows crash reports. Only `.dmp` files directly inside `%LocalAppData%\CrashDumps` are included. Keep them if you need to investigate a crash.

### Changed
- A dark in-app panel replaces the Windows cleanup dialog. Review every selected folder, its size and the total file count. Press **Esc** to cancel.
- Both Telegram entries remind you to quit the app from the system tray. If Telegram is running, Clearspace skips its cache and adjusts the total. If you selected only Telegram, it explains how to quit the app.
- If the GitHub API is temporarily unavailable, Clearspace can check the public release page and offer a link for manual download. It retries the API once while the app stays open. Automatic installation still requires SHA-256 verification.

**Before cleaning** — Deletion bypasses the Recycle Bin. Save important Telegram media separately because some files may no longer be available to download.

---

## Русский · Проверка перед очисткой

В релиз вошли все изменения с v1.1.4, включая функции из промежуточной сборки v1.1.5.

### Что добавили
- Отдельные строки для файлов и медиа Telegram Desktop, браузерного кэша Spotify, кэша кода Cursor и VS Code и старых папок кэша Яндекс Браузера.
- Поддержку веб-кэша Steam в папке `htmlcache\Default`.
- Очистку отчётов о сбоях Windows по выбору пользователя. В список попадают только файлы `.dmp` в корне `%LocalAppData%\CrashDumps`. Если разбираетесь в причинах сбоя, сохраните эти отчёты.

### Что изменили
- Стандартное окно Windows заменили тёмной панелью внутри приложения. Перед удалением можно просмотреть весь список папок, размер каждой и общее количество файлов. Для отмены нажмите **Esc**.
- В обеих строках Telegram появилось напоминание о выходе через системный трей. Если Telegram запущен, Clearspace пропускает его кэш и пересчитывает объём очистки. Если выбран только Telegram, программа подскажет, как его закрыть.
- Если API GitHub временно недоступен, Clearspace может проверить версию на публичной странице релиза и предложить ссылку для ручного скачивания. Пока приложение открыто, оно один раз повторит запрос к API. Для автоматической установки по-прежнему нужна проверка SHA-256.

**Перед очисткой** — Файлы удаляются без корзины. Сохраните важные медиа из Telegram отдельно, поскольку некоторые из них может быть невозможно скачать повторно.

---

# Clearspace v1.1.4

## English · Faster cleanup and live progress

Changes since v1.1.1, including the cleanup improvements from v1.1.2 and v1.1.3.

### Fixed in v1.1.4
- Removed the white strip and light checkbox from the language menu. The selected language now has a mint checkmark on the right, with a dark background for both options.

### Added
- Watch the percentage, processed file count and current cache category during cleanup.
- A separate status shows when Clearspace is checking what remains. The final report lists deleted and skipped files.

### Improved
- Clearspace can process up to eight files at once, depending on the number of logical processors.
- Scanning now reads files and subfolders in one pass and checks up to three cache locations in parallel.
- Cleanup reuses memory for file paths and avoids repeatedly walking the same parent folders.

### File checks
- Clearspace checks the final path, size, timestamps and attributes through the same exclusive file handle it uses for deletion. It skips locked files, detected changes, symbolic links and files with multiple hard links.

**How to update** — Restart the GitHub release of Clearspace and choose **Update app**, or [download Clearspace.exe](https://github.com/hazzder1no-art/Clearspace/releases/download/v1.1.4/Clearspace.exe).

---

## Русский · Ускоренная очистка и отображение прогресса

Изменения с v1.1.1, включая улучшения очистки из v1.1.2 и v1.1.3.

### Исправлено в v1.1.4
- Убрали белую полосу и светлый квадрат в меню выбора языка. Теперь у обоих пунктов тёмный фон, а справа от выбранного языка стоит мятная галочка.

### Добавлено
- Во время очистки видны процент выполнения, количество обработанных файлов и текущая категория кэша.
- Когда удаление заканчивается, программа отдельно показывает, что проверяет оставшиеся файлы. В итоговом отчёте указано, сколько файлов удалено и сколько пропущено.

### Улучшено
- Программа обрабатывает до восьми файлов одновременно. Число параллельных операций зависит от количества логических процессоров.
- При сканировании программа читает файлы и подпапки за один проход и проверяет до трёх папок кэша параллельно.
- При очистке программа повторно использует память для путей к файлам и реже обходит одни и те же родительские папки.

### Проверка файлов
- Перед удалением Clearspace открывает файл в монопольном режиме, сверяет фактический путь, размер, даты создания и изменения, а также атрибуты. Программа пропускает занятые файлы, файлы с обнаруженными изменениями, символические ссылки и файлы с несколькими жёсткими ссылками.

**Как обновиться** — Перезапустите версию Clearspace из GitHub и нажмите **«Обновить приложение»** или [скачайте Clearspace.exe](https://github.com/hazzder1no-art/Clearspace/releases/download/v1.1.4/Clearspace.exe).
