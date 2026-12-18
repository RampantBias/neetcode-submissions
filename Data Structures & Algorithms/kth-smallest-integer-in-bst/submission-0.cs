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

public class Solution {
    private Stack<int> stack = new();
    public int KthSmallest(TreeNode root, int k) {
        DFS(root);
        while (stack.Count > 0 && stack.Count > k) {
            stack.Pop();
        }
        return stack.Peek();
    }

    private void DFS(TreeNode root) {
        if (root == null) {
            return;
        }

        DFS(root.left);
        stack.Push(root.val);
        DFS(root.right); 
    }
}
