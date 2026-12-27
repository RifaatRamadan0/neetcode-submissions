public class Solution {
    public bool IsAnagram(string s, string t) {
        
        char[] CharsS = s.ToCharArray();
        char[] CharsT = t.ToCharArray();

        Array.Sort(CharsS);
        Array.Sort(CharsT);

        string sortedS = new string(CharsS);
        string sortedT = new string(CharsT);

        return sortedS == sortedT;
    }
}
