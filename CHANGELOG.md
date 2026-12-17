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
