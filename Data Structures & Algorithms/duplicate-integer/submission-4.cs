public class Solution {
    public bool hasDuplicate(int[] nums) {
        // using hashmap in c#
        Dictionary<int,int> freq = new Dictionary<int,int>();

        foreach (int num in nums)
        {
            if (freq.ContainsKey(num))
            {
                return true;
            }

            else freq[num] = 1;
        }
    return false;
    }
}