    public class Solution {
        public bool IsAnagram(string s, string t) {
            //time complexity is O(m+n)
            //space complexity is O(m+n) but because it only 26 charaters it is O(1)
if (s.Length != t.Length) return false;

    Dictionary<char, int> sMap = new Dictionary<char,   int>();
    Dictionary<char, int> tMap = new Dictionary<char, int>();

    foreach (var item in s)
    {
        if (sMap.ContainsKey(item)) sMap[item]++;
        else sMap[item] = 1;
    }
    foreach (var item in t)
    {
        if (tMap.ContainsKey(item)) tMap[item]++;
        else tMap[item] = 1;
    }

    foreach (var (key, val) in sMap)
    {
        if (!tMap.TryGetValue(key, out var other) || val != other)
            return false;
    }
    return true;

        }
    }
