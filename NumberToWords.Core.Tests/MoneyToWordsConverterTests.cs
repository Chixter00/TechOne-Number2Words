using System;
using NumberToWords.Core;
using Xunit;

namespace NumberToWords.Core.Tests
{
    public class MoneyToWordsConverterTests
    {
        [Theory]
        [InlineData("0", "Zero Dollars")]
        [InlineData("1", "One Dollar")]
        [InlineData("2", "Two Dollars")]
        [InlineData("1.01", "One Dollar And One Cent")]
        [InlineData("0.25", "Zero Dollars And Twenty-Five Cents")]
        [InlineData("23", "Twenty-Three Dollars")]
        [InlineData("126", "One Hundred And Twenty-Six Dollars")]
        [InlineData("100", "One Hundred Dollars")]
        [InlineData("1001", "One Thousand And One Dollars")]
        [InlineData("-1", "Negative One Dollar")]
        [InlineData("1.999", "Two Dollars")]
        public void Converts_Valid_Inputs(string input, string expected)
        {
            var result = MoneyToWordsConverter.Convert(input);
            Assert.Equal(expected, result);
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        [InlineData("1 2")]
        [InlineData("abc")]
        [InlineData("1.2.3")]
        [InlineData("--1")]
        [InlineData("1.")]
        [InlineData(".1")]
        public void Invalid_Inputs_Throw(string input)
        {
            Assert.ThrowsAny<ArgumentException>(() => MoneyToWordsConverter.Convert(input));
        }
    }
}
