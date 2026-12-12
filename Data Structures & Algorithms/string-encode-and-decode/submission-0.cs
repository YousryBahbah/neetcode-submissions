public class Solution {

    public string Encode(IList<string> strs) {
        var sb = new StringBuilder();
        foreach(var str in strs)
        {
            sb.Append(str.Length);
            sb.Append("#");
            sb.Append(str);
        }
        var result = sb.ToString();
        return result;
    }

    public List<string> Decode(string s) {
         var result = new List<string>();
 int i = 0;
 while (i < s.Length)
 {
        //find the # and start that from index i
     int Hash = s.IndexOf('#', i);      
        // try to get the length                             
     int length = int.Parse(s.Substring(i, Hash - i)); 
        //the start of the string 
     int Start = Hash + 1;

     result.Add(s.Substring(Start, length));

     i = Start + length;

 }
 return result;
   }
}
