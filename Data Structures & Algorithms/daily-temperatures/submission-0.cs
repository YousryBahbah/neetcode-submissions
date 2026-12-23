public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        //Monotonic Stack

// will hold the index of the day waiting to know whether is there an warmer day 
        Stack<int> Waiting = new Stack<int>();

        int[] Answer = new int[temperatures.Length];
        

        for(int Today =0; Today < temperatures.Length; Today++)
        {

            while (Waiting.Count > 0 && temperatures[Today] > temperatures[Waiting.Peek()] )
            {
                int day = Waiting.Pop();
                Answer[day] = Today - day;
            }
            Waiting.Push(Today);
        }
        return Answer;       
    }
}
