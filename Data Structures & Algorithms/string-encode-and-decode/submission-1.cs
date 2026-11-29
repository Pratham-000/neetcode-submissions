public class Solution {

   public string Encode(IList<string> strs) {
        StringBuilder result = new StringBuilder();

        foreach (string s in strs) {
            result.Append(s.Length);
            result.Append('#');
            result.Append(s);
        }

        return result.ToString();
    }

    public List<string> Decode(string s) {
        List<string> result = new List<string>();

        int i = 0;

        while (i < s.Length) {

            // Find the delimiter
            int j = i;

            while (s[j] != '#') {
                j++;
            }

            // Extract length
            int length = int.Parse(s.Substring(i, j - i));

            // Extract actual string
            j++;

            string str = s.Substring(j, length);

            result.Add(str);

            // Move to the next chunk
            i = j + length;
        }

        return result;
    }
}
