namespace Algorithm;

// https://leetcode.cn/problems/longest-palindromic-substring/description/
public class Solution5
{
    private int ExpandAround(string s, int left, int right)
    {
        int n = s.Length;
        while (left >= 0 && right < n && s[left] == s[right])
        {
            left--;
            right++;
        }
        return right - left - 1;              // 返回长度
    }

    // expand around center (O(n^2))
    public string LongestPalindrome(string s)
    {
        int n = s.Length;
        if (n < 2) return s;

        int start = 0, maxLen = 1;

        for (int i = 0; i < n; i++)
        {
            int odd = ExpandAround(s, i, i);        // 奇数长度中心
            int even = ExpandAround(s, i, i + 1);   // 偶数长度中心
            int len = Math.Max(odd, even);

            if (len >= maxLen)
            {
                maxLen = len;
                start = i - (len - 1) / 2;    // 由中心+长度反推起点
            }
        }

        return s.Substring(start, maxLen);
    }
}