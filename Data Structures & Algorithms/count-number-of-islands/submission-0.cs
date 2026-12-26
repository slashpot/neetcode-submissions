public class Solution {
    private int[][] directions = new int[][] { new int[] { 1, 0 }, new int[] { -1, 0 },
                                               new int[] { 0, 1 }, new int[] { 0, -1 } };

    public int NumIslands(char[][] grid) { int ROWS = grid.Length, COLS = grid[0].Length;
    var islands = 0;
    for (int r = 0; r < ROWS; r++) {
        for (int c = 0; c < COLS; c++) {
            if (grid[r][c] == '1') {
                this.Dfs(grid, r, c);
                islands++;
            }
        }
    }
    return islands;
}
private void Dfs(char[][] grid, int r, int c) {
    if (r < 0 || c < 0 || r >= grid.Length || c >= grid[0].Length || grid[r][c] == '0') {
        return;
    }
    grid[r][c] = '0';
    for (int i = 0; i < 4; i++) {
        var direction = this.directions[i];
        this.Dfs(grid, r + direction[0], c + direction[1]);
    }
}
}
