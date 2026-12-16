class Solution {
    /**
     * @param {string} s
     * @return {number}
     */
    numDecodings(s) {
        const map = new Map();

        function dfs(index) {
            if(map.has(index)) {
                return map.get(index);
            }
            const char = s[index];
            if(char === '0') return 0;
            if(index === s.length) return 1;
            let res = dfs(index+1);
            if(index < s.length-1) {
                if(s[index] === '1' || (s[index] === '2' && s[index+1] < '7')){
                    res += dfs(index + 2);
                }
            }
            map.set(index, res)
            return res;
        }

        return dfs(0)
    }
}
