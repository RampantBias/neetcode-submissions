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
        if (node == null) {
            return null;
        }
        // Map original -> clone
        Dictionary<Node, Node> mappingToClones = new();
        mappingToClones[node] = new Node(node.val);
        
        Queue<Node> queue = new();
        queue.Enqueue(node);
        while (queue.Count > 0) {
            // Check if we've created this node already
            var next = queue.Dequeue();
            foreach(Node neighbor in next.neighbors) {
                if (!mappingToClones.ContainsKey(neighbor)) {
                    mappingToClones[neighbor] = new Node(neighbor.val);
                    queue.Enqueue(neighbor);
                }
                mappingToClones[next].neighbors.Add(mappingToClones[neighbor]);
            }
        }

        return mappingToClones[node];
    }
}
