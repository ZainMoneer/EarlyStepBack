

namespace EarlyStep.Contracts.DTOS.Requests.AccountRequests;

public class RegisterRequests
    {
    public string FullName { get; set; }

    public string Email { get; set; }

    public string Password { get; set; }

    public string ConfirmPassword { get; set; }
    public string Role { get; set; } // "Parent" أو "Teacher" أو "Specialist"

    }

