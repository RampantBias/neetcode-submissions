public class Solution {
    public int LengthOfLongestSubstring(string s) {
        if (s.Length == 0) {
            return 0;
        }

        HashSet<char> seen = new();

        int left = 0, right = 0;
        int maxLength = 0;
        while (right < s.Length) {            
            // We've hit max string size
            while (seen.Contains(s[right])) {
                seen.Remove(s[left]);
                left++;
            }

            seen.Add(s[right]);
            maxLength = Math.Max(maxLength, right - left + 1);
            right++;
        }
        return maxLength;
    }


}
