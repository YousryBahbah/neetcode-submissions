public class Solution {
    public bool IsValid(string s) {
        //My Solution Code 
        
    var stack = new Stack<char>();
    foreach(var c in s)
    {
        if(c=='(' ||  c=='[' || c == '{')
        {
            stack.Push(c);
        }
        if(c == ')')
        {
            stack.TryPeek(out char x);
            if (x != '(')
            {
                return false;
            }
            stack.Pop();
        }
        if(c == ']')
        {
            stack.TryPeek(out char x);
            if (x != '[')
            {
                return false;
            }
            stack.Pop();
        }
        if(c == '}')
        {
            stack.TryPeek(out char x);
            if (x != '{')
            {
                return false;
            }
            stack.Pop();
        }

    }
    // the last lines is equal to return stack.Count == 0 but i kept this for simplicity
    if (stack.Count == 0)
    {
        return true;
    }
    return false;    
        }
}
