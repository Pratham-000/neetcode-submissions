public class Solution {
    public bool hasDuplicate(int[] nums) {
       bool counter = false;
       Array.Sort(nums);
       for(int i=0; i <= nums.Length -2 ; i++)
       {
            if(nums[i] == nums[i+1]) counter = true;
       }

       return counter;
    }
}