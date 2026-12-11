public class World
{
    string[] map;
    GameObject?[,] objects;
    public Player Player { get; } = new Player();

    World(int width, int height)
    {
        map = new string[height];
        objects = new GameObject?[height, width];
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        int width = int.Parse(size[0]), height = int.Parse(size[1]);
        World world = new World(width, height);
        for (int y = 0; y < height; y++)
        {
            world.map[y] = lines[y + 1];
            for (int x = 0; x < width; x++)
            {
                // Тип выбираем только при загрузке, дальше вызываем общий Interact.
                switch (world.map[y][x])
                {
                    case 'M': world.objects[y, x] = new Monster(x, y); break;
                    case 'F': world.objects[y, x] = new Campfire(x, y); break;
                    case 'C': world.objects[y, x] = new Chest(x, y); break;
                    case 'T': world.objects[y, x] = new Trap(x, y); break;
                }
            }
        }
        return world;
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= objects.GetLength(1) || y >= objects.GetLength(0)) return null;
        return objects[y, x];
    }

    public string[] GetMapRows()
    {
        string[] rows = new string[map.Length];
        for (int y = 0; y < map.Length; y++)
        {
            char[] row = map[y].ToCharArray();
            for (int x = 0; x < row.Length; x++)
            {
                GameObject? obj = objects[y, x];
                if (obj != null) row[x] = obj.MapSymbol;
            }
            rows[y] = new string(row);
        }
        return rows;
    }
}
