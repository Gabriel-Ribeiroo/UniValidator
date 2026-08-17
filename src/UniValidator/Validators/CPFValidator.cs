using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using UniValidator.Helpers; 

namespace UniValidator.Validators;

public static partial class CPFValidator
{

    [GeneratedRegex(@"\A(\d{11}|\d{3}\.\d{3}\.\d{3}-\d{2})\z")]
    private static partial Regex MaskedCpfPattern();

    public static bool IsValid(string? rawCPF)
    {
        if (!IsValidFormat(rawCPF)) return false;

        string sanitizedCPF = StringHelper.KeepDigits(rawCPF);

        if (StringHelper.IsAllCharsEqual(sanitizedCPF)) return false;

        int firstDigit = CalculateCheckDigit(sanitizedCPF[..9]);
        int secondDigit = CalculateCheckDigit(sanitizedCPF[..10]);

        bool isValid = sanitizedCPF[9] - '0' == firstDigit && sanitizedCPF[10] - '0' == secondDigit;

        return isValid; 
    }

    private static bool IsValidFormat([NotNullWhen(true)] string? rawCPF)
    {
        return !string.IsNullOrEmpty(rawCPF) && MaskedCpfPattern().IsMatch(rawCPF);  
    }

    private static int CalculateCheckDigit(string digits)
    {
        int weight = digits.Length + 1; 
        int sum = digits.Aggregate(0, (acc, digit) => acc + (digit - '0') * weight--);

        int remainder = sum % 11;

        return remainder < 2 ? 0 : 11 - remainder; 
    }

}
