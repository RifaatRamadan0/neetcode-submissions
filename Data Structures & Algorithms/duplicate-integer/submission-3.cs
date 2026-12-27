public class Solution {
    public bool hasDuplicate(int[] nums) {
        List<int> uniqueNums = new List<int>();

        for(int i = 0; i < nums.Length; i++)
        {
            if(uniqueNums.Contains(nums[i]))
            {
                return true;
            }
            
            uniqueNums.Add(nums[i]);
        }

        return uniqueNums.Count < nums.Length;

    }
}