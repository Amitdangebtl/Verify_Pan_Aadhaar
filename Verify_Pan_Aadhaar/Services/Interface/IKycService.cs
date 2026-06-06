namespace Verify_Pan_Aadhaar.Services.Interface
{
    public interface IKycService
    {
        bool ValidateAadhaar(string aadhaar);
        bool ValidatePan(string pan);
    }
}
