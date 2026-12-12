using System.ComponentModel.DataAnnotations;

namespace EarlyStep.Contracts.DTOS.Requests.AccountRequests;

public class RegisterRequests
    {
    public string FullName { get; set; }

    public string Email { get; set; }

    [Compare("Password")]

    public string Password { get; set; }

    public string ConfirmPassword { get; set; }

    }

