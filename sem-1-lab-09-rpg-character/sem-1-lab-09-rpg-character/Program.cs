internal static class Program
{
    private static void Main()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "character.txt");
        string[] data = File.ReadAllText(path).Trim().Split('|');
        string name = data[0];
        string characterClass = data[1];
        int health = int.Parse(data[2]);
        int level = int.Parse(data[3]);
        int experience = int.Parse(data[4]);
        int gold = int.Parse(data[5]);
        int strength = int.Parse(data[6]);
        int defense = int.Parse(data[7]);
        Character p = new Character(name, health, characterClass, level, experience, gold, strength, defense);

        while (true)
        {
            Console.WriteLine("\n1 — сведения, 2 — урон, 3 — лечение, 4 — опыт, 5 — получить золото");
            Console.WriteLine("6 — потратить золото, 7 — повысить уровень, 8 — добавить предмет, 9 — удалить, 0 — выход");
            string command = Console.ReadLine();
            if (command == null || command == "0")
            {
                return;
            }

            try
            {
                switch (command)
                {
                    case "1":
                        PrintCharacter(p);
                        break;
                    case "2":
                        p.TakeDamage(ReadAmount());
                        break;
                    case "3":
                        p.Heal(ReadAmount());
                        break;
                    case "4":
                        p.GainExperience(ReadAmount());
                        break;
                    case "5":
                        p.GainGold(ReadAmount());
                        break;
                    case "6":
                        p.SpendGold(ReadAmount());
                        break;
                    case "7":
                        p.LevelUp();
                        break;
                    case "8":
                        p.AddItem(ReadItem());
                        break;
                    case "9":
                        p.RemoveItem(ReadItem());
                        break;
                    default:
                        Console.WriteLine("Выберите пункт меню.");
                        break;
                }
            }
            catch (Exception error)
            {
                Console.WriteLine(error.Message);
            }
        }
    }

    private static void PrintCharacter(Character p)
    {
        Console.WriteLine($"{p.Name}, {p.CharacterClass} | уровень {p.Level} | опыт {p.Experience}/{p.RequiredExperience}");
        Console.WriteLine($"Здоровье: {p.Health}/{p.MaximumHealth} | золото: {p.Gold}");
        Console.WriteLine($"Сила: {p.Strength} | защита: {p.Defense}");
        Console.WriteLine("Предметы: " + string.Join(", ", p.Inventory));
    }

    private static int ReadAmount()
    {
        Console.Write("Количество: ");
        if (!int.TryParse(Console.ReadLine(), out int amount))
        {
            throw new FormatException("Введите целое число.");
        }
        return amount;
    }

    private static string ReadItem()
    {
        Console.Write("Предмет: ");
        return Console.ReadLine();
    }
}
