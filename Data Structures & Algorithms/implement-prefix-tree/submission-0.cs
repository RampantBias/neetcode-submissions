public class PrefixTree {
    private HashSet<string> prefixes = new();
    private HashSet<string> words = new();

    public PrefixTree() {
        
    }
    
    public void Insert(string word) {
        words.Add(word);
        string prefix = "";
        for (int i = 0; i < word.Length; i++) {
            prefix += word[i].ToString();
            if (!prefixes.Contains(prefix)) {
                prefixes.Add(prefix);
            }
        }
    }
    
    public bool Search(string word) {
        return words.Contains(word);
    }
    
    public bool StartsWith(string prefix) {
        return prefixes.Contains(prefix);
    }
}
