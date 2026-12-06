
namespace LineCat.Infrastructure.Dtos;

public class TreeNode
{
    public TreeNode()
    {
        @checked = false;
    }

    public string id { get; set; } = "";

    public string text { get; set; } = "";

    public bool @checked { get; set; }

    public int state { get; set; }

    public string iconCls { get; set; } = "";

    public ICollection<TreeNode> children { get; set; } = new List<TreeNode>();

    public object? attributes { get; set; } = null;
}
