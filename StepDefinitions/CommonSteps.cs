using System.Text.Json.Nodes;
using NUnit.Framework;
using TechTalk.SpecFlow;
using WebApiTests.Api;

namespace WebApiTests.StepDefinitions;

/// <summary>Steps shared by both features (status code, JSON field checks).</summary>
[Binding]
public class CommonSteps
{
    private readonly ApiContext _ctx;
    public CommonSteps(ApiContext ctx) => _ctx = ctx;

    [Then(@"the response status code is (\d+)")]
    public void ThenStatusCodeIs(int expected) =>
        Assert.AreEqual(expected, (int)_ctx.Response.StatusCode,
            $"Unexpected status. Body: {_ctx.Response.Content}");

    [Then(@"the JSON field ""(.*)"" equals ""(.*)""")]
    public void ThenFieldEquals(string field, string expected)
    {
        var node = FindField(_ctx.Json, field);
        Assert.IsNotNull(node, $"Field '{field}' not found in: {_ctx.Response.Content}");
        Assert.AreEqual(expected, node.ToString());
    }

    // A field can be at the top level (GET, PUT, PATCH) or inside "booking" (POST).
    private static JsonNode FindField(JsonNode root, string field) =>
        root[field] ?? root["booking"]?[field];
}
