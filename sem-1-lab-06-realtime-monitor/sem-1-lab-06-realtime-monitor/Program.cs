using System;
using System.IO;

internal class Program
{
    static Monitor[] history = { new Monitor(1), new Monitor(10), new Monitor(60), new Monitor(300) };
    static int[] seconds = { 1, 10, 60, 300 };
    static int scale, cpu, ram, temp;
    static object screen = new object();
    static bool stopped;

    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--file")
        {
            foreach (string line in File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "measurements.txt")))
            {
                string[] p = line.Split('|');
                Add(int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2]));
            }
            Draw();
            return;
        }
        ServerMonitor monitor = new ServerMonitor();
        monitor.DataReceived += OnData;
        Console.WriteLine("Ожидание данных. 1/2/3/4 — масштаб 1/10/60/300 секунд. Enter — выход.");
        monitor.Start();
        if (Console.IsInputRedirected) Console.ReadLine();
        else
        {
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter) break;
                int n = key.KeyChar - '1';
                if (n < 0 || n > 3) continue;
                lock (screen)
                {
                    scale = n;
                    Draw();
                }
            }
        }
        // Таймер и клавиатура могут обращаться к экрану одновременно.
        lock (screen)
        {
            stopped = true;
            monitor.Stop();
        }
    }

    static void OnData(double a, double b, double c)
    {
        lock (screen)
        {
            if (stopped) return;
            Add((int)Math.Round(a), (int)Math.Round(b), (int)Math.Round(c));
            Draw();
        }
    }

    static void Add(int a, int b, int c)
    {
        cpu = a;
        ram = b;
        temp = c;
        foreach (Monitor m in history) m.Add(a, b, c);
    }

    static void Draw()
    {
        if (!Console.IsOutputRedirected) Console.Clear();
        Console.WriteLine($"История: {seconds[scale]} с на колонку, новые справа");
        Console.WriteLine($"CPU {cpu}% |{history[scale].GetGraph(0)}| {Monitor.RenderCurrent(cpu)}");
        Console.WriteLine($"RAM {ram}% |{history[scale].GetGraph(1)}| {Monitor.RenderCurrent(ram)}");
        Console.WriteLine($"Температура {temp} °C |{history[scale].GetGraph(2)}| {Monitor.RenderCurrent(temp)}");
        Console.WriteLine("1/2/3/4 — масштаб 1/10/60/300 секунд. Enter — выход.");
    }
}
