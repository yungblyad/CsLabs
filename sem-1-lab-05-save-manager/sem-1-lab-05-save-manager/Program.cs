using Newtonsoft.Json;

public class Program
{
    static void Main()
    {
        Directory.CreateDirectory("saves");
        Directory.CreateDirectory("backups");
        List<SaveEntry> entries = LoadIndex("index.json");
        if (entries == null) return;
        string[] actions = { "", "", "просмотр", "изменение", "резервное копирование", "восстановление", "удаление" };

        while (true)
        {
            Console.WriteLine("1 — список, 2 — просмотр, 3 — изменить, 4 — копия, 5 — восстановить, 6 — удалить, 7 — выход");
            string cmd = Console.ReadLine();
            if (cmd == null || cmd == "7") return;
            if (cmd == "1")
            {
                foreach (SaveEntry e in entries) Console.WriteLine($"{e.Name} | {e.FileName} | {e.UpdatedAt}");
                continue;
            }
            if (cmd.Length != 1 || !int.TryParse(cmd, out int action) || action < 2 || action > 6)
                continue;
            Console.Write("Имя сохранения: ");
            string name = Console.ReadLine();
            if (name == null) return;
            SaveEntry entry = FindByName(entries, name.Trim());
            if (entry == null)
            {
                Console.WriteLine("Сохранение не найдено.");
                continue;
            }
            try
            {
                switch (action)
                {
                    case 2:
                    case 3:
                        SaveData save = LoadSave("saves", entry);
                        if (save == null) continue;
                        if (action == 2)
                        {
                            PrintSave(entry, save);
                            break;
                        }
                        Edit(save);
                        SaveGame("saves", entry, save);
                        entry.UpdatedAt = DateTime.Now;
                        SaveIndex("index.json", entries);
                        break;
                    case 4:
                        CreateBackup("saves", "backups", entry);
                        break;
                    case 5:
                        if (!RestoreBackup("saves", "backups", entry)) continue;
                        break;
                    case 6:
                        DeleteSave("saves", "index.json", entries, entry);
                        break;
                }
                File.AppendAllText("operations.log", $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {entry.Name} | {actions[action]}\n");
                Console.WriteLine("Готово.");
            }
            catch (Exception e) { Console.WriteLine("Ошибка: " + e.Message); }
        }
    }

    public static List<SaveEntry> LoadIndex(string indexPath)
    {
        try
        {
            List<SaveEntry> entries = JsonConvert.DeserializeObject<List<SaveEntry>>(File.ReadAllText(indexPath));
            if (entries == null) Console.WriteLine("В индексе нет списка сохранений.");
            return entries;
        }
        catch (Exception e)
        {
            Console.WriteLine("Не удалось прочитать индекс: " + e.Message);
            return null;
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        try
        {
            string path = SavePath(savesDirectory, entry);
            SaveData save = JsonConvert.DeserializeObject<SaveData>(File.ReadAllText(path));
            if (save == null) Console.WriteLine("В файле нет данных сохранения.");
            return save;
        }
        catch (Exception e)
        {
            Console.WriteLine(entry.Name + ": " + e.Message);
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine($"{entry.Name} | {save.Character} | {save.Map}");
        Console.WriteLine($"Позиция: {save.Position.X}, {save.Position.Y} | Здоровье: {save.Health}");
        Console.WriteLine("Предметы: " + string.Join(", ", save.Inventory));
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        foreach (SaveEntry e in entries)
            if (e.Name.Equals(name, StringComparison.OrdinalIgnoreCase)) return e;
        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        Directory.CreateDirectory(savesDirectory);
        File.WriteAllText(SavePath(savesDirectory, entry), JsonConvert.SerializeObject(save, Formatting.Indented));
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        JsonSerializerSettings settings = new JsonSerializerSettings();
        settings.DateFormatString = "yyyy-MM-ddTHH:mm:ss";
        File.WriteAllText(indexPath, JsonConvert.SerializeObject(entries, Formatting.Indented, settings));
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        Directory.CreateDirectory(backupsDirectory);
        File.Copy(SavePath(savesDirectory, entry), SavePath(backupsDirectory, entry), true);
    }

    public static bool RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string file = SavePath(backupsDirectory, entry);
        if (!File.Exists(file))
        {
            Console.WriteLine("Резервной копии нет.");
            return false;
        }
        Directory.CreateDirectory(savesDirectory);
        File.Copy(file, SavePath(savesDirectory, entry), true);
        return true;
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string file = SavePath(savesDirectory, entry);
        if (File.Exists(file)) File.Delete(file);
        else Console.WriteLine("Файл отсутствует. Удаляется запись индекса.");
        entries.Remove(entry);
        SaveIndex(indexPath, entries);
    }

    static string SavePath(string dir, SaveEntry entry)
    {
        string name = entry.FileName;
        if (string.IsNullOrWhiteSpace(name) || name == "." || name == ".." ||
            name.Contains('/') || name.Contains('\\') || Path.IsPathRooted(name))
            throw new JsonException("В индексе должно быть имя файла без пути.");
        return Path.Combine(dir, name);
    }

    static void Edit(SaveData save)
    {
        Console.WriteLine("Enter оставляет поле без изменений.");
        string map = ReadText($"Карта ({save.Map}): ").Trim();
        if (map != "") save.Map = map;
        save.Position.X = ReadNumber("X", save.Position.X);
        save.Position.Y = ReadNumber("Y", save.Position.Y);
        save.Health = ReadNumber("Здоровье", save.Health);
        string text = ReadText("Предметы через запятую (одна запятая очищает список): ");
        if (string.IsNullOrWhiteSpace(text)) return;
        save.Inventory.Clear();
        foreach (string item in text.Split(','))
        {
            string name = item.Trim();
            if (name != "") save.Inventory.Add(name);
        }
    }

    static int ReadNumber(string label, int old)
    {
        string text = ReadText($"{label} ({old}): ");
        if (string.IsNullOrWhiteSpace(text)) return old;
        if (!int.TryParse(text, out int number)) throw new FormatException("Нужно целое число, изменения отменены.");
        return number;
    }

    static string ReadText(string prompt)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (text == null) throw new FormatException("Ввод завершён, изменения отменены.");
        return text;
    }
}
