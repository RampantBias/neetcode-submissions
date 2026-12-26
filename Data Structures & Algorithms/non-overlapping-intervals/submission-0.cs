public class Solution {
    public int EraseOverlapIntervals(int[][] intervals) {
        if (intervals.Length == 0) {
            return 0;
        }
        // sort intervals first
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));

        int removalCount = 0;
        int b = intervals[0][1];
        for(int i = 1; i < intervals.Length; i++) {
            // Check for overlap
            if (intervals[i][0] < b) {
                removalCount++;
                b = Math.Min(b, intervals[i][1]);
            } else {
                b = intervals[i][1];
            }
        }

        return removalCount;
    }
}
