using UniValidator.Validators;

namespace UniValidator.Tests.Validators;

public class CPFValidatorTest
{

    [Fact]
    public void IsValid_NullCPF_ReturnFalse()
    {
        Assert.False(CPFValidator.IsValid(null)); 
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void IsValid_WhitespaceOnlyCPF_ReturnFalse(string CPF)
    {
        Assert.False(CPFValidator.IsValid(CPF));
    }

    [Theory]
    [InlineData("529.982.247-25")]
    [InlineData("52998224725")]
    [InlineData("111.444.777-35")]
    [InlineData("24681357928")]
    [InlineData("564.738.291-64")]
    [InlineData("987.654.321-00")]           // covers the remainder < 2 => DV 0 branch on both digits
    public void IsValid_CPFWithValidCheckDigits_ReturnTrue(string CPF)
        => Assert.True(CPFValidator.IsValid(CPF));

    [Theory]
    [InlineData("529.982.247-11")]           // wrong first check digit (expected 2)
    [InlineData("52998224726")]              // wrong second check digit (expected 5)
    [InlineData("987.654.321-10")]           // wrong first check digit (expected 0)
    [InlineData("987.654.321-01")]           // wrong second check digit (expected 0)
    [InlineData("24681357918")]              // wrong first check digit (expected 2)
    public void IsValid_CPFWithInvalidCheckDigits_ReturnFalse(string CPF)
        => Assert.False(CPFValidator.IsValid(CPF));

    [Theory]
    [InlineData("11111111111")]
    [InlineData("00000000000")]
    [InlineData("999.999.999-99")]
    public void IsValid_CPFWithAllCharsEqual_ReturnFalse(string CPF)
        => Assert.False(CPFValidator.IsValid(CPF));

    [Theory]
    [InlineData("5299822472")]
    [InlineData("529982247255")]             // 12 digits
    [InlineData("529.982.247-2A")]           // letter in the check digits
    [InlineData("abc.def.ghi-jk")]           // letters only
    [InlineData("529.982.247-2")]            // incomplete mask
    [InlineData("52.9982.247-25")]           // misplaced separator
    [InlineData("529.98.2247-25")]           // misplaced separator
    [InlineData("529.982.2472-5")]           // misplaced separator
    [InlineData("529-982-247.25")]           // wrong separators
    [InlineData("529982247-25")]             // partial mask
    [InlineData(" 564.738.291-64")]          // leading whitespace
    [InlineData("564.738.291-64 ")]          // trailing whitespace
    [InlineData("abc529.982.247-25")]        // junk before
    [InlineData("529.982.247-25abc")]        // junk after
    public void IsValid_CPFWithInvalidFormat_ReturnFalse(string CPF)
    {
        Assert.False(CPFValidator.IsValid(CPF)); 
    }

}