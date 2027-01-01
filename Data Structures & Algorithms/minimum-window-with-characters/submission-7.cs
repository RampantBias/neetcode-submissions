public class Solution {
    public string MinWindow(string s, string t) {
        if (s.Length == 0) {
            return "";
        }

        // build counts
        Dictionary<char, int> tCounts = new();
        foreach(char c in t) {
            if (tCounts.ContainsKey(c)) {
                tCounts[c]++;
            } else {
                tCounts.Add(c, 1);
            }
        }

        int left = 0, right = 0;
        string smallest = "";
        Dictionary<char, int> sCounts = new();
        sCounts.Add(s[right], 1);

        while (right < s.Length) {
            // Evaluate
            bool isMatch = true;
            foreach(var tCount in tCounts) {
                if (sCounts.ContainsKey(tCount.Key)) {
                    if (sCounts[tCount.Key] < tCount.Value) {
                        isMatch = false;
                        break;
                    }
                } else {
                    isMatch = false;
                    break;
                }
            }

            // valid condition, move left forward
            if (isMatch) {
                sCounts[s[left]]--;
                if (sCounts[s[left]] == 0) {
                    sCounts.Remove(s[left]);
                }
                string potential = s.Substring(left, right - left + 1);
                if (potential.Length < smallest.Length || smallest.Length == 0) {
                    smallest = potential;
                }
                left++;
            } else {
                // invalid condition, move right forward
                right++;
                if (right >= s.Length) {
                    break;
                }
                if (sCounts.ContainsKey(s[right])) {
                    sCounts[s[right]] += 1;
                } else {
                    sCounts.Add(s[right], 1);
                }
            }
        }
        return smallest;
    }
}
