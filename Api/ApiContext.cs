using System.Text.Json.Nodes;
using RestSharp;

namespace WebApiTests.Api;

/// <summary>
/// Shared state of one scenario. SpecFlow creates a new instance for every scenario
/// and injects it into the step classes through their constructors.
/// </summary>
public class ApiContext : IDisposable
{
    public const string BookerUrl = "https://restful-booker.herokuapp.com";
    public const string DogUrl = "https://dog.ceo/api";

    public RestClient Booker { get; } = new RestClient(BookerUrl);
    public RestClient Dog { get; } = new RestClient(DogUrl);

    public RestResponse Response { get; set; }
    public string Token { get; set; }
    public int BookingId { get; set; }
    public JsonObject BookingBody { get; set; }

    /// <summary>Parsed JSON body of the last response.</summary>
    public JsonNode Json => JsonNode.Parse(Response.Content);

    public static RestRequest NewRequest(string resource, Method method)
    {
        var request = new RestRequest(resource, method);
        request.AddHeader("Accept", "application/json");
        return request;
    }

    public void Dispose()
    {
        Booker.Dispose();
        Dog.Dispose();
    }
}
