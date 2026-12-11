internal class Program
{
    static void Main()
    {
        List<ItemStack> stacks = new List<ItemStack>();
        foreach (string line in File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "stacks.txt")))
        {
            string[] p = line.Split('|');
            stacks.AddRange(new ItemStack(p[0], int.Parse(p[1])).SplitWithOverflow());
        }
        while (true)
        {
            Console.WriteLine("1 — создать, 2 — объединить, 3 — разделить, 4 — сравнить, 5 — список, 6 — уменьшить, 0 — выход");
            string cmd = Console.ReadLine();
            if (cmd == null || cmd == "0") return;
            try
            {
                switch (cmd)
                {
                    case "1":
                        Console.Write("Предмет: ");
                        string name = Console.ReadLine();
                        stacks.AddRange(new ItemStack(name, Number("Количество: ")).SplitWithOverflow());
                        break;
                    case "2":
                        int first = Index(stacks);
                        int second = Index(stacks);
                        if (first == second) throw new ArgumentException("Выберите разные стопки.");
                        ItemStack merged = stacks[first] + stacks[second];
                        int smallerIndex = Math.Min(first, second);
                        int largerIndex = Math.Max(first, second);
                        // Сначала удаляем больший индекс, чтобы меньший не сдвинулся.
                        List<ItemStack> newStacks = merged.SplitWithOverflow();
                        stacks.RemoveAt(largerIndex);
                        stacks.RemoveAt(smallerIndex);
                        stacks.InsertRange(smallerIndex, newStacks);
                        break;
                    case "3":
                        int i = Index(stacks);
                        List<ItemStack> parts = stacks[i].Split(Number("Число частей: "));
                        stacks.RemoveAt(i);
                        stacks.InsertRange(i, parts);
                        break;
                    case "4":
                        ItemStack left = stacks[Index(stacks)];
                        ItemStack right = stacks[Index(stacks)];
                        Console.WriteLine("Стопки равны: " + (left == right));
                        break;
                    case "5":
                        for (int j = 0; j < stacks.Count; j++) Console.WriteLine($"{j + 1}. {stacks[j]}");
                        break;
                    case "6":
                        int k = Index(stacks);
                        stacks[k] = stacks[k] - Number("Сколько убрать: ");
                        break;
                }
            }
            catch (Exception e) { Console.WriteLine(e.Message); }
        }
    }

    static int Number(string label)
    {
        Console.Write(label);
        if (!int.TryParse(Console.ReadLine(), out int n)) throw new FormatException("Нужно целое число.");
        return n;
    }

    static int Index(List<ItemStack> stacks)
    {
        int n = Number("Номер стопки: ");
        if (n < 1 || n > stacks.Count) throw new ArgumentException("Такой стопки нет.");
        return n - 1;
    }
}
