using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using UniValidator.Helpers; 

namespace UniValidator.Validators;

public static partial class CNPJValidator
{

    [GeneratedRegex(@"\A([0-9A-Z]{12}\d{2}|[0-9A-Z]{2}\.[0-9A-Z]{3}\.[0-9A-Z]{3}/[0-9A-Z]{4}-\d{2})\z")]
    private static partial Regex MaskedCnpjPattern();

    public static bool IsValid(string? rawCNPJ)
    {
        if (!IsFormatValid(rawCNPJ)) return false;

        string sanitizedCNPJ = StringHelper.KeepAlphanumeric(rawCNPJ);

        if (StringHelper.IsAllCharsEqual(sanitizedCNPJ)) return false;

        int firstDigit = CalculateCheckDigit(sanitizedCNPJ[..12]);
        int secondDigit = CalculateCheckDigit(sanitizedCNPJ[..13]);

        bool isValid = sanitizedCNPJ[12] - '0' == firstDigit && sanitizedCNPJ[13] - '0' == secondDigit;

        return isValid;
    }

    private static bool IsFormatValid([NotNullWhen(true)] string? rawCNPJ)
    {
        return !string.IsNullOrEmpty(rawCNPJ) && MaskedCnpjPattern().IsMatch(rawCNPJ); 
    }

    private static int CalculateCheckDigit(string digits)
    {
        int weight = 2;
        int sum = digits.Reverse().Aggregate(0, (acc, digit) =>
        {
            int value = (digit - '0') * weight;
            weight = weight == 9 ? 2 : weight + 1;
            return acc + value;
        });

        int remainder = sum % 11;

        return remainder < 2 ? 0 : 11 - remainder;
    }

}
