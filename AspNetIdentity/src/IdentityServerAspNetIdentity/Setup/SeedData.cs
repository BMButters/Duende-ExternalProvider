using Duende.IdentityModel;
using Duende.IdentityServer.EntityFramework.DbContexts;
using IdentityServerAspNetIdentity;
using IdentityServerAspNetIdentity.Data;
using IdentityServerAspNetIdentity.Models;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using Duende.IdentityServer.EntityFramework.Mappers;
using Microsoft.EntityFrameworkCore;

public class SeedData
{
    public static void EnsureSeedData(WebApplication app)
    {
        using var scope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope();

        var appDbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var configDbContext = scope.ServiceProvider.GetService<ConfigurationDbContext>();
        var persistedGrantDbContext = scope.ServiceProvider.GetService<PersistedGrantDbContext>();

        if (appDbContext.Database.IsInMemory())
        {
            appDbContext.Database.EnsureCreated();

            if (configDbContext != null)
                configDbContext.Database.EnsureCreated();

            if (persistedGrantDbContext != null)
                persistedGrantDbContext.Database.EnsureCreated();
        }
        else
        {
            appDbContext.Database.Migrate();

            if (configDbContext != null)
                configDbContext.Database.Migrate();

            if (persistedGrantDbContext != null)
                persistedGrantDbContext.Database.Migrate();
        }

        // SeedUsers(scope);

        if (configDbContext != null)
            SeedIdentityServerData(configDbContext);
    }

    private static void SeedUsers(IServiceScope scope)
    {
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        var alice = userMgr.FindByNameAsync("alice").Result;
        if (alice == null)
        {
            alice = new ApplicationUser
            {
                UserName = "alice",
                Email = "AliceSmith@example.com",
                EmailConfirmed = true,
                CurrentSystemId = 1,
            };
            var result = userMgr.CreateAsync(alice, "Pass123$").Result;
            if (!result.Succeeded)
                throw new Exception(result.Errors.First().Description);

            result = userMgr.AddClaimsAsync(alice, new[]
            {
                new Claim(JwtClaimTypes.Name, "Alice Smith"),
                new Claim(JwtClaimTypes.GivenName, "Alice"),
                new Claim(JwtClaimTypes.FamilyName, "Smith"),
                new Claim(JwtClaimTypes.WebSite, "http://alice.example.com"),
            }).Result;
            if (!result.Succeeded)
                throw new Exception(result.Errors.First().Description);
        }

        var bob = userMgr.FindByNameAsync("bob").Result;
        if (bob == null)
        {
            bob = new ApplicationUser
            {
                UserName = "bob",
                Email = "BobSmith@example.com",
                EmailConfirmed = true
            };
            var result = userMgr.CreateAsync(bob, "Pass123$").Result;
            if (!result.Succeeded)
                throw new Exception(result.Errors.First().Description);

            result = userMgr.AddClaimsAsync(bob, new[]
            {
                new Claim(JwtClaimTypes.Name, "Bob Smith"),
                new Claim(JwtClaimTypes.GivenName, "Bob"),
                new Claim(JwtClaimTypes.FamilyName, "Smith"),
                new Claim(JwtClaimTypes.WebSite, "http://bob.example.com"),
                new Claim("location", "somewhere")
            }).Result;
            if (!result.Succeeded)
                throw new Exception(result.Errors.First().Description);
        }
    }

    private static void SeedIdentityServerData(ConfigurationDbContext context)
    {
        // Add Clients
        if (!context.Clients.Any())
        {
            foreach (var client in Config.Clients)
            {
                context.Clients.Add(client.ToEntity());
            }
            context.SaveChanges();
        }

        // Add ApiScopes
        if (!context.ApiScopes.Any())
        {
            foreach (var scope in Config.ApiScopes)
            {
                context.ApiScopes.Add(scope.ToEntity());
            }
            context.SaveChanges();
        }

        // Add ApiResources
        if (!context.ApiResources.Any() && Config.ApiResources.Any())
        {
            foreach (var resource in Config.ApiResources)
            {
                context.ApiResources.Add(resource.ToEntity());
            }
            context.SaveChanges();
        }
    }
}
