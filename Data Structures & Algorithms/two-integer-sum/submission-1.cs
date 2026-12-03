public class Solution {
    public int[] TwoSum(int[] nums, int target) {
    //time O(n)
    //space O(n)
    //More human readable
   Dictionary<int , int> map = new Dictionary<int , int>();
    for (int i  = 0; i < nums.Length; i++)
    {
        map[nums[i]]=i;
    }
    for (int i = 0; i < nums.Length; i++) {
        int partner = target - nums[i];

        // for the duplicates cases (don't use the same index twice)
        if(map.TryGetValue(partner , out int j) && i != j) 
        {
            return [i ,j];
        }
    }
    return [-1 ,-1];
    }
}
