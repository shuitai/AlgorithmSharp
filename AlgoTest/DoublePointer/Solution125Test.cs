using Algorithm;

namespace AlgoTest;

public class Solution125Test
{
    [Test]
    public void Test1()
    {
        var solution = new Solution125();
        var result = solution.IsPalindrome("A man, a plan, a canal: Panama");
        Assert.That(result, Is.EqualTo(true));

        result = solution.IsPalindrome("race a car");
        Assert.That(result, Is.EqualTo(false));

        result = solution.IsPalindrome(" ");
        Assert.That(result, Is.EqualTo(true));
    }

    [Test]
    public void Test2()
    {
        var solution = new Solution125();
        var result = solution.IsPalindrome("");
        Assert.That(result, Is.EqualTo(true));

        result = solution.IsPalindrome(".,");
        Assert.That(result, Is.EqualTo(true));

        result = solution.IsPalindrome("a.");
        Assert.That(result, Is.EqualTo(true));
    }

    [Test]
    public void Test3()
    {
        var solution = new Solution125();
        var result = solution.IsPalindrome("0P");
        Assert.That(result, Is.EqualTo(false));

        result = solution.IsPalindrome("1b1");
        Assert.That(result, Is.EqualTo(true));

        result = solution.IsPalindrome("ab");
        Assert.That(result, Is.EqualTo(false));
    }
}
