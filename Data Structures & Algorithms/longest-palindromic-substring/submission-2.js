class Solution {
    /**
     * @param {string} s
     * @return {string}
     */
    longestPalindrome(s) {
        let resIdx = 0,
            resLength = 0;
        for (let i = 0; i < s.length; i++) {
            //check odd
            let l = i,
                r = i;
            while (s[l] === s[r] && l >= 0 && r < s.length) {
                if (r - l + 1 > resLength) {
                    resIdx = l;
                    resLength = r - l + 1;
                }
                l--;
                r++;
            }
            //checc even
            ((l = i), (r = i + 1));
            while (s[l] === s[r] && l >= 0 && r < s.length) {
                if (r - l + 1 > resLength) {
                    resIdx = l;
                    resLength = r - l + 1;
                }
                l--;
                r++;
            }
        }
        return s.slice(resIdx, resIdx + resLength)
    }
}
