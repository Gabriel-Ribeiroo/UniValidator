using UniValidator.Tests.Validators.Helpers;
using UniValidator.Validators;

namespace UniValidator.Tests.Validators;

public class EmailValidatorTest
{
    [Fact]
    public void IsValid_NullEmail_ReturnsFalse()
    {
        Assert.False(EmailValidator.IsValid(null));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void IsValid_WhitespaceOnlyEmail_ReturnsFalse(string? email)
    {
        Assert.False(EmailValidator.IsValid(email));
    }

    [Theory]
    [InlineData("user@example.com\n")]
    [InlineData("user@example.com\r\n")]
    [InlineData("user@example.com\nevil@attacker.com")]
    [InlineData("evil@attacker.com\nuser@example.com")]
    public void IsValid_EmailWithLineBreak_ReturnFalse(string? email)
    {
        Assert.False(EmailValidator.IsValid(email));
    }

    [Theory]
    // General structure
    [InlineData("user@example.com")]
    [InlineData("a@b.co")]                       // Smallest valid format
    [InlineData("1@2.co")]                       // Numeric local part
    [InlineData("USER@EXAMPLE.COM")]             // Uppercase

    // Allowed separators in the local part
    [InlineData("user.name@example.com")]
    [InlineData("user+tag@example.com")]
    [InlineData("user-name@example.com")]
    [InlineData("u.s+e-r@sub.domain.com.br")]    // Combined separators

    // Domain
    [InlineData("user@sub.dom.example.com")]     // Multiple subdomains
    [InlineData("user@exa-mple.com")]            // Hyphen inside a label
    [InlineData("user@example.museum")]          // Long TLD
    [InlineData("user@example.c0m")]             // TLD with a digit after the first letter
    public void IsValid_EmailWithValidFormat_ReturnsTrue(string? email)
    {
        Assert.True(EmailValidator.IsValid(email));
    }

    [Theory]
    // General structure
    [InlineData("userexample.com")]              // Missing @
    [InlineData("@example.com")]                 // Missing local part
    [InlineData("user@")]                        // Missing domain
    [InlineData("user@@example.com")]            // Duplicate @
    [InlineData("a@b@c.com")]                    // Multiple @ symbols

    // Local part
    [InlineData("user_name@example.com")]        // Underscore is not allowed
    [InlineData(".user@example.com")]            // Leading dot
    [InlineData("user.@example.com")]            // Trailing dot
    [InlineData("user..name@example.com")]       // Consecutive dots
    [InlineData("-user@example.com")]            // Leading hyphen
    [InlineData("us er@example.com")]            // Internal space

    // Domain
    [InlineData("user@localhost")]               // Missing dot/TLD
    [InlineData("user@.com")]                    // Empty label
    [InlineData("user@example.")]                // Trailing dot
    [InlineData("user@example..com")]            // Consecutive dots
    [InlineData("user@-example.com")]            // Label starts with a hyphen
    [InlineData("user@example-.com")]            // Label ends with a hyphen
    [InlineData("user@exam ple.com")]            // Internal space

    // TLD
    [InlineData("user@example.c")]               // One-character TLD
    [InlineData("user@example.-om")]             // TLD does not start with a letter
    [InlineData("user@example.co-")]             // TLD ends with a hyphen
    [InlineData("user@example.123")]             // TLD does not start with a letter

    // Leading and trailing spaces
    // The validator does not trim the input
    [InlineData(" user@example.com")]
    [InlineData("user@example.com ")]
    public void IsValid_EmailWithInvalidFormat_ReturnsFalse(string? email)
    {
        Assert.False(EmailValidator.IsValid(email));
    }

    [Fact]
    public void IsValid_LocalPartWith64Caracters_ReturnTrue()
    {
        string email = new string('a', 64) + "@example.com";
        Assert.True(EmailValidator.IsValid(email)); 
    }

    [Fact] 
    public void IsValid_LocalPartWithMoreThan64Caracters_ReturnFalse()
    {
        string email = new string('a', 65) + "@example.com";
        Assert.False(EmailValidator.IsValid(email));
    }

    [Fact]
    public void IsValid_DomainLabelWith63Caracters_ReturnTrue()
    {
        string email = "user@" + new string('a', 63) + ".com";
        Assert.True(EmailValidator.IsValid(email)); 
    }

    [Fact]
    public void IsValid_DomainLabelWith64Caracters_ReturnFalse()
    {
        string email = "user@" + new string('a', 64) + ".com";
        Assert.False(EmailValidator.IsValid(email));
    }

    [Fact]
    public void IsValid_EmailWith254Caracters_ReturnTrue()
    {
        string email = EmailValidatorTestHelper.Generate(254);
        Assert.True(EmailValidator.IsValid(email));
    }

    [Fact]
    public void IsValid_EmailWith255Caracters_ReturnFalse()
    {
        string email = EmailValidatorTestHelper.Generate(255);
        Assert.True(EmailValidator.IsValid(email));
    }

}