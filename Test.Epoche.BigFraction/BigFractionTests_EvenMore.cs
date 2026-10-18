using System.Numerics;

namespace Epoche;

public class BigFractionTests_EvenMore
{
    static async Task AssertEqual(BigFraction f1, BigFraction f2)
    {
        await Assert.That(f2.DecimalString).IsEqualTo(f1.DecimalString);
        await Assert.That(f2.Denominator).IsEqualTo(f1.Denominator);
        await Assert.That(f2.IsZero).IsEqualTo(f1.IsZero);
        await Assert.That(f2.Numerator).IsEqualTo(f1.Numerator);
        await Assert.That(f2.Sign).IsEqualTo(f1.Sign);
        await Assert.That(f2.WholeNumber).IsEqualTo(f1.WholeNumber);
        await Assert.That(f2.ToApproximateDecimal()).IsEqualTo(f1.ToApproximateDecimal());
        await Assert.That(f2.ToApproximateDouble()).IsEqualTo(f1.ToApproximateDouble());
        await Assert.That(f1 == f2).IsTrue();
        await Assert.That(f1 != f2).IsFalse();
        await Assert.That(f1.CompareTo(f2)).IsEqualTo(0);
        await Assert.That(f2.CompareTo(f1)).IsEqualTo(0);
        await Assert.That(f1 < f2).IsFalse();
        await Assert.That(f2 < f1).IsFalse();
        await Assert.That(f1 > f2).IsFalse();
        await Assert.That(f2 > f1).IsFalse();
        await Assert.That(f1 >= f2).IsTrue();
        await Assert.That(f1 <= f2).IsTrue();
        await Assert.That(f2 >= f1).IsTrue();
        await Assert.That(f2 <= f1).IsTrue();
        await Assert.That(f1.Equals(f2)).IsTrue();
        await Assert.That(f2.Equals(f1)).IsTrue();
        await Assert.That(f2.GetHashCode()).IsEqualTo(f1.GetHashCode());
        await Assert.That(f2.ToString()).IsEqualTo(f1.ToString());
        await Assert.That(-f2).IsEqualTo(-f1);
        await Assert.That(f2.Truncate(f1.DecimalString.Length)).IsEqualTo(f1);
        await Assert.That(f1.Truncate(f2.DecimalString.Length)).IsEqualTo(f2);
        await Assert.That(+f2).IsEqualTo(f1);
        await Assert.That(+f1).IsEqualTo(f2);
        await Assert.That(f2).IsEqualTo(f1.DividePow10(0));
        await Assert.That(f1).IsEqualTo(f2.DividePow10(0));
        await Assert.That(f2 < 0 ? -f2 : f2).IsEqualTo(BigFraction.Abs(f1));
        await Assert.That(f1 < 0 ? -f1 : f1).IsEqualTo(BigFraction.Abs(f2));
    }
    readonly Random Random = new();
    double RandomDouble() => (Random.NextDouble() - 0.5) * RandomHelper.GetRandomInt64();

    [Test]
    public async Task AddingSubtracting_BigFraction_YieldsSame()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();
            var f2 = (BigFraction)RandomDouble();

            var result = f1 + f2;
            result -= f2;
            await AssertEqual(f1, result);

            result = f1 + f2;
            result -= f1;
            await AssertEqual(f2, result);
        }
    }
    [Test]
    public async Task AddingSubtracting_BigInteger_YieldsSame()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();
            var f2 = (BigInteger)RandomHelper.GetRandomInt64();

            var result = f1 + f2;
            result -= f2;
            await AssertEqual(f1, result);

            result = f1 + f2;
            result -= f1;
            await AssertEqual(f2, result);
        }
    }
    [Test]
    public async Task AddingSubtracting_Int64_YieldsSame()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();
            var f2 = RandomHelper.GetRandomInt64();

            var result = f1 + f2;
            result -= f2;
            await AssertEqual(f1, result);

            result = f1 + f2;
            result -= f1;
            await AssertEqual(f2, result);
        }
    }

    [Test]
    public async Task Adding_BigFraction_BothWays_YieldsSame()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();
            var f2 = (BigFraction)RandomDouble();

            await AssertEqual(f1 + f2, f2 + f1);
        }
    }

    [Test]
    public async Task Adding_BigInteger_BothWays_YieldsSame()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();
            var f2 = (BigInteger)RandomHelper.GetRandomInt64();

            await AssertEqual(f1 + f2, f2 + f1);
        }
    }
    [Test]
    public async Task Adding_Int64_BothWays_YieldsSame()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();
            var f2 = RandomHelper.GetRandomInt64();

            await AssertEqual(f1 + f2, f2 + f1);
        }
    }

    [Test]
    public async Task Negate_Equals_SubtractFromZero()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();

            await AssertEqual(-f1, 0 - f1);
        }
    }

    [Test]
    public async Task Multiply_BigFraction_ThenSubtract_YieldsSame()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();
            var f2 = f1 * (BigFraction)2;
            f2 -= f1;

            await AssertEqual(f1, f2);
        }
    }

    [Test]
    public async Task Multiply_BigInteger_ThenSubtract_YieldsSame()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();
            var f2 = f1 * (BigInteger)2;
            f2 -= f1;

            await AssertEqual(f1, f2);
        }
    }

    [Test]
    public async Task Multiply_Int64_ThenSubtract_YieldsSame()
    {
        for (var x = 0; x < 100; ++x)
        {
            var f1 = (BigFraction)RandomDouble();
            var f2 = f1 * (long)2;
            f2 -= f1;

            await AssertEqual(f1, f2);
        }
    }
}
