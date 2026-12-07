public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
            var Group = new Dictionary<string, List<string>>();
    foreach (var str in strs)
    {
        //1 the counting [0 , 25]
        int[] count = new int[26];
        foreach (var c in str)
        {
         count[c - 'a']++;
        }
        //2 key separators (,) so (11,1) and (1,11) Case 
        string key = string.Join(",", count);
        // 3 Grouping
        if (!Group.TryGetValue(key, out List<string> list))
        {
            list = new List<string> ();
            Group[key] = list;
        }
        list.Add(str);
       
    }
   
    //4 converting 
    var result = new List<List<string>>();
    foreach (var group in Group.Values) {
        result.Add(group);
}
    return result;
    }
}
