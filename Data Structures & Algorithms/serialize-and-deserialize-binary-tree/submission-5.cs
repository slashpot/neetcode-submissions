/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Codec {

    // Encodes a tree to a single string.
    public string Serialize(TreeNode root) {
        var res = new List<string>();
        this.DfsSerialize(root, res);
        return String.Join(",",res);
    }
    private void DfsSerialize(TreeNode node, List<string> res) {
        if(node == null) {
            res.Add("n");
            return;
        }
        res.Add(node.val.ToString());
        this.DfsSerialize(node.left, res);
        this.DfsSerialize(node.right, res);
    }

    // Decodes your encoded data to tree.
    public TreeNode Deserialize(string data) {
        var list = data.Split(",");
        var index = 0;
        return this.DfsDeserialize(list, ref index);
    }
    private TreeNode DfsDeserialize(string[] list, ref int index) {
        var val = list[index];
        if(val == "n") {
            index++;
            return null;
        }
        var node = new TreeNode(Int32.Parse(val));
        index++;
        node.left = this.DfsDeserialize(list, ref index);
        node.right = this.DfsDeserialize(list, ref index);
        return node;
    }
}
