namespace UniValidator;

using UniValidator.Validators; 

public static class Validator
{

    public static bool IsCPFValid(string rawCPF) => CPFValidator.IsValid(rawCPF);

    public static bool IsCNPJValid(string rawCNPJ) => CNPJValidator.IsValid(rawCNPJ); 
    
    public static bool IsCEPValid(string CEP) => CEPValidator.IsValid(CEP);

    public static bool IsEmailValid(string email) => EmailValidator.IsValid(email); 
    
}