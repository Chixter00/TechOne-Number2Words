using NumberToWords.Core;
using Xunit;

namespace NumberToWords.Core.Tests
{
    public class IntegrationTest1
    {
        [Fact]
        public void EndToEnd_SmokeTest()
        {
            Assert.Equal("One Hundred And Twenty-Six Dollars And Five Cents", MoneyToWordsConverter.Convert("126.05"));
            Assert.Equal("Negative Zero Dollars And One Cent", MoneyToWordsConverter.Convert("-0.01"));
            Assert.Equal("Two Dollars", MoneyToWordsConverter.Convert("1.999")); 
        }
    }
}
