public struct Position
{
    public int X, Y;
    public Position(int x, int y) { X = x; Y = y; }
}

public struct Cell { public char Symbol; }
public struct Player { public Position Position; }

public class MapSnapshot
{
    internal Cell[,] cells;
    internal bool hasPlayer;
    public Position PlayerPosition { get; internal set; }
}

public class Map
{
    Cell[,] cells;
    Player player;
    public Player Player { get { return player; } }
    public bool HasPlayer { get; private set; }
    public int Width { get { return cells.GetLength(1); } }
    public int Height { get { return cells.GetLength(0); } }

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0) throw new ArgumentException("Размеры должны быть положительными.");
        cells = new Cell[height, width];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++) cells[y, x].Symbol = '.';
    }

    public static Map Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        Map map = new Map(int.Parse(size[0]), int.Parse(size[1]));
        if (lines.Length != map.Height + 1) throw new FormatException("Неверная высота карты.");
        for (int y = 0; y < map.Height; y++)
        {
            if (lines[y + 1].Length != map.Width) throw new FormatException("Неверная ширина карты.");
            for (int x = 0; x < map.Width; x++)
            {
                char c = lines[y + 1][x];
                if (c == 'P')
                {
                    if (map.HasPlayer) throw new FormatException("На карте два игрока.");
                    map.PlacePlayer(new Position(x, y));
                }
                else map.SetCell(new Position(x, y), c);
            }
        }
        return map;
    }

    public void SetCell(Position p, char c)
    {
        Check(p);
        if (c != '.' && c != '#' && c != 'W') throw new ArgumentException("Тип клетки: . # W");
        if (c == '#' && At(p.X, p.Y)) throw new InvalidOperationException("На клетке игрок.");
        cells[p.Y, p.X].Symbol = c;
    }

    public void PlacePlayer(Position p)
    {
        Check(p);
        if (cells[p.Y, p.X].Symbol == '#') throw new InvalidOperationException("Игрок не может быть в стене.");
        player.Position = p;
        HasPlayer = true;
    }

    public void MovePlayer(Position p)
    {
        if (!HasPlayer) throw new InvalidOperationException("Сначала разместите игрока.");
        PlacePlayer(p);
    }

    public MapSnapshot CreateSnapshot()
    {
        MapSnapshot copy = new MapSnapshot();
        // Clone копирует массив; Cell и Position — структуры, поэтому копии независимы.
        copy.cells = (Cell[,])cells.Clone();
        copy.hasPlayer = HasPlayer;
        copy.PlayerPosition = Player.Position;
        return copy;
    }

    public void Restore(MapSnapshot copy)
    {
        cells = (Cell[,])copy.cells.Clone();
        player.Position = copy.PlayerPosition;
        HasPlayer = copy.hasPlayer;
    }

    public string[] GetRows()
    {
        string[] rows = new string[Height];
        for (int y = 0; y < Height; y++)
        {
            char[] row = new char[Width];
            for (int x = 0; x < Width; x++)
            {
                row[x] = cells[y, x].Symbol;
            }
            if (HasPlayer && player.Position.Y == y)
                row[player.Position.X] = 'P';
            rows[y] = new string(row);
        }
        return rows;
    }

    bool At(int x, int y)
    {
        return HasPlayer && Player.Position.X == x && Player.Position.Y == y;
    }

    void Check(Position p)
    {
        if (p.X < 0 || p.Y < 0 || p.X >= Width || p.Y >= Height)
            throw new ArgumentException("Координаты за пределами карты.");
    }
}
