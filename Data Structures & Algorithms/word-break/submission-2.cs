public class Solution {
    private Dictionary<string, bool> memo = new Dictionary<string, bool>();

    public bool WordBreak(string s, List<string> wordDict) {
       if (memo.ContainsKey(s)) return memo[s];
       var matched = false;
       foreach(var word in wordDict) {
            if(s == word) {
                return memo[s] = true;
            }
            if(s.StartsWith(word)) {
                var result = this.WordBreak(s.Substring(word.Length), wordDict);
                if(result) {
                    matched = true;
                    break;
                }
            }
       }
       return memo[s] = matched;
    }
}