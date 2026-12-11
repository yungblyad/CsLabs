using System.Diagnostics;

internal class Program
{
    static void Main(string[] args)
    {
        string file = Path.Combine(AppContext.BaseDirectory, "players.csv");
        if (args.Length > 0) file = args[0];
        GameServer server = GameServer.Load(file);
        Console.WriteLine("Загружено: " + server.Players.Count);
        while (true)
        {
            Console.WriteLine("1 — вход, 2 — отключить, 3 — список, 4 — поиск, 5 — изменить, 6 — сведения");
            Console.WriteLine("7 — замер поиска, 8 — создать комнату, 9 — переместить, 10 — комнаты, 0 — выход");
            string cmd = Console.ReadLine();
            if (cmd == null || cmd == "0") return;
            try
            {
                if (cmd == "10")
                {
                    server.PrintRooms();
                    continue;
                }
                if (cmd.Length != 1 || !int.TryParse(cmd, out int command)) continue;
                if (command == 3)
                {
                    foreach (Player p in server.Players) Console.WriteLine(p);
                    continue;
                }
                if (command == 8)
                {
                    server.CreateRoom(Read("Название комнаты: "));
                    continue;
                }

                string login = Read("Логин: ");
                if (command == 1)
                {
                    server.Connect(login);
                    Console.WriteLine("Игрок подключён.");
                    continue;
                }
                Player player = server.FindByLogin(login);
                if (player == null) { Console.WriteLine("Игрок не найден."); continue; }
                switch (command)
                {
                    case 2:
                        server.Disconnect(player);
                        break;
                    case 4:
                    case 6:
                        Console.WriteLine(player);
                        break;
                    case 5:
                        int level = int.Parse(Read("Уровень: "));
                        int health = int.Parse(Read("Здоровье: "));
                        player.SetCharacteristics(level, health);
                        break;
                    case 7:
                        Measure(server, login);
                        break;
                    case 9:
                        server.MoveToRoom(player, Read("Комната: "));
                        break;
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
        }
    }

    static void Measure(GameServer server, string login)
    {
        server.FindByScan(login);
        server.FindByLogin(login);
        int found = 0;
        Stopwatch watch = Stopwatch.StartNew();
        for (int i = 0; i < 10000; i++)
            if (server.FindByScan(login) != null) found++;
        watch.Stop();
        Console.WriteLine($"Список: {watch.Elapsed.TotalMilliseconds:F3} мс, найдено {found}");
        found = 0;
        watch.Restart();
        for (int i = 0; i < 10000; i++)
            if (server.FindByLogin(login) != null) found++;
        watch.Stop();
        Console.WriteLine($"Словарь: {watch.Elapsed.TotalMilliseconds:F3} мс, найдено {found}");
    }

    static string Read(string label)
    {
        Console.Write(label);
        string text = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(text)) throw new FormatException("Введите значение.");
        return text.Trim();
    }
}
