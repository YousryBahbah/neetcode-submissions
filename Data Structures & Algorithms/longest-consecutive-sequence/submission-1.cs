public class Solution {
    public int LongestConsecutive(int[] nums) {
          HashSet<int> hash = new HashSet<int>(nums);
    int longest = 0;

    foreach (int start in hash)
    {
//this condition when met  means this is not the beginning of a sequence         
        if (hash.Contains(start - 1))
            continue;                     

        int length = 1;
        while (hash.Contains(start + length))
            length++;

        longest = Math.Max(longest, length);
    }

    return longest;
    }
}
