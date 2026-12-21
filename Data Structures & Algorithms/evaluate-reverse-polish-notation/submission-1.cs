public class Solution {
    public int EvalRPN(string[] tokens) {
            //My Code 👌

    Stack<string> stack = new Stack<string>();
    HashSet<string> op = new HashSet<string> { "+","-","*","/"};

    foreach (var token in tokens)
    {
        if (op.Contains(token)){
            int operand2 = int.Parse(stack.Pop());
            int operand1 = int.Parse(stack.Pop());
            if (token == "+")
            {
                var result = operand1 + operand2;
                stack.Push(result.ToString());
            }
            else if (token == "-")
            {
                var result = operand1 - operand2;
                stack.Push(result.ToString());
            }
            else if (token == "*")
            {
                var result = operand1 * operand2;
                stack.Push(result.ToString());
            }
            else if (token == "/")
            {
                var result = operand1 / operand2;
                stack.Push(result.ToString());
            }

        }
        else
        {
            stack.Push(token);
        }
    }

    return int.Parse(stack.Pop());    
    }
}
