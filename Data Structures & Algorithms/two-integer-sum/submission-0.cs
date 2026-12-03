public class Solution {
    public int[] TwoSum(int[] nums, int target) {
    //time O(n)
    //space O(n)
   Dictionary<int , int> map = new Dictionary<int , int>();
    
    for (int i = 0; i < nums.Length; i++) {
        int partner = target - nums[i];

        if(map.TryGetValue(partner , out int j))
        {
            return [j ,i];
        }
        map[nums[i]] = i;

}
    return [-1, -1];
    }
}
