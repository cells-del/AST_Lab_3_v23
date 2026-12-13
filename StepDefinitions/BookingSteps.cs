using System.Text.Json.Nodes;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;
using WebApiTests.Api;

namespace WebApiTests.StepDefinitions;

[Binding]
public class BookingSteps
{
    private readonly ApiContext _ctx;
    public BookingSteps(ApiContext ctx) => _ctx = ctx;

    // ---------- Given ----------

    [Given(@"the restful-booker API is available")]
    public void GivenApiIsAvailable()
    {
        var response = _ctx.Booker.Execute(ApiContext.NewRequest("ping", Method.Get));
        Assert.AreEqual(201, (int)response.StatusCode); // restful-booker returns 201 Created
    }

    [Given(@"I am authenticated as admin")]
    public void GivenIAmAuthenticated()
    {
        RequestToken("admin", "password123");
        var token = _ctx.Json["token"]?.ToString();
        Assert.IsFalse(string.IsNullOrEmpty(token), "Token was not returned");
        _ctx.Token = token;
    }

    [Given(@"I have booking data for ""(.*)"" ""(.*)""")]
    public void GivenIHaveBookingData(string firstName, string lastName) =>
        _ctx.BookingBody = BuildBooking(firstName, lastName);

    [Given(@"a booking exists for ""(.*)"" ""(.*)""")]
    public void GivenBookingExists(string firstName, string lastName)
    {
        _ctx.BookingBody = BuildBooking(firstName, lastName);
        CreateBooking();
        Assert.AreEqual(200, (int)_ctx.Response.StatusCode);
        _ctx.BookingId = _ctx.Json["bookingid"].GetValue<int>();
    }

    // ---------- When ----------

    [When(@"I request the list of bookings")]
    public void WhenIRequestList() =>
        _ctx.Response = _ctx.Booker.Execute(ApiContext.NewRequest("booking", Method.Get));

    [When(@"I create the booking")]
    public void WhenICreateBooking() => CreateBooking();

    [When(@"I get the booking by id")]
    public void WhenIGetBooking() =>
        _ctx.Response = _ctx.Booker.Execute(
            ApiContext.NewRequest($"booking/{_ctx.BookingId}", Method.Get));

    [When(@"I update the booking with firstname ""(.*)"" and lastname ""(.*)""")]
    public void WhenIUpdateBooking(string firstName, string lastName)
    {
        var body = BuildBooking(firstName, lastName);
        var request = ApiContext.NewRequest($"booking/{_ctx.BookingId}", Method.Put);
        request.AddHeader("Cookie", $"token={_ctx.Token}");
        request.AddStringBody(body.ToJsonString(), DataFormat.Json);
        _ctx.Response = _ctx.Booker.Execute(request);
    }

    [When(@"I partially update the booking firstname to ""(.*)""")]
    public void WhenIPatchBooking(string firstName)
    {
        var body = new JsonObject { ["firstname"] = firstName };
        var request = ApiContext.NewRequest($"booking/{_ctx.BookingId}", Method.Patch);
        request.AddHeader("Cookie", $"token={_ctx.Token}");
        request.AddStringBody(body.ToJsonString(), DataFormat.Json);
        _ctx.Response = _ctx.Booker.Execute(request);
    }

    [When(@"I delete the booking")]
    public void WhenIDeleteBooking()
    {
        var request = ApiContext.NewRequest($"booking/{_ctx.BookingId}", Method.Delete);
        request.AddHeader("Cookie", $"token={_ctx.Token}");
        _ctx.Response = _ctx.Booker.Execute(request);
    }

    [When(@"I request an auth token with username ""(.*)"" and password ""(.*)""")]
    public void WhenIRequestToken(string user, string password) => RequestToken(user, password);

    // ---------- Then ----------

    [Then(@"the response is a non-empty JSON array")]
    public void ThenResponseIsNonEmptyArray()
    {
        var array = _ctx.Json as JsonArray;
        Assert.IsNotNull(array, "Response is not a JSON array");
        Assert.Greater(array.Count, 0);
    }

    [Then(@"the response contains a booking id")]
    public void ThenResponseContainsBookingId()
    {
        var id = _ctx.Json["bookingid"];
        Assert.IsNotNull(id, "bookingid not found");
        _ctx.BookingId = id.GetValue<int>();
        Assert.Greater(_ctx.BookingId, 0);
    }

    // ---------- helpers ----------

    private void CreateBooking()
    {
        var request = ApiContext.NewRequest("booking", Method.Post);
        request.AddStringBody(_ctx.BookingBody.ToJsonString(), DataFormat.Json);
        _ctx.Response = _ctx.Booker.Execute(request);
    }

    private void RequestToken(string user, string password)
    {
        var body = new JsonObject { ["username"] = user, ["password"] = password };
        var request = ApiContext.NewRequest("auth", Method.Post);
        request.AddStringBody(body.ToJsonString(), DataFormat.Json);
        _ctx.Response = _ctx.Booker.Execute(request);
    }

    private static JsonObject BuildBooking(string firstName, string lastName) => new()
    {
        ["firstname"] = firstName,
        ["lastname"] = lastName,
        ["totalprice"] = 111,
        ["depositpaid"] = true,
        ["bookingdates"] = new JsonObject
        {
            ["checkin"] = "2026-01-01",
            ["checkout"] = "2026-01-05"
        },
        ["additionalneeds"] = "Breakfast"
    };
}
