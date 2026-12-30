using System.Net;
using Newtonsoft.Json.Linq;
using NUnit.Framework;
using RestSharp;

namespace UnitTesting.ApiTests
{
    // Runs against the public Swagger Petstore API, so it needs an internet connection.
    public class PetstoreTests
    {
        private const string BaseUrl = "https://petstore.swagger.io/v2";
        private const int MaxAttempts = 10;
        private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(500);

        private RestClient client = null!;
        private long petId;

        [SetUp]
        public void SetUp()
        {
            client = new RestClient(BaseUrl);

            // Anyone can use this API, so a random ID avoids clashing with other people's pets.
            petId = Random.Shared.NextInt64(1_000_000_000, 1_000_000_000_000);
        }

        [TearDown]
        public async Task TearDown()
        {
            await client.ExecuteAsync(new RestRequest($"/pet/{petId}", Method.Delete));
            client.Dispose();
        }

        [Test]
        public async Task CreatedPet_CanBeReadBack()
        {
            var newPet = new JObject
            {
                ["id"] = petId,
                ["name"] = $"pet-{petId}",
                ["photoUrls"] = new JArray("https://example.com/photo.png"),
                ["status"] = "available"
            };

            var created = await client.ExecuteAsync(
                new RestRequest("/pet", Method.Post).AddStringBody(newPet.ToString(), DataFormat.Json));
            AssertOk(created);

            var read = await GetPetWhenAvailable();
            AssertOk(read);

            var pet = JObject.Parse(read.Content!);
            Assert.Multiple(() =>
            {
                Assert.That((long?)pet["id"], Is.EqualTo(petId));
                Assert.That((string?)pet["name"], Is.EqualTo($"pet-{petId}"));
                Assert.That((string?)pet["status"], Is.EqualTo("available"));
            });
        }

        // A new pet can take a moment to appear, so "not found" is retried a few times.
        private async Task<RestResponse> GetPetWhenAvailable()
        {
            for (var attempt = 1; ; attempt++)
            {
                var response = await client.ExecuteAsync(new RestRequest($"/pet/{petId}", Method.Get));
                if (response.StatusCode != HttpStatusCode.NotFound || attempt == MaxAttempts)
                {
                    return response;
                }

                await Task.Delay(RetryDelay);
            }
        }

        private static void AssertOk(RestResponse response)
        {
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK),
                $"{response.Request.Method} {response.ResponseUri}: {response.ErrorMessage} {response.Content}");
        }
    }
}
