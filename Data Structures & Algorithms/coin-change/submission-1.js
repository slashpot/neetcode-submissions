class Solution {
    /**
     * @param {number[]} coins
     * @param {number} amount
     * @return {number}
     */
    coinChange(coins, amount) {
        const map = new Map();
        function dfs(remain) {
            if(remain === 0) return 0;
            if(map.has(remain)) {
                return map.get(remain);
            }
            let res = Infinity;
            for(const c of coins) {
                if(remain >= c) {
                    res = Math.min(res, dfs(remain-c) + 1)
                }
            }
            map.set(remain, res)
            return res;
        }
        const res = dfs(amount);
        return res === Infinity ? -1 : res;
    }
}
