class Solution {
    /**
     * @param {number[]} nums
     * @param {number} k
     * @return {number[]}
     */
    topKFrequent(nums, k) {
        const map1 = new Map();
        const output = [];

        for(let n of nums) {
            const count = map1.get(n);
            if(count === undefined) {
                map1.set(n,1)
            } else {
                map1.set(n, count+1)
            }
        }
        // console.log('map1: ',map1)
        const map2 = new Map();
        for(const [key, val] of map1) {
            if(map2.has(val)) {
                map2.get(val).push(key)
            } else {
                map2.set(val, [key])
            }
        }
        // console.log('map2: ',map2)

        const sorted = [...map2.keys()].sort((a, b) => b-a)
        for(let s of sorted) {
            const arr = map2.get(s);
            while(arr.length > 0) {
                output.push(arr.pop())
            }
            if(output.length === k) break;
        }
        return output;
    }
}
