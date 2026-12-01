public class Solution {
    public bool EqualFrequency(string word) {
        Dictionary<char, int> dict=new();
        foreach(char c in word) dict[c] = dict.GetValueOrDefault(c)+1;

        var a = dict.Values.OrderBy(x => x).ToList();
        int n = a.Count;

        if(n==1) return true;
        else if(a[0]==1 && a[1]==a[n-1]) return true;
        else if(a[0]==a[n-2] && a[n-1]==a[n-2]+1) return true;
        else return false;
    }
}