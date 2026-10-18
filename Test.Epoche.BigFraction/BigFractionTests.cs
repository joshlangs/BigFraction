using System.Numerics;

namespace Epoche;

public class BigFractionTests
{
    static BigFraction BF_Zero => BigFraction.Zero;
    static BigFraction BF_ZeroPointNine => BigFraction.Parse("0.9");
    static BigFraction BF_One => 1;
    static BigFraction BF_OnePointOne => BigFraction.Parse("1.1");
    static BigFraction BF_Two => 2;
    static BigFraction BF_Three => 3;
    static BigFraction BF_MinusZeroPointNine => BigFraction.Parse("-0.9");
    static BigFraction BF_MinusOne => -1;
    static BigFraction BF_MinusOnePointOne => BigFraction.Parse("-1.1");
    static BigFraction BF_MinusTwo => -2;
    static BigFraction BF_MinusThree => -3;

    static BigInteger BI_Zero => BigInteger.Zero;
    static BigInteger BI_One => 1;
    static BigInteger BI_Two => 2;
    static BigInteger BI_Three => 3;
    static BigInteger BI_MinusOne => -1;
    static BigInteger BI_MinusTwo => -2;
    static BigInteger BI_MinusThree => -3;

    static long I64_One => 1;
    static long I64_Two => 2;
    static long I64_MinusOne => -1;
    static long I64_MinusTwo => -2;
    static long I64_MinusThree => -3;

    static int I32_One => 1;
    static int I32_Two => 2;
    static int I32_Three => 3;
    static int I32_MinusOne => -1;
    static int I32_MinusTwo => -2;

    public static IEnumerable<object[]> InvalidStrings => new[]
    {
        "",
        " ",
        ".",
        "-",
        "0.",
        "1.",
        "1.2.3",
        "a",
        "0a",
        "a0",
        "0.2.",
        "0..2",
        "1..2",
        "01,33",
        " 0.2",
        " 0.2 ",
        "0.2 ",
        "0.2z",
        "z0.2",
        "0z.2",
        "0.z2",
        "0.-1",
    }.Select(x => new object[] { x });

    /// <summary>
    /// These are normalized.  In other words, 000.000 -> 0.  -010.10 -> -10.1
    /// </summary>
    public static IEnumerable<object[]> ValidMinimalStrings => new[]
    {
        "0",
        "1",
        "-1",
        "10",
        "-10",
        "109",
        "-109",
        "0.1",
        "-0.1",
        "0.01",
        "-0.01",
        "5.01",
        "-5.01",
        "50.01",
        "-50.01",
        "1234.987605",
        "-1234.987605",
        "0.0203405",
        "-0.0203405",
        "1.0203405",
        "-1.0203405"
    }.Select(x => new object[] { x });

    public static IEnumerable<object[]> ValidStringNumeratorDenominators = new[]
    {
        ("0", 0, 1),
        ("0.0", 0, 1),
        ("000000000000000000000.000000000000000000000", 0, 1),
        (".0", 0, 1),
        (".001", 1, 1000),
        ("1", 1, 1),
        ("1.0", 1, 1),
        ("2", 2, 1),
        ("10", 10, 1),
        ("01", 1, 1),
        ("001", 1, 1),
        ("001010", 1010, 1),
        ("0.1", 1, 10),
        ("1.1", 11, 10),
        ("2.1", 21, 10),
        ("0002.1000", 21, 10),
        (".1000", 1, 10),
        ("1000.1000", 10001, 10),
        ("12345678.90123456789", 1234567890123456789, 100000000000),
        ("0000000000000000000000000000000000000000000000000000000000000000000012345678.9012345678900000000000000000000000000000000000000000000000000000000000000000000", 1234567890123456789, 100000000000),
        ("-0", 0, 1),
        ("-0.0", 0, 1),
        ("-000000000000000000000.000000000000000000000", 0, 1),
        ("-.0", 0, 1),
        ("-.001", -1, 1000),
        ("-1", -1, 1),
        ("-1.0", -1, 1),
        ("-2", -2, 1),
        ("-10", -10, 1),
        ("-01", -1, 1),
        ("-001", -1, 1),
        ("-001010", -1010, 1),
        ("-0.1", -1, 10),
        ("-1.1", -11, 10),
        ("-2.1", -21, 10),
        ("-0002.1000", -21, 10),
        ("-.1000", -1, 10),
        ("-1000.1000", -10001, 10),
        ("-12345678.90123456789", -1234567890123456789, 100000000000),
        ("-0000000000000000000000000000000000000000000000000000000000000000000012345678.9012345678900000000000000000000000000000000000000000000000000000000000000000000", -1234567890123456789, 100000000000)
    }.Select(x => new object[] { x.Item1, x.Item2, x.Item3 });

    [Test]
    [Arguments(typeof(IEquatable<BigFraction>))]
    [Arguments(typeof(IEquatable<BigInteger>))]
    [Arguments(typeof(IEquatable<long>))]
    [Arguments(typeof(IEquatable<int>))]
    [Arguments(typeof(IComparable<BigFraction>))]
    [Arguments(typeof(IComparable<BigInteger>))]
    [Arguments(typeof(IComparable<long>))]
    [Arguments(typeof(IComparable<int>))]
    public async Task BigFraction_ImplementsExpectedInterfaces(Type interfaceType) => await Assert.That(typeof(BigFraction).GetInterfaces()).Contains(interfaceType);

    [Test]
    public async Task Zero_IsZero() => await Assert.That(BigFraction.Zero.IsZero).IsTrue();

    [Test]
    public async Task Parse_Null_ThrowsArgumentNullException() => Assert.Throws<ArgumentNullException>(() => BigFraction.Parse(null!));

    [Test]
    [MethodDataSource(nameof(InvalidStrings))]
    public async Task Parse_Invalid_ThrowsFormatException(string s) => Assert.Throws<FormatException>(() => BigFraction.Parse(s));

    [Test]
    public async Task TryParse_Null_ReturnsFalse() => await Assert.That(BigFraction.TryParse(null!, out _)).IsFalse();

    [Test]
    [MethodDataSource(nameof(InvalidStrings))]
    public async Task TryParse_Invalid_ReturnsFalse(string s) => await Assert.That(BigFraction.TryParse(s, out _)).IsFalse();


    [Test]
    [MethodDataSource(nameof(InvalidStrings))]
    public async Task TryParseDefault_Invalid_ReturnsZero(string s) => await Assert.That(BigFraction.TryParseDefault(s).IsZero).IsTrue();

    [Test]
    [MethodDataSource(nameof(InvalidStrings))]
    public async Task TryParseDefault_Invalid_ReturnsDefault(string s) => await Assert.That(BigFraction.TryParseDefault(s, 1) == 1).IsTrue();

    [Test]
    [MethodDataSource(nameof(ValidMinimalStrings))]
    public async Task Parse_ValidMinimalStrings_ToStringYieldsSameString(string s) => await Assert.That(BigFraction.Parse(s).ToString()).IsEqualTo(s);

    [Test]
    public async Task ToString_Negative_Throws() => Assert.Throws<ArgumentOutOfRangeException>(() => BigFraction.Zero.ToString(-1));

    [Test]
    [MethodDataSource(nameof(ValidMinimalStrings))]
    public async Task Parse_ValidMinimalStrings_ToStringYieldsSameString_MaxLength(string s) => await Assert.That(BigFraction.Parse(s).ToString(int.MaxValue)).IsEqualTo(s);

    [Test]
    [MethodDataSource(nameof(ValidMinimalStrings))]
    public async Task Parse_ValidMinimalStrings_ToStringYieldsWhole_0(string s) => await Assert.That(BigFraction.Parse(s).ToString(0)).IsEqualTo(s.Split('.')[0].Replace("-0", "0"));

    [Test]
    [MethodDataSource(nameof(ValidMinimalStrings))]
    public async Task Parse_ValidMinimalStrings_ToStringMatchesDecimals(string s)
    {
        var parts = s.Split('.');
        if (parts.Length == 1)
        {
            return;
        }
        var declen = parts[1].Length;
        for (var x = 0; x <= declen; ++x)
        {
            var trunc = BigFraction.Parse(s).ToString(x);
            var test = $"{parts[0]}.{parts[1][..x]}0";
            await Assert.That(trunc).IsEqualTo(BigFraction.Parse(test).ToString());
        }
    }

    [Test]
    public async Task Equals_SameBigFraction_ReturnsTrue()
    {
        var f = (new Random().NextDouble() * 100 - 50).ToString();
        await Assert.That(BigFraction.Parse(f).Equals(BigFraction.Parse(f))).IsTrue();
    }
    [Test]
    public async Task Equals_DifferentBigFraction_ReturnsFalse()
    {
        var f = (new Random().NextDouble() * 100 - 50).ToString();
        await Assert.That(BigFraction.Parse(f).Equals(BigFraction.Parse(f) + 1)).IsFalse();
    }
    [Test]
    public async Task Equals_SameInBigFraction_ReturnsTrue()
    {
        var f = (new Random().NextDouble() * 100 - 50).ToString();
        var f2 = BigFraction.Parse(f);
        await Assert.That(BigFraction.Parse(f).Equals(in f2)).IsTrue();
    }
    [Test]
    public async Task Equals_DifferentInBigFraction_ReturnsFalse()
    {
        var f = (new Random().NextDouble() * 100 - 50).ToString();
        var f2 = BigFraction.Parse(f) + 1;
        await Assert.That(BigFraction.Parse(f).Equals(in f2)).IsFalse();
    }
    [Test]
    public async Task Equals_SameBigInteger_ReturnsTrue()
    {
        var f = RandomHelper.GetRandomInt64();
        await Assert.That(((BigFraction)f).Equals((BigInteger)f)).IsTrue();
    }
    [Test]
    public async Task Equals_DifferentBigInteger_ReturnsFalse()
    {
        var f = RandomHelper.GetRandomInt64();
        await Assert.That(((BigFraction)f).Equals((BigInteger)f + 1)).IsFalse();
    }
    [Test]
    public async Task Equals_SameInt64_ReturnsTrue()
    {
        var f = RandomHelper.GetRandomInt64();
        await Assert.That(((BigFraction)f).Equals(f)).IsTrue();
    }
    [Test]
    public async Task Equals_DifferentInt64_ReturnsFalse()
    {
        var f = RandomHelper.GetRandomInt64();
        await Assert.That(((BigFraction)f).Equals(f + 1)).IsFalse();
    }
    [Test]
    public async Task Equals_SameInt32_ReturnsTrue()
    {
        var f = RandomHelper.GetRandomInt32();
        await Assert.That(((BigFraction)f).Equals(f)).IsTrue();
    }
    [Test]
    public async Task Equals_DifferentInt32_ReturnsFalse()
    {
        var f = RandomHelper.GetRandomInt32();
        await Assert.That(((BigFraction)f).Equals(f + 1)).IsFalse();
    }
    [Test]
    public async Task GetHashCode_DifferentValues_DifferentCode() => await Assert.That(BF_MinusOne.GetHashCode()).IsNotEqualTo(BF_One.GetHashCode());
    [Test]
    public async Task GetHashCode_SameValues_SameCode() => await Assert.That(BF_Two.GetHashCode()).IsEqualTo(BF_Two.GetHashCode());

    [Test]
    public async Task CompareTo_LargerBigFraction_ReturnsMinus1() => await Assert.That(BF_One.CompareTo(BF_OnePointOne)).IsEqualTo(-1);
    [Test]
    public async Task CompareTo_EqualBigFraction_Returns0() => await Assert.That(BF_OnePointOne.CompareTo(BF_OnePointOne)).IsEqualTo(0);
    [Test]
    public async Task CompareTo_SmallerBigFraction_Returns1() => await Assert.That(BF_One.CompareTo(BF_ZeroPointNine)).IsEqualTo(1);
    [Test]
    public async Task CompareTo_NegativeLargerBigFraction_ReturnsMinus1() => await Assert.That(BF_MinusOne.CompareTo(BF_MinusZeroPointNine)).IsEqualTo(-1);
    [Test]
    public async Task CompareTo_NegativeEqualBigFraction_Returns0() => await Assert.That((BF_MinusOnePointOne).CompareTo(BF_MinusOnePointOne)).IsEqualTo(0);
    [Test]
    public async Task CompareTo_NegativeSmallerBigFraction_Returns1() => await Assert.That(BF_MinusOne.CompareTo(BF_MinusOnePointOne)).IsEqualTo(1);

    [Test]
    public async Task CompareTo_LargerBigInteger_ReturnsMinus1() => await Assert.That(BF_One.CompareTo(BI_Two)).IsEqualTo(-1);
    [Test]
    public async Task CompareTo_EqualBigInteger_Returns0() => await Assert.That(BF_One.CompareTo(BI_One)).IsEqualTo(0);
    [Test]
    public async Task CompareTo_SmallerBigInteger_Returns1() => await Assert.That(BF_OnePointOne.CompareTo(BI_One)).IsEqualTo(1);
    [Test]
    public async Task CompareTo_NegativeLargerBigInteger_ReturnsMinus1() => await Assert.That(BF_MinusTwo.CompareTo(BI_MinusOne)).IsEqualTo(-1);
    [Test]
    public async Task CompareTo_NegativeEqualBigInteger_Returns0() => await Assert.That(BF_MinusOne.CompareTo(BI_MinusOne)).IsEqualTo(0);
    [Test]
    public async Task CompareTo_NegativeSmallerBigInteger_Returns1() => await Assert.That(BF_MinusOne.CompareTo(BI_MinusTwo)).IsEqualTo(1);

    [Test]
    public async Task CompareTo_LargerInt64_ReturnsMinus1() => await Assert.That(BF_One.CompareTo(I64_Two)).IsEqualTo(-1);
    [Test]
    public async Task CompareTo_EqualInt64_Returns0() => await Assert.That(BF_One.CompareTo(I64_One)).IsEqualTo(0);
    [Test]
    public async Task CompareTo_SmallerInt64_Returns1() => await Assert.That(BF_OnePointOne.CompareTo(I64_One)).IsEqualTo(1);
    [Test]
    public async Task CompareTo_NegativeLargerInt64_ReturnsMinus1() => await Assert.That(BF_MinusTwo.CompareTo(I64_MinusOne)).IsEqualTo(-1);
    [Test]
    public async Task CompareTo_NegativeEqualInt64_Returns0() => await Assert.That(BF_MinusOne.CompareTo(I64_MinusOne)).IsEqualTo(0);
    [Test]
    public async Task CompareTo_NegativeSmallerInt64_Returns1() => await Assert.That(BF_MinusOne.CompareTo(I64_MinusTwo)).IsEqualTo(1);

    [Test]
    public async Task CompareTo_LargerInt32_ReturnsMinus1() => await Assert.That(BF_One.CompareTo(I32_Two)).IsEqualTo(-1);
    [Test]
    public async Task CompareTo_EqualInt32_Returns0() => await Assert.That(BF_One.CompareTo(I32_One)).IsEqualTo(0);
    [Test]
    public async Task CompareTo_SmallerInt32_Returns1() => await Assert.That(BF_OnePointOne.CompareTo(I32_One)).IsEqualTo(1);
    [Test]
    public async Task CompareTo_NegativeLargerInt32_ReturnsMinus1() => await Assert.That(BF_MinusTwo.CompareTo(I32_MinusOne)).IsEqualTo(-1);
    [Test]
    public async Task CompareTo_NegativeEqualInt32_Returns0() => await Assert.That(BF_MinusOne.CompareTo(I32_MinusOne)).IsEqualTo(0);
    [Test]
    public async Task CompareTo_NegativeSmallerInt32_Returns1() => await Assert.That(BF_MinusOne.CompareTo(I32_MinusTwo)).IsEqualTo(1);

    [Test]
    public async Task IsZero_0_IsTrue() => await Assert.That(((BigFraction)0).IsZero).IsTrue();
    [Test]
    public async Task IsZero_Positive_IsFalse() => await Assert.That(BF_ZeroPointNine.IsZero).IsFalse();
    [Test]
    public async Task IsZero_Negative_IsFalse() => await Assert.That(BF_MinusZeroPointNine.IsZero).IsFalse();

    [Test]
    public async Task Sign_0_Is0() => await Assert.That(((BigFraction)0).Sign).IsEqualTo(0);
    [Test]
    public async Task Sign_Positive_Is1() => await Assert.That(BF_ZeroPointNine.Sign).IsEqualTo(1);
    [Test]
    public async Task Sign_Negative_IsMinus1() => await Assert.That(BF_MinusZeroPointNine.Sign).IsEqualTo(-1);

    [Test]
    public async Task Cast_Int32_ReturnsSameValue()
    {
        var f = RandomHelper.GetRandomInt32();
        await Assert.That(((BigFraction)f).Equals(f)).IsTrue();
    }
    [Test]
    public async Task Cast_Int64_ReturnsSameValue()
    {
        var f = RandomHelper.GetRandomInt64();
        await Assert.That(((BigFraction)f).Equals(f)).IsTrue();
    }
    [Test]
    public async Task Cast_Decimal_ReturnsSameValue()
    {
        var f = decimal.Round((decimal)(new Random().NextDouble() * 30 + 15), 6);
        await Assert.That(((BigFraction)f).Equals(f)).IsTrue();
    }
    [Test]
    public async Task Cast_Double_ReturnsSameValue()
    {
        var f = (double)RandomHelper.GetRandomInt32();
        await Assert.That(((BigFraction)f).ToString()).IsEqualTo(f.ToString());
    }
    [Test]
    public async Task Cast_BigInteger_ReturnsSameValue()
    {
        var f = (BigInteger)RandomHelper.GetRandomInt64();
        await Assert.That(((BigFraction)f).Equals(f)).IsTrue();
    }

    [Test]
    public async Task Equals_SameBigFractionObject_ReturnsTrue() => await Assert.That(BF_Two.Equals((object)BF_Two)).IsTrue();
    [Test]
    public async Task Equals_DifferentBigFractionObject_ReturnsFalse() => await Assert.That(BF_Two.Equals((object)(BF_Three))).IsFalse();
    [Test]
    public async Task Equals_SameBigIntegerObject_ReturnsTrue() => await Assert.That(BF_Two.Equals((object)BI_Two)).IsTrue();
    [Test]
    public async Task Equals_DifferentBigIntegerObject_ReturnsFalse() => await Assert.That(BF_Two.Equals((object)BI_One)).IsFalse();
    [Test]
    public async Task Equals_SameInt64Object_ReturnsTrue() => await Assert.That(BF_Two.Equals((object)I64_Two)).IsTrue();
    [Test]
    public async Task Equals_DifferentInt64Object_ReturnsFalse() => await Assert.That(BF_Two.Equals((object)I64_One)).IsFalse();
    [Test]
    public async Task Equals_SameInt32Object_ReturnsTrue() => await Assert.That(BF_Two.Equals((object)I32_Two)).IsTrue();
    [Test]
    public async Task Equals_DifferentInt32Object_ReturnsFalse() => await Assert.That(BF_Two.Equals((object)I32_Three)).IsFalse();
    [Test]
    public async Task Equals_Object_ReturnsFalse() => await Assert.That(BF_Two.Equals(new object())).IsFalse();


    [Test]
    public async Task OpEqualsEquals_SameBigFraction_ReturnsTrue() => await Assert.That(BF_MinusTwo == BF_MinusTwo).IsTrue();
    [Test]
    public async Task OpEqualsEquals_DifferentBigFraction_ReturnsFalse() => await Assert.That(BF_MinusTwo == BF_MinusThree).IsFalse();
    [Test]
    public async Task OpNotEquals_SameBigFraction_ReturnsFalse() => await Assert.That(BF_MinusTwo != BF_MinusTwo).IsFalse();
    [Test]
    public async Task OpNotEquals_DifferentBigFraction_ReturnsTrue() => await Assert.That(BF_MinusTwo != BF_MinusThree).IsTrue();

    [Test]
    public async Task OpEqualsEquals_SameBigInteger_ReturnsTrue() => await Assert.That(BF_MinusTwo == BI_MinusTwo).IsTrue();
    [Test]
    public async Task OpEqualsEquals_DifferentBigInteger_ReturnsFalse() => await Assert.That(BF_MinusTwo == BI_MinusThree).IsFalse();
    [Test]
    public async Task OpNotEquals_SameBigInteger_ReturnsFalse() => await Assert.That(BF_MinusTwo != BI_MinusTwo).IsFalse();
    [Test]
    public async Task OpNotEquals_DifferentBigInteger_ReturnsTrue() => await Assert.That(BF_MinusTwo != BI_MinusThree).IsTrue();
    [Test]
    public async Task OpEqualsEquals_FlippedSameBigInteger_ReturnsTrue() => await Assert.That(BI_MinusTwo == BF_MinusTwo).IsTrue();
    [Test]
    public async Task OpEqualsEquals_FlippedDifferentBigInteger_ReturnsFalse() => await Assert.That(BI_MinusTwo == BF_MinusThree).IsFalse();
    [Test]
    public async Task OpNotEquals_FlippedSameBigInteger_ReturnsFalse() => await Assert.That(BI_MinusTwo != BF_MinusTwo).IsFalse();
    [Test]
    public async Task OpNotEquals_FlippedDifferentBigInteger_ReturnsTrue() => await Assert.That(BI_MinusTwo != BF_MinusThree).IsTrue();

    [Test]
    public async Task OpEqualsEquals_SameInt64_ReturnsTrue() => await Assert.That(BF_MinusTwo == I64_MinusTwo).IsTrue();
    [Test]
    public async Task OpEqualsEquals_DifferentInt64_ReturnsFalse() => await Assert.That(BF_MinusTwo == I64_MinusThree).IsFalse();
    [Test]
    public async Task OpNotEquals_SameInt64_ReturnsFalse() => await Assert.That(BF_MinusTwo != I64_MinusTwo).IsFalse();
    [Test]
    public async Task OpNotEquals_DifferentInt64_ReturnsTrue() => await Assert.That(BF_MinusTwo != I64_MinusThree).IsTrue();
    [Test]
    public async Task OpEqualsEquals_FlippedSameInt64_ReturnsTrue() => await Assert.That(I64_MinusTwo == BF_MinusTwo).IsTrue();
    [Test]
    public async Task OpEqualsEquals_FlippedDifferentInt64_ReturnsFalse() => await Assert.That(I64_MinusTwo == BF_MinusThree).IsFalse();
    [Test]
    public async Task OpNotEquals_FlippedSameInt64_ReturnsFalse() => await Assert.That(I64_MinusTwo != BF_MinusTwo).IsFalse();
    [Test]
    public async Task OpNotEquals_FlippedDifferentInt64_ReturnsTrue() => await Assert.That(I64_MinusTwo != BF_MinusThree).IsTrue();

    [Test]
    public async Task OpGreater_SameBigFraction_ReturnsFalse() => await Assert.That(BF_Two > BF_Two).IsFalse();
    [Test]
    public async Task OpGreater_BiggerBigFraction_ReturnsFalse() => await Assert.That(BF_Two > BF_Three).IsFalse();
    [Test]
    public async Task OpGreater_SmallerBigFraction_ReturnsTrue() => await Assert.That(BF_Two > BF_One).IsTrue();
    [Test]
    public async Task OpGreaterEqual_SameBigFraction_ReturnsTrue() => await Assert.That(BF_Two >= BF_Two).IsTrue();
    [Test]
    public async Task OpGreaterEqual_BiggerBigFraction_ReturnsFalse() => await Assert.That(BF_Two >= BF_Three).IsFalse();
    [Test]
    public async Task OpGreaterEqual_SmallerBigFraction_ReturnsTrue() => await Assert.That(BF_Two >= BF_One).IsTrue();

    [Test]
    public async Task OpLess_SameBigFraction_ReturnsFalse() => await Assert.That(BF_Two < BF_Two).IsFalse();
    [Test]
    public async Task OpLess_BiggerBigFraction_ReturnsTrue() => await Assert.That(BF_Two < BF_Three).IsTrue();
    [Test]
    public async Task OpLess_SmallerBigFraction_ReturnsFalse() => await Assert.That(BF_Two < BF_One).IsFalse();
    [Test]
    public async Task OpLessEqual_SameBigFraction_ReturnsTrue() => await Assert.That(BF_Two <= BF_Two).IsTrue();
    [Test]
    public async Task OpLessEqual_BiggerBigFraction_ReturnsTrue() => await Assert.That(BF_Two <= BF_Three).IsTrue();
    [Test]
    public async Task OpLessEqual_SmallerBigFraction_ReturnsFalse() => await Assert.That(BF_Two <= BF_One).IsFalse();

    [Test]
    public async Task OpGreater_SameBigInteger_ReturnsFalse() => await Assert.That(BF_Two > BI_Two).IsFalse();
    [Test]
    public async Task OpGreater_BiggerBigInteger_ReturnsFalse() => await Assert.That(BF_Two > BI_Three).IsFalse();
    [Test]
    public async Task OpGreater_SmallerBigInteger_ReturnsTrue() => await Assert.That(BF_Two > BI_One).IsTrue();
    [Test]
    public async Task OpGreaterEqual_SameBigInteger_ReturnsTrue() => await Assert.That(BF_Two >= BI_Two).IsTrue();
    [Test]
    public async Task OpGreaterEqual_BiggerBigInteger_ReturnsFalse() => await Assert.That(BF_Two >= BI_Three).IsFalse();
    [Test]
    public async Task OpGreaterEqual_SmallerBigInteger_ReturnsTrue() => await Assert.That(BF_Two >= BI_One).IsTrue();

    [Test]
    public async Task OpLess_SameBigInteger_ReturnsFalse() => await Assert.That(BF_Two < BI_Two).IsFalse();
    [Test]
    public async Task OpLess_BiggerBigInteger_ReturnsTrue() => await Assert.That(BF_Two < BI_Three).IsTrue();
    [Test]
    public async Task OpLess_SmallerBigInteger_ReturnsFalse() => await Assert.That(BF_Two < BI_One).IsFalse();
    [Test]
    public async Task OpLessEqual_SameBigInteger_ReturnsTrue() => await Assert.That(BF_Two <= BI_Two).IsTrue();
    [Test]
    public async Task OpLessEqual_BiggerBigInteger_ReturnsTrue() => await Assert.That(BF_Two <= BI_Three).IsTrue();
    [Test]
    public async Task OpLessEqual_SmallerBigInteger_ReturnsFalse() => await Assert.That(BF_Two <= BI_One).IsFalse();

    [Test]
    public async Task OpGreater_FlippedSameBigInteger_ReturnsFalse() => await Assert.That(BI_Two > BF_Two).IsFalse();
    [Test]
    public async Task OpGreater_FlippedBiggerBigInteger_ReturnsFalse() => await Assert.That(BI_Two > BF_Three).IsFalse();
    [Test]
    public async Task OpGreater_FlippedSmallerBigInteger_ReturnsTrue() => await Assert.That(BI_Two > BF_One).IsTrue();
    [Test]
    public async Task OpGreaterEqual_FlippedSameBigInteger_ReturnsTrue() => await Assert.That(BI_Two >= BF_Two).IsTrue();
    [Test]
    public async Task OpGreaterEqual_FlippedBiggerBigInteger_ReturnsFalse() => await Assert.That(BI_Two >= BF_Three).IsFalse();
    [Test]
    public async Task OpGreaterEqual_FlippedSmallerBigInteger_ReturnsTrue() => await Assert.That(BI_Two >= BF_One).IsTrue();

    [Test]
    public async Task OpLess_FlippedSameBigInteger_ReturnsFalse() => await Assert.That(BI_Two < BF_Two).IsFalse();
    [Test]
    public async Task OpLess_FlippedBiggerBigInteger_ReturnsTrue() => await Assert.That(BI_Two < BF_Three).IsTrue();
    [Test]
    public async Task OpLess_FlippedSmallerBigInteger_ReturnsFalse() => await Assert.That(BI_Two < BF_One).IsFalse();
    [Test]
    public async Task OpLessEqual_FlippedSameBigInteger_ReturnsTrue() => await Assert.That(BI_Two <= BF_Two).IsTrue();
    [Test]
    public async Task OpLessEqual_FlippedBiggerBigInteger_ReturnsTrue() => await Assert.That(BI_Two <= BF_Three).IsTrue();
    [Test]
    public async Task OpLessEqual_FlippedSmallerBigInteger_ReturnsFalse() => await Assert.That(BI_Two <= BF_One).IsFalse();

    [Test]
    public async Task OpGreater_FlippedSameInt64_ReturnsFalse() => await Assert.That(I64_Two > BF_Two).IsFalse();
    [Test]
    public async Task OpGreater_FlippedBiggerInt64_ReturnsFalse() => await Assert.That(I64_Two > BF_Three).IsFalse();
    [Test]
    public async Task OpGreater_FlippedSmallerInt64_ReturnsTrue() => await Assert.That(I64_Two > BF_One).IsTrue();
    [Test]
    public async Task OpGreaterEqual_FlippedSameInt64_ReturnsTrue() => await Assert.That(I64_Two >= BF_Two).IsTrue();
    [Test]
    public async Task OpGreaterEqual_FlippedBiggerInt64_ReturnsFalse() => await Assert.That(I64_Two >= BF_Three).IsFalse();
    [Test]
    public async Task OpGreaterEqual_FlippedSmallerInt64_ReturnsTrue() => await Assert.That(I64_Two >= BF_One).IsTrue();

    [Test]
    public async Task OpLess_FlippedSameInt64_ReturnsFalse() => await Assert.That(I64_Two < BF_Two).IsFalse();
    [Test]
    public async Task OpLess_FlippedBiggerInt64_ReturnsTrue() => await Assert.That(I64_Two < BF_Three).IsTrue();
    [Test]
    public async Task OpLess_FlippedSmallerInt64_ReturnsFalse() => await Assert.That(I64_Two < BF_One).IsFalse();
    [Test]
    public async Task OpLessEqual_FlippedSameInt64_ReturnsTrue() => await Assert.That(I64_Two <= BF_Two).IsTrue();
    [Test]
    public async Task OpLessEqual_FlippedBiggerInt64_ReturnsTrue() => await Assert.That(I64_Two <= BF_Three).IsTrue();
    [Test]
    public async Task OpLessEqual_FlippedSmallerInt64_ReturnsFalse() => await Assert.That(I64_Two <= BF_One).IsFalse();

    [Test]
    public async Task OpAdd_BigFraction_ReturnsCorrectResult() => await Assert.That((BF_One + BF_Two) == BF_Three).IsTrue();
    [Test]
    public async Task OpAdd_PlusZero_ReturnsSame() => await Assert.That((BF_One + BF_Zero) == BF_One).IsTrue();
    [Test]
    public async Task OpAdd_ZeroPlus_ReturnsSame() => await Assert.That((BF_Zero + BF_One) == BF_One).IsTrue();
    [Test]
    public async Task OpAdd_BigInteger_ReturnsCorrectResult() => await Assert.That((BF_One + BI_Two) == BF_Three).IsTrue();
    [Test]
    public async Task OpAdd_FlippedBigInteger_ReturnsCorrectResult() => await Assert.That((BI_One + BF_Two) == BF_Three).IsTrue();
    [Test]
    public async Task OpAdd_Int64_ReturnsCorrectResult() => await Assert.That((BF_One + I64_Two) == BF_Three).IsTrue();
    [Test]
    public async Task OpAdd_FlippedInt64_ReturnsCorrectResult() => await Assert.That((I64_One + BF_Two) == BF_Three).IsTrue();


    [Test]
    public async Task OpSubtract_BigFraction_ReturnsCorrectResult() => await Assert.That((BF_One - BF_Two) == BF_MinusOne).IsTrue();
    [Test]
    public async Task OpSubtract_MinusZero_ReturnsSame() => await Assert.That((BF_One - BF_Zero) == BF_One).IsTrue();
    [Test]
    public async Task OpSubtract_BigInteger_ReturnsCorrectResult() => await Assert.That((BF_One - BI_Two) == BF_MinusOne).IsTrue();
    [Test]
    public async Task OpSubtract_FlippedBigInteger_ReturnsCorrectResult() => await Assert.That((BI_One - BF_Two) == BF_MinusOne).IsTrue();
    [Test]
    public async Task OpSubtract_Int64_ReturnsCorrectResult() => await Assert.That((BF_One - I64_Two) == BF_MinusOne).IsTrue();
    [Test]
    public async Task OpSubtract_FlippedInt64_ReturnsCorrectResult() => await Assert.That((I64_One - BF_Two) == BF_MinusOne).IsTrue();


    [Test]
    public async Task OpUnaryMinus_BigFraction_ReturnsCorrectResult() => await Assert.That(-BF_ZeroPointNine == BF_MinusZeroPointNine).IsTrue();
    [Test]
    public async Task OpUnaryPlus_BigFraction_ReturnsCorrectResult() => await Assert.That(+BF_MinusZeroPointNine == BF_MinusZeroPointNine).IsTrue();

    [Test]
    public async Task OpMultiply_BigFraction_ReturnsCorrectResult() => await Assert.That((BF_MinusOnePointOne * BF_MinusOne) == BF_OnePointOne).IsTrue();
    [Test]
    public async Task OpMultiply_Zero_ReturnsZero() => await Assert.That((BF_MinusOnePointOne * BF_Zero).IsZero).IsTrue();
    [Test]
    public async Task OpMultiply_BigInteger_ReturnsCorrectResult() => await Assert.That((BF_MinusOnePointOne * BI_MinusOne) == BF_OnePointOne).IsTrue();
    [Test]
    public async Task OpMultiply_FlippedBigInteger_ReturnsCorrectResult() => await Assert.That((BI_MinusOne * BF_MinusOnePointOne) == BF_OnePointOne).IsTrue();

    [Test]
    public async Task Abs_Positive_ReturnsSame() => await Assert.That(BigFraction.Abs(BF_ZeroPointNine) == BF_ZeroPointNine).IsTrue();
    [Test]
    public async Task Abs_Negative_ReturnsPositive() => await Assert.That(BigFraction.Abs(BF_MinusZeroPointNine) == BF_ZeroPointNine).IsTrue();
    [Test]
    public async Task Abs_Zero_ReturnsZero() => await Assert.That(BigFraction.Abs(BF_Zero).IsZero).IsTrue();

    [Test]
    public async Task DividePow10_BigIntegerNegativePower_ThrowsArgumentOutOfRangeException() => Assert.Throws<ArgumentOutOfRangeException>(() => BigFraction.DividePow10(BI_MinusThree, -1));
    [Test]
    public async Task DividePow10_BigIntegerPower0_ReturnsSame() => await Assert.That(BigFraction.DividePow10(BI_MinusThree, 0) == BF_MinusThree).IsTrue();
    [Test]
    public async Task DividePow10_ZeroPower1_ReturnsZero() => await Assert.That(BigFraction.DividePow10(BI_Zero, 0).IsZero).IsTrue();
    [Test]
    public async Task DividePow10_BigIntegerPower1_ReturnsCorrectResult() => await Assert.That(BigFraction.DividePow10(BI_MinusThree, 1) == BigFraction.Parse("-0.3")).IsTrue();

    [Test]
    public async Task DividePow10_Negative_ThrowsArgumentOutOfRangeException() => Assert.Throws<ArgumentOutOfRangeException>(() => BF_One.DividePow10(-1));
    [Test]
    public async Task DividePow10_Power0_ReturnsSame() => await Assert.That(BF_MinusZeroPointNine.DividePow10(0) == BF_MinusZeroPointNine).IsTrue();
    [Test]
    public async Task DividePow10_Power1_ReturnsCorrectResult() => await Assert.That(BF_MinusZeroPointNine.DividePow10(1) == BigFraction.Parse("-0.09")).IsTrue();

    [Test]
    public async Task ToApproximateDecimal_ReturnsCorrectResult() => await Assert.That(decimal.Parse(BF_MinusZeroPointNine.ToString())).IsEqualTo(BF_MinusZeroPointNine.ToApproximateDecimal());
    [Test]
    public async Task ToApproximateDouble_ReturnsCorrectResult() => await Assert.That(double.Parse(BF_MinusZeroPointNine.ToString())).IsEqualTo(BF_MinusZeroPointNine.ToApproximateDouble());

#pragma warning disable xUnit1026 // Theory methods should use all of their parameters
#pragma warning disable IDE0060 // Remove unused parameter
    [Test]
    [MethodDataSource(nameof(ValidStringNumeratorDenominators))]
    public async Task CtorParse_TestCases_SetCorrectNumerator(string str, long numerator, long denominator) => await Assert.That(BigFraction.Parse(str).Numerator).IsEqualTo(numerator);
    [Test]
    [MethodDataSource(nameof(ValidStringNumeratorDenominators))]
    public async Task CtorParse_TestCases_SetCorrectDenominator(string str, long numerator, long denominator) => await Assert.That(BigFraction.Parse(str).Denominator).IsEqualTo(denominator);
    [Test]
    [MethodDataSource(nameof(ValidStringNumeratorDenominators))]
    public async Task CtorParse_TestCases_SetCorrectWholeNumber(string str, long numerator, long denominator) => await Assert.That(BigFraction.Parse(str).WholeNumber).IsEqualTo((str.StartsWith('-') ? -1 : 1) * BigInteger.Parse("0" + str.TrimStart('-').Split('.')[0]));
    [Test]
    [MethodDataSource(nameof(ValidStringNumeratorDenominators))]
    public async Task CtorParse_TestCases_CorrectSign(string str, long numerator, long denominator) => await Assert.That(BigFraction.Parse(str).Sign).IsEqualTo(Math.Sign(numerator));
    [Test]
    [MethodDataSource(nameof(ValidStringNumeratorDenominators))]
    public async Task CtorParse_TestCases_CorrectIsZero(string str, long numerator, long denominator) => await Assert.That(BigFraction.Parse(str).IsZero).IsEqualTo(numerator == 0);
    [Test]
    [MethodDataSource(nameof(ValidStringNumeratorDenominators))]
    public async Task CtorParse_TestCases_SetCorrectDecimalString(string str, long numerator, long denominator) => await Assert.That(BigFraction.Parse(str).DecimalString).IsEqualTo(str.Split('.').Skip(1).FirstOrDefault()?.TrimEnd('0') ?? "");
#pragma warning restore xUnit1026 // Theory methods should use all of their parameters
#pragma warning restore IDE0060 // Remove unused parameter

    [Test]
    public async Task CtorParse_WholeNumbers_HaveDenominatorOne()
    {
        for (var x = 0; x < 1000; ++x)
        {
            await Assert.That(BigFraction.Parse(RandomHelper.GetRandomInt64().ToString()).Denominator).IsEqualTo(1);
        }
    }
    [Test]
    public async Task CtorParse_WholeNumbers_HaveSameNumerator()
    {
        for (var x = 0; x < 1000; ++x)
        {
            var num = RandomHelper.GetRandomInt64();
            await Assert.That(BigFraction.Parse(num.ToString()).Numerator).IsEqualTo(num);
        }
    }
    [Test]
    public async Task CtorParse_WholeNumbers_HaveSameWholeNumber()
    {
        for (var x = 0; x < 1000; ++x)
        {
            var num = RandomHelper.GetRandomInt64();
            await Assert.That(BigFraction.Parse(num.ToString()).WholeNumber).IsEqualTo(num);
        }
    }
    [Test]
    public async Task CtorParse_WholeNumbers_HaveEmptyDecimalString()
    {
        for (var x = 0; x < 1000; ++x)
        {
            var num = RandomHelper.GetRandomInt64();
            await Assert.That(BigFraction.Parse(num.ToString()).DecimalString).IsEqualTo("");
        }
    }
    [Test]
    public async Task CtorParse_Decimals_AreCompact()
    {
        var rnd = new Random();
        for (var x = 0; x < 1000; ++x)
        {
            var s = ((BigFraction)(rnd.NextDouble() * 400 - 200)).ToString();
            var beforeDecimal = s.Split('.')[0].Trim('-');
            await Assert.That(beforeDecimal.Length > 1 && beforeDecimal.StartsWith('0')).IsFalse();
            await Assert.That(beforeDecimal.Length >= 1).IsTrue();
            await Assert.That(!s.Contains('.') || !s.EndsWith('0')).IsTrue();
        }
    }
    [Test]
    public async Task Comparisons_RandomWhole_Match()
    {
        for (var x = 0; x < 1000; ++x)
        {
            var num = RandomHelper.GetRandomInt64();
            var num2 = RandomHelper.GetRandomInt64();
            var bf = (BigFraction)num;
            var bf2 = (BigFraction)num2;
            await Assert.That(bf == bf2).IsEqualTo(bf.Equals(bf2));
            await Assert.That(bf == bf2).IsEqualTo(num == num2);
            await Assert.That(bf != bf2).IsEqualTo(num != num2);
            await Assert.That(bf > bf2).IsEqualTo(num > num2);
            await Assert.That(bf >= bf2).IsEqualTo(num >= num2);
            await Assert.That(bf < bf2).IsEqualTo(num < num2);
            await Assert.That(bf <= bf2).IsEqualTo(num <= num2);
        }
    }
    [Test]
    public async Task Comparisons_RandomDecimals_Match()
    {
        var rnd = new Random();
        for (var x = 0; x < 1000; ++x)
        {
            var num = rnd.NextDouble() * 400 - 200;
            var num2 = rnd.NextDouble() * 400 - 200;
            var bf = (BigFraction)num;
            var bf2 = (BigFraction)num2;
            await Assert.That(bf == bf2).IsEqualTo(bf.Equals(bf2));
            await Assert.That(bf == bf2).IsEqualTo(num == num2);
            await Assert.That(bf != bf2).IsEqualTo(num != num2);
            await Assert.That(bf > bf2).IsEqualTo(num > num2);
            await Assert.That(bf >= bf2).IsEqualTo(num >= num2);
            await Assert.That(bf < bf2).IsEqualTo(num < num2);
            await Assert.That(bf <= bf2).IsEqualTo(num <= num2);
        }
    }

    [Test]
    [Arguments("0", 0, "0")]
    [Arguments("1", 0, "1")]
    [Arguments("-1", 0, "-1")]
    [Arguments("-1", 2, "-1")]
    [Arguments("1.5", 0, "1")]
    [Arguments("1.5", 1, "1.5")]
    [Arguments("1.5", 2, "1.5")]
    [Arguments("1.26", 0, "1")]
    [Arguments("1.26", 1, "1.2")]
    [Arguments("1.26", 2, "1.26")]
    [Arguments("-1.26", 1, "-1.2")]
    [Arguments("-1.26", int.MaxValue, "-1.26")]
    [Arguments("0.999", 0, "0")]
    [Arguments("0.099", 1, "0")]
    [Arguments("1.06", 1, "1")]
    [Arguments("1.06", 2, "1.06")]
    public async Task Truncate_TestCases_ReturnsCorrectResult(string input, int decimalCount, string expected) => await Assert.That(BigFraction.Parse(input).Truncate(decimalCount).ToString()).IsEqualTo(expected);

    [Test]
    public async Task Truncate_NegativeDecimals_ThrowsArgumentOutOfRangeException() => Assert.Throws<ArgumentOutOfRangeException>(() => BigFraction.Zero.Truncate(-1));

    [Test]
    public async Task GetPowerOfTen_Negative_ThrowsArgumentOutOfRangeException() => Assert.Throws<ArgumentOutOfRangeException>(() => BigFraction.GetPowerOfTen(-1));

    [Test]
    public async Task GetPowerOfTen_TooBig_ThrowsArgumentOutOfRangeException() => Assert.Throws<ArgumentOutOfRangeException>(() => BigFraction.GetPowerOfTen(BigFraction.MaxPowerOfTen + 1));

    [Test]
    public async Task GetPowerOfTen_Max_ReturnsValueResult() => await Assert.That(BigFraction.GetPowerOfTen(BigFraction.MaxPowerOfTen).ToString()).IsEqualTo("1" + new string('0', BigFraction.MaxPowerOfTen));

    [Test]
    [Arguments(0, 1)]
    [Arguments(1, 10)]
    [Arguments(2, 100)]
    [Arguments(3, 1000)]
    [Arguments(4, 10000)]
    [Arguments(5, 100000)]
    [Arguments(6, 1000000)]
    public async Task GetPowerOfTen_TestCases(int power, long expected) => await Assert.That(BigFraction.GetPowerOfTen(power)).IsEqualTo(expected);

    [Test]
    [Arguments("123.45", 0, false)]
    [Arguments("123.45", 1, false)]
    [Arguments("123.45", 2, false)]
    [Arguments("123.45", 3, false)]
    [Arguments("123.45", 4, false)]
    [Arguments("123.45", 5, false)]
    [Arguments("123.45", 6, true)]
    [Arguments("123.45", 7, true)]
    [Arguments("-123.45", 0, false)]
    [Arguments("-123.45", 1, false)]
    [Arguments("-123.45", 2, false)]
    [Arguments("-123.45", 3, false)]
    [Arguments("-123.45", 4, false)]
    [Arguments("-123.45", 5, false)]
    [Arguments("-123.45", 6, false)]
    [Arguments("-123.45", 7, true)]
    [Arguments("-123.45", 8, true)]
    [Arguments("0", 0, false)]
    [Arguments("0", 1, true)]
    [Arguments("-1", 0, false)]
    [Arguments("-1", 1, false)]
    [Arguments("-1", 2, true)]
    [Arguments("-1", 3, true)]
    [Arguments("-0.3", 3, false)]
    [Arguments("-0.3", 4, true)]
    [Arguments("-0.3", 5, true)]
    [Arguments("-1.3", 3, false)]
    [Arguments("-1.3", 4, true)]
    [Arguments("-1.3", 5, true)]
    [Arguments("0.3", 2, false)]
    [Arguments("0.3", 3, true)]
    [Arguments("0.3", 4, true)]
    [Arguments("1.3", 2, false)]
    [Arguments("1.3", 3, true)]
    [Arguments("1.3", 4, true)]
    public async Task TryToCharSpan_TestCases(string decString, int charLen, bool shouldSucceed)
    {
        BigFraction f = BigFraction.Parse(decString);
        Span<char> chars = stackalloc char[charLen];
        var result = f.TryToCharSpan(chars, out var written);
        var charString = chars[..written].ToString();
        await Assert.That(result).IsEqualTo(shouldSucceed);
        if (shouldSucceed)
        {
            await Assert.That(written).IsEqualTo(decString.Length);
            await Assert.That(charString).IsEqualTo(decString);
        }
    }
}
