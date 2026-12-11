public class Program
{
    const string ReadyMessage = "Сервер готов к запуску.";

    static void Main()
    {
        Console.Write("Лимит игроков: ");
        bool playersOk = int.TryParse(Console.ReadLine(), out int players);
        Console.Write("Память в гигабайтах: ");
        bool memoryOk = int.TryParse(Console.ReadLine(), out int memory);
        Console.Write("Публичный сервер (да/нет): ");
        string open = Console.ReadLine();
        Console.Write("Есть пароль (да/нет): ");
        string pass = Console.ReadLine();
        if (open == null || pass == null) return;
        open = open.Trim().ToLower();
        pass = pass.Trim().ToLower();
        bool openOk = open == "да" || open == "нет";
        bool passOk = pass == "да" || pass == "нет";
        if (!playersOk || !memoryOk || !openOk || !passOk)
        {
            Console.WriteLine("Введите целые числа и ответы да/нет.");
            return;
        }
        Console.WriteLine(CheckAllProblems(players, memory, open == "да", pass == "да"));
    }

    public static string CheckConfiguration(int players, int memory, bool isPublic, bool hasPassword)
    {
        List<string> problems = GetProblems(players, memory, isPublic, hasPassword);
        if (problems.Count == 0) return ReadyMessage;
        return problems[0];
    }

    public static string CheckAllProblems(int players, int memory, bool isPublic, bool hasPassword)
    {
        List<string> problems = GetProblems(players, memory, isPublic, hasPassword);
        if (problems.Count == 0) return ReadyMessage;
        return string.Join("\n", problems);
    }

    static List<string> GetProblems(int players, int memory, bool isPublic, bool hasPassword)
    {
        List<string> problems = new List<string>();
        if (players <= 0)
            problems.Add("Запуск невозможен: количество игроков должно быть больше нуля.");
        if (memory < 2)
            problems.Add("Запуск невозможен: серверу недостаточно оперативной памяти.");
        if (isPublic && hasPassword)
            problems.Add("Запуск возможен с предупреждением: публичный сервер защищён паролем.");
        if (players > 100 && memory < 8)
            problems.Add("Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.");
        return problems;
    }
}
