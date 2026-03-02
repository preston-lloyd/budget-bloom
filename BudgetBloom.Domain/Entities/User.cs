namespace BudgetBloom.Domain.Entities;

public class User
{
    public int Id { get; set; }
    /// <summary>ASP.NET Identity user id (AspNetUsers.Id). Links this profile to the auth account.</summary>
    public string IdentityId { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public List<Organization> Organizations { get; set; } = new List<Organization>();
}