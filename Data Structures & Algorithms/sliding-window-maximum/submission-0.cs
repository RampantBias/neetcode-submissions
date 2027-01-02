public class Solution {
    public int[] MaxSlidingWindow(int[] nums, int k) {
        var result = new int[nums.Length - k + 1];

        // create max heap
        var queue = new PriorityQueue<int, int>(Comparer<int>.Create((a, b) => b.CompareTo(a)));

        int left = 0, right = k - 1;
        for (int i = 0; i < k - 1; i++) {
            queue.Enqueue(i, nums[i]);
        }

        int resultIndex = 0;
        while (right < nums.Length) {
            // enqueue new right element
            queue.Enqueue(right, nums[right]);
            
            // Get next value
            queue.TryPeek(out var element, out var priority);
            while (element < left) {
                queue.Dequeue();
                queue.TryPeek(out element, out priority);
            }

            result[resultIndex] = priority;
            resultIndex++;

            // iterate window forward
            left++;
            right++;
        }
        return result;
    }
}
