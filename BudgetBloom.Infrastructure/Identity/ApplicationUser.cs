using Microsoft.AspNetCore.Identity;

namespace BudgetBloom.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }
}
