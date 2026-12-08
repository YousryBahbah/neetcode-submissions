public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
        //Sorted version
    var map = new Dictionary<int, int>();
    foreach (var num in nums) {
        if (map.ContainsKey(num))
        {
            map[num]++;
        }
        else
        {
            map[num] = 1;
        }
}
    var result =  map.OrderByDescending(x =>            x.Value).Take(k).Select(y => y.Key).ToArray();
    return result;
    }
}
