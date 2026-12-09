public class Solution {
    public bool hasDuplicate(int[] nums) {
    // Resolve 
 HashSet<int> map = new HashSet<int>();
 foreach(var num in nums)
 {
     if (!map.Add(num))
         return true;
 }
 return false;
 } 
    }
