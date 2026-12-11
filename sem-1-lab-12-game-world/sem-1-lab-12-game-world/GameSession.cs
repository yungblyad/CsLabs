using System.Text;
using GameReplay;

public class GameSession : IReplaySession
{
    World world;
    ReplayCell[] targets;
    string file;
    StringBuilder log = new StringBuilder();
    int step;

    public GameSession(World world, string interactionsPath, string logPath)
    {
        this.world = world;
        file = logPath;
        string[] lines = File.ReadAllLines(interactionsPath);
        targets = new ReplayCell[lines.Length];
        for (int i = 0; i < lines.Length; i++)
        {
            string[] coordinates = lines[i].Split('|');
            int x = int.Parse(coordinates[0]);
            int y = int.Parse(coordinates[1]);
            targets[i] = new ReplayCell(x, y);
        }
    }

    public ReplayFrame GetFrame()
    {
        ReplayCell? last = null;
        if (step > 0) last = targets[step - 1];
        return new ReplayFrame(world.GetMapRows(), world.Player.Health, step, targets.Length, last, log.ToString());
    }

    public void Step()
    {
        if (step >= targets.Length) return;
        ReplayCell target = targets[step];
        GameObject? obj = world.FindAt(target.X, target.Y);
        string text = "Объект для взаимодействия отсутствует.";
        if (obj != null) text = obj.Interact(world.Player);
        step++;
        log.AppendGameEvent(step, target, text, world.Player.Health);
        if (step == targets.Length)
        {
            log.AppendLine("Итоговое здоровье: " + world.Player.Health);
            File.WriteAllText(file, log.ToString());
        }
    }
}

public static class GameLogExtensions
{
    public static void AppendGameEvent(this StringBuilder log, int step, ReplayCell target, string text, int health)
    {
        log.AppendLine($"Ход {step} | ({target.X}, {target.Y}) | {text} Здоровье: {health}");
    }
}
