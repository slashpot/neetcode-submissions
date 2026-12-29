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
        var visited = new Dictionary<Node, Node>();
        var head = this.Dfs(node, visited);
        return head;
    }
    private Node Dfs(Node node, Dictionary<Node, Node> visited) {
        if(visited.ContainsKey(node)) {
            return visited[node];
        }
        var cur = new Node(node.val);
        visited[node] = cur;
        foreach(var n in node.neighbors) {
            cur.neighbors.Add(this.Dfs(n, visited));
        }
        return cur;
    }
}