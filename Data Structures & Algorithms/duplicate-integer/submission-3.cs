public class Solution {
    public bool hasDuplicate(int[] nums) {
        //the code time complexity is O(n)
        //the code Space complexity is O(n)
Dictionary<int ,int> Freq = new Dictionary<int, int>();
 for (int i = 0; i < nums.Length; i++) {
     if (Freq.ContainsKey(nums[i])) 
     {
         Freq[nums[i]]++;
         return true;
     }
     else
     {
         Freq[nums[i]] = 1;
     }
 }
 return false;
 } 
    }
