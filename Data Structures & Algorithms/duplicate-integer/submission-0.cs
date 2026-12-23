public class Solution {
    public bool hasDuplicate(int[] nums) {
        
        Dictionary<int, bool> seen = new Dictionary<int, bool>(nums.Length);

        foreach (int i in nums) {

            try {
                return seen[i];
            }
            catch (Exception e) {

                seen[i] = true;

            }

        }

        return false;

    }
}