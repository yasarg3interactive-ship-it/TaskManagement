namespace TaskManagement.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; set; } = string.Empty; // Admin, Manager, User
    
    public Company Company { get; set; } = null!;
    public ICollection<User> Users { get; set; } = new List<User>();
}
