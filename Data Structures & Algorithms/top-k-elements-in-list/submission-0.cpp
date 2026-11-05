class Solution {
public:
    vector<int> topKFrequent(vector<int>& nums, int k) {
        unordered_map<int, int> freq;
        for (int n : nums) freq[n]++;

        vector<vector<int>> bucket(nums.size() + 1);
        for (auto& [num, f] : freq) {
            bucket[f].push_back(num);
        }

        vector<int> res;
        for (int i = bucket.size() - 1; i >= 0 && res.size() < k; i--) {
            for (int num : bucket[i]) {
                res.push_back(num);
                if (res.size() == k) break;
            }
        }
        return res;
    }
};
