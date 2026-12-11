internal class Program
{
    static void Main()
    {
        Map map = Map.Load(Path.Combine(AppContext.BaseDirectory, "map.txt"));
        List<MapSnapshot> copies = new List<MapSnapshot>();
        while (true)
        {
            Console.WriteLine("1 — карта, 2 — клетка, 3 — переместить, 4 — снимок, 5 — восстановить, 6 — новая карта, 7 — разместить, 0 — выход");
            string cmd = Console.ReadLine();
            if (cmd == null || cmd == "0") return;
            try
            {
                switch (cmd)
                {
                    case "1":
                        foreach (string row in map.GetRows()) Console.WriteLine(row);
                        break;
                    case "2":
                        Position p = ReadPair("X Y клетки (с нуля): ");
                        Console.Write("Тип (. # W): ");
                        string text = Console.ReadLine();
                        if (text == null || text.Length != 1) throw new FormatException("Нужен один символ.");
                        map.SetCell(p, text[0]);
                        break;
                    case "3": map.MovePlayer(ReadPair("Новые X Y: ")); break;
                    case "4":
                        copies.Add(map.CreateSnapshot());
                        Console.WriteLine("Номер снимка: " + copies.Count);
                        break;
                    case "5":
                        Console.Write("Номер снимка: ");
                        if (!int.TryParse(Console.ReadLine(), out int n) || n < 1 || n > copies.Count)
                            throw new ArgumentException("Такого снимка нет.");
                        map.Restore(copies[n - 1]);
                        break;
                    case "6":
                        Position size = ReadPair("Ширина высота: ");
                        map = new Map(size.X, size.Y);
                        break;
                    case "7":
                        if (map.HasPlayer) throw new InvalidOperationException("Игрок уже размещён.");
                        map.PlacePlayer(ReadPair("X Y игрока: "));
                        break;
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
        }
    }

    static Position ReadPair(string prompt)
    {
        Console.Write(prompt);
        string text = Console.ReadLine();
        if (text == null) throw new FormatException("Ввод завершён.");
        string[] p = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (p.Length != 2 || !int.TryParse(p[0], out int x) || !int.TryParse(p[1], out int y))
            throw new FormatException("Нужно два целых числа.");
        return new Position(x, y);
    }
}
