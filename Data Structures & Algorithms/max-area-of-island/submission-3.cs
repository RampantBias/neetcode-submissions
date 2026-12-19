public class Solution {

    public int MaxAreaOfIsland(int[][] grid) {
        int maxArea = 0;
        for (int i = 0; i < grid.Length; i++) {
            for (int j = 0; j < grid[i].Length; j++) {
                if (grid[i][j] == 1) {
                    int area = 0;
                    ExploreIsland(i, j, ref area, ref grid);
                    maxArea = Math.Max(area, maxArea);
                }
            }
        }

        return maxArea;
    }

    private void ExploreIsland(int i, int j, ref int area, ref int[][] grid) {
        // bounds check
        if (i < 0 || j < 0 || i >= grid.Length || j >= grid[i].Length) {
            return;
        }

        // island check
        if (grid[i][j] == 0) {
            return;
        }

        area += 1;
        grid[i][j] = 0;

        ExploreIsland(i + 1, j, ref area, ref grid);
        ExploreIsland(i - 1, j, ref area, ref grid);
        ExploreIsland(i, j + 1, ref area, ref grid);
        ExploreIsland(i, j - 1, ref area, ref grid);
    }

}
