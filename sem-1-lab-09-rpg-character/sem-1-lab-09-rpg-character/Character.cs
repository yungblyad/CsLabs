public class Character
{
    List<string> items = new List<string>();
    public string Name { get; }
    public string CharacterClass { get; }
    public int MaximumHealth { get; }
    public int Strength { get; }
    public int Defense { get; }
    public int Health { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public long RequiredExperience { get { return (long)Level * 100; } }
    public IReadOnlyList<string> Inventory { get { return items.AsReadOnly(); } }

    public Character(string name, int maximumHealth, string characterClass = "Adventurer",
        int level = 1, int experience = 0, int gold = 0, int strength = 0, int defense = 0)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(characterClass))
            throw new ArgumentException("Имя и класс не должны быть пустыми.");
        if (maximumHealth <= 0 || level <= 0 || experience < 0 || gold < 0 || strength < 0 || defense < 0)
            throw new ArgumentException("Недопустимые характеристики.");
        Name = name;
        CharacterClass = characterClass;
        MaximumHealth = maximumHealth;
        Health = maximumHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public void TakeDamage(int n)
    {
        Check(n);
        int damage = Math.Max(0, n - Defense);
        Health = Math.Max(0, Health - damage);
    }

    public void Heal(int n)
    {
        Check(n);
        int missingHealth = MaximumHealth - Health;
        Health += Math.Min(n, missingHealth);
    }

    public void GainExperience(int n)
    {
        Check(n);
        Experience = checked(Experience + n); // checked не даёт переполнению превратить число в отрицательное.
    }

    public void GainGold(int n)
    {
        Check(n);
        Gold = checked(Gold + n);
    }

    public void SpendGold(int n)
    {
        Check(n);
        if (n > Gold) throw new InvalidOperationException("Не хватает золота.");
        Gold -= n;
    }

    public void LevelUp()
    {
        if (Level == int.MaxValue) throw new InvalidOperationException("Достигнут максимальный уровень.");
        long cost = RequiredExperience;
        if (Experience < cost) throw new InvalidOperationException("Не хватает опыта.");
        Experience -= (int)cost;
        Level++;
    }

    public void AddItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item) || items.Contains(item.Trim()))
            throw new InvalidOperationException("Введите новый непустой предмет.");
        items.Add(item.Trim());
    }

    public void RemoveItem(string item)
    {
        if (string.IsNullOrWhiteSpace(item) || !items.Remove(item.Trim()))
            throw new InvalidOperationException("Такого предмета нет.");
    }

    static void Check(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException("n", "Количество не может быть отрицательным.");
    }
}
