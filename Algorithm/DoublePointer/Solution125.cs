namespace Algorithm;

public class Solution125
{
    public bool IsPalindrome(string s)
    {
        ReadOnlySpan<char> span = s.AsSpan();
        var i = 0;
        var j = s.Length - 1;
        while (i < j)
        {
            while (!Char.IsAsciiLetterOrDigit(span[i]) && i < j)
            {
                i++;
            }

            while (!Char.IsAsciiLetterOrDigit(span[j]) && i < j)
            {
                j--;
            }

            if (Char.ToLowerInvariant(span[i]) != Char.ToLowerInvariant(span[j]))
            {
                return false;
            }

            i++;
            j--;
        }

        return true;
    }
}