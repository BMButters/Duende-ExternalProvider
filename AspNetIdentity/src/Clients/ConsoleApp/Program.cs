using Duende.IdentityModel.Client;
using System.Net.Http.Json;
using System.Text.Json;

// Discovery and HTTP setup
var client = new HttpClient();
var disco = await client.GetDiscoveryDocumentAsync("https://localhost:5001"); 
if (disco.IsError)
{
    Console.WriteLine($"Discovery error: {disco.Error}");
    return;
}

// === Test with READ scope only ===
await TestScopes("weatherapi.read");

// === Test with WRITE scope only ===
await TestScopes("weatherapi.write");

// === Test with BOTH scopes ===
await TestScopes("weatherapi.read weatherapi.write");

Console.Read();

async Task TestScopes(string scopes)
{
    Console.WriteLine($"\n🔑 Requesting token with scopes: {scopes}");

    var tokenResponse = await client.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
    {
        Address = disco.TokenEndpoint,
        ClientId = "external-service",
        ClientSecret = "SuperSecretPassword",
        Scope = scopes
    });

    if (tokenResponse.IsError)
    {
        Console.WriteLine($"Token error: {tokenResponse.Error}");
        return;
    }

    Console.WriteLine("✅ Got access token");

    var apiClient = new HttpClient();
    apiClient.SetBearerToken(tokenResponse.AccessToken);

    // Test GET (requires weatherapi.read)
    var getResponse = await apiClient.GetAsync("https://localhost:6002/weatherforecast"); 
    Console.WriteLine($"GET /weatherforecast → {getResponse.StatusCode}");
    if (getResponse.IsSuccessStatusCode)
    {
        var data = await getResponse.Content.ReadFromJsonAsync<object>();
        Console.WriteLine(JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
    }

    // Test POST (requires weatherapi.write)
    var payload = new { Date = DateTime.Now.ToString("yyyy-MM-dd"), TemperatureC = 20, Summary = "Sunny" };
    var postResponse = await apiClient.PostAsJsonAsync("https://localhost:6002/weatherforecast", payload);
    Console.WriteLine($"POST /weatherforecast → {postResponse.StatusCode}");
    if (postResponse.IsSuccessStatusCode)
    {
        var data = await postResponse.Content.ReadFromJsonAsync<object>();
        Console.WriteLine(JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true }));
    }

}
