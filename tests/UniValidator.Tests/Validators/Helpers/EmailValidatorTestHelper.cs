namespace UniValidator.Tests.Validators.Helpers;

public static class EmailValidatorTestHelper
{

    public static string Generate(int size)
        => new string('a', 64) + '@'
           + new string('b', 63) + '.'
           + new string('c', 63) + '.'
           + new string('d', size - 193);             
}
