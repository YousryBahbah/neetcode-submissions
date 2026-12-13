public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int L = nums.Length;
        int[] result = new int[L];

        //the prefix loop (every thing before the num)
        result[0] = 1;
        for (int i = 1; i < result.Length; i++)
        {
            result[i] = result[i - 1] * nums[i - 1];
        }

        //the postfix loop (every thing after me)
        int postfix = 1;
        for(int i = L-1; i >= 0; i--)
        {
            result[i] *= postfix;
            postfix *= nums[i];
        }

        return result;
    }
}
