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
        Console.Write(BuildReport(File.ReadAllLines(path)));
    }

    public static string BuildReport(string[] lines)
    {
        int start = -1;
        int end = -1;
        string name = "";
        string winner = "";
        string startText = "Событие началось: ";
        string winnerText = " объявлены победителями события";
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            int messageStart = line.IndexOf("] ") + 2;
            string message = line.Substring(messageStart);
            if (start == -1)
            {
                if (!message.StartsWith(startText)) continue;
                start = i;
                name = message.Substring(startText.Length);
            }

            string header = line.Substring(0, messageStart - 1);
            int winnerEnd = message.IndexOf(winnerText);
            if (header.EndsWith("[Reward]") && winnerEnd >= 0)
                winner = message.Substring(0, winnerEnd);
            if (message == "Событие \"" + name + "\" закрыто")
            {
                end = i;
                break;
            }
        }
        if (start == -1 || end == -1) return "В журнале нет полного события.\n";

        DateTime date = DateTime.Parse(lines[start].Substring(0, 23), CultureInfo.InvariantCulture);
        string points = "нет данных";
        string item = "нет данных";
        string reward = "Утешительная награда: нет данных";
        string best = "";
        int warnings = 0;
        int errors = 0;
        int kills = -1;
        string winnerPoints = winner + " получили ";
        string winnerItem = winner + " получили ивентовый предмет: ";
        string consolation = " получили утешительную награду: ";
        for (int i = start; i <= end; i++)
        {
            string line = lines[i];
            int messageStart = line.IndexOf("] ") + 2;
            string header = line.Substring(0, messageStart - 1);
            string message = line.Substring(messageStart);
            if (line.Substring(24).StartsWith("[Warning]")) warnings++;
            if (line.Substring(24).StartsWith("[Error]")) errors++;
            if (header.EndsWith("[Reward]"))
            {
                if (winner != "" && message.StartsWith(winnerPoints))
                {
                    string value = Between(message, winnerPoints, " очков события");
                    if (int.TryParse(value, out int number)) points = number.ToString();
                }

                int clanEnd = message.IndexOf(consolation);
                if (clanEnd >= 0)
                {
                    string clan = message.Substring(0, clanEnd);
                    if (clan.EndsWith("ые волки")) clan = clan.Substring(0, clan.Length - 8) + "ых волков";
                    else clan = "клана «" + clan + "»";
                    string value = Between(message, consolation, " очков события");
                    reward = "Утешительная награда " + clan + ": " + value + " очков";
                }
            }
            if (winner != "" && header.EndsWith("[Loot]") && message.StartsWith(winnerItem))
                item = message.Substring(winnerItem.Length);

            if (message.StartsWith("Игрок "))
            {
                string value = Between(message, " победил ", " врагов");
                if (int.TryParse(value, out int number) && number > kills)
                {
                    kills = number;
                    best = Between(message, "Игрок ", " победил ");
                }
            }
        }
        string report = $"# Итоги события: {name}\n\nДата: {date:dd.MM.yyyy}\n";
        if (winner == "") winner = "нет данных";
        report += $"Победитель: {winner}\nОчки победителя: {points}\nИвентовый предмет: {item}\n";
        report += reward + $"\nПредупреждений во время события: {warnings}\nОшибок во время события: {errors}\n";
        if (kills >= 0) report += $"Лучший игрок: {best} ({kills} побед)\n";
        return report;
    }

    static string Between(string text, string left, string right)
    {
        int start = text.IndexOf(left);
        if (start == -1) return "";
        start += left.Length;
        int end = text.IndexOf(right, start);
        if (end == -1) return "";
        return text.Substring(start, end - start);
    }
}
