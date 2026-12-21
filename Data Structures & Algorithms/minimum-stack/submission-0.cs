public class MinStack {

        //Easy to understand 

        private Stack<(int value , int min)> stack;
        public MinStack()
        {
        stack = new Stack<(int value , int min)> ();
        }

        public void Push(int val)
        {
            if(stack.Count == 0)
            {
                stack.Push((val, val));
            }
            else
            {
                int current_min = stack.Peek().min;
                if(val < current_min)
                {
                    stack.Push((val, val));
                }
                else
                {
                    stack.Push((val, current_min));
                }
            }
        }

        public void Pop()
        {
            stack.Pop();
        }

        public int Top()
        {
        return stack.Peek().value;
        }

        public int GetMin()
        {
            return stack.Peek().min;
        }
}


