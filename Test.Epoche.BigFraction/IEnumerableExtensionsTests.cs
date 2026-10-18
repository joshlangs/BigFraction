namespace Epoche;

public class IEnumerableExtensionsTests
{
    [Test]
    public async Task SumBigFraction_Null_ThrowsArgumentNullException() => Assert.Throws<ArgumentNullException>(() => IEnumerableExtensions.SumBigFraction(null!));

    [Test]
    public async Task SumBigFraction_Empty_Returns0() => await Assert.That(Array.Empty<BigFraction>().SumBigFraction().IsZero).IsTrue();

    [Test]
    public async Task SumBigFraction_OneNumber_ReturnsSame()
    {
        var b = (BigFraction)RandomHelper.GetRandomInt64();
        await Assert.That(new[] { b }.SumBigFraction()).IsEqualTo(b);
    }

    [Test]
    public async Task SumBigFraction_RandomNumbers_ReturnsSum()
    {
        var rnd = new Random();
        var nums = Enumerable.Range(0, 5 + rnd.Next() % 100).Select(x => (BigFraction)rnd.NextDouble()).ToArray();
        BigFraction sum = 0;
        foreach (var num in nums)
        {
            sum += num;
        }

        await Assert.That(sum.Equals(nums.SumBigFraction())).IsTrue();
    }
}
