using UniValidator.Validators;

namespace UniValidator.Tests.Validators;

public class CNPJValidatorTest
{
    [Fact]
    public void IsValid_NullCNPJ_ReturnFalse()
    {
        Assert.False(CNPJValidator.IsValid(null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void IsValid_WhitespaceOnlyCNPJ_ReturnFalse(string CNPJ)
    {
        Assert.False(CNPJValidator.IsValid(CNPJ)); 
    }

    [Theory]
    [InlineData("11222333000181")]
    [InlineData("11.222.333/0001-81")]
    [InlineData("00000000000191")]           // Banco do Brasil
    [InlineData("00.000.000/0001-91")]
    [InlineData("00000000000604")]           // synthetic: covers the remainder < 2 => DV 0 branch
    public void IsValid_NumericCNPJWithValidCheckDigits_ReturnTrue(string cnpj)
    {
        Assert.True(CNPJValidator.IsValid(cnpj));
    }

    [Theory]
    [InlineData("12ABC34501DE35")]           // official example from Receita Federal
    [InlineData("12.ABC.345/01DE-35")]
    public void IsValid_AlphanumericCNPJWithValidCheckDigits_ReturnTrue(string cnpj)
    {
        Assert.True(CNPJValidator.IsValid(cnpj));
    }

    [Theory]
    [InlineData("11222333000191")]           // wrong first check digit (expected 8)
    [InlineData("11222333000182")]           // wrong second check digit (expected 1)
    [InlineData("12ABC34501DE45")]           // wrong first check digit (expected 3)
    [InlineData("12ABC34501DE36")]           // wrong second check digit (expected 5)
    [InlineData("11.222.333/0001-82")]
    [InlineData("11222333000A81")]           // letter in the base is allowed, but shifts the DV
    public void IsValid_CNPJWithInvalidCheckDigits_ReturnFalse(string cnpj)
    {
        Assert.False(CNPJValidator.IsValid(cnpj));
    }

    [Theory]
    [InlineData("11111111111111")]
    [InlineData("00000000000000")]
    [InlineData("11.111.111/1111-11")]
    public void IsValid_CNPJWithAllCharsEqual_ReturnFalse(string cnpj)
    {
        Assert.False(CNPJValidator.IsValid(cnpj));
    }

    [Theory]
    [InlineData("1122233300018")]            // 13 characters
    [InlineData("112223330001811")]          // 15 characters
    [InlineData("112223330001AB")]           // check digits must be numeric
    [InlineData("11.222.333/0001-8")]        // incomplete mask
    [InlineData("11222333/0001-81")]         // partial mask
    [InlineData("11.222.333.0001-81")]       // wrong separator
    [InlineData("11-222-333/0001-81")]
    [InlineData(" 11222333000181")]          // leading whitespace
    [InlineData("11222333000181 ")]          // trailing whitespace
    [InlineData("abc11222333000181")]        // junk before
    [InlineData("11222333000181abc")]        // junk after
    [InlineData("12.abc.345/01de-35")]       // lowercase letters
    public void IsValid_CNPJWithInvalidFormat_ReturnFalse(string cnpj)
    {
        Assert.False(CNPJValidator.IsValid(cnpj));
    }

}