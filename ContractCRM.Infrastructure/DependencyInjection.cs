using ContractCRM.Core.Entities;
using ContractCRM.Core.Interfaces;
using ContractCRM.Core.Services;
using ContractCRM.Infrastructure.Identity;
using ContractCRM.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ContractCRM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IApplicationDbContext>(provider =>
            provider.GetRequiredService<ApplicationDbContext>());

        services
            .AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;

                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        services
            .AddScoped<ILoginService, LoginService>();

        services
            .AddScoped<IContractService, ContractService>();

        services
            .AddScoped<IClientService, ClientService>();

        services
            .AddScoped<IAdvisorService, AdvisorService>();

        return services;
    }

    public static async Task SeedInfrastructureAsync(this IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var provider = scope.ServiceProvider;
        var dbContext = provider.GetRequiredService<ApplicationDbContext>();

        await dbContext.Database.MigrateAsync();

        await SeedInstitutionsAsync(dbContext);
        await SeedAdminUserAsync(provider);
    }

    private static async Task SeedInstitutionsAsync(ApplicationDbContext dbContext)
    {
        var institutions = new[]
        {
              new Institution { Name = "CSOB", Code = "CSOB" },
              new Institution { Name = "AEGON", Code = "AEGON" },
              new Institution { Name = "AXA", Code = "AXA" }
          };

        foreach (var institution in institutions)
        {
            var exists = await dbContext.Institutions
                .IgnoreQueryFilters()
                .AnyAsync(x => x.Code == institution.Code);

            if (!exists)
            {
                dbContext.Institutions.Add(institution);
            }
        }

        await dbContext.SaveChangesAsync();
    }

    private static async Task SeedAdminUserAsync(IServiceProvider provider)
    {
        var configuration = provider.GetRequiredService<IConfiguration>();
        var userManager = provider.GetRequiredService<UserManager<ApplicationUser>>();

        var email = configuration["Seed:AdminUser:Email"];
        var password = configuration["Seed:AdminUser:Password"];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException($"Failed to seed admin user: {errors}");
        }
    }
}
