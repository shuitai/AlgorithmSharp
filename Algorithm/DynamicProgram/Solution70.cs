namespace Algorithm.DynamicProgram;

public class Solution70
{
    public int ClimbStair(int n)
    {
        if (n == 1)
        {
            return 1;
        }
        
        var dp = new int[n];
        dp[0] = 1;
        dp[1] = 2;

        for (var i = 2; i < n; i++)
        {
            dp[i] = dp[i - 1] + dp[i - 2];
        }

        return dp[n - 1];
    }
}