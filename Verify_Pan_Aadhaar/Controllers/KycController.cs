using Microsoft.AspNetCore.Mvc;
using Verify_Pan_Aadhaar.Models;
using Verify_Pan_Aadhaar.Services.Interface;

[ApiController]
[Route("api/[controller]")]
public class KycController : ControllerBase
{
    private readonly IKycService _kycService;

    public KycController(IKycService kycService)
    {
        _kycService = kycService;
    }

    [HttpPost("validate")]
    public IActionResult Validate([FromBody] VerifyRequest request)
    {
        var isAadhaarValid = _kycService.ValidateAadhaar(request.Aadhaar);
        var isPanValid = _kycService.ValidatePan(request.Pan);

        if (isAadhaarValid && isPanValid)
        {
            return Ok(new
            {
                message = "Valid Aadhaar & PAN"
            });
        }

        return BadRequest(new
        {
            message = "Invalid Aadhaar or PAN"
        });
    }
}