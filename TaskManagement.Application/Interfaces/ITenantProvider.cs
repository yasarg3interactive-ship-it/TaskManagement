namespace TaskManagement.Application.Interfaces;

public interface ITenantProvider
{
    int CompanyId { get; }
    int UserId { get; }
    string Role { get; }
}
