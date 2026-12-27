public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<string>> sortedElements = new Dictionary<string, List<string>>();
        for(int i = 0; i < strs.Length; i++)
        {
            string sortedItem = new string(strs[i].OrderBy(s => s).ToArray());
            if(sortedElements.ContainsKey(sortedItem))
            {
                sortedElements[sortedItem].Add(strs[i]);
            }
            else
            {
                sortedElements[sortedItem] = new List<string>() {strs[i]};
            }
        }

        // List<List<string>> result = new List<List<string>>();

        // foreach(var dic in sortedElements)
        // {
        //     result.Add(dic.Value);
        // }

        // return result;

        return new List<List<string>> (sortedElements.Values);
    }
}
