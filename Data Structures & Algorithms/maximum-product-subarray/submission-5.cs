public class Solution {
    public int MaxProduct(int[] nums) {
        var res = nums[0];
        int curMin = 1, curMax = 1;
        foreach(int n in nums) {
            var tmp = curMax * n;
            curMax = Math.Max(curMax * n, Math.Max(curMin * n, n));
            curMin = Math.Min(tmp, Math.Min(curMin * n, n));
            res = Math.Max(curMax, res);
        } 
        return res;
    }
}
