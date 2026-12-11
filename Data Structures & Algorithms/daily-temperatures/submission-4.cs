public class Solution {
    public int[] DailyTemperatures(int[] temperatures) {
        int[] result = new int[temperatures.Length];
        Stack<(int temp, int index)> stack = new();

        for (int i = temperatures.Length - 1; i >= 0; i--) {
            while (stack.Count > 0 && stack.Peek().temp <= temperatures[i]) {
                stack.Pop();
            } 
            if (stack.Count > 0) {
                result[i] = stack.Peek().index - i;
            }
            stack.Push((temperatures[i], i));
        }
        return result;
    }
}
