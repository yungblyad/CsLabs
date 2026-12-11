public class Player
{
    public int Health { get; private set; } = 30;
    public void TakeDamage(int n)
    {
        if (n < 0) throw new ArgumentException("Урон не может быть отрицательным.");
        Health = Math.Max(0, Health - n);
    }
    public void Heal(int n)
    {
        if (n < 0) throw new ArgumentException("Лечение не может быть отрицательным.");
        Health += Math.Min(n, 30 - Health);
    }
}

public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }
    public abstract char MapSymbol { get; }
    protected GameObject(int x, int y) { X = x; Y = y; }
    public abstract string Interact(Player player);
}

public class Monster : GameObject
{
    public Monster(int x, int y) : base(x, y) { }
    public override char MapSymbol { get { return 'M'; } }
    public override string Interact(Player player)
    {
        player.TakeDamage(10);
        return "Монстр атаковал.";
    }
}

public class Campfire : GameObject
{
    public Campfire(int x, int y) : base(x, y) { }
    public override char MapSymbol { get { return 'F'; } }
    public override string Interact(Player player)
    {
        player.Heal(5);
        return "Игрок отдохнул у костра.";
    }
}

public class Chest : GameObject
{
    bool open;
    public Chest(int x, int y) : base(x, y) { }
    public override char MapSymbol
    {
        get
        {
            if (open) return 'c';
            return 'C';
        }
    }
    public override string Interact(Player player)
    {
        if (open) return "Сундук уже открыт.";
        open = true;
        return "Сундук открыт.";
    }
}

public class Trap : GameObject
{
    bool used;
    public Trap(int x, int y) : base(x, y) { }
    public override char MapSymbol { get { return 'T'; } }
    public override string Interact(Player player)
    {
        if (used) return "Ловушка уже сработала.";
        used = true;
        player.TakeDamage(15);
        return "Ловушка сработала.";
    }
}
