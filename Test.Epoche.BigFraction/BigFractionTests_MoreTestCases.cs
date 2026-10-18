using System.Numerics;

namespace Epoche;

public class BigFractionTests_MoreTestCases
{
    [Test]
    public async Task Add_BigInteger_ReturnsCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var num2 = (long)RandomHelper.GetRandomInt32();
            var val1 = (BigFraction)num1;
            var val2 = (BigInteger)num2;
            await Assert.That((val1 + val2).ToString()).IsEqualTo((num1 + num2).ToString());
            await Assert.That((val2 + val1).ToString()).IsEqualTo((num1 + num2).ToString());
            await Assert.That((val1 + val2).Denominator).IsEqualTo(val1.Denominator);
            await Assert.That((val1 + val2).DecimalString).IsEqualTo(val1.DecimalString);
            await Assert.That((val2 + val1).Denominator).IsEqualTo(val1.Denominator);
            await Assert.That((val2 + val1).DecimalString).IsEqualTo(val1.DecimalString);
            await Assert.That(num1 + num2 == val1 + val2).IsTrue();
            await Assert.That(num1 + num2 == val2 + val1).IsTrue();
            await Assert.That(val1 + val2 == num1 + num2).IsTrue();
            await Assert.That(val2 + val1 == num1 + num2).IsTrue();
        }
    }
    [Test]
    public async Task Add_Int64_ReturnsCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var num2 = (long)RandomHelper.GetRandomInt32();
            var val1 = (BigFraction)num1;
            await Assert.That(num1 + num2 == val1 + num2).IsTrue();
            await Assert.That(num1 + num2 == num2 + val1).IsTrue();
            await Assert.That(val1 + num2 == num1 + num2).IsTrue();
        }
    }

    [Test]
    public async Task Subtract_BigInteger_ReturnsCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var num2 = (long)RandomHelper.GetRandomInt32();
            var val1 = (BigFraction)num1;
            var val2 = (BigInteger)num2;
            await Assert.That((val1 - val2).ToString()).IsEqualTo((num1 - num2).ToString());
            await Assert.That((val2 - val1).ToString()).IsEqualTo((num2 - num1).ToString());
            await Assert.That((val1 - val2).Denominator).IsEqualTo(val1.Denominator);
            await Assert.That((val1 - val2).DecimalString).IsEqualTo(val1.DecimalString);
            await Assert.That((val2 - val1).Denominator).IsEqualTo(val1.Denominator);
            await Assert.That((val2 - val1).DecimalString).IsEqualTo(val1.DecimalString);
            await Assert.That(num1 - num2 == val1 - val2).IsTrue();
            await Assert.That(num2 - num1 == val2 - val1).IsTrue();
        }
    }
    [Test]
    public async Task Subtract_Int64_ReturnsCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var num2 = (long)RandomHelper.GetRandomInt32();
            var val1 = (BigFraction)num1;
            var val2 = num2;
            await Assert.That((val1 - val2).ToString()).IsEqualTo((num1 - num2).ToString());
            await Assert.That((val2 - val1).ToString()).IsEqualTo((num2 - num1).ToString());
            await Assert.That((val1 - val2).Denominator).IsEqualTo(val1.Denominator);
            await Assert.That((val1 - val2).DecimalString).IsEqualTo(val1.DecimalString);
            await Assert.That((val2 - val1).Denominator).IsEqualTo(val1.Denominator);
            await Assert.That((val2 - val1).DecimalString).IsEqualTo(val1.DecimalString);
            await Assert.That(num1 - num2 == val1 - val2).IsTrue();
            await Assert.That(num2 - num1 == val2 - val1).IsTrue();
        }
    }

    [Test]
    public async Task Add_WholeBigFractions_ReturnsCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var num2 = (long)RandomHelper.GetRandomInt32();
            var val1 = (BigFraction)num1;
            var val2 = (BigFraction)num2;
            await Assert.That((val2 + val1).ToString()).IsEqualTo((num1 + num2).ToString());
            await Assert.That(num1 + num2 == val1 + val2).IsTrue();
        }
    }
    [Test]
    public async Task Add_WholeAndDecimalBigFractions_ReturnsCorrectResults()
    {
        var rnd = new Random();
        for (var x = 0; x < 100; ++x)
        {
            var num1 = Math.Abs((long)RandomHelper.GetRandomInt32());
            var num2 = Math.Abs(rnd.NextDouble() * 1000000000 - 500000000);
            var val1 = (BigFraction)num1;
            var val2 = (BigFraction)num2;
            var sum = val1 + val2;
            await Assert.That(val1.WholeNumber + val2.WholeNumber).IsEqualTo(sum.WholeNumber);
            await Assert.That(val2.DecimalString).IsEqualTo(sum.DecimalString);
            await Assert.That(val2.Denominator).IsEqualTo(sum.Denominator);
            await Assert.That(val2.Denominator).IsEqualTo(sum.Denominator);
        }
    }
    [Test]
    public async Task Add_BigFractions_ReturnsCorrectResults()
    {
        var rnd = new Random();
        for (var x = 0; x < 100; ++x)
        {
            var num1 = rnd.NextDouble() * 1000000000 - 500000000;
            var num2 = rnd.NextDouble() * 1000000000 - 500000000;
            var val1 = (BigFraction)num1;
            var val2 = (BigFraction)num2;
            var sum = val1 + val2;
            await Assert.That((long)Math.Truncate(num1 + num2)).IsEqualTo(sum.WholeNumber);
        }
    }
    [Test]
    public async Task Subtract_BigFractions_ReturnsCorrectResults()
    {
        var rnd = new Random();
        for (var x = 0; x < 100; ++x)
        {
            var num1 = rnd.NextDouble() * 1000000000 - 500000000;
            var num2 = rnd.NextDouble() * 1000000000 - 500000000;
            var val1 = (BigFraction)num1;
            var val2 = (BigFraction)num2;
            var diff = val1 - val2;
            await Assert.That((long)Math.Truncate(num1 - num2)).IsEqualTo(diff.WholeNumber);
        }
    }
    [Test]
    [Arguments("0", "0", "0")]
    [Arguments("1", "1", "0")]
    [Arguments("0", "1", "1")]
    [Arguments("-1", "1", "2")]
    [Arguments("-1", "-1", "0")]
    [Arguments("0", "-1", "-1")]
    [Arguments("1", "-1", "-2")]
    [Arguments("-2", "-1", "1")]
    [Arguments("0.1", "0.3", "0.2")]
    [Arguments("0.24", "0.37", "0.13")]
    [Arguments("1.24", "1.37", "0.13")]
    [Arguments("1.7", "1.1", "-0.6")]
    [Arguments("-1.7", "-1.1", "0.6")]
    [Arguments("-0.55", "-1.15", "-0.6")]
    [Arguments("0", "-0.234", "-0.234")]
    [Arguments("0", "-0", "0")]
    [Arguments("0", "-0", "-0")]
    public async Task Subtract_TestCases_ReturnsCorrectResults(string diffstr, string val1, string val2)
    {
        var num1 = BigFraction.Parse(val1);
        var num2 = BigFraction.Parse(val2);
        var diff = num1 - num2;
        await Assert.That(diff.ToString()).IsEqualTo(diffstr);
    }
    [Test]
    [Arguments("0", "0", "0", 0, 1)]
    [Arguments("1", "1", "0", 0, 1)]
    [Arguments("2", "1", "1", 0, 1)]
    [Arguments("3", "1", "2", 0, 1)]
    [Arguments("-1", "-1", "0", 0, 1)]
    [Arguments("-2", "-1", "-1", 0, 1)]
    [Arguments("-3", "-1", "-2", 0, 1)]
    [Arguments("0", "-1", "1", 0, 1)]
    [Arguments("0.5", "0.3", "0.2", 1, 10)]
    [Arguments("0.5", "0.37", "0.13", 1, 10)]
    [Arguments("1.5", "1.37", "0.13", 1, 10)]
    [Arguments("0.5", "1.1", "-0.6", 1, 10)]
    [Arguments("-0.5", "-1.1", "0.6", 1, 10)]
    [Arguments("-1.75", "-1.15", "-0.6", 2, 100)]
    [Arguments("0", "-0.234", "0.234", 0, 1)]
    [Arguments("0", "-0", "0", 0, 1)]
    [Arguments("0", "-0", "-0", 0, 1)]
    public async Task Add_TestCases_ReturnsCorrectResults(string sum, string val1, string val2, int decLength, int denominator)
    {
        var num1 = BigFraction.Parse(val1);
        var num2 = BigFraction.Parse(val2);
        var numSum = num1 + num2;
        var numSum2 = num2 + num1;
        await Assert.That(numSum2).IsEqualTo(numSum);
        await Assert.That(numSum.ToString()).IsEqualTo(sum);
        await Assert.That(numSum.DecimalString.Length).IsEqualTo(decLength);
        await Assert.That(numSum.Denominator).IsEqualTo(denominator);
    }
    [Test]
    public async Task Negate_BigFractions_ReturnCorrectResults()
    {
        var rnd = new Random();
        for (var x = 0; x < 100; ++x)
        {
            var num = (BigFraction)RandomHelper.GetRandomInt64();
            if (num.IsZero)
            {
                continue;
            }

            await Assert.That(("-" + (-num).ToString()).Replace("--", "")).IsEqualTo(num.ToString());
            num = (BigFraction)(rnd.NextDouble() * 10000 - 5000);
            if (num.IsZero)
            {
                continue;
            }

            await Assert.That(("-" + (-num).ToString()).Replace("--", "")).IsEqualTo(num.ToString());
        }
    }
    [Test]
    public async Task Negate_Zero_ReturnsZero()
    {
        await Assert.That(-BigFraction.Zero).IsEqualTo(BigFraction.Zero);
        await Assert.That((-BigFraction.Zero).ToString()).IsEqualTo(BigFraction.Zero.ToString());
    }

    [Test]
    public async Task Multiply_WholeBigFractions_ReturnCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var num2 = (long)RandomHelper.GetRandomInt32();
            var val1 = (BigFraction)num1;
            var val2 = (BigFraction)num2;
            await Assert.That((val2 * val1).ToString()).IsEqualTo((num1 * num2).ToString());
        }
    }
    [Test]
    public async Task Multiply_BigInteger_ReturnCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var num2 = (long)RandomHelper.GetRandomInt32();
            var val1 = (BigFraction)num1;
            var val2 = (BigInteger)num2;
            await Assert.That((val2 * val1).ToString()).IsEqualTo((num1 * num2).ToString());
            await Assert.That((val1 * val2).ToString()).IsEqualTo((num1 * num2).ToString());
            await Assert.That(val1 * val2 == val2 * val1).IsTrue();
        }
    }
    [Test]
    public async Task Multiply_TwoBigFractions_ReturnCorrectResults()
    {
        var rnd = new Random();
        for (var x = 0; x < 100; ++x)
        {
            var num1 = decimal.Round((decimal)(rnd.NextDouble() * 100000 - 50000), 6);
            var num2 = decimal.Round((decimal)(rnd.NextDouble() * 100000 - 50000), 6);
            var val1 = (BigFraction)num1;
            var val2 = (BigFraction)num2;
            var mul = val1 * val2;
            await Assert.That(mul == BigFraction.Parse((num1 * num2).ToString())).IsTrue();
        }
    }
    [Test]
    [Arguments("0", "0", "0", 0, 1)]
    [Arguments("0", "1", "0", 0, 1)]
    [Arguments("1", "1", "1", 0, 1)]
    [Arguments("2", "1", "2", 0, 1)]
    [Arguments("0", "-1", "0", 0, 1)]
    [Arguments("1", "-1", "-1", 0, 1)]
    [Arguments("2", "-1", "-2", 0, 1)]
    [Arguments("-1", "-1", "1", 0, 1)]
    [Arguments("0.06", "0.3", "0.2", 2, 100)]
    [Arguments("0.0481", "0.37", "0.13", 4, 10000)]
    [Arguments("0.1781", "1.37", "0.13", 4, 10000)]
    [Arguments("-0.66", "1.1", "-0.6", 2, 100)]
    [Arguments("-0.66", "-1.1", "0.6", 2, 100)]
    [Arguments("0.69", "-1.15", "-0.6", 2, 100)]
    [Arguments("-0.054756", "-0.234", "0.234", 6, 1000000)]
    [Arguments("0", "-0", "0", 0, 1)]
    [Arguments("0", "-0", "-0", 0, 1)]
    public async Task Multiply_TestCases_ReturnCorrectResults(string mul, string val1, string val2, int decLength, int denominator)
    {
        var num1 = BigFraction.Parse(val1);
        var num2 = BigFraction.Parse(val2);
        var numMul = num1 * num2;
        var numMul2 = num2 * num1;
        await Assert.That(numMul2).IsEqualTo(numMul);
        await Assert.That(numMul.ToString()).IsEqualTo(mul);
        await Assert.That(numMul.DecimalString.Length).IsEqualTo(decLength);
        await Assert.That(numMul.Denominator).IsEqualTo(denominator);
    }

    [Test]
    [Arguments(0, 0, "0")]
    [Arguments(123, 0, "123")]
    [Arguments(123, 1, "12.3")]
    [Arguments(123, 2, "1.23")]
    [Arguments(123, 3, "0.123")]
    [Arguments(123, 4, "0.0123")]
    [Arguments(-123, 5, "-0.00123")]
    [Arguments(100, 0, "100")]
    [Arguments(100, 1, "10")]
    [Arguments(100, 2, "1")]
    [Arguments(100, 3, "0.1")]
    [Arguments(1010, 3, "1.01")]
    [Arguments(-1010, 3, "-1.01")]
    public async Task DividePow10_TestCases_ReturnCorrectResults(long start, int shift, string end)
    {
        var f = BigFraction.DividePow10(start, shift);
        await Assert.That(f.ToString()).IsEqualTo(end);
        await Assert.That(((BigFraction)start).DividePow10(shift)).IsEqualTo(f);
    }

    [Test]
    public async Task Comparisons_Int32_ReturnCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = RandomHelper.GetRandomInt32();
            var num2 = RandomHelper.GetRandomInt32();
            var bf1 = (BigFraction)num1;
            await Assert.That(bf1 < num2).IsEqualTo(num1 < num2);
            await Assert.That(bf1 <= num2).IsEqualTo(num1 <= num2);
            await Assert.That(bf1 > num2).IsEqualTo(num1 > num2);
            await Assert.That(bf1 >= num2).IsEqualTo(num1 >= num2);
            await Assert.That(bf1 == num2).IsEqualTo(num1 == num2);
            await Assert.That(bf1 != num2).IsEqualTo(num1 != num2);

            await Assert.That(bf1.CompareTo(num2)).IsEqualTo(num1.CompareTo(num2));
            await Assert.That(-num1 == -bf1).IsTrue();
            await Assert.That(!(-num1 != -bf1)).IsTrue();

            await Assert.That(num2 < bf1).IsEqualTo(num2 < num1);
            await Assert.That(num2 <= bf1).IsEqualTo(num2 <= num1);
            await Assert.That(num2 > bf1).IsEqualTo(num2 > num1);
            await Assert.That(num2 >= bf1).IsEqualTo(num2 >= num1);
            await Assert.That(num2 == bf1).IsEqualTo(num2 == num1);
            await Assert.That(num2 != bf1).IsEqualTo(num2 != num1);
        }
    }

    [Test]
    public async Task Comparisons_Int64_ReturnCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = RandomHelper.GetRandomInt64();
            var num2 = RandomHelper.GetRandomInt64();
            var bf1 = (BigFraction)num1;
            await Assert.That(bf1 < num2).IsEqualTo(num1 < num2);
            await Assert.That(bf1 <= num2).IsEqualTo(num1 <= num2);
            await Assert.That(bf1 > num2).IsEqualTo(num1 > num2);
            await Assert.That(bf1 >= num2).IsEqualTo(num1 >= num2);
            await Assert.That(bf1 == num2).IsEqualTo(num1 == num2);
            await Assert.That(bf1 != num2).IsEqualTo(num1 != num2);

            await Assert.That(bf1.CompareTo(num2)).IsEqualTo(num1.CompareTo(num2));
            await Assert.That(-num1 == -bf1).IsTrue();
            await Assert.That(!(-num1 != -bf1)).IsTrue();

            await Assert.That(num2 < bf1).IsEqualTo(num2 < num1);
            await Assert.That(num2 <= bf1).IsEqualTo(num2 <= num1);
            await Assert.That(num2 > bf1).IsEqualTo(num2 > num1);
            await Assert.That(num2 >= bf1).IsEqualTo(num2 >= num1);
            await Assert.That(num2 == bf1).IsEqualTo(num2 == num1);
            await Assert.That(num2 != bf1).IsEqualTo(num2 != num1);
        }
    }

    [Test]
    public async Task Comparisons_BigInteger_ReturnCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = RandomHelper.GetRandomInt64();
            var num2 = (BigInteger)RandomHelper.GetRandomInt64();
            var bf1 = (BigFraction)num1;
            await Assert.That(bf1 < num2).IsEqualTo(num1 < num2);
            await Assert.That(bf1 <= num2).IsEqualTo(num1 <= num2);
            await Assert.That(bf1 > num2).IsEqualTo(num1 > num2);
            await Assert.That(bf1 >= num2).IsEqualTo(num1 >= num2);
            await Assert.That(bf1 == num2).IsEqualTo(num1 == num2);
            await Assert.That(bf1 != num2).IsEqualTo(num1 != num2);

            await Assert.That(bf1.CompareTo(num2)).IsEqualTo(((BigInteger)num1).CompareTo(num2));
            await Assert.That(-num1 == -bf1).IsTrue();
            await Assert.That(!(-num1 != -bf1)).IsTrue();

            await Assert.That(num2 < bf1).IsEqualTo(num2 < num1);
            await Assert.That(num2 <= bf1).IsEqualTo(num2 <= num1);
            await Assert.That(num2 > bf1).IsEqualTo(num2 > num1);
            await Assert.That(num2 >= bf1).IsEqualTo(num2 >= num1);
            await Assert.That(num2 == bf1).IsEqualTo(num2 == num1);
            await Assert.That(num2 != bf1).IsEqualTo(num2 != num1);
        }
    }

    [Test]
    public async Task Comparisons_BigFractions_ReturnCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = RandomHelper.GetRandomInt64();
            var num2 = RandomHelper.GetRandomInt64();
            var bf1 = (BigFraction)num1;
            var bf2 = (BigFraction)num2;
            await Assert.That(bf1 < bf2).IsEqualTo(num1 < num2);
            await Assert.That(bf1 <= bf2).IsEqualTo(num1 <= num2);
            await Assert.That(bf1 > bf2).IsEqualTo(num1 > num2);
            await Assert.That(bf1 >= bf2).IsEqualTo(num1 >= num2);
            await Assert.That(bf1 == bf2).IsEqualTo(num1 == num2);
            await Assert.That(bf1 != bf2).IsEqualTo(num1 != num2);

            await Assert.That(bf1.CompareTo(num2)).IsEqualTo(num1.CompareTo(num2));
            await Assert.That(-num1 == -bf1).IsTrue();
            await Assert.That(!(-num1 != -bf1)).IsTrue();

            await Assert.That(bf2 < bf1).IsEqualTo(num2 < num1);
            await Assert.That(bf2 <= bf1).IsEqualTo(num2 <= num1);
            await Assert.That(bf2 > bf1).IsEqualTo(num2 > num1);
            await Assert.That(bf2 >= bf1).IsEqualTo(num2 >= num1);
            await Assert.That(bf2 == bf1).IsEqualTo(num2 == num1);
            await Assert.That(bf2 != bf1).IsEqualTo(num2 != num1);
        }
    }
    [Test]
    public async Task Abs_BigFraction_ReturnsCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var bf1 = (BigFraction)num1;
            await Assert.That(Math.Abs(num1) == BigFraction.Abs(bf1)).IsTrue();
        }
    }
    [Test]
    public async Task Sign_BigFraction_ReturnsCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var bf1 = (BigFraction)num1;
            await Assert.That(bf1.Sign).IsEqualTo(Math.Sign(num1));
        }
    }
    [Test]
    public async Task UnaryPlus_BigFraction_ReturnsCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var bf1 = (BigFraction)num1;
            await Assert.That(bf1.Equals(+bf1)).IsTrue();
        }
    }
    [Test]
    public async Task UnaryMinus_BigFraction_ReturnsCorrectResults()
    {
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (long)RandomHelper.GetRandomInt32();
            var bf1 = (BigFraction)num1;
            await Assert.That(bf1.Equals(-(-bf1))).IsTrue();
            await Assert.That(bf1.Equals(-(0 - bf1))).IsTrue();
        }
    }

    [Test]
    [Arguments(int.MinValue)]
    [Arguments(int.MaxValue)]
    [Arguments(long.MinValue)]
    [Arguments(long.MaxValue)]
    [Arguments(0)]
    public async Task Operations_EdgeCases_ReturnCorrectResults(long val)
    {
        BigInteger x = RandomHelper.GetRandomInt64();
        BigInteger bigval = val;
        var f = (BigFraction)x;

        await Assert.That((f + val).Equals(x + bigval)).IsTrue();
        await Assert.That((f - val).Equals(x - bigval)).IsTrue();
        await Assert.That((f * val).Equals(x * bigval)).IsTrue();
    }

    [Test]
    public async Task Equal_ApproximateDouble_ReturnsCorrectResults()
    {
        var rnd = new Random();
        for (var x = 0; x < 100; ++x)
        {
            var num1 = (decimal)rnd.NextDouble();
            await Assert.That(((BigFraction)num1).ToApproximateDecimal()).IsEqualTo(num1);
        }
    }

    [Test]
    public async Task OrderBy_BigFraction_ReturnsCorrectResults()
    {
        var nums = new BigFraction[] { -1, (BigFraction)(-0.051), (BigFraction)(-0.05), BigFraction.Zero, (BigFraction)0.02, (BigFraction)0.05, BigFraction.Parse("12.34"), 30, 99 };
        var rnd = new Random();
        for (var a = 0; a < 100; ++a)
        {
            var sorted =
                nums
                .OrderBy(x => rnd.Next())
                .OrderBy(x => x)
                .ToList();
            for (var z = 0; z < nums.Length; ++z)
            {
                await Assert.That(nums[z] == sorted[z]).IsTrue();
            }
        }
    }

    [Test]
    public async Task AddBigInteger_PositivePositive_ReturnsCorrectResults()
    {
        BigFraction f = 0.01m;
        var f2 = f + (BigInteger)1;
        await Assert.That(f2.Numerator).IsEqualTo(101);
        await Assert.That(f2.Denominator).IsEqualTo(100);
        await Assert.That(f2.DecimalString).IsEqualTo("01");
        await Assert.That(f2.WholeNumber).IsEqualTo(1);
    }
    [Test]
    public async Task AddBigInteger_PositiveNegative_ReturnsCorrectResults()
    {
        BigFraction f = 0.01m;
        var f2 = f + (BigInteger)(-1);
        await Assert.That(f2.Numerator).IsEqualTo(-99);
        await Assert.That(f2.Denominator).IsEqualTo(100);
        await Assert.That(f2.DecimalString).IsEqualTo("99");
        await Assert.That(f2.WholeNumber).IsEqualTo(0);
    }
    [Test]
    public async Task AddBigInteger_NegativePositive_ReturnsCorrectResults()
    {
        BigFraction f = -0.01m;
        var f2 = f + (BigInteger)1;
        await Assert.That(f2.Numerator).IsEqualTo(99);
        await Assert.That(f2.Denominator).IsEqualTo(100);
        await Assert.That(f2.DecimalString).IsEqualTo("99");
        await Assert.That(f2.WholeNumber).IsEqualTo(0);
    }
    [Test]
    public async Task AddBigInteger_NegativeNegative_ReturnsCorrectResults()
    {
        BigFraction f = -0.01m;
        var f2 = f + (BigInteger)(-1);
        await Assert.That(f2.Numerator).IsEqualTo(-101);
        await Assert.That(f2.Denominator).IsEqualTo(100);
        await Assert.That(f2.DecimalString).IsEqualTo("01");
        await Assert.That(f2.WholeNumber).IsEqualTo(-1);
    }

    [Test]
    [Arguments("\0")]
    [Arguments("0\0")]
    [Arguments("\00")]
    [Arguments("\0-0.1")]
    [Arguments("-\00.1")]
    [Arguments("-0\0.1")]
    [Arguments("-0.\01")]
    [Arguments("-0.1\0")]
    public async Task ParseFails(string str) => Assert.Throws<FormatException>(() => BigFraction.Parse(str));

    [Test]
    [Arguments("\0")]
    [Arguments("0\0")]
    [Arguments("\00")]
    [Arguments("\0-0.1")]
    [Arguments("-\00.1")]
    [Arguments("-0\0.1")]
    [Arguments("-0.\01")]
    [Arguments("-0.1\0")]
    public async Task TryParseFails(string str) => await Assert.That(BigFraction.TryParse(str, out _)).IsFalse();

    [Test]
    [Arguments("\0")]
    [Arguments("0\0")]
    [Arguments("\00")]
    [Arguments("\0-0.1")]
    [Arguments("-\00.1")]
    [Arguments("-0\0.1")]
    [Arguments("-0.\01")]
    [Arguments("-0.1\0")]
    public async Task TryParseDefaultReturnsDefault(string str) => await Assert.That(BigFraction.TryParseDefault(str, 123) == 123).IsTrue();
}
