using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace Practice07
{
    /// <summary>
    /// Категорія помилки розбору рядка (для самостійного завдання 2).
    /// </summary>
    internal enum ErrorCategory
    {
        None,
        Structure,   // Бракує полів або зайві поля
        Type,        // Не той тип даних
        OutOfRange   // Значення поза допустимими межами
    }

    /// <summary>
    /// Структура для збереження коректного запису показників лічильника (завдання 5).
    /// </summary>
    internal struct MeterRecord
    {
        public string Account { get; set; }
        public string Address { get; set; }
        public DateTime Date { get; set; }
        public int Previous { get; set; }
        public int Current { get; set; }
        public int Consumption => Current - Previous;
    }

    /// <summary>
    /// Структура для збереження інформації про відхилений рядок (завдання 4).
    /// </summary>
    internal struct ErrorEntry
    {
        public int LineNumber { get; set; }
        public string Text { get; set; }
        public string Reason { get; set; }
    }

    internal class Program
    {
        // Підтримувані формати дати (для самостійного завдання 1)
        private static readonly string[] SupportedDateFormats = { "dd.MM.yyyy", "yyyy-MM-dd" };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Практична робота №9. Розбір рядка файлу та перевірка коректності даних ===");
            Console.WriteLine("Виконав: Пазяк Андрій, група КН-23\n");

            // 1. Демонстрація Завдання 1 (TrySplitFields)
            Console.WriteLine("--- Завдання 1 (рівень А): TrySplitFields ---");
            TestTrySplitFields("Коваль Олена ; 3 ; 28.10.2026 ; 4", 4);
            TestTrySplitFields("Пилипчинець Марта;3;29.10.2026", 4);

            // 2. Демонстрація Завдання 2 (TryParseAmount)
            Console.WriteLine("\n--- Завдання 2 (рівень А): TryParseAmount ---");
            TestTryParseAmount("1250.00");
            TestTryParseAmount("1250,00");
            TestTryParseAmount("-340.50");
            TestTryParseAmount("двадцять");

            // 3. Демонстрація Завдання 3 (ValidateDate)
            Console.WriteLine("\n--- Завдання 3 (рівень А): ValidateDate ---");
            TestValidateDate("28.10.2026");
            TestValidateDate("30.02.2026");
            TestValidateDate("10.05.2027");
            TestValidateDate("15.05.2019");

            // 4. Демонстрація Завдання 4 (ReportErrors) на файлі marks.txt
            Console.WriteLine("\n--- Завдання 4 (рівень А): ReportErrors (marks.txt) ---");
            string marksPath = Path.Combine(AppContext.BaseDirectory, "marks.txt");
            ReportErrors(marksPath);

            // 5. Демонстрація Завдання 5 (рівень Б): Прийом показників лічильників
            Console.WriteLine("\n--- Завдання 5 (рівень Б): Обробка показників лічильників (meters.txt) ---");
            string metersPath = Path.Combine(AppContext.BaseDirectory, "meters.txt");
            string metersErrorsPath = Path.Combine(AppContext.BaseDirectory, "meters_errors.txt");
            ProcessMeters(metersPath, metersErrorsPath);

            // 6. Демонстрація Завдань для самостійного опрацювання
            Console.WriteLine("\n--- Самостійне завдання 1: Підтримка форматів dd.MM.yyyy та yyyy-MM-dd ---");
            TestFlexibleDate("28.10.2026");
            TestFlexibleDate("2026-10-28");
            TestFlexibleDate("2026/10/28");

            Console.WriteLine("\n--- Самостійне завдання 2: CountByReason (marks.txt) ---");
            CountByReason(marksPath);

            Console.WriteLine("\n--- Самостійне завдання 3: Автовизначення роздільника (meters_tab.txt) ---");
            string metersTabPath = Path.Combine(AppContext.BaseDirectory, "meters_tab.txt");
            ProcessMetersAutoDelimiter(metersTabPath);
        }

        // =========================================================================
        // ЗАВДАННЯ 1 (рівень А): Розбиття рядка на поля з обрізанням пробілів
        // =========================================================================

        /// <summary>
        /// Розбиває рядок за крапкою з комою, обрізає пробіли в кожному полі та перевіряє їх кількість.
        /// </summary>
        public static bool TrySplitFields(string line, int expected, out string[] fields)
        {
            fields = Array.Empty<string>();
            if (line == null)
            {
                Console.WriteLine("Помилка: передано порожнє посилання (null) замість рядка.");
                return false;
            }

            string[] parts = line.Split(';');
            if (parts.Length != expected)
            {
                Console.WriteLine($"Помилка структури: очікувалося {expected} полів, отримано {parts.Length}.");
                return false;
            }

            // Прибираємо зайві пробіли на початку та в кінці кожного поля
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            fields = parts;
            return true;
        }

        // =========================================================================
        // ЗАВДАННЯ 2 (рівень А): Розбір грошової суми (крапка або кома, без від'ємних)
        // =========================================================================

        /// <summary>
        /// Розпізнає грошову суму з крапкою (1250.00) або комою (1250,00) та відкидає від'ємні значення.
        /// </summary>
        public static bool TryParseAmount(string text, out decimal amount)
        {
            amount = 0m;
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Помилка: поле суми порожнє.");
                return false;
            }

            string normalized = text.Trim().Replace(',', '.');

            // Дозволяємо знак та десяткову крапку; забороняємо роздільники тисяч для уникнення неоднозначності
            if (!decimal.TryParse(
                    normalized,
                    NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out decimal parsed))
            {
                Console.WriteLine($"Помилка типу: «{text.Trim()}» не є коректною грошовою сумою.");
                return false;
            }

            if (parsed < 0)
            {
                Console.WriteLine($"Помилка змісту: сума {parsed:F2} не може бути від'ємною.");
                return false;
            }

            amount = parsed;
            return true;
        }

        // =========================================================================
        // ЗАВДАННЯ 3 (рівень А): Валідація дати (dd.MM.yyyy, не майбутнє, >= 2020)
        // =========================================================================

        /// <summary>
        /// Перевіряє дату у форматі dd.MM.yyyy: відкидає неіснуючі, майбутні та старіші за 2020 рік.
        /// </summary>
        public static bool ValidateDate(string text, out DateTime date)
        {
            date = default;
            if (string.IsNullOrWhiteSpace(text))
            {
                Console.WriteLine("Помилка: поле дати порожнє.");
                return false;
            }

            string trimmed = text.Trim();
            if (!DateTime.TryParseExact(
                    trimmed,
                    "dd.MM.yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsed))
            {
                Console.WriteLine($"Помилка дати: «{trimmed}» — неіснуюча дата або не відповідає формату dd.MM.yyyy.");
                return false;
            }

            if (parsed > DateTime.Today)
            {
                Console.WriteLine($"Помилка змісту: дата {parsed:dd.MM.yyyy} ще не настала (майбутня дата).");
                return false;
            }

            if (parsed.Year < 2020)
            {
                Console.WriteLine($"Помилка змісту: дата {parsed:dd.MM.yyyy} старіша за 2020 рік.");
                return false;
            }

            date = parsed;
            return true;
        }

        // =========================================================================
        // ЗАВДАННЯ 4 (рівень А): Звіт про биті рядки файлу у вигляді таблиці
        // =========================================================================

        /// <summary>
        /// Читає файл marks.txt, збирає помилкові рядки та виводить підсумкову таблицю помилок.
        /// </summary>
        public static void ReportErrors(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл не знайдено: {path}");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            List<ErrorEntry> errors = new List<ErrorEntry>();
            int accepted = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                // Порожній рядок пропускаємо, щоб не рахувати його як зіпсований запис
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                if (TryParseMarkRecord(lines[i], out _, out _, out string reason, out _))
                {
                    accepted++;
                }
                else
                {
                    string shortText = Truncate(lines[i].Trim(), 40);
                    errors.Add(new ErrorEntry
                    {
                        LineNumber = i + 1,
                        Text = shortText,
                        Reason = reason
                    });
                }
            }

            Console.WriteLine($"Прочитано непорожніх рядків: {accepted + errors.Count}, прийнято: {accepted}, відхилено: {errors.Count}");
            if (errors.Count > 0)
            {
                Console.WriteLine(new string('-', 100));
                Console.WriteLine($"{"Рядок",-7} | {"Текст рядка (до 40 символів)",-40} | Причина відхилення");
                Console.WriteLine(new string('-', 100));
                foreach (ErrorEntry err in errors)
                {
                    Console.WriteLine($"{err.LineNumber,-7} | {err.Text,-40} | {err.Reason}");
                }
                Console.WriteLine(new string('-', 100));
            }
        }

        // =========================================================================
        // ЗАВДАННЯ 5 (рівень Б): Прийом показників лічильників (meters.txt)
        // =========================================================================

        /// <summary>
        /// Розбирає файл показників лічильників, зберігає коректні записи в масив,
        /// биті — у файл meters_errors.txt та виводить підсумкову статистику.
        /// </summary>
        public static void ProcessMeters(string inputPath, string errorsPath)
        {
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Файл не знайдено: {inputPath}");
                return;
            }

            string[] lines = File.ReadAllLines(inputPath, Encoding.UTF8);
            MeterRecord[] buffer = new MeterRecord[lines.Length];
            int acceptedCount = 0;
            List<string> errorLines = new List<string>();

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                int lineNumber = i + 1;
                if (TryParseMeterRecord(lines[i], ';', out MeterRecord record, out string reason))
                {
                    buffer[acceptedCount] = record;
                    acceptedCount++;
                }
                else
                {
                    errorLines.Add($"Рядок {lineNumber}: [{lines[i]}] -> Причина: {reason}");
                }
            }

            // Формуємо точний масив прийнятих записів
            MeterRecord[] validRecords = new MeterRecord[acceptedCount];
            Array.Copy(buffer, validRecords, acceptedCount);

            // Записуємо биті рядки у файл помилок
            File.WriteAllLines(errorsPath, errorLines, Encoding.UTF8);

            Console.WriteLine($"Прийнято записів: {validRecords.Length}");
            Console.WriteLine($"Відхилено записів: {errorLines.Count} (деталі записано у {Path.GetFileName(errorsPath)})");

            // Окремий випадок: коли прийнятих записів немає жодного
            if (validRecords.Length == 0)
            {
                Console.WriteLine("Увага: жодного коректного запису не прийнято. Розрахунок витрат неможливий.");
                return;
            }

            long totalConsumption = 0;
            MeterRecord maxRecord = validRecords[0];

            for (int i = 0; i < validRecords.Length; i++)
            {
                totalConsumption += validRecords[i].Consumption;
                if (validRecords[i].Consumption > maxRecord.Consumption)
                {
                    maxRecord = validRecords[i];
                }
            }

            Console.WriteLine($"Загальна витрата: {totalConsumption}");
            Console.WriteLine($"Адреса з найбільшою витратою: {maxRecord.Address} (витрата: {maxRecord.Consumption}, рахунок: {maxRecord.Account})");
        }

        // =========================================================================
        // САМОСТІЙНЕ ЗАВДАННЯ 1: Підтримка двох форматів дати одночасно
        // =========================================================================

        /// <summary>
        /// Розбирає дату у форматах dd.MM.yyyy або yyyy-MM-dd з перевіркою на майбутнє та рік >= 2020.
        /// </summary>
        public static bool TryParseFlexibleDate(string text, out DateTime date, out string reason)
        {
            date = default;
            reason = string.Empty;

            if (string.IsNullOrWhiteSpace(text))
            {
                reason = "дата не вказана";
                return false;
            }

            string trimmed = text.Trim();
            if (!DateTime.TryParseExact(
                    trimmed,
                    SupportedDateFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsed))
            {
                reason = $"«{trimmed}» не відповідає форматам dd.MM.yyyy або yyyy-MM-dd";
                return false;
            }

            if (parsed > DateTime.Today)
            {
                reason = $"дата {parsed:dd.MM.yyyy} ще не настала";
                return false;
            }

            if (parsed.Year < 2020)
            {
                reason = $"дата {parsed:dd.MM.yyyy} старіша за 2020 рік";
                return false;
            }

            date = parsed;
            return true;
        }

        // =========================================================================
        // САМОСТІЙНЕ ЗАВДАННЯ 2: Підрахунок помилок за категоріями з відсотками
        // =========================================================================

        /// <summary>
        /// Аналізує файл і виводить таблицю відхилених рядків за причинами (структура, тип, межі) з відсотками.
        /// </summary>
        public static void CountByReason(string path)
        {
            if (!File.Exists(path))
            {
                Console.WriteLine($"Файл не знайдено: {path}");
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int structureErrors = 0;
            int typeErrors = 0;
            int rangeErrors = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                if (!TryParseMarkRecord(lines[i], out _, out _, out _, out ErrorCategory category))
                {
                    switch (category)
                    {
                        case ErrorCategory.Structure:
                            structureErrors++;
                            break;
                        case ErrorCategory.Type:
                            typeErrors++;
                            break;
                        case ErrorCategory.OutOfRange:
                            rangeErrors++;
                            break;
                    }
                }
            }

            int totalRejected = structureErrors + typeErrors + rangeErrors;
            if (totalRejected == 0)
            {
                Console.WriteLine("Відхилених рядків не виявлено.");
                return;
            }

            Console.WriteLine(new string('-', 62));
            Console.WriteLine($"{"Причина відхилення",-32} | {"Кількість",10} | {"Частка, %",12}");
            Console.WriteLine(new string('-', 62));
            PrintReasonRow("Бракує / зайві поля (структура)", structureErrors, totalRejected);
            PrintReasonRow("Не той тип даних", typeErrors, totalRejected);
            PrintReasonRow("Значення поза межами", rangeErrors, totalRejected);
            Console.WriteLine(new string('-', 62));
            Console.WriteLine($"{"Разом відхилено",-32} | {totalRejected,10} | {100.0,11:F1}%");
            Console.WriteLine(new string('-', 62));
        }

        // =========================================================================
        // САМОСТІЙНЕ ЗАВДАННЯ 3: Автовизначення роздільника (; , \t)
        // =========================================================================

        /// <summary>
        /// Визначає роздільник полів (';', ',' або '\t') за першим непорожнім рядком файлу.
        /// </summary>
        public static char DetectDelimiter(string firstLine)
        {
            char[] candidates = { ';', ',', '\t' };
            char best = ';';
            int maxCount = -1;

            foreach (char c in candidates)
            {
                int count = 0;
                foreach (char ch in firstLine)
                {
                    if (ch == c) count++;
                }

                if (count > maxCount)
                {
                    maxCount = count;
                    best = c;
                }
            }

            return best;
        }

        /// <summary>
        /// Обробляє файл лічильників з автоматичним визначенням роздільника за першим рядком.
        /// </summary>
        public static void ProcessMetersAutoDelimiter(string inputPath)
        {
            if (!File.Exists(inputPath))
            {
                Console.WriteLine($"Файл не знайдено: {inputPath}");
                return;
            }

            string[] lines = File.ReadAllLines(inputPath, Encoding.UTF8);
            string? firstNonEmpty = null;
            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    firstNonEmpty = line;
                    break;
                }
            }

            if (firstNonEmpty == null)
            {
                Console.WriteLine("Файл порожній.");
                return;
            }

            char delimiter = DetectDelimiter(firstNonEmpty);
            string delimiterName = delimiter == '\t' ? "\\t (табуляція)" : $"'{delimiter}'";
            Console.WriteLine($"Визначено роздільник: {delimiterName}");

            int accepted = 0;
            int rejected = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                if (TryParseMeterRecord(lines[i], delimiter, out MeterRecord record, out string reason))
                {
                    accepted++;
                    Console.WriteLine($"  [OK] Рахунок {record.Account}, {record.Address}, витрата: {record.Consumption}");
                }
                else
                {
                    rejected++;
                    Console.WriteLine($"  [ERR] Рядок {i + 1}: {reason}");
                }
            }

            Console.WriteLine($"Підсумок (автороздільник): прийнято {accepted}, відхилено {rejected}.");
        }

        // =========================================================================
        // ДОПОМІЖНІ МЕТОДИ РОЗБОРУ ТА ВИВЕДЕННЯ
        // =========================================================================

        private static bool TryParseMarkRecord(
            string line,
            out string name,
            out int mark,
            out string reason,
            out ErrorCategory category)
        {
            name = string.Empty;
            mark = 0;
            reason = string.Empty;
            category = ErrorCategory.None;

            string[] parts = line.Split(';');
            if (parts.Length != 4)
            {
                reason = $"очікувалося 4 поля, отримано {parts.Length}";
                category = ErrorCategory.Structure;
                return false;
            }

            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            if (parts[0].Length == 0)
            {
                reason = "прізвище не вказане";
                category = ErrorCategory.OutOfRange;
                return false;
            }

            if (!int.TryParse(parts[1], out int work))
            {
                reason = $"«{parts[1]}» — некоректний тип номера роботи";
                category = ErrorCategory.Type;
                return false;
            }

            if (work < 1 || work > 17)
            {
                reason = $"номер роботи {work} поза межами 1–17";
                category = ErrorCategory.OutOfRange;
                return false;
            }

            if (!DateTime.TryParseExact(
                    parts[2],
                    SupportedDateFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
            {
                reason = $"«{parts[2]}» — не дата";
                category = ErrorCategory.Type;
                return false;
            }

            if (date > DateTime.Today || date.Year < 2020)
            {
                reason = $"дата {date:dd.MM.yyyy} поза допустимими межами";
                category = ErrorCategory.OutOfRange;
                return false;
            }

            if (!int.TryParse(parts[3], out int value))
            {
                reason = $"«{parts[3]}» — оцінка не є числом";
                category = ErrorCategory.Type;
                return false;
            }

            if (value < 0 || value > 5)
            {
                reason = $"оцінка {value} поза межами 0–5";
                category = ErrorCategory.OutOfRange;
                return false;
            }

            name = parts[0];
            mark = value;
            return true;
        }

        private static bool TryParseMeterRecord(
            string line,
            char delimiter,
            out MeterRecord record,
            out string reason)
        {
            record = default;
            reason = string.Empty;

            string[] parts = line.Split(delimiter);
            if (parts.Length != 5)
            {
                reason = $"очікувалося 5 полів, отримано {parts.Length}";
                return false;
            }

            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = parts[i].Trim();
            }

            // 1. Особовий рахунок: рівно 8 цифр
            string account = parts[0];
            if (account.Length != 8 || !IsAllDigits(account))
            {
                reason = $"особовий рахунок «{account}» має складатися з 8 цифр";
                return false;
            }

            // 2. Адреса: не порожня
            string address = parts[1];
            if (string.IsNullOrWhiteSpace(address))
            {
                reason = "адреса не вказана";
                return false;
            }

            // 3. Дата: коректна (dd.MM.yyyy або yyyy-MM-dd) та не в майбутньому
            if (!DateTime.TryParseExact(
                    parts[2],
                    SupportedDateFormats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
            {
                reason = $"«{parts[2]}» — некоректна дата";
                return false;
            }

            if (date > DateTime.Today)
            {
                reason = $"дата {date:dd.MM.yyyy} ще не настала";
                return false;
            }

            // 4. Показники: невід'ємні цілі числа, поточний >= попереднього
            if (!int.TryParse(parts[3], out int previous))
            {
                reason = $"попередній показник «{parts[3]}» не є цілим числом";
                return false;
            }

            if (previous < 0)
            {
                reason = $"попередній показник {previous} від'ємний";
                return false;
            }

            if (!int.TryParse(parts[4], out int current))
            {
                reason = $"поточний показник «{parts[4]}» не є цілим числом";
                return false;
            }

            if (current < 0)
            {
                reason = $"поточний показник {current} від'ємний";
                return false;
            }

            if (current < previous)
            {
                reason = $"поточний показник ({current}) менший за попередній ({previous})";
                return false;
            }

            record = new MeterRecord
            {
                Account = account,
                Address = address,
                Date = date,
                Previous = previous,
                Current = current
            };
            return true;
        }

        private static bool IsAllDigits(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        private static string Truncate(string text, int maxLength)
        {
            if (text.Length <= maxLength) return text;
            return text.Substring(0, maxLength - 3) + "...";
        }

        private static void PrintReasonRow(string label, int count, int total)
        {
            double pct = total > 0 ? (double)count / total * 100.0 : 0.0;
            Console.WriteLine($"{label,-32} | {count,10} | {pct,11:F1}%");
        }

        // Методи-обгортки для наочної демонстрації в Main
        private static void TestTrySplitFields(string line, int expected)
        {
            Console.WriteLine($"Вхід: \"{line}\" (очікується {expected})");
            if (TrySplitFields(line, expected, out string[] fields))
            {
                Console.WriteLine($"  Успіх: [{string.Join(" | ", fields)}]");
            }
        }

        private static void TestTryParseAmount(string text)
        {
            if (TryParseAmount(text, out decimal amount))
            {
                Console.WriteLine($"  Успіх: \"{text}\" -> {amount:F2} грн");
            }
        }

        private static void TestValidateDate(string text)
        {
            if (ValidateDate(text, out DateTime date))
            {
                Console.WriteLine($"  Успіх: \"{text}\" -> {date:dd.MM.yyyy}");
            }
        }

        private static void TestFlexibleDate(string text)
        {
            if (TryParseFlexibleDate(text, out DateTime date, out string reason))
            {
                Console.WriteLine($"  Успіх: \"{text}\" -> {date:dd.MM.yyyy}");
            }
            else
            {
                Console.WriteLine($"  Відхилено: {reason}");
            }
        }
    }
}
