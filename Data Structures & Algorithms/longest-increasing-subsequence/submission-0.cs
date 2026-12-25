public class Solution {
    public int LengthOfLIS(int[] nums) {
        var dp = new int[nums.Length];
        dp[nums.Length-1] = 1;
        var result = 1;

        for(int i = nums.Length-2; i >= 0; i--) {
            var max = 1;
            for(int j = i + 1; j < nums.Length; j++) {
                if(nums[i] < nums[j]) {
                    max = Math.Max(max, 1 + dp[j]);
                }
            }
            dp[i] = max; 
            if(max > result) {
                result = max;
            }
        }
        // foreach(int i in dp) {
        //     Console.WriteLine(i);
        // }

        return result;
    }
}
