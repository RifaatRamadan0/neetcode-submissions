public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> results = new Dictionary<string, List<string>>();

        foreach(string s in strs)
        {
            /*
            List<Dictionary<int, int>> label = new List<Dictionary<int, int>>
            {
                new Dictionary<int, int> {
                    { 97, 0 },  // a
                    { 98, 0 },  // b
                    { 99, 0 },  // c
                    { 100, 0 }, // d
                    { 101, 0 }, // e
                    { 102, 0 }, // f
                    { 103, 0 }, // g
                    { 104, 0 }, // h
                    { 105, 0 }, // i
                    { 106, 0 }, // j
                    { 107, 0 }, // k
                    { 108, 0 }, // l
                    { 109, 0 }, // m
                    { 110, 0 }, // n
                    { 111, 0 }, // o
                    { 112, 0 }, // p
                    { 113, 0 }, // q
                    { 114, 0 }, // r
                    { 115, 0 }, // s
                    { 116, 0 }, // t
                    { 117, 0 }, // u
                    { 118, 0 }, // v
                    { 119, 0 }, // w
                    { 120, 0 }, // x
                    { 121, 0 }, // y
                    { 122, 0 }  // z
                }          
            };
            */

            List<int> frequencyOfEachChar = Enumerable.Repeat(0, 26).ToList();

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
