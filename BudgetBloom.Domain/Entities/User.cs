namespace BudgetBloom.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string IdentityId { get; private set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public List<Organization> Organizations { get; set; } = new List<Organization>();
}