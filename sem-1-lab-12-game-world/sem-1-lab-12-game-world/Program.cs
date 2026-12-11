using GameReplay;

internal class Program
{
    static void Main(string[] args)
    {
        string map = "world.txt", script = "interactions.txt";
        if (args.Length > 0 && args[0] == "--trap")
        {
            map = "world-trap.txt";
            script = "interactions-trap.txt";
        }
        try
        {
            World world = World.Load(Path.Combine(AppContext.BaseDirectory, map));
            GameSession session = new GameSession(world, Path.Combine(AppContext.BaseDirectory, script), "game.log");
            ReplayScreen.Run(session);
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }
}
