public class Solution {
    public int CarFleet(int target, int[] position, int[] speed) {
            //A key => item Sort (the position is important)
            Array.Sort(position, speed);

            // one arrival time per fleet
            Stack<double> fleets = new Stack<double>();

            // start from the car closest to the target (end of the array)
            for (int i = position.Length -1; i >=0; i--)
            {
                
                int distance = target - position[i];

                // cast to double so 7 / 2 gives 3.5, not 3
                double time = (double)distance / speed[i];

                if(fleets.Count == 0)
                {
                    // the front car always starts the first fleet
                    fleets.Push(time);
                }
                else
                {
                    // too slow to catch up, so it is a new fleet
                    if (time > fleets.Peek())
                    {
                        fleets.Push(time);
                    }
            // otherwise it joins the fleet ahead, so push nothing
                }
            }
            return fleets.Count;  
    }
}
