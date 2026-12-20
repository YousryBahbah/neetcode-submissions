public class Solution {
    public bool IsValid(string s) {
        //My optimal Code (Using a Hashmap)
        
    if (s.Length % 2 != 0) return false;

            var pairs = new Dictionary<char, char> {
                { ')', '(' },
                { ']', '[' },
                { '}', '{' }
            };
            var stack = new Stack<char>();

            foreach (char c in s) {
                if (pairs.ContainsKey(c)) {
                    if (stack.Count == 0 || stack.Pop() != pairs[c]) return false;
                } else {
                    stack.Push(c);
                }
            }
            return stack.Count == 0;
        }
}
