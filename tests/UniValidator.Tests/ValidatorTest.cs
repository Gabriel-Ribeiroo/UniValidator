using UniValidator.Validators;

namespace UniValidator.Tests;

public class ValidatorTest
{

    [Fact]
    public void IsCEPValid_DelegateToCEPValidator()
    {
        Assert.Equal(Validator.IsCEPValid("13410-800"), CEPValidator.IsValid("13410-800")); 
    }

    [Fact]
    public void IsCPFValid_DelegateToCPFValidator()
    {
        Assert.Equal(Validator.IsCPFValid("529.982.247-25"), CPFValidator.IsValid("529.982.247-25")); 
    }

    [Fact]
    public void IsCNPJValid_DelegateToCNPJValidator()
    {
        Assert.Equal(Validator.IsCNPJValid("11.222.333/0001-81"), CNPJValidator.IsValid("11.222.333/0001-81")); 
    }

    [Fact]
    public void IsEmailValid_DelegateToEmailValidator()
    {
        Assert.Equal(Validator.IsEmailValid("user@example.com"), EmailValidator.IsValid("user@example.com")); 
    }

}
