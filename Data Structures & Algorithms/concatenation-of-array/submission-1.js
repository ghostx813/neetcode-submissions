class Solution {
    /**
     * @param {number[]} nums
     * @return {number[]}
     */
    getConcatenation(nums) {
        var n = nums.length
        var newIndex = n
        for(var i = 0; i < n; i++){
            nums[newIndex] = nums[i]
            newIndex += 1
        }
        return nums
    }
}
