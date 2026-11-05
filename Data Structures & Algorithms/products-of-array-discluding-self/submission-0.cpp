class Solution {
public:
    vector<int> productExceptSelf(vector<int>& nums) 
    {
        int n = nums.size();
        vector<int>res;
        for(int i=0 ; i<n ; i++)
        {
            int ans = 1;
            for(int j=0 ; j<n ; j++)
            {
                if( j == i)
                {
                    continue;
                }
                ans = nums[j] * ans;
            }
            res.push_back(ans);
        }
        return res;
    }
};
