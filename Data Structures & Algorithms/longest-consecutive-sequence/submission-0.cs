public class Solution {
    public int LongestConsecutive(int[] nums) {
        //My Initial Sol Code 
        
        HashSet<int> Hash = new HashSet<int>(nums);
        int Consecutive = 0;
        int longest = 0;
        foreach(int i in Hash)
        {
//this condition when met  means this is not the beginning of a sequence          
            if (Hash.Contains(i - 1))
            {
                continue;
            }
            //start of a sequence
            Consecutive++;
            //if the Consecutive nums exist in the set
            for(int j = 1; j < Hash.Count ; j++)
            {
                if(!Hash.Contains(i + j))
                {
                    break;
                }
                    Consecutive++;
            }
            if(Consecutive > longest)
            {
                longest = Consecutive;
            }
            Consecutive = 0;
        }

        return longest;
    }
}
