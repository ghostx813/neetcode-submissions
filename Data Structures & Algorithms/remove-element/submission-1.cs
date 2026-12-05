public class Solution {
    public int RemoveElement(int[] nums, int val) {
        if(nums.Length < 1) {
            return nums.Length;
        }
       List<int> newNums = new List<int>();
        for(int i =0; i < nums.Length; i++){
            if(val != nums[i])
                newNums.Add(nums[i]);
        }
        for(int i = 0; i < newNums.Count; i++) {
            nums[i] = newNums[i];
        }
        return newNums.Count;
    }
}