public class Solution {

    public int MaxAreaOfIsland(int[][] grid) {
        int maxArea = 0;

        for (int i = 0; i < grid.Length; i++) {
            for (int j = 0; j < grid[i].Length; j++) {
                if (grid[i][j] == 1) {
                    int area = 0;
                    Explore(i, j, ref area, ref grid);
                    maxArea = Math.Max(area, maxArea);
                }
            }
        }
        return maxArea;
    }

    private void Explore(int i, int j, ref int area, ref int[][] grid) {
        if (i < 0 || j < 0 || i >= grid.Length || j >= grid[i].Length || grid[i][j] == 0) {
            return;
        }

        // mark and accumulate
        grid[i][j] = 0;
        area++;

        Explore(i - 1, j, ref area, ref grid);
        Explore(i + 1, j, ref area, ref grid);
        Explore(i, j - 1, ref area, ref grid);
        Explore(i, j + 1, ref area, ref grid);
    }
}
