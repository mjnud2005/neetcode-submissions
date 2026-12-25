public class Solution {
    public int[] TwoSum(int[] nums, int target) {

        int n = nums.Length;
        Dictionary<int, int> seen = new Dictionary<int, int>(n);

        for (int i = 0; i < n; i++) {

            int complement = target - nums[i];

            if (seen.Keys.Contains(complement)) {
                return [seen[complement], i];
            }

            seen[nums[i]] = i;

        }

        return null;

    }

}
