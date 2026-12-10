    public class Solution {
        public bool IsAnagram(string s, string t) {
            //Resolve 
    //anoter idea the 
    // loop to add to the map (s) and loop to remove from the map (s) and then check if it is empty
    // empty (true) vaild anagram
    // not empty (false) not vaild anagram

    if(s.Length != t.Length)
        return false;
    Dictionary<char, int> S = new Dictionary<char, int>();
    
    //Mapping for s , t to maps
    foreach(var c in s)
    {
        if (S.ContainsKey(c))
        {
            S[c]++;
        }
        else
        {
            S[c] = 1;
        }
    }
    foreach(var c in t)
    {
        if (S.ContainsKey(c))
        {
            S[c]--;
        }
       
    }

//empty check
foreach(var pair in S)
    {
        if (pair.Value != 0)
            return false;

    }
       
    return true;

        }
    }
