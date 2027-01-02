public class Solution {
    Dictionary<int, List<int>> preMap = new Dictionary<int,List<int>>();
    HashSet<int> visiting = new HashSet<int>();

    public bool CanFinish(int numCourses, int[][] prerequisites) {
        //create preMap
        for(int i = 0; i < numCourses; i++) {
            preMap.Add(i, new List<int>());
        }

        foreach(var p in prerequisites) {
            preMap[p[0]].Add(p[1]);
        }

        for(int i = 0; i < numCourses; i++) {
            if(!dfs(i)) {
                return false;
            }
        }

        return true;
    }

    private bool dfs(int i) {
        if(visiting.Contains(i)){
            return false;
        }
        var preList = preMap[i];
        if(preList.Count == 0) {
            return true;
        }
        visiting.Add(i);
        foreach(var p in preList) {
            if(!dfs(p)) {
                return false;
            }
        }
        preList.Clear();
        visiting.Remove(i);
        return true;
    }
}
