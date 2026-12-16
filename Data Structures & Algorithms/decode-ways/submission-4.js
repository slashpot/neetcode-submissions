class Solution {
    /**
     * @param {string} s
     * @return {number}
     */
    numDecodings(s) {
        const dp = new Array(s.length+1).fill(0);
        dp[s.length] = 1
        for (let i = s.length - 1; i >= 0; i--) {
            const char = s[i];
            if (char === "0") {
                dp[i] = 0;
            } else {
                dp[i] = dp[i + 1];
                if (i < s.length - 1 && (s[i] === "1" || (s[i] === "2" && s[i + 1] < "7"))) {
                    dp[i] += dp[i + 2];
                }
            }
        }
        console.log("dp: ", dp);
        return dp[0];
    }
}
