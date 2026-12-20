public class Solution {
    public int MaxProduct(int[] nums) {
        //create sub arrays seperating by 0
        //and find max value and assign to res
        //iterate each sub array,
        //calculate neg counts, and need count in order to remain positive
        //iterate i, j and calculate prod, if neg > need, move j foward.
        //if(j <= i) res = Math.Max(res, prod)
        //return res
        var subs = new List<List<int>>();
        var cur = new List<int>();
        var res = int.MinValue;

        foreach(int n in nums) {
            if(n > res) {
                res = n;
            }
            if(n == 0 && cur.Count > 0) {
                if(cur.Count > 0) {
                    subs.Add(new List<int>(cur));
                }
                cur.Clear();
            } else {
                cur.Add(n);
            }
        }
        if(cur.Count > 0) subs.Add(cur);

        foreach(var sub in subs) {
            // var negs = sub.Select(x => x).Where(x => x < 0).Count();
            var negs = sub.Count(x => x < 0);
            var need = (negs % 2 == 0) ? negs : negs-1;
            var prod = 1;
            negs = 0;

            for(int i = 0, j = 0; i < sub.Count; i++) {
                prod *= sub[i];
                if(sub[i] < 0) {
                    negs++;
                }
                while(negs > need) {
                    prod /= sub[j];
                    if(sub[j] < 0) {
                        negs--;
                    }
                    j++;
                }
                if(j <= i) {
                    res = Math.Max(res, prod);
                }
            }
            
        }

        return res;
    }
}
