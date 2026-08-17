using UniValidator.Helpers;

namespace UniValidator.Tests.Helpers;

public class StringHelperTest
{

    [Theory]
    [InlineData("a")]   
    [InlineData("aaa")]
    [InlineData("111")]
    public void IsAllCharsEqual_AllCharsEqual_ReturnTrue(string value)
    {
        Assert.True(StringHelper.IsAllCharsEqual(value)); 
    }

    [Theory]
    [InlineData("123")]
    [InlineData("aA")]
    [InlineData("ab")]
    [InlineData("a.a")]
    public void IsAllCharsEqual_CharsNotEqual_ReturnFalse(string value)
    {
        Assert.False(StringHelper.IsAllCharsEqual(value)); 
    }

    [Theory]
    [InlineData("abc123", "123")]
    [InlineData("abc", "")]
    [InlineData("", "")]
    [InlineData(" 1 ", "1")]
    public void KeepDigits_RemoveNonDigits(string input, string expected)
    {
        Assert.Equal(expected, StringHelper.KeepDigits(input)); 
    }

    [Theory]
    [InlineData("123.abc", "123abc")]
    [InlineData("123.ABC", "123ABC")]
    [InlineData(" 123.abc ", "123abc")]
    [InlineData("...", "")]
    public void KeepAlphanumeric_RemoveNonAlphanumeric(string input, string expected)
    {
        Assert.Equal(expected, StringHelper.KeepAlphanumeric(input)); 
    }

}
