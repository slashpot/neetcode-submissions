public class Solution {
    private Dictionary<string, bool> memo = new Dictionary<string, bool>();

    public bool WordBreak(string s, List<string> wordDict) {
        bool matched = false;
        if(memo.TryGetValue(s, out matched)) {
            return matched;
        }
        foreach(var word in wordDict) {
            if(s == word) {
                memo.Add(s, true);
                return true;
            }
            if(s.StartsWith(word)) {
                var idx = s.IndexOf(word);
                if(idx != -1) {
                    var result = this.WordBreak(s.Substring(word.Length), wordDict);
                    if(result && !matched) {
                        matched = result;
                    }
                }
            }
        }
        memo.Add(s, matched);
        return matched;
    }
}
