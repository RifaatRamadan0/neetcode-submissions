public class Solution {
    public bool IsAnagram(string s, string t) {

        if(s.Length != t.Length)
            return false;

        int n = s.Length;
        SortedDictionary<char, int> DictionaryS = new SortedDictionary<char, int>();
        SortedDictionary<char, int> DictionaryT = new SortedDictionary<char, int>();

        for(int i = 0; i < n; i++)
        {
            if(DictionaryS.ContainsKey(s[i]))
            {
                DictionaryS[s[i]] += 1;
            }
            else
            {
                 DictionaryS.Add(s[i], 1);
                //DictionaryS[s[i]] = 1;
            }

            if(DictionaryT.ContainsKey(t[i]))
            {
                DictionaryT[t[i]] += 1;
            }
            else
            {
                 DictionaryT.Add(t[i], 1);
                //DictionaryT[t[i]] = 1;
            }
        }

        for(int i = 0; i < n; i++)
        {
            int valueOfS = DictionaryS.GetValueOrDefault(s[i]);
            int valueOfT = DictionaryT.GetValueOrDefault(s[i]);

            if(valueOfS != valueOfT)
                return false;

        }

        return true;
    }
}
