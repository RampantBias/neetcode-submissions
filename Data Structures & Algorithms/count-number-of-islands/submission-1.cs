public class Solution {
    public int NumIslands(char[][] grid) {
        int islandCount = 0;

        for (int i = 0; i < grid.Length; i++) {
            for (int j = 0; j < grid[0].Length; j++) {
                if (grid[i][j] == '1') {
                    islandCount++;
                    Explore(i, j, ref grid);
                }
            }
        }
        return islandCount;
    }

    private void Explore(int i, int j, ref char[][] grid) {
        // Apply bounds check
        if (i < 0 || j < 0 || i >= grid.Length || j >= grid[i].Length || grid[i][j] == '0') {
            return;
        }

        // Mark as visited
        grid[i][j] = '0';
        
        // Explore each direction
        Explore(i + 1, j, ref grid);
        Explore(i - 1, j, ref grid);
        Explore(i, j + 1, ref grid);
        Explore(i, j - 1, ref grid);
    }
}
       
