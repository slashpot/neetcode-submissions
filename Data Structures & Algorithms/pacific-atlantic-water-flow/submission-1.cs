public class Solution {
    private int[][] Directions = new int[][]{
        new int[] {0, 1},
        new int[] {0, -1},
        new int[] {1, 0},
        new int[] {-1, 0},
    };

    public List<List<int>> PacificAtlantic(int[][] heights) {
       //從oceans用DFS找尋所有路徑
       //將pacific與atlantic的路徑個別儲存arr
       //如果[r][c]在pacific與atlantic都有路徑, 代表這格可以到達兩個ocean 
       int ROWS = heights.Length, COLS = heights[0].Length;
       bool[,] pacs = new bool[ROWS,COLS];
       bool[,] atls = new bool[ROWS,COLS];
       for(int r = 0; r < ROWS; r++)
       {
        //DFS pacific ocean col = 0
        this.Dfs(r, 0, heights, pacs);
        this.Dfs(r, COLS-1, heights, atls);
       }
       for(int c = 0; c < COLS; c++) {
        this.Dfs(0,c, heights, pacs);
        this.Dfs(ROWS-1,c, heights, atls);
       }
       
       var output = new List<List<int>>();
        for(int r = 0; r< ROWS; r++) {
            for(int c = 0; c < COLS; c++) {
                if(pacs[r,c] && atls[r,c]) {
                    output.Add(new List<int>{
                        r, c
                    });
                }
            }
        }
        return output;
    }

    private void Dfs(int r, int c, int[][] heights, bool[,] stored) {
        stored[r,c] = true;
        for(int i = 0; i < Directions.Length; i++) {
            var dir = Directions[i];
            int nr = r + dir[0], nc = c + dir[1];
            if(nr >= 0 && nr < heights.Length && nc >= 0 && nc < heights[0].Length && !stored[nr,nc] && heights[nr][nc] >= heights[r][c]) {
                Dfs(nr, nc, heights, stored);
            }
        }
    }
}
