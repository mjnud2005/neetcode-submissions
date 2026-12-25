public class Solution {
    public bool IsAnagram(string s, string t) {

        if (s.Length != t.Length) return false;

        // there has to be a more efficient way than two dictionaries

        int[] sc = new int[26];
        int[] tc = new int[26];

        for (int i = 0; i < t.Length; i++) {

            sc[s[i] - 'a']++;
            tc[t[i] - 'a']++;

        }

        for (int i = 0; i < sc.Length; i++) {
            if (sc[i] != tc[i]) return false;
        }

        return true;

    }
}
