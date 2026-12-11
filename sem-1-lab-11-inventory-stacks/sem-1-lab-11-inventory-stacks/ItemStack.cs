public class ItemStack
{
    public string Item { get; }
    public int Count { get; }

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item)) throw new ArgumentException("Введите название предмета.");
        if (count < 1) throw new ArgumentException("В стопке должен быть хотя бы один предмет.");
        Item = item.Trim();
        Count = count;
    }

    public static ItemStack operator +(ItemStack a, ItemStack b)
    {
        if (!a.Item.Equals(b.Item, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Нельзя объединять разные предметы.");
        return new ItemStack(a.Item, checked(a.Count + b.Count));
    }

    public static ItemStack operator -(ItemStack a, int n)
    {
        if (n < 1 || n >= a.Count) throw new InvalidOperationException("Нужно убрать от 1 до Count - 1 предметов.");
        return new ItemStack(a.Item, a.Count - n);
    }

    public List<ItemStack> Split(int parts)
    {
        if (parts < 1 || parts > Count) throw new InvalidOperationException("Недопустимое число частей.");
        List<ItemStack> result = new List<ItemStack>();
        int size = Count / parts;
        int remainder = Count % parts;
        result.Add(new ItemStack(Item, size + remainder));
        for (int i = 1; i < parts; i++)
        {
            result.Add(new ItemStack(Item, size));
        }
        return result;
    }

    public List<ItemStack> SplitWithOverflow()
    {
        int max = 999;
        if (Item.Equals("Факел", StringComparison.OrdinalIgnoreCase)) max = 99;
        List<ItemStack> result = new List<ItemStack>();
        int left = Count;
        while (left > 0)
        {
            int n = Math.Min(left, max);
            result.Add(new ItemStack(Item, n));
            left -= n;
        }
        return result;
    }

    public static bool operator ==(ItemStack a, ItemStack b) { return object.Equals(a, b); }
    public static bool operator !=(ItemStack a, ItemStack b) { return !(a == b); }

    public override bool Equals(object obj)
    {
        ItemStack b = obj as ItemStack;
        if (b is null) return false;
        return Count == b.Count && Item.Equals(b.Item, StringComparison.OrdinalIgnoreCase);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(StringComparer.OrdinalIgnoreCase.GetHashCode(Item), Count);
    }

    public override string ToString() { return Item + " x" + Count; }
}
