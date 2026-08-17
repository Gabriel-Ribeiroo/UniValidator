namespace UniValidator.Helpers;

public static class StringHelper
{

    public static bool IsAllCharsEqual(string value) => value.All(v => v == value[0]); 
   
    public static string KeepDigits(string value) => new([..value.Where(char.IsDigit)]);

    public static string KeepAlphanumeric(string value) => new([.. value.Where(char.IsLetterOrDigit)]); 
    
}