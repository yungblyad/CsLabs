public class Player
{
    public string Login { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login)) throw new ArgumentException("Пустой логин.");
        Login = login;
        SetCharacteristics(level, health);
        IsOnline = isOnline;
    }

    public void SetCharacteristics(int level, int health)
    {
        if (level < 1 || health < 0) throw new ArgumentException("Уровень от 1, здоровье от 0.");
        Level = level;
        Health = health;
    }

    internal void SetOnline(bool online) { IsOnline = online; }

    public override string ToString()
    {
        return $"{Login} | уровень {Level} | здоровье {Health} | в сети: {IsOnline}";
    }
}

public class GameServer
{
    List<Player> players = new List<Player>();
    Dictionary<string, Player> logins = new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase);
    Dictionary<string, List<Player>> rooms = new Dictionary<string, List<Player>>(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyList<Player> Players { get { return players.AsReadOnly(); } }

    public static GameServer Load(string path)
    {
        GameServer server = new GameServer();
        foreach (string line in File.ReadAllLines(path))
        {
            string[] p = line.Split('|');
            server.Add(new Player(p[0], int.Parse(p[1]), int.Parse(p[2]), bool.Parse(p[3])));
        }
        return server;
    }

    void Add(Player p)
    {
        // В обеих коллекциях хранится ссылка на одного и того же игрока.
        logins.Add(p.Login, p);
        players.Add(p);
    }

    public Player FindByLogin(string login)
    {
        logins.TryGetValue(login, out Player p);
        return p;
    }

    public Player FindByScan(string login)
    {
        foreach (Player p in players)
            if (p.Login.Equals(login, StringComparison.OrdinalIgnoreCase)) return p;
        return null;
    }

    public void Connect(string login)
    {
        Player p = FindByLogin(login);
        if (p == null) Add(new Player(login, 1, 100, true));
        else p.SetOnline(true);
    }

    public void Disconnect(Player p)
    {
        p.SetOnline(false);
        RemoveFromRooms(p);
    }

    public void CreateRoom(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || rooms.ContainsKey(name))
            throw new ArgumentException("Введите новое непустое название.");
        rooms.Add(name, new List<Player>());
    }

    public void MoveToRoom(Player p, string room)
    {
        if (!p.IsOnline) throw new InvalidOperationException("Игрок не в сети.");
        if (!rooms.TryGetValue(room, out List<Player> roomPlayers))
            throw new ArgumentException("Комната не найдена.");
        RemoveFromRooms(p);
        roomPlayers.Add(p);
    }

    void RemoveFromRooms(Player p)
    {
        foreach (List<Player> list in rooms.Values) list.Remove(p);
    }

    public void PrintRooms()
    {
        foreach (string name in rooms.Keys)
        {
            List<Player> roomPlayers = rooms[name];
            Console.WriteLine(name + " (" + roomPlayers.Count + ")");
            foreach (Player p in roomPlayers) Console.WriteLine("  " + p.Login);
        }
    }
}
