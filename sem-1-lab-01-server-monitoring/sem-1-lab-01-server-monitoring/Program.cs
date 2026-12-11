internal class Program
{
    static void Main()
    {
        Console.Write("Игроков на сервере (0–50): ");
        if (!int.TryParse(Console.ReadLine(), out int players) || players < 0 || players > 50)
        {
            Console.WriteLine("Нужно число от 0 до 50.");
            return;
        }
        Console.Write("Загрузка процессора (0–100): ");
        if (!int.TryParse(Console.ReadLine(), out int cpu) || cpu < 0 || cpu > 100)
        {
            Console.WriteLine("Нужно число от 0 до 100.");
            return;
        }

        int freeSlots = 50 - players;
        int percent = freeSlots * 100 / 50;
        bool ready = freeSlots > 0 && cpu < 90;
        Console.WriteLine($"Игроки: {players}/50 | свободно: {freeSlots} ({percent}%)");
        Console.WriteLine($"Процессор: {cpu}% | готов принимать игроков: {ready}");

        string file = "last-load.txt";
        if (File.Exists(file) && int.TryParse(File.ReadAllText(file), out int lastCpu))
        {
            if (cpu < lastCpu)
                Console.WriteLine("Загрузка снизилась, ситуация улучшилась.");
            else if (cpu > lastCpu)
                Console.WriteLine("Загрузка выросла, ситуация ухудшилась.");
            else
                Console.WriteLine("Загрузка не изменилась.");
        }
        File.WriteAllText(file, cpu.ToString());
    }
}
