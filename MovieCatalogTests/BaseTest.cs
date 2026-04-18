using NUnit.Framework;
using RestSharp;
using System.Text.Json;

public class BaseTest
{
    protected RestClient client;
    protected static string token;

    [OneTimeSetUp]
    public void Setup()
    {
        client = new RestClient("http://144.91.123.158:5000/api");

        var request = new RestRequest("/User/Authentication", Method.Post);
        request.AddJsonBody(new
        {
            email = "test12345_987@gmail.com",
            password = "123456"
        });

        var response = client.Execute(request);

        var json = JsonSerializer.Deserialize<JsonElement>(response.Content);
        token = json.GetProperty("accessToken").GetString();

        client.AddDefaultHeader("Authorization", $"Bearer {token}");
    }

    [OneTimeTearDown]
    public void Cleanup()
    {
        client?.Dispose();
    }
}