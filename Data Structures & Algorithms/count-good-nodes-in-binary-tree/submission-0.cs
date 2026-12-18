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
    private int goodNodes = 0;
    public int GoodNodes(TreeNode root) {
        DFS(root, int.MinValue);
        return goodNodes;
    }

    private void DFS(TreeNode root, int max) {
        if (root == null) {
            return;
        }

        if (root.val >= max) {
            max = root.val;
            goodNodes++;
        }
        DFS(root.left, max);
        DFS(root.right, max);
    }
}
