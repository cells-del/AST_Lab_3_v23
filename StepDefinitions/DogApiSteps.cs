using System.Text.Json.Nodes;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;
using WebApiTests.Api;

namespace WebApiTests.StepDefinitions;

[Binding]
public class DogApiSteps
{
    private readonly ApiContext _ctx;
    public DogApiSteps(ApiContext ctx) => _ctx = ctx;

    // ---------- When ----------

    [When(@"I request the list of all dog breeds")]
    public void WhenIRequestAllBreeds() => Get("breeds/list/all");

    [When(@"I request a random dog image")]
    public void WhenIRequestRandomImage() => Get("breeds/image/random");

    [When(@"I request (\d+) random dog images")]
    public void WhenIRequestRandomImages(int count) => Get($"breeds/image/random/{count}");

    [When(@"I request images of the breed ""(.*)""")]
    public void WhenIRequestBreedImages(string breed) => Get($"breed/{breed}/images");

    // ---------- Then ----------

    [Then(@"the breed list contains ""(.*)""")]
    public void ThenBreedListContains(string breed)
    {
        var breeds = _ctx.Json["message"] as JsonObject;
        Assert.IsNotNull(breeds, "'message' is not a JSON object");
        Assert.IsTrue(breeds.ContainsKey(breed), $"Breed '{breed}' not found");
    }

    [Then(@"the image URL points to the Dog CEO image host")]
    public void ThenImageUrlIsValid()
    {
        var url = _ctx.Json["message"]?.ToString();
        StringAssert.StartsWith("https://images.dog.ceo/breeds/", url);
    }

    [Then(@"the response contains exactly (\d+) images")]
    public void ThenExactlyImages(int expected)
    {
        var images = _ctx.Json["message"] as JsonArray;
        Assert.IsNotNull(images, "'message' is not a JSON array");
        Assert.AreEqual(expected, images.Count);
    }

    [Then(@"the response contains a non-empty list of images")]
    public void ThenNonEmptyImages()
    {
        var images = _ctx.Json["message"] as JsonArray;
        Assert.IsNotNull(images, "'message' is not a JSON array");
        Assert.Greater(images.Count, 0);
    }

    private void Get(string resource) =>
        _ctx.Response = _ctx.Dog.Execute(ApiContext.NewRequest(resource, Method.Get));
}
