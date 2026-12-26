public class Solution {
    private int[][] directions = new int[][] { new int[] { 1, 0 }, new int[] { -1, 0 },
                                               new int[] { 0, 1 }, new int[] { 0, -1 } };

    public int NumIslands(char[][] grid) {
        int ROWS = grid.Length, COLS = grid[0].Length;
        var islands = 0;
        for (int r = 0; r < ROWS; r++) {
            for (int c = 0; c < COLS; c++) {
                if (grid[r][c] == '1') {
                    this.Bfs(grid, r, c);
                    islands++;
                }
            }
        }
        return islands;
    }
    private void Bfs(char[][] grid, int r, int c) {
        var queue = new Queue<int[]>();
        grid[r][c] = '0';
        queue.Enqueue(new int[] { r, c });
        while (queue.Count > 0) {
            var cell = queue.Dequeue();
            int row = cell[0], col = cell[1];
            foreach (var d in this.directions) {
                int nr = row + d[0], nc = col + d[1];
                if (nr >= 0 && nr < grid.Length && nc >= 0 && nc < grid[0].Length &&
                    grid[nr][nc] == '1') {
                    grid[nr][nc] = '0';
                    queue.Enqueue(new int[] { nr, nc });
                }
            }
        }
    }
}
