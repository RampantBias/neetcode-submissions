public class Solution {
    private int[][] directions = new int[4][] 
    {
        new int[] { -1, 0 }, new int[] { 1, 0 },
        new int[] { 0, -1 }, new int[] { 0, 1 }
    };

    public void islandsAndTreasure(int[][] grid) {
        // must use bfs, dfs times outs
        // we'll queue every treasure cell instead
        // and as we look at each, we'll search the next
        Queue<int[]> cells = new();
        for (int i = 0; i < grid.Length; i++) {
            for (int j = 0; j < grid[i].Length; j++) {
                if (grid[i][j] == 0) {
                    cells.Enqueue(new int[] { i, j });
                }
            }
        }

        while (cells.Count > 0) {
            int[] cell = cells.Dequeue();
            int i = cell[0];
            int j = cell[1];

            foreach(var direction in directions) {
                int row = i + direction[0];
                int col = j + direction[1];
                if (row < 0 || col < 0 || row >= grid.Length || col >= grid[row].Length || grid[row][col] != int.MaxValue) {
                    continue; // no more exploring
                }

                cells.Enqueue(new int[] { row, col });
                grid[row][col] = grid[i][j] + 1;
            }
        }
    }
}
