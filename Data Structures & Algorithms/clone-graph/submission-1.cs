/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> neighbors;

    public Node() {
        val = 0;
        neighbors = new List<Node>();
    }

    public Node(int _val) {
        val = _val;
        neighbors = new List<Node>();
    }

    public Node(int _val, List<Node> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
}
*/

public class Solution {
    public Node CloneGraph(Node node) {
        if(node == null) {
            return null;
        }
        var dict = new Dictionary<Node, Node>();
        var head = this.Dfs(node, dict);
        return head;
    }
    private Node Dfs(Node node, Dictionary<Node, Node> dict) {
        if(dict.ContainsKey(node)) {
            return dict[node];
        }
        var newNode = new Node(node.val);
        dict.Add(node, newNode);
        foreach(var n in node.neighbors) {
            newNode.neighbors.Add(this.Dfs(n, dict));
        }
        return newNode;
    }
}
