public class Solution {
    public bool IsPalindrome(string s) {
        s = s.ToLower();
        int R = s.Length - 1;
        int L = 0;
        while(R > L)
        {
            if (!char.IsLetterOrDigit(s[R]))
            {
                R--;
                continue;
            }
            if (!char.IsLetterOrDigit(s[L]))
            {
                L++;
                continue;
            }
            if (s[R] != s[L])
            {
                return false;
            }
            R--;
            L++;
        }
        return true;
    }
}
