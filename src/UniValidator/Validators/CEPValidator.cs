using System.Text.RegularExpressions;

namespace UniValidator.Validators; 

public static partial class CEPValidator
{

    [GeneratedRegex(@"\A\d{5}-?\d{3}\z")]
    private static partial Regex MaskedCepPattern(); 

    public static bool IsValid(string? CEP)
    {
        return !string.IsNullOrEmpty(CEP) && MaskedCepPattern().IsMatch(CEP); 
    }

}
