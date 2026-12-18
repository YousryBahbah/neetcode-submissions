public class Solution {
    public int LongestConsecutive(int[] nums) {
        // the polished Code (the while is a good Choice)
        //better than the for in my Code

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
