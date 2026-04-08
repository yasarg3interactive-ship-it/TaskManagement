using TaskManagement.Domain.Entities;
using TaskManagement.Domain.Enums;

namespace TaskManagement.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (context.Companies.Any()) return;

        // ========== SEED COMPANIES ==========
        var companies = new List<Company>
        {
            new Company { Name = "TechCorp Solutions", CreatedAt = DateTime.UtcNow.AddDays(-30) },
            new Company { Name = "Digital Innovations Ltd", CreatedAt = DateTime.UtcNow.AddDays(-20) },
            new Company { Name = "Cloud Systems Inc", CreatedAt = DateTime.UtcNow.AddDays(-10) }
        };
        context.Companies.AddRange(companies);
        await context.SaveChangesAsync();

        // ========== SEED ROLES FOR EACH COMPANY ==========
        var allRoles = new List<Role>();

        foreach (var company in companies)
        {
            var roles = new List<Role>
            {
                new Role { Name = "Admin", CompanyId = company.Id, CreatedAt = company.CreatedAt },
                new Role { Name = "Manager", CompanyId = company.Id, CreatedAt = company.CreatedAt },
                new Role { Name = "Developer", CompanyId = company.Id, CreatedAt = company.CreatedAt },
                new Role { Name = "User", CompanyId = company.Id, CreatedAt = company.CreatedAt }
            };
            allRoles.AddRange(roles);
        }

        context.Roles.AddRange(allRoles);
        await context.SaveChangesAsync();

        // ========== SEED USERS FOR EACH COMPANY ==========
        var allUsers = new List<User>();

        // Company 1 - TechCorp Solutions
        var techCorpRoles = allRoles.Where(r => r.CompanyId == companies[0].Id).ToList();
        allUsers.AddRange(new List<User>
        {
            new User
            {
                Name = "Admin User",
                Email = "admin@techcorp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                RoleId = techCorpRoles[0].Id, // Admin
                CompanyId = companies[0].Id,
                IsActive = true,
                CreatedAt = companies[0].CreatedAt
            },
            new User
            {
                Name = "Project Manager",
                Email = "manager@techcorp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager123!"),
                RoleId = techCorpRoles[1].Id, // Manager
                CompanyId = companies[0].Id,
                IsActive = true,
                CreatedAt = companies[0].CreatedAt.AddDays(1)
            },
            new User
            {
                Name = "John Developer",
                Email = "john@techcorp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Dev123!"),
                RoleId = techCorpRoles[2].Id, // Developer
                CompanyId = companies[0].Id,
                IsActive = true,
                CreatedAt = companies[0].CreatedAt.AddDays(2)
            },
            new User
            {
                Name = "Sarah Developer",
                Email = "sarah@techcorp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Dev123!"),
                RoleId = techCorpRoles[2].Id, // Developer
                CompanyId = companies[0].Id,
                IsActive = true,
                CreatedAt = companies[0].CreatedAt.AddDays(3)
            },
            new User
            {
                Name = "Test User",
                Email = "user@techcorp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!"),
                RoleId = techCorpRoles[3].Id, // User
                CompanyId = companies[0].Id,
                IsActive = true,
                CreatedAt = companies[0].CreatedAt.AddDays(4)
            }
        });

        // Company 2 - Digital Innovations
        var digitalRoles = allRoles.Where(r => r.CompanyId == companies[1].Id).ToList();
        allUsers.AddRange(new List<User>
        {
            new User
            {
                Name = "Digital Admin",
                Email = "admin@digital.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                RoleId = digitalRoles[0].Id,
                CompanyId = companies[1].Id,
                IsActive = true,
                CreatedAt = companies[1].CreatedAt
            },
            new User
            {
                Name = "Tech Lead",
                Email = "lead@digital.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Lead123!"),
                RoleId = digitalRoles[1].Id,
                CompanyId = companies[1].Id,
                IsActive = true,
                CreatedAt = companies[1].CreatedAt.AddDays(1)
            },
            new User
            {
                Name = "Mike Coder",
                Email = "mike@digital.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Code123!"),
                RoleId = digitalRoles[2].Id,
                CompanyId = companies[1].Id,
                IsActive = true,
                CreatedAt = companies[1].CreatedAt.AddDays(2)
            },
            new User
            {
                Name = "Emma Designer",
                Email = "emma@digital.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Design123!"),
                RoleId = digitalRoles[3].Id,
                CompanyId = companies[1].Id,
                IsActive = true,
                CreatedAt = companies[1].CreatedAt.AddDays(3)
            }
        });

        // Company 3 - Cloud Systems
        var cloudRoles = allRoles.Where(r => r.CompanyId == companies[2].Id).ToList();
        allUsers.AddRange(new List<User>
        {
            new User
            {
                Name = "Cloud Admin",
                Email = "admin@cloudsys.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                RoleId = cloudRoles[0].Id,
                CompanyId = companies[2].Id,
                IsActive = true,
                CreatedAt = companies[2].CreatedAt
            },
            new User
            {
                Name = "DevOps Manager",
                Email = "devops@cloudsys.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("DevOps123!"),
                RoleId = cloudRoles[1].Id,
                CompanyId = companies[2].Id,
                IsActive = true,
                CreatedAt = companies[2].CreatedAt.AddDays(1)
            },
            new User
            {
                Name = "Alex Engineer",
                Email = "alex@cloudsys.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Engineer123!"),
                RoleId = cloudRoles[2].Id,
                CompanyId = companies[2].Id,
                IsActive = true,
                CreatedAt = companies[2].CreatedAt.AddDays(2)
            }
        });

        context.Users.AddRange(allUsers);
        await context.SaveChangesAsync();

        // ========== SEED TASKS FOR EACH COMPANY ==========
        var allTasks = new List<TaskEntity>();

        // Company 1 Tasks
        var techCorpUsers = allUsers.Where(u => u.CompanyId == companies[0].Id).ToList();
        allTasks.AddRange(new List<TaskEntity>
        {
            new TaskEntity
            {
                Title = "Implement User Authentication",
                Description = "Add JWT-based authentication with refresh tokens",
                CompanyId = companies[0].Id,
                CreatedById = techCorpUsers[1].Id, // Manager
                AssignedToId = techCorpUsers[2].Id, // John Developer
                Status = TaskState.Completed,
                CreatedAt = companies[0].CreatedAt.AddDays(5),
                CreatedBy = "Project Manager"
            },
            new TaskEntity
            {
                Title = "Design Database Schema",
                Description = "Create efficient database schema for multi-tenant architecture",
                CompanyId = companies[0].Id,
                CreatedById = techCorpUsers[1].Id,
                AssignedToId = techCorpUsers[3].Id, // Sarah Developer
                Status = TaskState.Completed,
                CreatedAt = companies[0].CreatedAt.AddDays(6)
            },
            new TaskEntity
            {
                Title = "Build REST API Endpoints",
                Description = "Implement CRUD operations for all core entities",
                CompanyId = companies[0].Id,
                CreatedById = techCorpUsers[1].Id,
                AssignedToId = techCorpUsers[2].Id,
                Status = TaskState.InProgress,
                CreatedAt = companies[0].CreatedAt.AddDays(10)
            },
            new TaskEntity
            {
                Title = "Write Unit Tests",
                Description = "Achieve 80% code coverage with comprehensive unit tests",
                CompanyId = companies[0].Id,
                CreatedById = techCorpUsers[2].Id,
                AssignedToId = techCorpUsers[3].Id,
                Status = TaskState.InProgress,
                CreatedAt = companies[0].CreatedAt.AddDays(12)
            },
            new TaskEntity
            {
                Title = "Setup CI/CD Pipeline",
                Description = "Configure automated testing and deployment pipeline",
                CompanyId = companies[0].Id,
                CreatedById = techCorpUsers[1].Id,
                AssignedToId = techCorpUsers[2].Id,
                Status = TaskState.Pending,
                CreatedAt = companies[0].CreatedAt.AddDays(15)
            },
            new TaskEntity
            {
                Title = "Create API Documentation",
                Description = "Document all API endpoints with Swagger and examples",
                CompanyId = companies[0].Id,
                CreatedById = techCorpUsers[1].Id,
                AssignedToId = techCorpUsers[4].Id, // Test User
                Status = TaskState.Pending,
                CreatedAt = companies[0].CreatedAt.AddDays(18)
            },
            new TaskEntity
            {
                Title = "Performance Optimization",
                Description = "Optimize database queries and API response times",
                CompanyId = companies[0].Id,
                CreatedById = techCorpUsers[1].Id,
                AssignedToId = techCorpUsers[2].Id,
                Status = TaskState.OnHold,
                CreatedAt = companies[0].CreatedAt.AddDays(20)
            }
        });

        // Company 2 Tasks
        var digitalUsers = allUsers.Where(u => u.CompanyId == companies[1].Id).ToList();
        allTasks.AddRange(new List<TaskEntity>
        {
            new TaskEntity
            {
                Title = "Mobile App Development",
                Description = "Build cross-platform mobile application using React Native",
                CompanyId = companies[1].Id,
                CreatedById = digitalUsers[1].Id, // Tech Lead
                AssignedToId = digitalUsers[2].Id, // Mike Coder
                Status = TaskState.InProgress,
                CreatedAt = companies[1].CreatedAt.AddDays(3)
            },
            new TaskEntity
            {
                Title = "UI/UX Design",
                Description = "Create modern and intuitive user interface designs",
                CompanyId = companies[1].Id,
                CreatedById = digitalUsers[1].Id,
                AssignedToId = digitalUsers[3].Id, // Emma Designer
                Status = TaskState.Completed,
                CreatedAt = companies[1].CreatedAt.AddDays(4)
            },
            new TaskEntity
            {
                Title = "Payment Gateway Integration",
                Description = "Integrate Stripe payment processing system",
                CompanyId = companies[1].Id,
                CreatedById = digitalUsers[1].Id,
                AssignedToId = digitalUsers[2].Id,
                Status = TaskState.Pending,
                CreatedAt = companies[1].CreatedAt.AddDays(8)
            },
            new TaskEntity
            {
                Title = "Security Audit",
                Description = "Conduct comprehensive security assessment",
                CompanyId = companies[1].Id,
                CreatedById = digitalUsers[0].Id, // Admin
                AssignedToId = digitalUsers[1].Id,
                Status = TaskState.Pending,
                CreatedAt = companies[1].CreatedAt.AddDays(10)
            },
            new TaskEntity
            {
                Title = "User Analytics Dashboard",
                Description = "Build analytics dashboard with charts and reports",
                CompanyId = companies[1].Id,
                CreatedById = digitalUsers[1].Id,
                AssignedToId = digitalUsers[2].Id,
                Status = TaskState.InProgress,
                CreatedAt = companies[1].CreatedAt.AddDays(12)
            }
        });

        // Company 3 Tasks
        var cloudUsers = allUsers.Where(u => u.CompanyId == companies[2].Id).ToList();
        allTasks.AddRange(new List<TaskEntity>
        {
            new TaskEntity
            {
                Title = "Cloud Infrastructure Setup",
                Description = "Deploy and configure AWS infrastructure",
                CompanyId = companies[2].Id,
                CreatedById = cloudUsers[1].Id, // DevOps Manager
                AssignedToId = cloudUsers[2].Id, // Alex Engineer
                Status = TaskState.Completed,
                CreatedAt = companies[2].CreatedAt.AddDays(2)
            },
            new TaskEntity
            {
                Title = "Docker Containerization",
                Description = "Containerize all microservices using Docker",
                CompanyId = companies[2].Id,
                CreatedById = cloudUsers[1].Id,
                AssignedToId = cloudUsers[2].Id,
                Status = TaskState.InProgress,
                CreatedAt = companies[2].CreatedAt.AddDays(4)
            },
            new TaskEntity
            {
                Title = "Monitoring & Logging",
                Description = "Setup application monitoring with Grafana and ELK stack",
                CompanyId = companies[2].Id,
                CreatedById = cloudUsers[1].Id,
                AssignedToId = cloudUsers[2].Id,
                Status = TaskState.Pending,
                CreatedAt = companies[2].CreatedAt.AddDays(6)
            },
            new TaskEntity
            {
                Title = "Load Testing",
                Description = "Perform load testing and identify bottlenecks",
                CompanyId = companies[2].Id,
                CreatedById = cloudUsers[0].Id, // Admin
                AssignedToId = cloudUsers[2].Id,
                Status = TaskState.OnHold,
                CreatedAt = companies[2].CreatedAt.AddDays(8)
            }
        });

        context.Tasks.AddRange(allTasks);
        await context.SaveChangesAsync();
    }
}
