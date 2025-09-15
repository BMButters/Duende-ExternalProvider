using Duende.IdentityServer.Models;

namespace IdentityServerAspNetIdentity;

public static class Config
{
   
    // The permissions or capabilities a client can request.
    // use in authorization policies to restrict what a client can access.
    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
        {
            new ApiScope("weatherapi.read"),
            new ApiScope("weatherapi.write"),
        };

    // ✅ API Resources (Your APIs) that are protected by IdentityServer.
    // They are associated with one or more ApiScopes
    public static IEnumerable<ApiResource> ApiResources => new[]
    {
        new ApiResource("weatherapi")
        {
            Scopes = new List<string> {"weatherapi.read", "weatherapi.write"},
            ApiSecrets = new List<Secret> {new Secret("ScopeSecret".Sha256())}
        }
    };


    // ✅ Clients (Apps that log in users or call APIs)

    public static IEnumerable<Client> Clients =>
        new Client[]
        {
           
            // Example 1
            new Client
            {
              ClientId = "external-service",

              AllowedGrantTypes = GrantTypes.ClientCredentials,
              ClientSecrets = {new Secret("SuperSecretPassword".Sha256())},

              AllowedScopes = {"weatherapi.read", "weatherapi.write"}
            },

            // Example 2
            new Client
            {
                ClientId = "postman-test",
                AllowedGrantTypes = GrantTypes.ClientCredentials,
                ClientSecrets = { new Secret("postmanSecret".Sha256()) },
                AllowedScopes = { "weatherapi.read" }
            }
          
        };
}
