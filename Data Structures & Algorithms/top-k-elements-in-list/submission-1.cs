public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {
  //Bucket Sort Trick!
  // map Creation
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
  // Creating the Buckets and a list for Each Bucket 
  List<int>[] Buckets = new List<int>[nums.Length + 1];
  for (int i = 0; i < Buckets.Length; i++)
  {
      Buckets[i] = new List<int>();
  }
  // adding the key of the map ( the numbers) to it is bucket (it is count)
  foreach( var pair in map)
  {
      Buckets[pair.Value].Add(pair.Key);
  }
   // forming the result going in each bucket from the end (highest frequency) and adding the nums to the list needed (K)
  var result = new List<int>();
  for (int count = Buckets.Length-1; count > 0; count--)
  {
      foreach( var num in Buckets[count])
      {
          result.Add(num);
          if(result.Count == k)
          {
              return result.ToArray();
          }
      }
  }
  return result.ToArray();
    }
}
