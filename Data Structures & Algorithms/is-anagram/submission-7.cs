public class Solution {
    public bool IsAnagram(string s, string t) {

        if(s.Length != t.Length)
            return false;

        int n = s.Length;
        Dictionary<char, int> DictionaryS = new Dictionary<char, int>();
        Dictionary<char, int> DictionaryT = new Dictionary<char, int>();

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

        foreach(char c in DictionaryS.Keys)
        {
            int FrequencyOfS = DictionaryS.GetValueOrDefault(c);
            int FrequencyOfT = DictionaryT.GetValueOrDefault(c);

            if(FrequencyOfS != FrequencyOfT)
                return false;

        }

        return true;
    }
}
