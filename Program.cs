using IdentityModel.Client;
using System.Net.Http;
using System.Net.Http.Headers;

// ================================
// 1. Discover endpoints
// ================================
var client = new HttpClient();

// NOTE: đường dẫn ".well-known/openid-configuration"
var disco = await client.GetDiscoveryDocumentAsync("https://localhost:5000");
if (disco.IsError)
{
    Console.WriteLine($"Discovery error: {disco.Error}");
    return;
}

// ================================
// 2. Request access token
// ================================
var tokenResponse = await client.RequestClientCredentialsTokenAsync(new ClientCredentialsTokenRequest
{
    Address = disco.TokenEndpoint,
    ClientId = "api-client",
    ClientSecret = "Api@123",
    Scope = "api"
});

if (tokenResponse.IsError)
{
    Console.WriteLine($"Token error: {tokenResponse.Error}");
    return;
}

Console.WriteLine("ACCESS TOKEN:");
Console.WriteLine(tokenResponse.AccessToken);
Console.WriteLine("==================================");

// ================================
// 3. Call protected API
// ================================
var apiClient = new HttpClient();
apiClient.DefaultRequestHeaders.Authorization =
    new AuthenticationHeaderValue("Bearer", tokenResponse.AccessToken);

var result = await apiClient.GetStringAsync("https://localhost:5001/api/product/get-all-protected");

Console.WriteLine("API RESPONSE:");
Console.WriteLine(result);
