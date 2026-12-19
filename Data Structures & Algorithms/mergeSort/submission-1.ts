/** Pair class to store key-value pairs */
// class Pair {
//   /**
//    * @param {number} key The key to be stored in the pair
//    * @param {string} value The value to be stored in the pair
//    */
//   constructor(key, value) {
//       this.key = key;
//       this.value = value;
//   }
// }
class Solution {
    /**
     * @param {Pair[]} pairs
     * @returns {Pair[]}
     */
    mergeSort(pairs: Pair[]): Pair[] {
        if(pairs.length === 0) return[]
        return this.divide(pairs, 0, pairs.length-1);
    }
    divide(pairs, l, r) : Pair[]{
        if(l === r) return [pairs[l]]
        const mid = Math.floor((l + r) / 2);
        const left = this.divide(pairs, l, mid);
        const right = this.divide(pairs, mid+1, r);
        return this.merge(left, right);
    }
    merge(left: Pair[], right: Pair[]) : Pair[] {
        console.log('merge', left, right)        
        const output: Pair[] = [];
        while(left.length > 0 && right.length > 0) {
            if(left[0].key <= right[0].key) {
                output.push(left.shift())
            } else {
                output.push(right.shift())
            }
        }
        while(left.length > 0) {
            output.push(left.shift())
        }
        while(right.length > 0){
            output.push(right.shift())
        }
        return output;
    } 
}
