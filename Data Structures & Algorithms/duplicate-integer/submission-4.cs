public class Solution {
    public bool hasDuplicate(int[] nums) {
    // Resolve (using hashset is optimal as add return bool)
 HashSet<int> map = new HashSet<int>();
 foreach(var num in nums)
 {
     if (!map.Add(num))
         return true;
 }
 return false;
 } 
    }
