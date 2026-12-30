using Application.Interfaces.DataAccess;
using Domain.Constants;
using Domain.Entities;
using Domain.Helpers;
using Microsoft.EntityFrameworkCore;

namespace WebApi.Configurations;

// Creates the first administrator (fixed id UserConstants.AdminId, role SuperAdmin)
// from Seed:Admin settings: user secrets or environment variables, never a hash
// committed in a migration. Idempotent: does nothing once that user exists.
public static class AdminSeedConfiguration
{
    public static async Task SeedAdminAsync(this WebApplication app)
    {
        var userName = app.Configuration[ConfigKeys.Seed.AdminUserName];
        var password = app.Configuration[ConfigKeys.Seed.AdminPassword];
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (!password.ValidatePasswordPolicy())
        {
            throw new InvalidOperationException($"'{ConfigKeys.Seed.AdminPassword}' does not meet the password policy.");
        }

        using var scope = app.Services.CreateScope();
        var unitOfWork = scope.ServiceProvider.GetRequiredService<IWriteUnitOfWork>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(AdminSeedConfiguration));

        var users = unitOfWork.DbContext.Set<User>().IgnoreQueryFilters();
        if (await users.AnyAsync(u => u.Id == UserConstants.AdminId))
        {
            return;
        }

        var email = app.Configuration[ConfigKeys.Seed.AdminEmail];
        await unitOfWork.GetRepository<User>().Add(new User
        {
            Id = UserConstants.AdminId,
            FirstName = "Admin",
            UserName = userName,
            NormalizedUserName = userName.ToUpperInvariant(),
            Email = string.IsNullOrWhiteSpace(email) ? null : email,
            NormalizedEmail = string.IsNullOrWhiteSpace(email) ? null : email.ToUpperInvariant(),
            EmailConfirmed = true,
            PasswordHash = password.HashPassword(),
            SecurityStamp = Guid.NewGuid().ToString("N"),
            ConcurrencyStamp = Guid.NewGuid().ToString(),
            LockoutEnabled = true,
            UserRoles = [new UserRole { RoleId = UserConstants.Role.SuperAdmin }],
        });
        await unitOfWork.SaveChanges();

        logger.LogInformation("First administrator {UserName} created", userName);
    }
}
