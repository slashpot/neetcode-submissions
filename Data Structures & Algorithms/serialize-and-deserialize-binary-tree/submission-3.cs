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
        if (root == null) return "";
        var nodes = new List<string>();
        var queue = new Queue<TreeNode>();
        queue.Enqueue(root);

        while (queue.Count > 0) {
            var current = queue.Dequeue();
            if (current == null) {
                nodes.Add("n");
            } else {
                nodes.Add(current.val.ToString());
                queue.Enqueue(current.left);
                queue.Enqueue(current.right);
            }
        }
        return String.Join(",", nodes);
    }

    // Decodes your encoded data to tree.
    public TreeNode Deserialize(string data) {
        if (string.IsNullOrEmpty(data)) {
            return null;
        }
        string[] arr = data.Split(',');
        var queue = new Queue<TreeNode>();
        var head = new TreeNode(int.Parse(arr[0]));
        queue.Enqueue(head);

        var index = 1;
        while (queue.Count > 0 && index < arr.Length) {
            var node = queue.Dequeue();

            if (index < arr.Length) {
                var leftVal = arr[index++];
                if (leftVal != "n") {
                    node.left = new TreeNode(int.Parse(leftVal));
                    queue.Enqueue(node.left);
                }
            }
            if (index < arr.Length) {
                var rightVal = arr[index++];
                if (rightVal != "n") {
                    node.right = new TreeNode(int.Parse(rightVal));
                    queue.Enqueue(node.right);
                }
            }
        }

        return head;
    }
}