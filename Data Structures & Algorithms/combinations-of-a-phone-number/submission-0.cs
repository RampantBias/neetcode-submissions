public class Solution {
    private Dictionary<char, string> letterLookup = new Dictionary<char, string> {
        {'2', "abc"}, {'3', "def"}, {'4', "ghi"}, {'5', "jkl"},
        {'6', "mno"}, {'7', "qprs"}, {'8', "tuv"}, {'9', "wxyz"}
    };
    private List<string> combinations = new();
    
    public List<string> LetterCombinations(string digits) {
        if (digits == null || digits.Length == 0) {
            return combinations;
        }
        Backtrack(digits, 0, "");
        return combinations;
    }

    private void Backtrack(string digits, int index, string current) {
        if (digits.Length == current.Length) {
            combinations.Add(current);
            return;
        }

        // Look 
        for (int i = index; i < digits.Length; i++) {
            foreach(char c in letterLookup[digits[i]]) {
                Backtrack(digits, i + 1, current + c.ToString());
            }
        }
    }
}
