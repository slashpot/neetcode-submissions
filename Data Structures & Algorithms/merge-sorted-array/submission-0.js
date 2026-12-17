class Solution {
    /**
     * @param {number[]} nums1
     * @param {number} m
     * @param {number[]} nums2
     * @param {number} n
     * @return {void} Do not return anything, modify nums1 in-place instead.
     */
    merge(nums1, m, nums2, n) {
        let i1 = m-1, i2 = n-1, c = nums1.length-1;
        while(i1 >= 0 && i2 >= 0) {
            if(nums1[i1] > nums2[i2]) {
                nums1[c] = nums1[i1];
                i1--;
            } else {
                nums1[c] = nums2[i2];
                i2--;
            }
            c--;
        }
        while(i1 >= 0) {
            nums1[c] = nums1[i1];
            i1--; 
            c--
        }
        while(i2 >= 0) {
            nums1[c] = nums2[i2];
            i2--; 
            c--
        }
    }
}
