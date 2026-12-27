public class Solution {
    public int[] TwoSum(int[] nums, int target) {

        Dictionary<int, int> indices = new Dictionary<int, int>();

        for(int i = 0; i < nums.Length; i++)
        {
            int NumberToSearch = target - nums[i];

            if(indices.TryGetValue(NumberToSearch, out int j))
            {
                return new int[]{j, i};
            }

            indices[nums[i]] = i;
        }

        return new int[]{};
    }
}
