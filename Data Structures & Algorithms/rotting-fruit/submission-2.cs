public class Solution {
    private int[][] directions = new int[4][] {
        new int[2] { -1, 0 }, 
        new int[2] { 1, 0 }, 
        new int[2] { 0, -1 }, 
        new int[2] { 0, 1 }
    };

    public int OrangesRotting(int[][] grid) {
        Queue<(int i, int j)> cells = new();
        int freshCount = 0;
        for (int i = 0; i < grid.Length; i++) {
            for (int j = 0; j < grid[i].Length; j++) {
                if (grid[i][j] == 2) {
                    cells.Enqueue((i, j));
                } else if (grid[i][j] == 1) {
                    freshCount++;
                }
            }
        }

        int minutes = 0;
        while (cells.Count > 0) {
            int count = cells.Count;
            for (int k = 0; k < count; k++) {
                (int i, int j) = cells.Dequeue();
                foreach(var direction in directions) {
                    int row = i + direction[0];
                    int col = j + direction[1];

                    // boundary check
                    if (row < 0 || col < 0 || row >= grid.Length || col >= grid[row]. Length) {
                        continue;
                    }

                    if (grid[row][col] == 1) {
                        cells.Enqueue((row, col));
                        grid[row][col] = 2;
                        freshCount--;
                    }
                }
            }
            minutes++;
        }

        if (minutes > 0) --minutes;

        return freshCount == 0 ? minutes : -1;
    }
}
