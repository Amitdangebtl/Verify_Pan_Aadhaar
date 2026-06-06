using System.Linq;
using System.Text.RegularExpressions;
using Verify_Pan_Aadhaar.Services.Interface;

public class KycService : IKycService
{
    
    public bool ValidateAadhaar(string aadhaar)
    {
        return !string.IsNullOrEmpty(aadhaar) && aadhaar.Length == 12 && aadhaar.All(char.IsDigit);
    }

    public bool ValidatePan(string pan)
    {
        return !string.IsNullOrEmpty(pan) && Regex.IsMatch(pan, @"^[A-Z]{5}[0-9]{4}[A-Z]{1}$");
    }
}