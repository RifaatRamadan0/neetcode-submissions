public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> results = new Dictionary<string, List<string>>();

        foreach(string s in strs)
        {

            int[] frequencyOfEachChar = new int[26];

            for(int i = 0; i < s.Length; i++)
            {
                frequencyOfEachChar[s[i] - 'a'] = frequencyOfEachChar[s[i] - 'a'] + 1;
            }

            string label = String.Join(",", frequencyOfEachChar);
            if(results.ContainsKey(label))
            {
                results[label].Add(s);
            }
            else
            {
               results[label] = new List<string> {s};
            }
        }

        return results.Values.ToList();
    }
}
