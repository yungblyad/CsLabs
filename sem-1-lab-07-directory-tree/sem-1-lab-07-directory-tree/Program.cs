internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            string file = Path.Combine(AppContext.BaseDirectory, "tree.txt");
            TreeNode root = TreeBuilder.Build(File.ReadAllLines(file));
            bool counts = args.Length > 0 && args[0] == "--counts";
            Console.WriteLine(TreeBuilder.FormatTree(root, counts));
        }
        catch (Exception e) { Console.WriteLine(e.Message); }
    }
}
