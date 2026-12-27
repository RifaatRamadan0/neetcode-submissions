public class Solution {
    public int[] TwoSum(int[] nums, int target) {

        Dictionary<int, int> indices = new Dictionary<int, int>();
        for(int i = 0; i < nums.Length; i++)
        {
            indices[nums[i]] = i;
        }

        for(int i = 0; i < nums.Length; i++)
        {
            int NumberToSearch = target - nums[i];

            if(indices.TryGetValue(NumberToSearch, out int j))
            {
                if( i == j)
                    continue;
                    
                return new int[]{i, j};
            }
        }

        return new int[]{};
    }
}
