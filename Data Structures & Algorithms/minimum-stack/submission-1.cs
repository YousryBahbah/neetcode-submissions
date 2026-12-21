public class MinStack {

    //Two Stacks Solution(Also Easy to understand)
     
    private Stack<int> values;
    private Stack<int> mins;

    public MinStack() {
        values = new Stack<int>();
        mins = new Stack<int>();
    }

    public void Push(int val) {
        values.Push(val);

        if (mins.Count == 0)
        {
            // first entry: nothing to compare against, so it is its own minimum
            mins.Push(val);
        }
        else
        {
            int currentMin = mins.Peek();
            if (val < currentMin)
            {
                mins.Push(val);
            }
            else
            {
                mins.Push(currentMin);
            }
        }
    }

    public void Pop() {
       
        values.Pop();
        mins.Pop();
    }

    public int Top() {
        return values.Peek();
    }

    public int GetMin() {
        return mins.Peek();
    }
}


