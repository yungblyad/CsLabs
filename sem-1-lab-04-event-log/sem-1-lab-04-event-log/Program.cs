using System.Globalization;

public class Program
{
    static void Main(string[] args)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "event_server.log");
        if (args.Length > 0) path = args[0];
        if (!File.Exists(path))
        {
            Console.WriteLine("Журнал не найден.");
            return;
        }
        LogEntry[] entries = ParseLog(File.ReadAllLines(path));
        Console.WriteLine(GetServerStatus(entries));
        foreach (string level in new[] { "Info", "Warning", "Error", "Fatal" })
            Console.WriteLine($"{level}: {CountByLevel(entries, level)}");

        while (true)
        {
            Console.WriteLine("1 — дата, 2 — уровень, 3 — категория, 4 — поиск, 0 — выход");
            string cmd = Console.ReadLine();
            if (cmd == null || cmd == "0") return;
            if (cmd != "1" && cmd != "2" && cmd != "3" && cmd != "4") continue;
            Console.Write("Значение (дата: гггг-мм-дд): ");
            string text = Console.ReadLine();
            if (text == null) return;
            LogEntry[] result;
            if (cmd == "1")
            {
                if (!DateTime.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime date))
                {
                    Console.WriteLine("Неверная дата.");
                    continue;
                }
                result = FilterByDate(entries, date);
            }
            else if (cmd == "2") result = FilterByLevel(entries, text);
            else if (cmd == "3") result = FilterByCategory(entries, text);
            else result = Search(entries, text);
            foreach (LogEntry e in result) Console.WriteLine(FormatEntry(e));
            Console.WriteLine($"Найдено: {result.Length}");
            Console.Write("Сохранить в filtered.log (да/нет)? ");
            if (Console.ReadLine() == "да") ExportFiltered("filtered.log", result);
        }
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] result = new LogEntry[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            int levelStart = line.IndexOf('[') + 1;
            int levelEnd = line.IndexOf(']');
            int categoryStart = line.IndexOf('[', levelEnd);
            int categoryEnd = line.IndexOf(']', categoryStart);
            LogEntry entry = new LogEntry();
            entry.Timestamp = DateTime.Parse(line.Substring(0, 23), CultureInfo.InvariantCulture);
            entry.Level = line.Substring(levelStart, levelEnd - levelStart);
            entry.Category = line.Substring(categoryStart + 1, categoryEnd - categoryStart - 1);
            entry.Message = line.Substring(categoryEnd + 2);
            result[i] = entry;
        }
        return result;
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry e in entries)
            if (e.Timestamp.Date == date.Date) result.Add(e);
        return result.ToArray();
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry e in entries)
            if (e.Level.Equals(level, StringComparison.OrdinalIgnoreCase)) result.Add(e);
        return result.ToArray();
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry e in entries)
            if (e.Category.Equals(category, StringComparison.OrdinalIgnoreCase)) result.Add(e);
        return result.ToArray();
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        List<LogEntry> result = new List<LogEntry>();
        foreach (LogEntry e in entries)
            if (e.Message.Contains(text, StringComparison.OrdinalIgnoreCase)) result.Add(e);
        return result.ToArray();
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int n = 0;
        foreach (LogEntry e in entries)
            if (e.Level.Equals(level, StringComparison.OrdinalIgnoreCase)) n++;
        return n;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        string status = "Сервер работает штатно";
        foreach (LogEntry e in entries)
        {
            if (e.Level == "Fatal" && e.Category == "Server")
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            if (e.Level == "Error" || e.Level == "Fatal") status = "Есть ошибки: требуется проверка";
        }
        return status;
    }

    public static void ExportFiltered(string path, LogEntry[] entries)
    {
        string[] lines = new string[entries.Length];
        for (int i = 0; i < entries.Length; i++) lines[i] = FormatEntry(entries[i]);
        File.WriteAllLines(path, lines);
    }

    static string FormatEntry(LogEntry e)
    {
        return e.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)
            + $" [{e.Level}][{e.Category}] {e.Message}";
    }
}
