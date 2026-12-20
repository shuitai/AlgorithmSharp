namespace Algorithm.DynamicProgram;

public class Solution53
{
    public int MaxSubArray(int[] nums)
    {
        var length = nums.Length;

        if (length == 1)
        {
            return nums[0];
        }
        
        var dp = new int[length];
        dp[0] = nums[0];
        for (var i = 1; i < length; i++)
        {
            dp[i] = Math.Max(dp[i - 1] + nums[i], nums[i]);
        }

        return dp.Max();
    }
}