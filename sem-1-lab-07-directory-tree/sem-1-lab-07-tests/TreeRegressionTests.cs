using NUnit.Framework;

public class TreeRegressionTests
{
    [Test]
    public void BlankLinesAndEndDoNotSkipSiblings()
    {
        string[] input = { "A", "", "BEGIN B", "BEGIN C", "END", "", "BEGIN D", "END", "END", "", "BEGIN E", "END" };
        TreeNode root = TreeBuilder.Build(input);

        Assert.That(TreeBuilder.FormatTree(root, showCounts: false),
            Is.EqualTo(string.Join(Environment.NewLine, "A", "├─B", "│ ├─C", "│ └─D", "└─E")));
        Assert.That(TreeBuilder.FormatTree(root, showCounts: true),
            Is.EqualTo(string.Join(Environment.NewLine, "A (2)", "├─B (2)", "│ ├─C (0)", "│ └─D (0)", "└─E (0)")));
    }

    [Test]
    public void RejectsUnpairedEnd()
    {
        Assert.Throws<FormatException>(delegate
        {
            TreeBuilder.Build(new string[] { "A", "END" });
        });

        Assert.Throws<FormatException>(delegate
        {
            TreeBuilder.Build(new string[] { "A", "BEGIN B" });
        });
    }
}
