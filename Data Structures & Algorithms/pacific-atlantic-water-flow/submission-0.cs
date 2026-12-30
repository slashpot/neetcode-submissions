public class Solution {
    private int[][] Directions = new int[][] {
        new int[] { 0, 1 },   // right
        new int[] { 1, 0 },   // down
        new int[] { -1, 0 },  // up
        new int[] { 0, -1 }   // left
    };

    private HashSet<(int, int)> Traced = new HashSet<(int, int)>();

    public List<List<int>> PacificAtlantic(int[][] heights) {
        List<List<int>> output = new List<List<int>>();
        for (int i = 0; i < heights.Length; i++) {
            for (int j = 0; j < heights[0].Length; j++) {
                int[] pos = new int[] { i, j };
                bool pacific = false;
                bool atlantic = false;
                this.Dfs(pos, heights, ref pacific, ref atlantic);
                if (pacific && atlantic) {
                    output.Add(pos.ToList());
                }
                this.Traced.Clear();
            }
        }
        return output;
    }

    private void Dfs(int[] pos, int[][] heights, ref bool pacific, ref bool atlantic) {
        this.Traced.Add((pos[0], pos[1]));
        for (int i = 0; i < 4; i++) {
            var direction = this.Directions[i];
            var nextPosition = new int[] { pos[0] + direction[0], pos[1] + direction[1] };
            if (!this.Traced.Contains((nextPosition[0], nextPosition[1])) &&
                   this.CanProceed(pos, nextPosition, heights)) {
                var ocean = this.GetOcean(nextPosition, heights);
                if (ocean == "Pacific") {
                    pacific = true;
                } else if (ocean == "Atlantic") {
                    atlantic = true;
                } else {
                    this.Dfs(nextPosition, heights, ref pacific, ref atlantic);
                }
            }
        }
    }

    private bool CanProceed(int[] position, int[] nextPosition, int[][] heights) {
        if (this.GetOcean(nextPosition, heights) != "") {
            return true;
        }
        var oldVal = heights[position[0]][position[1]];
        var newVal = heights[nextPosition[0]][nextPosition[1]];
        return newVal <= oldVal;
    }
    private string GetOcean(int[] position, int[][] heights) {
        if (position[0] < 0 || position[1] < 0)
            return "Pacific";
        if (position[0] >= heights.Length || position[1] >= heights[0].Length)
            return "Atlantic";
        return "";
    }
}
