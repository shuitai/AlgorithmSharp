using Algorithm.DynamicProgram;

namespace AlgoTest.DynamicProgram;

public class Solution53Test
{
    [Test]
    public void Test1()
    {
        int[] nums = [-2, 1, -3, 4, -1, 2, 1, -5, 4];
        var result = new Solution53().MaxSubArray(nums);
        Assert.That(result, Is.EqualTo(6));
    }
}