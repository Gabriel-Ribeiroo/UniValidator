using UniValidator.Validators;

namespace UniValidator.Tests.Validators;

public class CEPValidatorTest
{

    [Fact]
    public void IsValid_NullCEP_ReturnFalse()
    {
        Assert.False(CEPValidator.IsValid(null)); 
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t")]
    public void IsValid_WhitespaceOnlyCEP(string CEP)
    {
        Assert.False(CEPValidator.IsValid(CEP));
    }

    [Theory]
    [InlineData("13410810")]                 // no mask
    [InlineData("13530-920")]                // with mask
    [InlineData("00000-000")]                // well-formed even though no such CEP exists
    public void IsValid_CEPWithValidFormat_ReturnTrue(string CEP)
    {
        Assert.True(CEPValidator.IsValid(CEP));
    }

    [Theory]                   // whitespace only
    [InlineData("abcde-abc")]                // letters with mask
    [InlineData("abcdeabc")]                 // letters without mask
    [InlineData("13ab1-bb2")]                // mixed digits and letters
    [InlineData("00-000123")]                // misplaced separator
    [InlineData("  13765-021")]              // leading whitespace
    [InlineData("13765-021  ")]              // trailing whitespace
    [InlineData("abc13765-021")]             // junk before
    [InlineData("13765-021abc")]             // junk after
    public void IsValid_CEPWithInvalidFormat_ReturnFalse(string CEP)
    {
        Assert.False(CEPValidator.IsValid(CEP));
    }

}