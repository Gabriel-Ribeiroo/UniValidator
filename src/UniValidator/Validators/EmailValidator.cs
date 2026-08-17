using System.Text.RegularExpressions;

namespace UniValidator.Validators;
public static partial class EmailValidator
{

    private const string Pattern =
        @"\A(?=.{1,254}\z)(?=[^@]{1,64}@)" +
        @"[A-Za-z0-9]+(?:[.+-][A-Za-z0-9]+)*" +
        @"@" +
        @"(?:[A-Za-z0-9](?:[A-Za-z0-9-]{0,61}[A-Za-z0-9])?\.)+" +
        @"[A-Za-z][A-Za-z0-9-]{0,61}[A-Za-z0-9]" +
        @"\z";

    [GeneratedRegex(Pattern)]
    private static partial Regex MaskedEmailPattern(); 


    public static bool IsValid(string? email) 
    {
        return !string.IsNullOrEmpty(email) && MaskedEmailPattern().IsMatch(email); 
    }

}