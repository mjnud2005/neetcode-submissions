public class Solution {
    public bool IsAnagram(string s, string t) {

        if (s.Length != t.Length) return false;

        // there has to be a more efficient way than two dictionaries

        // one Dictionary

        Dictionary<char, int> count = new Dictionary<char, int>();

        foreach (char c in s) {

            try {
                count[c] += 1;
            } catch (Exception e) {
                count[c] = 1;
            }

        }

        for (int i = 0; i < t.Length; i++) {

            if (!count.ContainsKey(t[i])) return false;

            count[t[i]] -= 1;

        }

        foreach (char c in count.Keys) {
            if (count[c] != 0) return false;
        }

        return true;

    }
}
