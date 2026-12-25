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
      if(root == null) return "";
      var nodes = new List<string>();
      var queue = new Queue<TreeNode>();
      queue.Enqueue(root);
      
      while(queue.Count > 0) {
        var node = queue.Dequeue();
        if(node == null) {
            nodes.Add("n");
        } else {
            nodes.Add(node.val.ToString());
            queue.Enqueue(node.left);
            queue.Enqueue(node.right);
        }
      } 
      var result = String.Join(",",nodes);
      Console.WriteLine($"result: {result}");
      return result;
    }

    // Decodes your encoded data to tree.
    public TreeNode Deserialize(string data) {
        if(data == "") return null;
        var strs = data.Split(",");
        var queue = new Queue<TreeNode>();
        var head = new TreeNode(Int32.Parse(strs[0]));
        queue.Enqueue(head);
        var index = 1;
        while(queue.Count > 0) {
            var node = queue.Dequeue();
            if(index < strs.Length) {
                var leftVal = strs[index++];
                if(leftVal != "n") {
                    node.left = new TreeNode(Int32.Parse(leftVal));
                    queue.Enqueue(node.left);
                }
            }
            if(index < strs.Length) {
                var rightVal = strs[index++];
                if(rightVal != "n") {
                    node.right = new TreeNode(Int32.Parse(rightVal));
                    queue.Enqueue(node.right);
                }
            }
        }
        return head;
    }
}
