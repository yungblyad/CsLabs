public class TreeNode
{
    public string Name { get; }
    public List<TreeNode> Children { get; } = new List<TreeNode>();
    public TreeNode(string name) { Name = name; }
}

public class TreeBuilder
{
    public static TreeNode Build(string[] lines)
    {
        if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
            throw new FormatException("Нет имени корневого каталога.");
        TreeNode root = new TreeNode(lines[0].Trim());
        int i = 1;
        Read(root, lines, ref i, true);
        return root;
    }

    static void Read(TreeNode node, string[] lines, ref int i, bool root)
    {
        while (i < lines.Length)
        {
            string line = lines[i].Trim();
            i++; // Каждую строку читаем только один раз, до рекурсивного вызова.
            if (line == "") continue;
            if (line == "END")
            {
                if (root) throw new FormatException("Лишний END.");
                return;
            }
            if (!line.StartsWith("BEGIN "))
                throw new FormatException("Ожидалось BEGIN с именем каталога.");
            string name = line.Substring(6).Trim();
            if (name == "") throw new FormatException("Ожидалось BEGIN с именем каталога.");
            TreeNode child = new TreeNode(name);
            node.Children.Add(child);
            Read(child, lines, ref i, false);
        }
        if (!root) throw new FormatException("Нет END для каталога " + node.Name);
    }

    public static string FormatTree(TreeNode root, bool showCounts)
    {
        return Print(root, "", showCounts);
    }

    static string Print(TreeNode node, string prefix, bool counts)
    {
        string text = node.Name;
        if (counts) text += " (" + node.Children.Count + ")";
        for (int i = 0; i < node.Children.Count; i++)
        {
            TreeNode child = node.Children[i];
            string branch = "├─";
            string next = "│ ";
            if (i == node.Children.Count - 1)
            {
                branch = "└─";
                next = "  ";
            }
            text += Environment.NewLine + prefix + branch + Print(child, prefix + next, counts);
        }
        return text;
    }
}
