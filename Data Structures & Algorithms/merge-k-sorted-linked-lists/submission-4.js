/**
 * Definition for singly-linked list.
 * class ListNode {
 *     constructor(val = 0, next = null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

class Solution {
    /**
     * @param {ListNode[]} lists
     * @return {ListNode}
     */
    mergeKLists(lists) {
        // divide with l, r index to 1 list per unit
        // conquer and merge to 1 list
        if(lists.length === 0) { 
            return null
        }
        return this.divide(lists, 0, lists.length-1)
    }
    divide(lists, l, r) {
        if( l > r) return null
        if(l === r) {
            return lists[l]
        }
        const mid = Math.floor(l + (r - l) / 2);
        const left = this.divide(lists, l, mid);
        const right = this.divide(lists, mid+1, r);
        return this.merge(left, right);
    }
    merge(left, right) {
        const head = new ListNode();
        let cur = head;
        while(left && right) {
            if(left.val <= right.val) {
                cur.next = left;
                left = left.next;
            } else {
                cur.next = right;
                right = right.next;
            }
            cur = cur.next;
        }
        cur.next = left ? left : right;
        return head.next;
    }
}
